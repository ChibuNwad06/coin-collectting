
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    private const float MaxHealth = 1f;
    private float currentHealth;

    // NEW: Reference to the player's countdown bar
    [SerializeField] private HealthBar playerTimer;

    // NEW: Seconds rewarded for each kill
    [SerializeField] private float secondsPerKill = 5f;

    private bool isDead;

    private void Start()
    {
        currentHealth = MaxHealth;

        // Automatically find the timer in the scene
        if (playerTimer == null)
        {
            playerTimer = FindFirstObjectByType<HealthBar>();
        }
    }

    public void TakeDamage(float damage)
    {
        if (isDead || damage <= 0f)
            return;

        currentHealth -= damage;

        Debug.Log("Enemy health: " + currentHealth);

        EnemyDeath();
    }

    private void EnemyDeath()
    {
        if (currentHealth <= 0)
        {
            isDead = true;

            // NEW: Award bonus time once per kill
            if (playerTimer != null)
            {
                playerTimer.AddTime(secondsPerKill);
            }

            // Original teammate death behaviour
            gameObject.SetActive(false);
        }
    }
}
