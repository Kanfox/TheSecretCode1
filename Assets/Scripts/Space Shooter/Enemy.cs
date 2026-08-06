using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class Enemy : MonoBehaviour
{
    private IPointble pointble;
    [Header("Variavel do Tiro")]
    private float _fireRate = 1.57437373f;
    [Header("Health")]
    [SerializeField]private int maxHealth = 1;
    [SerializeField]private int currentHealth = 1;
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
        yield return new WaitForSeconds(_fireRate);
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
