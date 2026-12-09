using UnityEngine;
using TMPro;

public enum GameState { Playing, Win, Lose }

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Progression")]
    [SerializeField] private float timeLimit = 180f;

    [Header("UI")]
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject gameOverPanel;

    [Header("Audio")]
    [SerializeField] private AudioClip winClip;
    [SerializeField] private AudioClip loseClip;

    public GameState State { get; private set; } = GameState.Playing;

    private float timeLeft;
    private float checkTimer;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        Time.timeScale = 1f;
        timeLeft = timeLimit;
        winPanel.SetActive(false);
        UpdateTimerText();
    }

    private void Update()
    {
        if (State != GameState.Playing) return;

        // player died through PlayerHealth: stop the timer
        // player died through PlayerHealth: stop the timer and play the lose sound
        if (gameOverPanel.activeSelf)
        {
            State = GameState.Lose;
            if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX2D(loseClip);
            return;
        }

        timeLeft -= Time.deltaTime;
        UpdateTimerText();
        if (timeLeft <= 0f)
        {
            Lose();
            return;
        }

        // win check 4 times per second: no keys left on the scene
        checkTimer -= Time.deltaTime;
        if (checkTimer <= 0f)
        {
            checkTimer = 0.25f;
            if (FindObjectsByType<ScorePickup>(FindObjectsSortMode.None).Length == 0)
                Win();
        }
    }

    private void UpdateTimerText()
    {
        int t = Mathf.Max(0, Mathf.CeilToInt(timeLeft));
        timerText.text = $"Time: {t / 60:00}:{t % 60:00}";
    }

    private void Win()
    {
        State = GameState.Win;
        winPanel.SetActive(true);
        Time.timeScale = 0f;
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX2D(winClip);

        // Показываем UI рекорда и передаём оставшееся время
        FindFirstObjectByType<WinHighScoreUI>()?.Show(timeLeft);
    }

    private void Lose()
    {
        State = GameState.Lose;
        gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX2D(loseClip);
    }
}