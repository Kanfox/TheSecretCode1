using System;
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
    [SerializeField] private TMP_Text pointText;
    public void Start()
    {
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

    public void VictoryThing(int pointsToVictory)
    {
        _currentPoints += pointsToVictory;
        if (_currentPoints < _maxPoints)
            return;
        SceneManager.LoadScene(cena);
    }
}
