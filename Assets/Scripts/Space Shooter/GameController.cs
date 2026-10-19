using UnityEngine;
using UnityEngine.Events;

public class GameController : MonoBehaviour
{
    public static GameController Instance { get; private set;}
    public GameObject Menu { get => _menu;}
    public GameObject WatingScreen { get => _watingScreen;}
    public Vector2 PlayerVector2 { get => _playerVector2;}
    public GameObject HurtPanel { get => _hurtPanel;}
    public GameObject RestorePanel { get => _restorePanel;}
    public float HealTimeInScreen { get => _healTimeInScreen;}
    public GameObject HealDrop { get => _healDrop;}
    public UnityEvent GenericPowerUpActivate { get => _genericPowerUpActivate;}
    public GameObject SpeeDrop { get => _speeDrop;}
    public Transform PlayerTransform { get => _playerTransform;}
    public AudioSource ShotAudio { get => _shotAudio;}
    public Transform[] SpawnPrefab { get => spawnPrefab;}
    public InfiniteSpawn Infinite { get => infinite;}
    public SpaceShoterPlayerMoviment PlayerMoviment { get => playerMoviment;}

    [Header("[]")]
    [SerializeField] private Transform[] spawnPrefab;
    [Space(40)]
    [Header("Codes")]
    [SerializeField] private InfiniteSpawn infinite;
    [SerializeField] private SpaceShoterPlayerMoviment playerMoviment;
    [Space(40)]
    [Header("Audio")]
    [SerializeField] private AudioSource _shotAudio;
    [Header("Int")]
    [SerializeField] private float _healTimeInScreen = 5;
    [Space(20)]
    [Header("Transform")]
    [SerializeField] private Transform _playerTransform;
    [Header("GameObjects")]
    [SerializeField] private GameObject _menu;
    [SerializeField] private GameObject _watingScreen;
    [SerializeField] private GameObject _hurtPanel;
    [SerializeField] private GameObject _restorePanel;
    [SerializeField] private GameObject _healDrop;
    [SerializeField] private GameObject _speeDrop;
    [Space(20)]
    [Header("Vector2")]
    [SerializeField] private Vector2 _playerVector2;
    [Header("Events")]
    [SerializeField] private UnityEvent _genericPowerUpActivate;
    public UnityEvent OnSaveGame;
    public UnityEvent OnLoadGame;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        Instance = this;
    }
}
