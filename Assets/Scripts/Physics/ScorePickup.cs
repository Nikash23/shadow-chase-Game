using UnityEngine;

public class ScorePickup : MonoBehaviour
{
    [SerializeField] private int points = 10;

    private bool counted;
    private bool quitting;

    private void OnApplicationQuit() { quitting = true; }

    // Ключ исчез со сцены (подобран) — начисляем очки
    private void OnDisable() { Award(); }
    private void OnDestroy() { Award(); }

    private void Award()
    {
        // Защита от повторного начисления, выхода из игры и выгрузки сцены (например, при Restart)
        if (counted || quitting) return;
        if (!gameObject.scene.isLoaded) return;   // сцена выгружается, а не подбор
        counted = true;

        Debug.Log("Key collected: +" + points);

        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.AddScore(points);
            ScoreManager.Instance.AddKey();
        }

        // Спавн всплывающего текста только при реальном подборе
        if (FloatingTextPool.Instance != null)
        {
            FloatingTextPool.Instance.Spawn(transform.position, "+" + points);
        }
    }
}