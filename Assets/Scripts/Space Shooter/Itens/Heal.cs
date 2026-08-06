using UnityEngine;

public class Heal : MonoBehaviour
{
    private float _healTimeInScreen;
    void Start()
    {
        _healTimeInScreen = GameController.Instance.HealTimeInScreen;
        Destroy(gameObject, _healTimeInScreen);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<PlayerHealth>() != null)
        {
            PlayerHealth playerHealth = collision.GetComponent<PlayerHealth>();
            playerHealth.Heal(1);
            Destroy(gameObject);
        }
    }
}
