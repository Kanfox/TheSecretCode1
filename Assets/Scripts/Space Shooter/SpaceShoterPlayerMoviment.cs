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
    [Header("Bullet")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    private bool isShotting = false;
    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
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
}
