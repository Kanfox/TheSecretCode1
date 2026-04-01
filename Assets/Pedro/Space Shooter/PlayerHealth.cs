using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class PlayerHealth : MonoBehaviour
{
    private int maxHealth = 3;
    private int currentHealth = 3;
    [SerializeField] UnityEvent death;
    [SerializeField] TMP_Text healthBar;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = maxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        healthBar.text = currentHealth.ToString() + "/" + maxHealth.ToString();
    }
    public void Damage(int amount)
    {
        if (amount < 0)
        {
            throw new System.ArgumentOutOfRangeException("Dano negativo é cura ;-;");
        }
        this.currentHealth -= amount;
        if (currentHealth <= 0)
        {
            Die();
        }
    }
    void Die()
    {
        Debug.Log("morreu");
        death.Invoke();
    }
}
