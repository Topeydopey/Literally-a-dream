using System.Collections;
using TMPro;
using UnityEngine;

/// <summary>
/// How the slot machine treated the player this run, for the ending. The rows appear one at a time,
/// and what it all came down to is saved for last: how much they gained or lost.
/// </summary>
public class SlotStatsCard : MonoBehaviour
{
    public CanvasGroup group;

    [Header("Rows")] // Two texts, so the numbers line up on the right
    public TextMeshProUGUI names;
    public TextMeshProUGUI numbers;
    public float rowDelay = 0.3f; // Time between each row

    [Header("Result")]
    public GameObject result; // Hidden until it is revealed
    public TextMeshProUGUI resultName;
    public TextMeshProUGUI resultNumber;
    public Color gainColor = Color.green;
    public Color lossColor = Color.red;

    public IEnumerator RevealRows()
    {
        names.text = "Spins\nJackpots\nSmall wins\nPoints spent\nPoints won";
        numbers.text = string.Join("\n", RunStats.SlotSpins, RunStats.SlotJackpots, RunStats.SlotSmallWins,
            RunStats.SlotPointsSpent, RunStats.SlotPointsWon);
        result.SetActive(false);

        const int RowCount = 5;
        for (int shown = 0; shown <= RowCount; shown++)
        {
            names.maxVisibleLines = shown;
            numbers.maxVisibleLines = shown;
            yield return new WaitForSeconds(rowDelay);
        }
    }

    public void RevealResult()
    {
        int points = RunStats.SlotProfit;
        resultName.text = points > 0 ? "You gained" : points < 0 ? "You lost" : "You broke even";
        resultNumber.text = points.ToString("+0;-0;0");
        resultNumber.color = points > 0 ? gainColor : points < 0 ? lossColor : Color.white;
        result.SetActive(true);
    }
}
