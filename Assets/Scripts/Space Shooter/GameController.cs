using UnityEngine;
using UnityEngine.Events;

public class GameController : MonoBehaviour
{
    public static GameController Instance { get; private set;}
    public GameObject Menu { get => _menu;}
    public GameObject WatingScreen { get => _watingScreen;}

    [Header("GameObjects")]
    [SerializeField] private GameObject _menu;
    [SerializeField] private GameObject _watingScreen;
    [Header("Events")]   
    public UnityEvent OnSaveGame;
    public UnityEvent OnLoadGame;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        Instance = this;
    }
}
