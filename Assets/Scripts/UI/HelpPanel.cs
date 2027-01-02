using UnityEngine;
using UnityEngine.InputSystem;

// Hangs on Canvas. H opens/closes the CONTROLS card (the game is frozen while it is open).
// On the very first launch the card opens by itself, so a new player sees the controls once.
public class HelpPanel : MonoBehaviour
{
    [SerializeField] private GameObject helpPanel;
    [SerializeField] private GameObject pauseMenuPanel;
    [SerializeField] private bool showOnFirstLaunch = true;

    private const string SeenKey = "helpSeen";
    private bool isOpen;
    private bool firstFrame = true;

    private void Start()
    {
        helpPanel.SetActive(false);
    }

    private void Update()
    {
        // first Update runs after every Start (GameManager resets Time.timeScale there)
        if (firstFrame)
        {
            firstFrame = false;
            if (showOnFirstLaunch && PlayerPrefs.GetInt(SeenKey, 0) == 0)
            {
                PlayerPrefs.SetInt(SeenKey, 1);
                Open();
            }
        }

        if (Keyboard.current != null && Keyboard.current.hKey.wasPressedThisFrame)
        {
            if (isOpen) Close();
            else Open();
        }

        // keep the game frozen while the card is open (e.g. after Resume in the pause menu)
        if (isOpen && Time.timeScale > 0f) Time.timeScale = 0f;
    }

    public void Open()
    {
        if (Time.timeScale == 0f) return; // paused, upgrade menu open, game over or win
        if (GameManager.Instance != null && GameManager.Instance.State != GameState.Playing) return;

        isOpen = true;
        helpPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Close()
    {
        isOpen = false;
        helpPanel.SetActive(false);
        bool paused = pauseMenuPanel != null && pauseMenuPanel.activeSelf;
        if (!paused) Time.timeScale = 1f;
    }
}
