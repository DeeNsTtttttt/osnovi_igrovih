using UnityEngine;

public class EnemyTarget : MonoBehaviour
{
    [SerializeField] private float maxHealth = 50f;
    [SerializeField] private GameObject deathEffect;

    private float currentHealth;
    private Renderer targetRenderer;
    private Color originalColor;
    private float flashUntil;

    private void Awake()
    {
        currentHealth = maxHealth;
        targetRenderer = GetComponentInChildren<Renderer>();
        if (targetRenderer != null)
        {
            originalColor = targetRenderer.material.color;
        }
    }

    private void Update()
    {
        if (targetRenderer != null && Time.time >= flashUntil)
        {
            targetRenderer.material.color = originalColor;
        }
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        FlashHit();

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    private void FlashHit()
    {
        if (targetRenderer == null)
        {
            return;
        }

        targetRenderer.material.color = Color.yellow;
        flashUntil = Time.time + 0.12f;
    }

    private void Die()
    {
        if (deathEffect != null)
        {
            Instantiate(deathEffect, transform.position, Quaternion.identity);
        }

        Destroy(gameObject);
    }
}
