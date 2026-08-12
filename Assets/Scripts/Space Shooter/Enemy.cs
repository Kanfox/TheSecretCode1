using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class Enemy : MonoBehaviour
{
    private IPointble pointble;
    [Header("Audio")]
    private AudioSource _shotAudio;
    [Header("Variavel do Tiro")]
    private float _fireRate = 1.57437373f;
    [Header("Health")]
    [SerializeField] private int maxHealth = 1;
    [SerializeField] private int currentHealth = 1;
    [Header("Objetos Serializados")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private UnityEvent pointsEvent;
    private Vector3 _gameObjectPosition;
    private GameObject _healDrop;
    private GameObject _speeDrop;
    void Start()
    {
        currentHealth = maxHealth;
        _shotAudio = GameController.Instance.ShotAudio;
        _healDrop = GameController.Instance.HealDrop;
        _speeDrop = GameController.Instance.SpeeDrop;
        _gameObjectPosition = gameObject.transform.position;
        pointble = FindFirstObjectByType<Points>();
        StartCoroutine(Shoot());
    }
    // Update is called once per frame
    IEnumerator Shoot()
    {
        yield return new WaitForSeconds(_fireRate);
        _shotAudio.Play();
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
        int randomEvent = Random.Range(0, 5);

        switch (randomEvent)
        {
            case 0:
                _gameObjectPosition = gameObject.transform.position;
                Instantiate(_healDrop, _gameObjectPosition, _healDrop.transform.rotation);
                break;
            case 1:
                _gameObjectPosition = gameObject.transform.position;
                Instantiate(_speeDrop, _gameObjectPosition, _speeDrop.transform.rotation);
                break;
            case 2:
                break; 
            case 3:
                break;
            case 4:
                break;
            case 5:
                break;
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<PlayerHealth>() != null)
        {
            PlayerHealth playerHealth = collision.GetComponent<PlayerHealth>();
            playerHealth.Damage(1);
            Destroy(gameObject);
        }
        if (collision.GetComponent<EnemyLeavingZone>() != null)
        {
            PlayerHealth playerHealth = collision.GetComponent<PlayerHealth>();
            playerHealth.Damage(1);
            Destroy(gameObject);
        }
    }
}
