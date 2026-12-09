using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public AudioClip hurtClip;
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private HealthBar healthBar;
    [SerializeField] private GameObject gameOverPanel;

    private int currentHealth;
    private bool isDead;

    private void Start()
    {
        currentHealth = maxHealth;
        healthBar.SetMaxHealth(maxHealth);
    }

    public void TakeDamage(int damage)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX2D(hurtClip);
        if (isDead) return;
        currentHealth = Mathf.Max(0, currentHealth - damage);
        healthBar.SetHealth(currentHealth);
        if (currentHealth <= 0) Die();
    }

    private void Die()
    {
        isDead = true;
        Debug.Log("Player died!");
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }
}