using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
public class SpaceShoterPlayerMoviment : MonoBehaviour
{
    [Header("Physics")]
    private Rigidbody2D _rb;
    [Header("Moviment")]
    private Vector2 _movement;
    [Header("Speed")]
    [SerializeField] private float _speed = 5;
    [SerializeField] private float _speedWhilePowerUp = 10f;
    private float _normalSpeed;
    [Header("CoolDown")]
    [SerializeField] private float _coolDownSpeedPowerUp = 5f;
    [Header("Bullet")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    private bool isShotting = false;
    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _normalSpeed = _speed;
    }
    void Update()
    {
        _movement = new Vector2(Input.GetAxis("HorizontalShooter"), Input.GetAxis("VerticalShooter"));

        if (Input.GetButtonDown("Jump"))
        {
            if (!isShotting == false)
                return;
            isShotting = true;
            StartCoroutine(Reload());
            Shoot();
        }
    }
    private void FixedUpdate()
    {
        _rb.linearVelocity = _movement * _speed;
    }
    void Shoot()
    {
        Instantiate(bulletPrefab, firePoint.position, bulletPrefab.transform.rotation);
    }
    IEnumerator Reload()
    {
        yield return new WaitForSeconds(0.25f);
        isShotting = false;
    }
    public void Resetar()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void SpeedPowerUp()
    {
        _speed = _speedWhilePowerUp;
        StartCoroutine(CoolDown());
    }
    IEnumerator CoolDown()
    {
        yield return new WaitForSeconds(_coolDownSpeedPowerUp);
        _speed = _normalSpeed;
    }
}
