using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    private IPointble pointble;
    [Header("Health")]
    [SerializeField]private int maxHealth = 2;
    [SerializeField]private int currentHealth = 2;
    [Header("Objetos Serializados")]
    [SerializeField] GameObject bulletPrefab;
    [SerializeField] Transform firePoint;
    [SerializeField] UnityEvent pointsEvent;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = maxHealth;
        pointble = FindFirstObjectByType<Points>();
        StartCoroutine(Shoot());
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
        pointsEvent.Invoke();
        Destroy(gameObject);
        pointble.VictoryThing(100);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<PlayerHealth>() != null)
        {
            PlayerHealth playerHealth = collision.GetComponent<PlayerHealth>();
            playerHealth.Damage(1);
            Destroy(gameObject);
        }
    }
}
