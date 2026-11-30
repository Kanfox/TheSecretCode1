using UnityEngine;
using UnityEngine.Events;

public class Jornal : MonoBehaviour, Iinteractable
{
    private Outline _outline;
    [SerializeField] private UnityEvent _activateJornal;
    public void HideOutline()
    {
        if (_outline != null)
        {
            _outline.enabled = false;
        }
    }

    public void Interact()
    {
        _activateJornal.Invoke();
        Cursor.lockState = CursorLockMode.None;
    }

    public void ShowOutline()
    {
        if (_outline != null)
        {
            _outline.enabled = true;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _outline = GetComponent<Outline>();
        _outline.enabled = false;
    }
}
