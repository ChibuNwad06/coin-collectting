
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Slider slider;
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float timeToEmpty = 60f;

    public UnityEvent onDeath;

    private float currentHealth;
    private bool isDead;

    void Start()
    {
        currentHealth = maxHealth;

        slider.maxValue = maxHealth;
        slider.value = currentHealth;
    }

    void Update()
    {
        if (isDead || timeToEmpty <= 0f)
            return;

        float drain = maxHealth / timeToEmpty;

        TakeDamage(drain * Time.deltaTime);
    }

    public void TakeDamage(float amount)
    {
        if (isDead || amount <= 0f)
            return;

        currentHealth = Mathf.Max(
            0f,
            currentHealth - amount
        );

        slider.value = currentHealth;

        if (currentHealth <= 0f)
            Die();
    }

    // NEW: Rewards the player with extra time
    public void AddTime(float seconds)
    {
        if (isDead || seconds <= 0f || timeToEmpty <= 0f)
            return;

        float bonus = seconds * (maxHealth / timeToEmpty);

        currentHealth = Mathf.Min(
            maxHealth,
            currentHealth + bonus
        );

        slider.value = currentHealth;
    }

    // Player dies instantly when hit by an enemy
    public void InstantKill()
    {
        TakeDamage(currentHealth);
    }

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;

        Debug.Log("Player died!");

        onDeath.Invoke();
    }
}
