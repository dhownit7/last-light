using UnityEngine;

public class CampfireHealth : MonoBehaviour
{
    public int maxHealth = 500;
    private int currentHealth;

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        Debug.Log("Campfire HP: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("Campfire Destroyed - Game Over!");
        // GameManager.instance.GameOver();
    }
}