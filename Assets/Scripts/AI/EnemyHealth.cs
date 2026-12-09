using UnityEngine;
using UnityEngine.UI;

public class EnemyHealth : MonoBehaviour
{
    public AudioClip deathClip;
    [SerializeField] private int maxHealth = 50;
    [SerializeField] private Slider healthBar;
    [SerializeField] private int scoreReward = 50;

    private int currentHealth;
    private bool isDead;

    private void Start()
    {
        currentHealth = maxHealth;
        if (healthBar != null) { healthBar.maxValue = maxHealth; healthBar.value = maxHealth; }
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;
        currentHealth -= damage;
        if (healthBar != null) healthBar.value = currentHealth;
        if (currentHealth <= 0) Die();
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX(deathClip, transform.position);
    }

    private void Die()
    {
        isDead = true;
        GetComponent<EnemyFSM>().Die();
        if (ScoreManager.Instance != null) ScoreManager.Instance.AddScore(scoreReward);
        Destroy(gameObject, 0.5f);
    }
}