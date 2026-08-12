using UnityEngine;

public class EnemyLeavingZone : MonoBehaviour
{
    [SerializeField] private PlayerHealth player;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<Enemy>() != null)
        {
            Enemy enemy = collision.GetComponent<Enemy>();
            enemy.Damage(1);
            player.Damage(1);
        }
    }
}
