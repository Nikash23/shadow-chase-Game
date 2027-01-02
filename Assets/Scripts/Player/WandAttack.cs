using UnityEngine;
using UnityEngine.InputSystem;

// Hangs on Player (replaces PlayerAttack). F shoots a magic bolt where the fairy is facing.
// Inspector values are the BASE stats; UpgradeMenu raises them when crystals are spent.
[RequireComponent(typeof(Rigidbody2D))]
public class WandAttack : MonoBehaviour
{
    [Header("Bolt")]
    [SerializeField] private MagicBolt boltPrefab;
    [SerializeField] private float spawnOffset = 0.5f;
    [SerializeField] private float boltLifetime = 1.5f;
    [SerializeField] private LayerMask obstacleMask;

    [Header("Base stats")]
    [SerializeField] private int damage = 25;
    [SerializeField] private float cooldown = 0.4f;
    [SerializeField] private float boltSpeed = 9f;
    [SerializeField] private float boltScale = 0.3f;
    [SerializeField] private Color boltColor = new Color(0.4f, 0.8f, 1f, 1f);

    public int Damage { get => damage; set => damage = value; }
    public float Cooldown { get => cooldown; set => cooldown = value; }
    public float BoltScale { get => boltScale; set => boltScale = value; }

    private Rigidbody2D rb;
    private Vector2 facing = Vector2.right;
    private float nextShot;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (Time.timeScale == 0f) return;

        // remember the last direction the fairy moved in
        Vector2 v = rb.linearVelocity;
        if (v.sqrMagnitude > 0.05f) facing = v.normalized;

        if (Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame && Time.time >= nextShot)
        {
            nextShot = Time.time + cooldown;
            Shoot();
        }
    }

    private void Shoot()
    {
        if (boltPrefab == null) return;

        Vector3 pos = transform.position + (Vector3)(facing * spawnOffset);
        MagicBolt bolt = Instantiate(boltPrefab, pos, Quaternion.identity);
        bolt.transform.localScale = Vector3.one * boltScale;

        SpriteRenderer sr = bolt.GetComponentInChildren<SpriteRenderer>();
        if (sr != null) sr.color = boltColor;

        bolt.Launch(facing, boltSpeed, damage, boltLifetime, obstacleMask);
    }
}
