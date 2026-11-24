using System.Collections;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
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
    [SerializeField] private string scene;
    [SerializeField] private int _currentPoints;
    [SerializeField] private int _maxPoints = 1600;
    [SerializeField] private int _enemyQuantity;
    [SerializeField] private TMP_Text pointText;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private GameObject victoryText;
    [SerializeField] private GameObject menuCode;
    [SerializeField] private LocalizedString _startDialogue;
    [SerializeField] private LocalizedString _midDialogue;
    private SpaceShoterPlayerMoviment _playerMoviment;
    private bool _isHalfTextAlredygone = false;
    private bool _isHalfTextAlredyAppear = false;
    private bool _isStartTextAlredygone = false;
    private InfiniteSpawn infinite;
    public void Start()
    {
        victoryText.SetActive(false);
        infinite = GameController.Instance.Infinite;
        GameController.Instance.OnSaveGame.AddListener(SavePointStatus);
        GameController.Instance.OnLoadGame.AddListener(LoadPointStatus);
        _playerMoviment = GameController.Instance.PlayerMoviment;
        dialogueText.text = _startDialogue.GetLocalizedString();
        Time.timeScale = 0;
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
        if (Input.GetButtonDown("Jump"))
        {
            print("sei la");
            if (_isStartTextAlredygone == false)
            {
                Time.timeScale = 1;
                dialogueText.text = "";
                _isStartTextAlredygone = true;
                _playerMoviment.ChangeBoolIsOnDialogue(false);
            }
            else if (_isHalfTextAlredyAppear == true)
            {
                Time.timeScale = 1;
                dialogueText.text = "";
                _isHalfTextAlredygone = true;
                _isHalfTextAlredyAppear = false;
                _playerMoviment.ChangeBoolIsOnDialogue(false);
            }
        }
        int halfMaxPoints = _maxPoints / 2;
        if (_currentPoints >= halfMaxPoints && _isHalfTextAlredygone == false)
        {
            dialogueText.text = _midDialogue.GetLocalizedString();
            _playerMoviment.ChangeBoolIsOnDialogue(true);
            Time.timeScale = 0;
            StartCoroutine(WatingToBeAbleToDisableDialogue());
        }
    }
    private IEnumerator WatingToBeAbleToDisableDialogue()
    {
        yield return new WaitForSecondsRealtime(1.2f);
        _isHalfTextAlredyAppear = true;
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
        SceneManager.LoadScene(scene);
    }
    public void GetEnemyQuantity(int enemyQuantity)
    {
        _enemyQuantity = enemyQuantity;
    }
}
