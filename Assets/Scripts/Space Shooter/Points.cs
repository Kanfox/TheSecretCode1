using System.Collections;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PointStatus
{
    public int _currentpoints;

    public PointStatus(int currentpoints)
    {
        _currentpoints = currentpoints;
    }
    public int CurrentPoints { get => _currentpoints;}
}
public class Points : MonoBehaviour, IPointble
{
    [SerializeField] private string cena;
    [SerializeField] private int _currentPoints;
    [SerializeField] private int _maxPoints = 1000;
    [SerializeField] private int _enemyQuantity;
    [SerializeField] private TMP_Text pointText;
    [SerializeField] private GameObject victoryText;
    [SerializeField] private GameObject menuCode;
    private InfiniteSpawn infinite;
    public void Start()
    {
        victoryText.SetActive(false);
        infinite = GameController.Instance.Infinite;
        GameController.Instance.OnSaveGame.AddListener(SavePointStatus);
        GameController.Instance.OnLoadGame.AddListener(LoadPointStatus);
    }
    private void SavePointStatus()
    {
        PointStatus status = new PointStatus(_currentPoints);
        string json = JsonUtility.ToJson(status);
        JsonUtility.ToJson(json);

        string path = Application.persistentDataPath + "/points.json";
        File.WriteAllText(path, json);
    }

    private void LoadPointStatus()
    {
        string json = File.ReadAllText(Application.persistentDataPath + "/points.json");
        PointStatus status = JsonUtility.FromJson<PointStatus>(json);
        _currentPoints = status.CurrentPoints;
    }

    public void Update()
    {
        pointText.text = _currentPoints + "/" + _maxPoints;
    }

    public void VictoryThing()
    {
        _currentPoints += 100;
        infinite.GetPointsValue(_currentPoints);
        if (_enemyQuantity > 0)
            return;
        if (_currentPoints >= _maxPoints)
        {
            StartCoroutine(EndGame());
        }
    }
    private IEnumerator EndGame()
    {
        Destroy(menuCode);
        victoryText.SetActive(true);
        Time.timeScale = 0;
        yield return new WaitForSecondsRealtime(2f);
        Time.timeScale = 1;
        SceneManager.LoadScene(cena);
    }
    public void GetEnemyQuantity(int enemyQuantity)
    {
        _enemyQuantity = enemyQuantity;
    }
}
