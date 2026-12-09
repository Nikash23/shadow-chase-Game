using UnityEngine;

public class FloatingTextPool : MonoBehaviour
{
    public static FloatingTextPool Instance { get; private set; }

    [SerializeField] private FloatingText prefab;
    [SerializeField] private int prewarm = 10;
    [SerializeField] private bool usePool = true;

    private SimplePool<FloatingText> pool;

    private void Awake()
    {
        Instance = this;
        if (usePool) pool = new SimplePool<FloatingText>(prefab, prewarm, transform);
    }

    public void Spawn(Vector3 position, string text)
    {
        FloatingText ft = usePool
            ? pool.Get(position, Quaternion.identity)
            : Instantiate(prefab, position, Quaternion.identity);
        ft.Setup(text);
    }

    public void Release(FloatingText ft)
    {
        if (usePool) pool.Release(ft);
        else Destroy(ft.gameObject);
    }
}
