using UnityEngine;
using UnityEngine.Events;

[DisallowMultipleComponent]
public class EnemyTarget : MonoBehaviour
{
    [Header("Health")]
    [Min(1f)] public float maxHealth = 100f;
    [Min(0f)] public float currentHealth = 100f;
    public bool destroyOnDeath = true;

    [Header("Events")]
    public UnityEvent<float, float> healthChanged = new UnityEvent<float, float>();
    public UnityEvent died = new UnityEvent();

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    public bool IsAlive => currentHealth > 0f;

    private void Awake()
    {
        maxHealth = Mathf.Max(1f, maxHealth);

        if (currentHealth <= 0f)
            currentHealth = maxHealth;

        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);
    }

    public void TakeDamage(float amount)
    {
        if (!IsAlive)
            return;

        amount = Mathf.Max(0f, amount);
        if (amount <= 0f)
            return;

        currentHealth = Mathf.Clamp(currentHealth - amount, 0f, maxHealth);
        healthChanged?.Invoke(currentHealth, maxHealth);

        if (currentHealth <= 0f)
            Die();
    }

    public void Heal(float amount)
    {
        if (!IsAlive)
            return;

        amount = Mathf.Max(0f, amount);
        currentHealth = Mathf.Clamp(currentHealth + amount, 0f, maxHealth);
        healthChanged?.Invoke(currentHealth, maxHealth);
    }

    private void Die()
    {
        died?.Invoke();

        if (destroyOnDeath)
            Destroy(gameObject);
    }

    private void OnValidate()
    {
        maxHealth = Mathf.Max(1f, maxHealth);
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);
    }
}
