using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerMovimentStatus
{
    public Vector3 _playerPosition;
    public  PlayerMovimentStatus(Vector3 playerPosition)
    {
        _playerPosition = playerPosition;
    }

    public Vector3 PlayerPosition { get => _playerPosition;}
}
public class SpaceShoterPlayerMoviment : MonoBehaviour
{
    [Header("Audio")]
    private AudioSource _shotAudio;
    [Header("Player")]
    private Transform _playerTransform;
    private Vector3 _playerPosition;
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
    private bool isShotting;
    private bool _isOnDialogue = true;
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        _shotAudio = GameController.Instance.ShotAudio;
        _playerTransform = GameController.Instance.PlayerTransform;
        _rb = GetComponent<Rigidbody2D>();
        _normalSpeed = _speed;
        GameController.Instance.OnSaveGame.AddListener(SavePlayerMovimentStatus);
        GameController.Instance.OnLoadGame.AddListener(LoadPlayerMovimentStatus);
    }

    private void SavePlayerMovimentStatus()
    {
        _playerPosition = _playerTransform.position;
        PlayerMovimentStatus status = new PlayerMovimentStatus(_playerPosition);
        string json = JsonUtility.ToJson(status);
        JsonUtility.ToJson(json);

        string path = Application.persistentDataPath + "/playermoviment.json";
        File.WriteAllText(path, json);
    }

    private void LoadPlayerMovimentStatus()
    {
        string json = File.ReadAllText(Application.persistentDataPath + "/playermoviment.json");
        PlayerMovimentStatus status = JsonUtility.FromJson<PlayerMovimentStatus>(json);
        _playerPosition = status.PlayerPosition;
        gameObject.transform.position = _playerPosition;
    }

    void Update()
    {
        _movement = new Vector2(Input.GetAxis("HorizontalShooter"), Input.GetAxis("VerticalShooter"));

        if (Input.GetButtonDown("Jump") && _isOnDialogue == false)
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
        _shotAudio.Play();
        Instantiate(bulletPrefab, firePoint.position, bulletPrefab.transform.rotation);
    }
    public void ChangeBoolIsOnDialogue(bool value)
    {
        _isOnDialogue = value;
    }
    IEnumerator Reload()
    {
        yield return new WaitForSeconds(0.25f);
        isShotting = false;
    }
    public void Resetar()
    {
        Time.timeScale = 1.0f;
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
