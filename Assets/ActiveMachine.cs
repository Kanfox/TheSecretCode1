using StarterAssets;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ActiveMachine : MonoBehaviour, Iinteractable
{
    private Outline _outline;
    [SerializeField]private StarterAssets.FirstPersonController _firstPersonController;
    [SerializeField] private writer _writer;
    public GameObject _camera;
    public GameObject _camera2;

    private void Start()
    {
        _outline = GetComponent<Outline>();
        _outline.enabled = false;
    }
    public void HideOutline()
    {
        if (_outline != null)
            _outline.enabled = false;
    }

    public void Interact()
    {
        _writer._canStart = true;
        _camera.SetActive(true);
        _camera2.SetActive(false);
        _firstPersonController.enabled = false;
    }

    public void ShowOutline()
    {
        if (_outline != null)
            _outline.enabled = true;
    }
}
