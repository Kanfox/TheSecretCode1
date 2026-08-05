using System;
using System.Collections;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class PlayerHealthStatus
{
    private int _currentHealth = 3;

    public PlayerHealthStatus(int currentHealth)
    {
        _currentHealth = currentHealth;
    }

    public int CurrentHealth { get => _currentHealth;}
}
public class PlayerHealth : MonoBehaviour
{
    private int maxHealth = 3;
    private int currentHealth = 3;
    [SerializeField] UnityEvent death;
    [SerializeField] UnityEvent hurtPanelOn;
    [SerializeField] UnityEvent hurtPanelOff;
    [SerializeField] TMP_Text healthBar;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = maxHealth;
        GameController.Instance.OnSaveGame.AddListener(SavePointStatus);
        GameController.Instance.OnLoadGame.AddListener(LoadPointStatus);
    }

    private void SavePointStatus()
    {
        /*
        PlayerHealthStatus status = new PlayerHealthStatus(currentHealth);
        int json = JsonUtility.ToJson(status);
        JsonUtility.ToJson(json);

        int path = Application.persistentDataPath + "/playerhealth.json";
        File.WriteAllText(path, json);*/
    }

    private void LoadPointStatus()
    {
        print(currentHealth + " quando começa a carregar");
        string json = File.ReadAllText(Application.persistentDataPath + "/playerhealth.json");
        print(json + " json");
        PlayerHealthStatus status = JsonUtility.FromJson<PlayerHealthStatus>(json);
        print(status + " status");
        currentHealth = status.CurrentHealth;
        print(currentHealth + " Depois de carregar");
    }

    // Update is called once per frame
    void Update()
    {
        healthBar.text = currentHealth.ToString() + "/" + maxHealth.ToString();
    }
    public void Damage(int amount)
    {
        print(currentHealth + " quando leva dano");
        StartCoroutine(Hit());
        if (amount < 0)
        {
            throw new System.ArgumentOutOfRangeException("Dano negativo é cura ;-;");
        }
        this.currentHealth -= amount;
        print(currentHealth);
        if (currentHealth <= 0)
        {
            print("Morreu");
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
