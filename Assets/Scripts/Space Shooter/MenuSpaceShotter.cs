using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class MenuSpaceShotter : MonoBehaviour
{
    [Header("GameObject")]
    private GameObject _menu;
    [Header("Events")]
    [SerializeField] private UnityEvent saveGame;
    [SerializeField] private UnityEvent loadGame;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _menu = GameController.Instance.Menu;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            print("menu erro");
            if (_menu == false)
            {
                Time.timeScale = 0f;
                Cursor.lockState = CursorLockMode.None;
                _menu.SetActive(true);
            }
            else
            {
                Time.timeScale = 1f;
                Cursor.lockState = CursorLockMode.Confined;
                _menu.SetActive(false);
            }
        }
    }
    public void TitleButton(string scene)
    {
        SceneManager.LoadScene(scene);
    }
}
