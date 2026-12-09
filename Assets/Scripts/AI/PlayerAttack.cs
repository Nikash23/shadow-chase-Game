using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private float attackRadius = 1.2f;
    [SerializeField] private int damage = 25;
    [SerializeField] private float cooldown = 0.4f;
    [SerializeField] private LayerMask enemyLayer;

    private float nextAttack;

    private void Update()
    {
        if (Time.timeScale == 0f) return;
        if (Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame && Time.time >= nextAttack)
        {
            nextAttack = Time.time + cooldown;
            foreach (var hit in Physics2D.OverlapCircleAll(transform.position, attackRadius, enemyLayer))
            {
                var hp = hit.GetComponent<EnemyHealth>();
                if (hp != null) hp.TakeDamage(damage);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, attackRadius);
    }
}
