using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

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
    //[Header("points")]
    //[SerializeField] int pointsToVictoryTotal = 1000;
    //[SerializeField] public int pointsToVictoryCurrent = 0;
    //[SerializeField] TMP_Text pointsText;
    void Start()
    {
        //pointsToVictoryTotal = 1000;
        //pointsToVictoryCurrent = 0;

        _rb = GetComponent<Rigidbody2D>();
        //StartCoroutine(Points());
    }
    void Update()
    {
        _movement = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));

        if (Input.GetButtonDown("Jump"))
        {
            if (!isShotting == false)
                return;
            isShotting = true;
            StartCoroutine(Reload());
            Shoot();
        }
        //if (pointsToVictoryTotal <= pointsToVictoryCurrent)
        //{
          //  SceneManager.LoadScene("Interrogation");
        //}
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
    //IEnumerator Points(int ganho = 10)
    //{
     //   while (true)
     //   {
       //     Debug.Log("antes");
         //   pointsText.text = pointsToVictoryCurrent.ToString() + "/" + pointsToVictoryTotal.ToString();
          //  yield return new WaitForSeconds(1);
            //Debug.Log("Depois");
            //pointsToVictoryCurrent += 30;
            //Debug.Log("Depois");
        //}
    //}
    public void Resetar()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
