using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    [SerializeField] private TextMeshProUGUI scoreText;

    private int score;

    private void Awake()
    {
        Instance = this;
        UpdateText();
    }

    public void AddPoints(int amount)
    {
        score += amount;
        UpdateText();
    }

    private void UpdateText()
    {
        scoreText.text = "SCORE: " + score;
    }
}