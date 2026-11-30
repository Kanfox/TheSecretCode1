using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class MenuSpaceShotter : MonoBehaviour
{
    [SerializeField] Points _points;
    [Header("Booleana")]
    [SerializeField] bool _isMenuActive = false;
    [Header("GameObject")]
    private GameObject _menu;
    [Header("Events")]
    [SerializeField] private UnityEvent saveGame;
    [SerializeField] private UnityEvent loadGame;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _menu = GameController.Instance.Menu;
        _menu.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (gameObject == null)
            return;
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (_isMenuActive == false)
            {
                Time.timeScale = 0f;
                Cursor.lockState = CursorLockMode.None;
                _menu.SetActive(true);
                _isMenuActive = true;
            }
            else
            {
                Time.timeScale = 1f;
                Cursor.lockState = CursorLockMode.Locked;
                _menu.SetActive(false);
                _isMenuActive = false;
            }
        }
    }
    public void TitleButton(string scene)
    {
        SceneManager.LoadScene(scene);
    }
    public void Resume()
    {
        _menu.SetActive(false);
        Cursor.lockState = CursorLockMode.None;
        Time.timeScale = 0;
    }
}
