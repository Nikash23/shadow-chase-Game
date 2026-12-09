using UnityEngine;

public class AlertUI : MonoBehaviour
{
    public static AlertUI Instance { get; private set; }

    [SerializeField] private CanvasGroup alertGroup;
    [SerializeField] private float blinkSpeed = 3f;

    private int chasers;

    private void Awake()
    {
        Instance = this;
        alertGroup.alpha = 0f;
    }

    public void AddChaser() { chasers++; }
    public void RemoveChaser() { chasers = Mathf.Max(0, chasers - 1); }

    private void Update()
    {
        alertGroup.alpha = chasers > 0
            ? 0.5f + Mathf.PingPong(Time.time * blinkSpeed, 1f) * 0.5f
            : 0f;
    }
}