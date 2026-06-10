using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class PlayerHealth : MonoBehaviour
{
    private int maxHealth = 3;
    private int currentHealth = 3;
    [SerializeField] UnityEvent death;
    [SerializeField] UnityEvent hurtPanelOn;
    [SerializeField] UnityEvent hurtPanelOff;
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
        StartCoroutine(Hit());
        if (amount < 0)
        {
            throw new System.ArgumentOutOfRangeException("Dano negativo é cura ;-;");
        }
        this.currentHealth -= amount;
        print(currentHealth);
        if (currentHealth <= 0)
        {
            print("Morreu");
            death.Invoke();
        }
    }
    IEnumerator Hit()
    {
        hurtPanelOn.Invoke();
        yield return new WaitForSeconds(0.2f);
        hurtPanelOff.Invoke();
    }
}
