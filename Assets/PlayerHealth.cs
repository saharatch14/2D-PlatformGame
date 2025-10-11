using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Player Stats")]
    public float maxHealth = 100f;
    public float currentHealth;

    [Header("Enemy Detection")]
    public float soundIntensity = 5f;
    public LayerMask enemyLayer;

    private void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        Debug.Log("Player took damage: " + amount + " | Current HP: " + currentHealth);

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    public void Heal(float amount)
    {
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        Debug.Log("Player healed: " + amount + " | Current HP: " + currentHealth);
    }

    private void Die()
    {
        Debug.Log("Player has died!");
        // Optional: trigger respawn, animation, or scene reload
        GetComponent<PlayerMovement>().canmove = false;
        // Example: FindObjectOfType<GameManager>().EndGame();
    }

    // Optional: alert enemies when making noise (2D version of Fire)
    public void MakeNoise()
    {
        Collider2D[] enemies = Physics2D.OverlapCircleAll(transform.position, soundIntensity, enemyLayer);
        foreach (Collider2D enemy in enemies)
        {
            enemy.GetComponent<Enemy>()?.OnAware();
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, soundIntensity);
    }
}