using UnityEngine;

// Hangs on the Crystal prefab. The player picks it up by touching it.
public class CrystalPickup : MonoBehaviour
{
    [SerializeField] private int crystals = 1;
    [SerializeField] private int points = 10;
    [SerializeField] private AudioClip pickupClip;

    [Header("Floating animation")]
    [SerializeField] private float bobHeight = 0.08f;
    [SerializeField] private float bobSpeed = 2.5f;

    private Vector3 startPos;
    private bool taken;

    private void Start()
    {
        startPos = transform.position;
    }

    private void Update()
    {
        // the crystal slowly floats up and down
        transform.position = startPos + Vector3.up * Mathf.Sin(Time.time * bobSpeed) * bobHeight;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (taken) return;
        if (other.GetComponentInParent<PlayerController>() == null) return; // only the player
        taken = true;

        if (CrystalWallet.Instance != null) CrystalWallet.Instance.Add(crystals);
        if (ScoreManager.Instance != null) ScoreManager.Instance.AddScore(points);
        if (FloatingTextPool.Instance != null) FloatingTextPool.Instance.Spawn(transform.position, "+" + crystals);
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX2D(pickupClip);

        Destroy(gameObject);
    }
}
