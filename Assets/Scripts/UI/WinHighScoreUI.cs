using UnityEngine;
using TMPro;

public class WinHighScoreUI : MonoBehaviour
{
    [SerializeField] private TMP_Text bestText;

    public void Show(float timeLeft)
    {
        bool isNew = HighScore.Submit(timeLeft);
        string left = Format(timeLeft);
        string best = Format(HighScore.Best);

        bestText.text = isNew
            ? "NEW RECORD! Time left: " + left
            : "Time left: " + left + "   Best: " + best;
    }

    private static string Format(float t)
    {
        int sec = Mathf.CeilToInt(t);
        return (sec / 60).ToString("00") + ":" + (sec % 60).ToString("00");
    }
}
