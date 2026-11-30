using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    private IPointble pointble;
    [Header("Audio")]
    private AudioSource _shotAudio;
    [Header("Variavel do Tiro")]
    private float _fireRate = 2f;
    [Header("Health")]
    [SerializeField] private int maxHealth = 1;
    [SerializeField] private int currentHealth = 1;
    [Header("Objetos Serializados")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    private Vector3 _gameObjectPosition;
    private GameObject _healDrop;
    private GameObject _speeDrop;
    private InfiniteSpawn infinite;
    private bool _startImunity;
    void Start()
    {
        currentHealth = maxHealth;
        infinite = GameController.Instance.Infinite;
        _shotAudio = GameController.Instance.ShotAudio;
        _healDrop = GameController.Instance.HealDrop;
        _speeDrop = GameController.Instance.SpeeDrop;
        _gameObjectPosition = gameObject.transform.position;
        pointble = FindFirstObjectByType<Points>();
        _startImunity = true;
        StartCoroutine(EnemyStartImunity());
        StartCoroutine(Shoot());
    }
    IEnumerator Shoot()
    {
        yield return new WaitForSeconds(_fireRate);
        _shotAudio.Play();
        Instantiate(bulletPrefab, firePoint.position, bulletPrefab.transform.rotation);
        StartCoroutine(Shoot());
    }
    IEnumerator EnemyStartImunity()
    {
        yield return new WaitForSeconds(0.5f);
        _startImunity = false;
    }
    public void Damage(int amount)
    {
        if (_startImunity == true)
            return;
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
        Destroy(this);
        Destroy(gameObject);
        infinite.VerifyEnemyValor(true);
        pointble.VictoryThing();
        int randomEvent = Random.Range(0, 6);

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
            infinite.VerifyEnemyValor(true);
        }
    }
}
