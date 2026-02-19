using UnityEngine;

public class SpaceShoterPlayerMoviment : MonoBehaviour
{
    [Header("Physics")]
    private Rigidbody2D _rb;
    [Header("Moviment")]
    private Vector2 _movement;
    [Header("Speed")]
    [SerializeField] private float _speed = 5;
    [Header("Bullet")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireRate = 0.2f;
    private float nextFireTime;

    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
    }
    void Update()
    {
        _movement = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));

        if (Input.GetButtonDown("Jump") && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }
    private void FixedUpdate()
    {
        _rb.linearVelocity = _movement * _speed;
    }
    void Shoot()
    {
        Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
    }
}
