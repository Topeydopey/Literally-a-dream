using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Waking up back in the car: ordinary scenery, a few traces of the dream, then the tunnel and the main menu.
/// The lines can be changed in the Inspector.
/// </summary>
public class EndingSequence : MonoBehaviour
{
    [Header("Lines")]
    [TextArea] public string wakeUpLine = "Huh? You must have dozed off.";
    [TextArea] public string roadLine = "Same old road. Just trees and hills.";
    [TextArea] public string treesLine = "Nobody out there stomped {0}."; // {0} becomes how many, such as "312 trees"
    [TextArea] public string humansLine = "Or {0}."; // Added if there were any
    [TextArea] public string dreamLine = "It was literally a dream.";
    [TextArea] public string doubtLine = "...right?";
    public float typingSpeed = 0.045f; // Time between each character
    public float readingTime = 2.2f; // How long a finished line stays

    [Header("Scene")]
    public Transform car;
    public Transform flattenedTree; // Passes by like any other tree
    public Transform slotMachine; // Only for players who gambled
    public Transform tunnel; // Its left edge is the entrance
    public DistantCat cat;
    public Volume dreamLook; // The dream's colors, which return with the cat
    public float dreamLookStrength = 0.9f;

    [Header("Screen")]
    public RectTransform topEyelid;
    public RectTransform bottomEyelid;
    public TextMeshProUGUI caption;
    public CanvasGroup titleCard;
    public CanvasGroup skipPrompt;

    [Header("Sound")]
    public AudioSource carHum;
    public AudioSource catSound;

    private const float JustOutOfView = 34f; // Distance from the middle of the window
    private const float SkipDelay = 1.5f; // So a key still held from the shop doesn't skip everything
    private float carHumVolume;
    private bool isLeaving = false;

    private void Start()
    {
        carHumVolume = carHum.volume;
        caption.text = "";
        titleCard.alpha = 0f;
        dreamLook.weight = 0f;
        slotMachine.gameObject.SetActive(RunStats.SlotSpins > 0);
        SetEyesOpen(0f);
        StartCoroutine(Play());
    }

    private void Update()
    {
        if (GameInput.ConfirmPressed && !isLeaving && Time.timeSinceLevelLoad > SkipDelay)
        {
            StopAllCoroutines();
            StartCoroutine(Leave(0.6f));
        }
    }

    private IEnumerator Play()
    {
        yield return new WaitForSeconds(0.8f);
        yield return MoveEyes(0f, 0.35f, 0.7f); // A first sleepy blink
        yield return MoveEyes(0.35f, 0.05f, 0.35f);
        yield return MoveEyes(0.05f, 1f, 1.1f);

        yield return Say(wakeUpLine);
        BringIntoView(flattenedTree);
        yield return Say(roadLine);
        BringIntoView(slotMachine);
        yield return Say(StompLine());

        caption.text = "";
        cat.gameObject.SetActive(true);
        yield return Fade(3.5f, t => dreamLook.weight = t * dreamLookStrength);
        yield return Say(dreamLine);
        caption.text = "";
        cat.NoticeCar();
        catSound.Play();
        yield return new WaitForSeconds(1f);
        BringIntoView(tunnel);
        yield return Say(doubtLine);

        // Wait until the tunnel fills the window
        while (tunnel.position.x > car.position.x - JustOutOfView) yield return null;
        caption.text = "";
        yield return Fade(1.2f, t => titleCard.alpha = t);
        yield return new WaitForSeconds(3.5f);
        yield return Leave(1.2f);
    }

    private IEnumerator Leave(float duration)
    {
        isLeaving = true;
        float startOpen = topEyelid.anchorMin.y * 2f - 1f;
        yield return MoveEyes(startOpen, 0f, duration);
        GameFlow.ReturnToMainMenu();
    }

    private IEnumerator Say(string line)
    {
        caption.text = line;
        for (int shown = 0; shown <= line.Length; shown++)
        {
            caption.maxVisibleCharacters = shown;
            yield return new WaitForSeconds(typingSpeed);
        }
        yield return new WaitForSeconds(readingTime);
    }

    private string StompLine()
    {
        string line = string.Format(treesLine, Count(RunStats.TreesStomped, "tree", "trees"));
        if (RunStats.HumansStomped > 0)
        {
            line += "\n" + string.Format(humansLine, Count(RunStats.HumansStomped, "person", "people"));
        }
        return line;
    }

    private static string Count(int amount, string one, string many)
    {
        return amount + " " + (amount == 1 ? one : many);
    }

    private void BringIntoView(Transform prop)
    {
        prop.position = new Vector3(car.position.x + JustOutOfView, prop.position.y, prop.position.z);
    }

    private IEnumerator MoveEyes(float from, float to, float duration)
    {
        yield return Fade(duration, t => SetEyesOpen(Mathf.Lerp(from, to, t)));
    }

    // The eyelids meet in the middle when closed and leave the screen when open
    private void SetEyesOpen(float open)
    {
        topEyelid.anchorMin = new Vector2(0f, 0.5f + open / 2f);
        topEyelid.anchorMax = new Vector2(1f, 1f + open / 2f);
        bottomEyelid.anchorMin = new Vector2(0f, -open / 2f);
        bottomEyelid.anchorMax = new Vector2(1f, 0.5f - open / 2f);
        carHum.volume = carHumVolume * open;
        skipPrompt.alpha = open * 0.6f;
    }

    private static IEnumerator Fade(float duration, System.Action<float> apply)
    {
        for (float timer = 0f; timer < duration; timer += Time.deltaTime)
        {
            apply(Mathf.SmoothStep(0f, 1f, timer / duration));
            yield return null;
        }
        apply(1f);
    }
}
