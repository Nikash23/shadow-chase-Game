using UnityEngine;

// Hangs on the MagicBolt prefab. Flies forward, damages the first enemy it touches,
// disappears on walls / box / door or after its lifetime.
[RequireComponent(typeof(Rigidbody2D))]
public class MagicBolt : MonoBehaviour
{
    private int damage;
    private LayerMask obstacleMask;
    private bool hit;

    public void Launch(Vector2 direction, float speed, int dmg, float lifetime, LayerMask obstacles)
    {
        damage = dmg;
        obstacleMask = obstacles;

        GetComponent<Rigidbody2D>().linearVelocity = direction * speed;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);

        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hit) return;

        EnemyHealth enemy = other.GetComponentInParent<EnemyHealth>();
        if (enemy != null)
        {
            hit = true;
            enemy.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }

        if (other.isTrigger) return; // ignore crystals and other triggers

        if (((1 << other.gameObject.layer) & obstacleMask) != 0)
        {
            hit = true;
            Destroy(gameObject);
        }
    }
}
