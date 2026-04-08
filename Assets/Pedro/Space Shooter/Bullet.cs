using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private GameObject parent;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(parent, 1.5f);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.GetComponent<Health>() != null)
        {
            Debug.Log("Acertou");
            Health health = collision.GetComponent<Health>();
            health.Damage(34);
            Destroy(parent);
        }
    }
}
