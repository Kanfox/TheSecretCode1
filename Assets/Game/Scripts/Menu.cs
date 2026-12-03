using StarterAssets;
using UnityEngine;
using UnityEngine.InputSystem;

public class Menu : MonoBehaviour
{
    [SerializeField] private GameObject _panel;
    private StarterAssets.FirstPersonController _firstPersonController;
    private bool _isPressed = false;

    private void Awake()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        _firstPersonController = GetComponent<StarterAssets.FirstPersonController>();
    }

    public void OnMenu(InputValue inputValue)
    {
        _panel.SetActive(!_panel.activeSelf);


        if (!_isPressed)
        {
            print("1");
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
            _firstPersonController.enabled = false;
            _isPressed = true;
        }
        else
        {
            print("2");
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
            _firstPersonController.enabled = true;
            _isPressed = false;
        }
    }
}
