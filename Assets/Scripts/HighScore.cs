using UnityEngine;

public static class HighScore
{
    private const string Key = "bestTimeLeft";

    public static float Best => PlayerPrefs.GetFloat(Key, 0f);

    // true, если поставлен новый рекорд
    public static bool Submit(float timeLeft)
    {
        if (timeLeft > Best)
        {
            PlayerPrefs.SetFloat(Key, timeLeft);
            PlayerPrefs.Save();
            return true;
        }
        return false;
    }
}