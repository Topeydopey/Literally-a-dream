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
    [TextArea] public string slotsLine = "Or played a slot machine {0}."; // Only for players who gambled
    [TextArea] public string slotsGainedLine = "And gained {0} from it."; // Followed by one of these three
    [TextArea] public string slotsLostLine = "And lost {0} to it.";
    [TextArea] public string slotsEvenLine = "And broke even.";
    [TextArea] public string dreamLine = "It was literally a dream.";
    [TextArea] public string doubtLine = "...right?";
    public float typingSpeed = 0.045f; // Time between each character
    public float readingTime = 2.2f; // How long a finished line stays
    public float statsReadingTime = 1f; // How much longer the slot machine statistics stay

    [Header("Scene")]
    public Transform car;
    public Transform flattenedTree; // Passes by like any other tree
    public Transform slotMachine; // Only for players who gambled
    public Transform tunnel; // Its left edge is the entrance
    public DistantCat cat;
    public Volume dreamLook; // The dream's colors, which return with the cat
    public float dreamLookStrength = 0.9f;

    [Header("Screen")]
    public SleepyEyes eyes;
    public CanvasGroup screen; // Everything below, which fades when leaving
    public TextMeshProUGUI caption;
    public SlotStatsCard slotStats; // Only for players who gambled
    public CanvasGroup titleCard;
    public CanvasGroup skipPrompt;

    [Header("Sound")]
    public AudioSource carHum;
    public AmbientMusicManager radio;
    public AudioSource catSound;

    private const float JustOutOfView = 34f; // Distance from the middle of the window
    private const float SkipDelay = 1.5f; // So a key still held from the shop doesn't skip everything
    private float carHumVolume;
    private float radioVolume;
    private float loudness; // Of the car and its radio, which fade with the eyes
    private bool isLeaving = false;

    private void Start()
    {
        carHumVolume = carHum.volume;
        radioVolume = radio.musicVolume;
        SetLoudness(0f);
        caption.text = "";
        slotStats.group.alpha = 0f;
        titleCard.alpha = 0f;
        skipPrompt.alpha = 0f;
        dreamLook.weight = 0f;
        slotMachine.gameObject.SetActive(RunStats.SlotSpins > 0);
        eyes.open = 0f;
        eyes.blur = 1f;
        eyes.glare = 1f;
        eyes.daylight = 0f;
        StartCoroutine(Play());
    }

    private void Update()
    {
        if (GameInput.ConfirmPressed && !isLeaving && Time.timeSinceLevelLoad > SkipDelay)
        {
            StopAllCoroutines();
            StartCoroutine(Skip());
        }
    }

    private IEnumerator Play()
    {
        yield return WakeUp();

        yield return Say(wakeUpLine);
        BringIntoView(flattenedTree);
        yield return Say(roadLine);
        yield return Say(StompLine());
        if (RunStats.SlotSpins > 0) yield return RememberSlots();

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
        eyes.daylight = 0f;
        yield return Fade(1.2f, t => titleCard.alpha = t);
        yield return new WaitForSeconds(3f);
        yield return NodOff();
        yield return DriftIntoMenu(0.9f, 2.2f);
    }

    // The slot machine drifts past while its statistics appear, and then how it turned out
    private IEnumerator RememberSlots()
    {
        BringIntoView(slotMachine);
        StartCoroutine(Fade(0.6f, t => slotStats.group.alpha = t));
        StartCoroutine(slotStats.RevealRows());
        yield return Say(string.Format(slotsLine, Count(RunStats.SlotSpins, "time", "times")));
        slotStats.RevealResult();
        yield return Say(SlotsResultLine());
        yield return new WaitForSeconds(statsReadingTime);
        yield return Fade(0.6f, t => slotStats.group.alpha = 1f - t);
    }

    // Light shines through the lids first, then the eyes struggle open and slowly get used to the day
    private IEnumerator WakeUp()
    {
        StartCoroutine(Fade(3f, SetLoudness));
        yield return Fade(1.2f, t => eyes.daylight = t);
        StartCoroutine(Fade(1f, t => skipPrompt.alpha = t * 0.6f));

        yield return MoveEyes(0.16f, 0.9f);
        yield return MoveEyes(0f, 0.3f);
        yield return new WaitForSeconds(0.3f);
        yield return MoveEyes(0.42f, 1f);
        yield return MoveEyes(0.2f, 0.7f);
        StartCoroutine(Fade(3.2f, t => eyes.blur = eyes.glare = 1f - t));
        yield return MoveEyes(0.85f, 0.8f);
        yield return MoveEyes(0f, 0.13f); // One proper blink
        yield return MoveEyes(1f, 0.4f);
    }

    // Fighting sleep and losing: each time the eyes open a little less
    private IEnumerator NodOff()
    {
        StartCoroutine(Fade(1.8f, t => screen.alpha = 1f - t));
        StartCoroutine(Fade(4f, t => eyes.blur = t));
        yield return MoveEyes(0.45f, 1.5f);
        yield return MoveEyes(0.7f, 0.5f);
        yield return MoveEyes(0.15f, 1.4f);
        yield return MoveEyes(0.35f, 0.5f);
        yield return MoveEyes(0f, 1.3f);
    }

    private IEnumerator Skip()
    {
        isLeaving = true;
        float startBlur = eyes.blur;
        StartCoroutine(Fade(0.4f, t => screen.alpha = 1f - t));
        StartCoroutine(Fade(0.7f, t => eyes.blur = Mathf.Lerp(startBlur, 1f, t)));
        yield return MoveEyes(0f, 0.8f);
        yield return DriftIntoMenu(0.6f, 1.4f);
    }

    // With the eyes closed, the car fades away and the menu's tunnel takes its place
    private IEnumerator DriftIntoMenu(float darkness, float fadeIn)
    {
        isLeaving = true;
        float startDaylight = eyes.daylight;
        float startLoudness = loudness;
        yield return Fade(darkness, t =>
        {
            eyes.daylight = startDaylight * (1f - t);
            SetLoudness(startLoudness * (1f - t));
        });
        GameFlow.FadeIntoMainMenu(fadeIn);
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

    private string SlotsResultLine()
    {
        int profit = RunStats.SlotProfit;
        if (profit == 0) return slotsEvenLine;

        return string.Format(profit > 0 ? slotsGainedLine : slotsLostLine, Count(Mathf.Abs(profit), "point", "points"));
    }

    private static string Count(int amount, string one, string many)
    {
        return amount + " " + (amount == 1 ? one : many);
    }

    private void BringIntoView(Transform prop)
    {
        prop.position = new Vector3(car.position.x + JustOutOfView, prop.position.y, prop.position.z);
    }

    private IEnumerator MoveEyes(float to, float duration)
    {
        float from = eyes.open;
        yield return Fade(duration, t => eyes.open = Mathf.Lerp(from, to, t));
    }

    private void SetLoudness(float amount)
    {
        loudness = amount;
        carHum.volume = carHumVolume * amount;
        radio.SetVolume(radioVolume * amount);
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
