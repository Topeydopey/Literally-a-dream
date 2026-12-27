using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SlotMachineSprites : MonoBehaviour
{
    public Image slot1Image;
    public Image slot2Image;
    public Image slot3Image;
    public TextMeshProUGUI resultText;
    public Button spinButton;

    public Sprite[] slotSymbols;
    public float shuffleSpeed = 0.1f;
    public float shuffleDuration = 2f;
    public float slotDelay = 0.5f;

    public AudioClip buttonPressSound;
    public AudioClip spinningSound;
    public AudioClip winSound;
    public AudioClip loseSound;

    public int spinCost = 10; // Points deducted for each spin
    public int smallWinReward = 20; // Points rewarded for small win
    public int jackpotReward = 100; // Points rewarded for jackpot
    [Range(0f, 1f)] public float luckySevenChance = 0.15f; // With the lucky seven, how often a slot copies the one before it

    public bool IsSpinning { get; private set; }

    private AudioSource audioSource;

    private void Awake()
    {
        // Ensure there's an AudioSource attached to this GameObject
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    private void OnEnable()
    {
        resultText.text = "Spin to win!\n" + spinCost + " points a spin";
    }

    public void Spin()
    {
        if (IsSpinning) return;

        // Deduct score for spinning
        if (!ScoreManager.instance.DeductScore(spinCost))
        {
            resultText.text = "Not enough points!";
            return;
        }

        IsSpinning = true;
        spinButton.interactable = false;
        PlaySound(buttonPressSound);
        StartCoroutine(PlaySpin());
    }

    private IEnumerator PlaySpin()
    {
        Sprite symbol1 = RandomSymbol();
        Sprite symbol2 = NextSymbol(symbol1);
        Sprite symbol3 = NextSymbol(symbol2);

        StartCoroutine(ShuffleSlot(slot1Image, slotDelay * 0, symbol1));
        StartCoroutine(ShuffleSlot(slot2Image, slotDelay * 1, symbol2));
        yield return ShuffleSlot(slot3Image, slotDelay * 2, symbol3);

        audioSource.Stop();
        ShowResult(symbol1, symbol2, symbol3);

        spinButton.interactable = true;
        IsSpinning = false;
    }

    private Sprite RandomSymbol()
    {
        return slotSymbols[Random.Range(0, slotSymbols.Length)];
    }

    private Sprite NextSymbol(Sprite previous)
    {
        bool isLucky = Inventory.Has(ShopItem.LuckySeven) && Random.value < luckySevenChance;
        return isLucky ? previous : RandomSymbol();
    }

    private IEnumerator ShuffleSlot(Image slotImage, float delay, Sprite finalSymbol)
    {
        yield return Wait(delay);

        if (!audioSource.isPlaying)
        {
            PlaySound(spinningSound, true);
        }

        for (float elapsedTime = 0f; elapsedTime < shuffleDuration; elapsedTime += shuffleSpeed)
        {
            slotImage.sprite = RandomSymbol();
            yield return Wait(shuffleSpeed);
        }

        slotImage.sprite = finalSymbol;
    }

    // The level is frozen while its slot machine is open, so count real time instead,
    // except while the pause menu is open on top (the only thing that pauses the sound)
    private static IEnumerator Wait(float seconds)
    {
        while (seconds > 0f)
        {
            yield return null;
            if (!AudioListener.pause) seconds -= Time.unscaledDeltaTime;
        }
    }

    private void ShowResult(Sprite symbol1, Sprite symbol2, Sprite symbol3)
    {
        if (symbol1 == symbol2 && symbol2 == symbol3)
        {
            Win("Jackpot! You win!", jackpotReward);
        }
        else if (symbol1 == symbol2 || symbol2 == symbol3 || symbol1 == symbol3)
        {
            Win("You got a small win!", smallWinReward);
        }
        else
        {
            resultText.text = "Try again!";
            PlaySound(loseSound);
        }
    }

    private void Win(string message, int reward)
    {
        resultText.text = message + "\n+" + reward + " points";
        PlaySound(winSound);
        ScoreManager.instance.AddScore(reward);
    }

    private void PlaySound(AudioClip clip, bool loop = false)
    {
        if (clip != null)
        {
            audioSource.loop = loop;
            audioSource.clip = clip;
            audioSource.Play();
        }
    }
}
