using StarterAssets;
using UnityEngine;
using UnityEngine.InputSystem;

public class Exitwriter : MonoBehaviour
{
    [SerializeField]private ActiveMachine _activeMachine;
    [SerializeField]private StarterAssets.FirstPersonController _firstPersonController;

    private void Start()
    {
        //_activeMachine = GetComponent<ActiveMachine>();
    }
    public void OnExit(InputValue inputValue)
    {
        _activeMachine._camera.SetActive(false);
        _activeMachine._camera2.SetActive(true);
        _firstPersonController.enabled = true;
    }
}
