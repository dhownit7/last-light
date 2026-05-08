using UnityEngine;
using TMPro;

public class CampfireHealth : MonoBehaviour
{
    public int maxHealth = 500;
    private int currentHealth;
    public TextMeshProUGUI campfireHealthText;

    void Start()
    {
        currentHealth = maxHealth;
        UpdateUI();
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        UpdateUI();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void UpdateUI()
    {
        if (campfireHealthText != null)
            campfireHealthText.text = "Fire HP: " + currentHealth;
    }

    void Die()
    {
        GameManager.instance.GameOver();
    }
}