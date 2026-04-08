using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    [SerializeField] private GameObject parent;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(parent, 1.5f);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<PlayerHealth>() != null)
        {
            Debug.Log("Acertou");
            PlayerHealth playerHealth = collision.GetComponent<PlayerHealth>();
            playerHealth.Damage(1);
            Destroy(parent);
        }
    }
}
