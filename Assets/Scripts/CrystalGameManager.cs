using System;
using UnityEngine;

/// <summary>Owns the crystal collection score for the current game session.</summary>
public sealed class CrystalGameManager : MonoBehaviour
{
    /// <summary>Raised whenever the score changes, with the updated score.</summary>
    public event Action<int> ScoreChanged;

    public int Score { get; private set; }

    private void OnEnable()
    {
        CrystalCollectible.Collected += HandleCrystalCollected;
    }

    private void OnDisable()
    {
        CrystalCollectible.Collected -= HandleCrystalCollected;
    }

    private void HandleCrystalCollected(CrystalCollectible collectible)
    {
        if (collectible == null)
        {
            return;
        }

        Score++;
        ScoreChanged?.Invoke(Score);
    }
}
