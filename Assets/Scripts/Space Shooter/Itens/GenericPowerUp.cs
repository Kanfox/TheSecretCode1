using UnityEngine;
using UnityEngine.Events;

public class GenericPowerUp : MonoBehaviour
{
    private float _genericPowerUpTimeInScreen;
    private UnityEvent _genericPowerUpActivate;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _genericPowerUpTimeInScreen = GameController.Instance.HealTimeInScreen;
        _genericPowerUpActivate = GameController.Instance.GenericPowerUpActivate;
        Destroy(gameObject, _genericPowerUpTimeInScreen);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<SpaceShoterPlayerMoviment>() != null)
        {
            _genericPowerUpActivate.Invoke();
            Destroy(gameObject);
        }
    }
}
