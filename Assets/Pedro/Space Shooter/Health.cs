using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Health : MonoBehaviour
{
    private int maxHealth = 100;
    private int currentHealth = 100;
    private int maxPoints = 1000;
    private int currentPoints = 0;
    [SerializeField] private TMP_Text pointsText;
    [SerializeField] GameObject bulletPrefab;
    [SerializeField] Transform firePoint;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = maxHealth;
        StartCoroutine(Shoot());
    }
    private void Update()
    {
        pointsText.text = currentPoints + "/" + maxPoints;

        if (currentPoints >= maxPoints)
        {
            print("win");
        }
    }
    // Update is called once per frame
    IEnumerator Shoot()
    {
        yield return new WaitForSeconds(1.57437373f);
        Instantiate(bulletPrefab, firePoint.position, bulletPrefab.transform.rotation);
        yield return 20;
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
        currentPoints += 100;
        Destroy(gameObject);
    }
}
