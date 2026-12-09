using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI keysText;
    [SerializeField] private int totalKeys = 7;

    private int score;
    private int keys;

    private void Awake()
    {
        Instance = this;
        UpdateUI();
    }

    public void AddScore(int amount) { score += amount; UpdateUI(); }
    public void AddKey() { keys++; UpdateUI(); }
    public int GetScore() => score;

    private void UpdateUI()
    {
        if (scoreText != null) scoreText.text = "Score: " + score;
        if (keysText != null) keysText.text = $"Keys: {keys} / {totalKeys}";
    }
}
