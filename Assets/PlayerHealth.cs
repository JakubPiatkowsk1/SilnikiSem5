using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 10;
    private int health;
    public event Action Death;
    public event Action<int> OnAddHealth;
    public event Action<int> OnHealthInnit;

    void Start()
    {
        health = maxHealth;
        OnHealthInnit?.Invoke(health);
    }

    public void AddHealth(int healthToAdd)
    {
        health = Mathf.Clamp(health + healthToAdd, 0, maxHealth);
        OnAddHealth?.Invoke(health);

        if (health <= 0)
        {
            Die();
        }
    }

    public void ResetHealth()
    {
        health = maxHealth;
        OnAddHealth?.Invoke(health);
    }

    private void Die()
    {
        Death?.Invoke();
    }

    public int GetHealth()
    {
        return health;
    }
}
