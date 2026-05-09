using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private GameObject deathScreen;

    private int currentHealth;
    private bool dead;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    private void Start()
    {
        Lab3UI.Instance?.SetHealth(currentHealth, maxHealth);
        if (deathScreen != null)
        {
            deathScreen.SetActive(false);
        }
    }

    public void TakeDamage(int amount)
    {
        if (dead)
        {
            return;
        }

        currentHealth = Mathf.Max(0, currentHealth - amount);
        Lab3UI.Instance?.SetHealth(currentHealth, maxHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Heal(int amount)
    {
        if (dead)
        {
            return;
        }

        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        Lab3UI.Instance?.SetHealth(currentHealth, maxHealth);
    }

    private void Die()
    {
        dead = true;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (deathScreen != null)
        {
            deathScreen.SetActive(true);
        }
    }
}
