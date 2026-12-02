using StarterAssets;
using UnityEngine;
using UnityEngine.InputSystem;

public class Exitwriter : MonoBehaviour
{
    [SerializeField]private ActiveMachine _activeMachine;
    [SerializeField]private StarterAssets.FirstPersonController _firstPersonController;
    [SerializeField]private writer _escritora;
    [SerializeField]private GameObject _panel;


    public void OnExit(InputValue inputValue)
    {
        _activeMachine.StopSound();
        _panel.SetActive(false);
        _activeMachine._camera.SetActive(false);
        _activeMachine._camera2.SetActive(true);
        _firstPersonController.enabled = true;
        _escritora.Cancel();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
