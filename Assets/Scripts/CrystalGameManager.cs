using UnityEngine;
using UnityEngine.UI;

public class CrystalGameManager : MonoBehaviour
{
    public static CrystalGameManager Instance { get; private set; }
    private int score;
    private Text scoreText;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void Start() => UpdateScore();

    public void CollectCrystal()
    {
        score++;
        UpdateScore();
    }

    private void UpdateScore()
    {
        if (scoreText == null)
        {
            Canvas canvas = FindObjectOfType<Canvas>();
            if (canvas != null)
            {
                Transform label = canvas.transform.Find("ScoreText");
                if (label != null) scoreText = label.GetComponent<Text>();
            }
        }
        if (scoreText != null) scoreText.text = "Crystals: " + score;
    }
}