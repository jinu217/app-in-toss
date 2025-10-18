using System.Collections.Generic;
using UnityEngine;

public class TreeStats : Singleton<TreeStats>
{

    public static Dictionary<int, List<float>> TreeSpawnTable = new()
    {
        { 20,  new List<float> { 1f, 0f, 0f, 0f, 0f, 0f, 0f, 0f, 0f, 0f } },
        { 40,  new List<float> { 0.8f, 0.2f, 0f, 0f, 0f, 0f, 0f, 0f, 0f, 0f } },
        { 60,  new List<float> { 0.6f, 0.3f, 0.1f, 0f, 0f, 0f, 0f, 0f, 0f, 0f } },
        { 80,  new List<float> { 0.4f, 0.35f, 0.2f, 0.05f, 0f, 0f, 0f, 0f, 0f, 0f } },
        { 100, new List<float> { 0.25f, 0.3f, 0.25f, 0.15f, 0.05f, 0f, 0f, 0f, 0f, 0f } },
        { 120, new List<float> { 0.15f, 0.25f, 0.25f, 0.2f, 0.1f, 0.05f, 0f, 0f, 0f, 0f } },
        { 140, new List<float> { 0.1f, 0.2f, 0.25f, 0.2f, 0.15f, 0.1f, 0f, 0f, 0f, 0f } },
        { 160, new List<float> { 0.05f, 0.15f, 0.25f, 0.25f, 0.15f, 0.1f, 0.05f, 0f, 0f, 0f } },
        { 180, new List<float> { 0.03f, 0.1f, 0.2f, 0.25f, 0.2f, 0.12f, 0.07f, 0.03f, 0f, 0f } },
        { 200, new List<float> { 0.02f, 0.08f, 0.15f, 0.2f, 0.2f, 0.15f, 0.1f, 0.07f, 0.03f, 0f } },
        { 220, new List<float> { 0.01f, 0.06f, 0.12f, 0.18f, 0.2f, 0.18f, 0.12f, 0.08f, 0.05f, 0f } },
        { 240, new List<float> { 0f, 0.04f, 0.1f, 0.15f, 0.2f, 0.2f, 0.15f, 0.1f, 0.06f, 0f } },
        { 260, new List<float> { 0f, 0.02f, 0.08f, 0.12f, 0.18f, 0.22f, 0.18f, 0.12f, 0.08f, 0f } },
        { 280, new List<float> { 0f, 0.01f, 0.05f, 0.1f, 0.15f, 0.2f, 0.2f, 0.13f, 0.1f, 0.06f } },
        { 300, new List<float> { 0f, 0f, 0.03f, 0.08f, 0.12f, 0.18f, 0.2f, 0.15f, 0.12f, 0.12f } },
        { 320, new List<float> { 0f, 0f, 0.02f, 0.05f, 0.1f, 0.15f, 0.18f, 0.18f, 0.15f, 0.17f } }
    };

    private static readonly List<int> ScoreThresholds;

    static TreeStats()
    {
        ScoreThresholds = new List<int>(TreeSpawnTable.Keys);
        ScoreThresholds.Sort();
    }

    /// <summary>
    /// Determines the grade based on the player's score using the configured spawn table.
    /// </summary>
    public int GetGradeByScore(int score)
    {
        if (ScoreThresholds.Count == 0)
        {
            return 0;
        }

        int selectedThreshold = ScoreThresholds[0];
        for (int i = 0; i < ScoreThresholds.Count; i++)
        {
            if (score >= ScoreThresholds[i])
            {
                selectedThreshold = ScoreThresholds[i];
            }
            else
            {
                break;
            }
        }

        if (!TreeSpawnTable.TryGetValue(selectedThreshold, out List<float> probabilities) || probabilities == null || probabilities.Count == 0)
        {
            return 0;
        }

        float randomValue = Random.value;
        float cumulative = 0f;

        for (int i = 0; i < probabilities.Count; i++)
        {
            cumulative += probabilities[i];
            if (randomValue <= cumulative)
            {
                return i;
            }
        }

        return probabilities.Count - 1;
    }
}
