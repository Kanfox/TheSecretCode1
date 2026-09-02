using StarterAssets;
using UnityEngine;
using UnityEngine.InputSystem;

public class Menu : MonoBehaviour
{
   // [SerializeField] private AudioSource _audioSource;
    [SerializeField] private GameObject _panel;
    private StarterAssets.FirstPersonController _firstPersonController;
    [SerializeField] private GameObject _player;
    private bool _isPressed = false;

    private void Awake()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        _firstPersonController = GetComponent<StarterAssets.FirstPersonController>();
    }

    public void OnMenu(InputValue inputValue)
    {
        //_audioSource.Play();
        _panel.SetActive(!_panel.activeSelf);

        //bool MenuOpen = !_panel.activeSelf;

        if (!_isPressed)
        {
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
            _firstPersonController.enabled = false;
            print("foi pressionado");
            _isPressed = true;
        }
        else
        {
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
            _firstPersonController.enabled = true;

            print("foi pressionado de novo");
            _isPressed = false;
        }
    }
}
