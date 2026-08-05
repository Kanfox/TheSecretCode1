using System;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PointStatus
{
    private int _currentpoints;

    public PointStatus(int currentpoints)
    {
        _currentpoints = currentpoints;
    }
    public int CurrentPoints { get => _currentpoints;}
}
public class Points : MonoBehaviour, IPointble
{
    [SerializeField] private string cena;
    [SerializeField] private int currentpoints;
    [SerializeField] private int _maxPoints = 1000;
    [SerializeField] private TMP_Text pointText;
    public void Start()
    {
        GameController.Instance.OnSaveGame.AddListener(SaveFlashlightStatus);
        GameController.Instance.OnLoadGame.AddListener(LoadFlashlightStatus);
    }
    public void SaveFlashlightStatus()
    {
        PointStatus status = new PointStatus(currentpoints);
        string json = JsonUtility.ToJson(status);
        JsonUtility.ToJson(json);

        string path = Application.persistentDataPath + "/points.json";
        File.WriteAllText(path, json);
    }

    public void LoadFlashlightStatus()
    {
        string json = File.ReadAllText(Application.persistentDataPath + "/points.json");
        PointStatus status = JsonUtility.FromJson<PointStatus>(json);
        _maxPoints = status.CurrentPoints;
    }

    public void Update()
    {
        pointText.text = currentpoints + "/" + _maxPoints;
    }

    public void VictoryThing(int pointsToVictory)
    {
        currentpoints += pointsToVictory;
        if (currentpoints < _maxPoints)
            return;
        SceneManager.LoadScene(cena);
    }
}
