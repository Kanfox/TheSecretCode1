using System;
using System.Collections;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

public class PlayerHealthStatus
{
    public int _currentHealth;
    private Transform _playerTransform;

    public PlayerHealthStatus(int currentHealth, Transform playerTransform)
    {
        _currentHealth = currentHealth;
        _playerTransform = playerTransform;
    }

    public int CurrentHealth { get => _currentHealth;}
    public Transform PlayerTransform { get => _playerTransform;}
}
public class PlayerHealth : MonoBehaviour
{
    private int maxHealth = 3;
    private int _currentHealth = 3;
    [Header("Events")]
    [SerializeField] UnityEvent death;
    [Space]
    [SerializeField] UnityEvent hurtPanelOn;
    [SerializeField] UnityEvent hurtPanelOff;
    [Space]
    [Header("Text")]
    [SerializeField] TMP_Text healthBar;
    [Space]
    [Header("GameObject")]
    private Transform _playerTransform;
    private Position _playerPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _currentHealth = maxHealth;
        _playerTransform = GameController.Instance.PlayerTransform;
        GameController.Instance.OnSaveGame.AddListener(SavePlayerHealthStatus);
        GameController.Instance.OnLoadGame.AddListener(LoadPlayerHealthStatus);
    }

    private void SavePlayerHealthStatus()
    {
        PlayerHealthStatus pstatus = new PlayerHealthStatus(_currentHealth, _playerTransform);
        string pjson = JsonUtility.ToJson(pstatus);
        JsonUtility.ToJson(pjson);

        string ppath = Application.persistentDataPath + "/playerhealth.json";
        File.WriteAllText(ppath, pjson);
    }

    private void LoadPlayerHealthStatus()
    {
        string pjson = File.ReadAllText(Application.persistentDataPath + "/playerhealth.json");
        PlayerHealthStatus pstatus = JsonUtility.FromJson<PlayerHealthStatus>(pjson);
        _currentHealth = pstatus.CurrentHealth;
        _playerTransform = pstatus.PlayerTransform;
    }

    // Update is called once per frame
    void Update()
    {
        healthBar.text = _currentHealth.ToString() + "/" + maxHealth.ToString();
    }
    public void Damage(int amount)
    {
        StartCoroutine(Hit());
        if (amount < 0)
        {
            throw new System.ArgumentOutOfRangeException("Dano negativo é cura ;-;");
        }
        this._currentHealth -= amount;
        if (_currentHealth <= 0)
        {
            death.Invoke();
        }
    }
    IEnumerator Hit()
    {
        hurtPanelOn.Invoke();
        yield return new WaitForSeconds(0.2f);
        hurtPanelOff.Invoke();
    }
}
