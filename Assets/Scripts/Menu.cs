using UnityEngine;
using UnityEngine.InputSystem;

public class Menu : MonoBehaviour
{
   // [SerializeField] private AudioSource _audioSource;
    [SerializeField] private GameObject _panel;

    private void Awake()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void OnMenu(InputValue inputValue)
    {
        //_audioSource.Play();
        _panel.SetActive(!_panel.activeSelf);

        bool MenuOpen = !_panel.activeSelf;

        if (MenuOpen)
        {
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
        }
        else
        {
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
    }
}
