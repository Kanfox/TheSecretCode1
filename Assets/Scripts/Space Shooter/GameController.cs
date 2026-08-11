using UnityEngine;
using UnityEngine.Events;

public class GameController : MonoBehaviour
{
    public static GameController Instance { get; private set;}
    public GameObject Menu { get => _menu;}
    public GameObject WatingScreen { get => _watingScreen;}
    public Vector2 PlayerTransform { get => _playerTransform;}
    public GameObject HurtPanel { get => _hurtPanel;}
    public GameObject RestorePanel { get => _restorePanel;}
    public float HealTimeInScreen { get => _healTimeInScreen;}
    public GameObject HealDrop { get => _healDrop;}
    public UnityEvent GenericPowerUpActivate { get => _genericPowerUpActivate;}
    public GameObject SpeeDrop { get => _speeDrop;}

    [Header("Int")]
    [SerializeField] private float _healTimeInScreen = 5;
    [Header("GameObjects")]
    [SerializeField] private GameObject _menu;
    [SerializeField] private GameObject _watingScreen;
    [SerializeField] private GameObject _hurtPanel;
    [SerializeField] private GameObject _restorePanel;
    [SerializeField] private GameObject _healDrop;
    [SerializeField] private GameObject _speeDrop;
    [Space(20)]
    [SerializeField] private Vector2 _playerTransform;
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
