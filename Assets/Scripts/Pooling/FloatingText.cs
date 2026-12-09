using UnityEngine;
using TMPro;

public class FloatingText : MonoBehaviour
{
    [SerializeField] private float lifetime = 0.8f;
    [SerializeField] private float riseSpeed = 1.5f;

    private TextMeshPro label;
    private Color baseColor;
    private float timer;

    private void Awake()
    {
        label = GetComponent<TextMeshPro>();
        baseColor = label.color;
    }

    public void Setup(string text)
    {
        label.text = text;
        label.color = baseColor;
        timer = 0f;
    }

    private void Update()
    {
        timer += Time.deltaTime;
        transform.position += Vector3.up * riseSpeed * Time.deltaTime;

        Color c = baseColor;
        c.a = 1f - timer / lifetime;
        label.color = c;

        if (timer >= lifetime)
            FloatingTextPool.Instance.Release(this);
    }
}
