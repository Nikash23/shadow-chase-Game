using UnityEngine;

public class GameBootstrap : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private Transform spawnPoint;

    private void Awake()
    {
        Time.timeScale = 1f;
    }

    private void Start()
    {
        Debug.Assert(AudioManager.Instance != null, "AudioManager is missing");
        Debug.Assert(GameManager.Instance != null, "GameManager is missing");
        Debug.Assert(ScoreManager.Instance != null, "ScoreManager is missing");
        Debug.Assert(AlertUI.Instance != null, "AlertUI is missing");
        Debug.Assert(player != null, "Player is missing");
        Debug.Assert(spawnPoint != null, "SpawnPoint is missing");

        if (player != null && spawnPoint != null)
            player.position = spawnPoint.position;
    }
}