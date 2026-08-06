using System;
using System.Collections;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class PlayerHealthStatus
{
    public int _currentHealth;

    public PlayerHealthStatus(int currentHealth)
    {
        _currentHealth = currentHealth;
    }

    public int CurrentHealth { get => _currentHealth;}
}
public class PlayerHealth : MonoBehaviour
{
    private int maxHealth = 3;
    private int _currentHealth = 3;
    [SerializeField] UnityEvent death;
    [SerializeField] UnityEvent hurtPanelOn;
    [SerializeField] UnityEvent hurtPanelOff;
    [SerializeField] TMP_Text healthBar;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _currentHealth = maxHealth;
        GameController.Instance.OnSaveGame.AddListener(SavePlayerHealthStatus);
        GameController.Instance.OnLoadGame.AddListener(LoadPlayerHealthStatus);
    }

    private void SavePlayerHealthStatus()
    {
        PlayerHealthStatus pstatus = new PlayerHealthStatus(_currentHealth);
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
