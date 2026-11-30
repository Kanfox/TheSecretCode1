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
    [Header("Events")]
    [SerializeField] private UnityEvent death;
    [Space]
    [Header("Panels")]
    private GameObject _hurtPanel;
    private GameObject _restorePanel;
    [Space]
    [Header("Text")]
    [SerializeField] private TMP_Text healthBar;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _currentHealth = maxHealth;
        _hurtPanel = GameController.Instance.HurtPanel;
        _restorePanel = GameController.Instance.RestorePanel;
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
            Cursor.lockState = CursorLockMode.None;
            Time.timeScale = 0;
            death.Invoke();
        }
    }
    public void Heal(int amount)
    {
        StartCoroutine(Restore());
        if (_currentHealth >= maxHealth)
            return;
        if (amount < 0)
        {
            throw new System.ArgumentOutOfRangeException("Cura negativa e dano ;-;");
        }
        this._currentHealth += amount;
    }
    IEnumerator Hit()
    {
        _hurtPanel.SetActive(true);
        yield return new WaitForSeconds(0.2f);
        _hurtPanel.SetActive(false);
    }
    IEnumerator Restore()
    {
        _restorePanel.SetActive(true);
        yield return new WaitForSeconds(0.2f);
        _restorePanel.SetActive(false);
    }
}
