using System;
using UnityEngine;

/// <summary>
/// The only place the score is kept. It survives scene changes, and anything that shows or
/// reacts to the score listens to ScoreChanged.
/// </summary>
public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance; // Singleton instance
    public static event Action<int> ScoreChanged; // Sent with the new score

    private int score = 0;

    // Safe to read in any scene, even one opened on its own without a ScoreManager
    public static int CurrentScore => instance != null ? instance.score : 0;

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject); // Reloading the level brings a second copy, keep the first
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject); // Persist the score across scenes
    }

    public void AddScore(int amount)
    {
        SetScore(score + amount);
    }

    public bool DeductScore(int amount)
    {
        if (score < amount) return false; // Not enough points

        SetScore(score - amount);
        return true;
    }

    public void ResetScore()
    {
        SetScore(0);
    }

    private void SetScore(int newScore)
    {
        score = Mathf.Max(newScore, 0);
        ScoreChanged?.Invoke(score);
    }
}
