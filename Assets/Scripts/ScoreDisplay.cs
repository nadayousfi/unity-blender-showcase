using UnityEngine;
using UnityEngine.UI;

/// <summary>Displays the current crystal score using a Unity UI Text component.</summary>
[RequireComponent(typeof(Text))]
public sealed class ScoreDisplay : MonoBehaviour
{
    [SerializeField] private CrystalGameManager gameManager;

    private Text scoreText;

    private void Awake()
    {
        scoreText = GetComponent<Text>();
    }

    private void OnEnable()
    {
        SubscribeToGameManager();
    }

    private void OnDisable()
    {
        UnsubscribeFromGameManager();
    }

    /// <summary>Assigns or replaces the score source at runtime or during editor setup.</summary>
    /// <param name="manager">The game manager that owns the score.</param>
    public void SetGameManagerReference(CrystalGameManager manager)
    {
        UnsubscribeFromGameManager();
        gameManager = manager;

        if (isActiveAndEnabled)
        {
            SubscribeToGameManager();
        }
    }

    private void SubscribeToGameManager()
    {
        if (gameManager == null)
        {
            return;
        }

        gameManager.ScoreChanged += UpdateScore;
        UpdateScore(gameManager.Score);
    }

    private void UnsubscribeFromGameManager()
    {
        if (gameManager != null)
        {
            gameManager.ScoreChanged -= UpdateScore;
        }
    }

    /// <summary>Updates the label with the latest score.</summary>
    /// <param name="score">Number of collected crystals.</param>
    private void UpdateScore(int score)
    {
        if (scoreText != null)
        {
            scoreText.text = $"Crystals: {score}";
        }
    }
}
