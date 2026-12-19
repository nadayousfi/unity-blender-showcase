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
        if (gameManager == null)
        {
            Debug.LogError("ScoreDisplay requires a CrystalGameManager reference.", this);
            enabled = false;
            return;
        }

        gameManager.ScoreChanged += UpdateScore;
        UpdateScore(gameManager.Score);
    }

    private void OnDisable()
    {
        if (gameManager != null)
        {
            gameManager.ScoreChanged -= UpdateScore;
        }
    }

    /// <summary>Assigns the score source. Intended for editor-generated UI setup.</summary>
    /// <param name="manager">The game manager that owns the score.</param>
    public void SetGameManagerReference(CrystalGameManager manager)
    {
        gameManager = manager;
        if (!enabled && gameObject.activeInHierarchy)
        {
            enabled = true;
        }
    }

    /// <summary>Updates the label with the latest score.</summary>
    /// <param name="score">Number of collected crystals.</param>
    private void UpdateScore(int score)
    {
        scoreText.text = $"Crystals: {score}";
    }
}
