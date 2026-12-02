using StarterAssets;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ActiveMachine : MonoBehaviour, Iinteractable
{
    private Outline _outline;
    [SerializeField]private StarterAssets.FirstPersonController _firstPersonController;
    [SerializeField] private writer _writer;
    [SerializeField]private Machine2 _machine2;
    [SerializeField]private GameObject _panel;
    public GameObject _camera;
    public GameObject _camera2;
    private AudioSource _audioSource;
    [SerializeField]private AudioClip _audioClip;

    private void Start()
    {
        _outline = GetComponent<Outline>();
        _outline.enabled = false;
        _audioSource = GetComponent<AudioSource>();
    }
    public void HideOutline()
    {
        if (_outline != null)
            _outline.enabled = false;
    }

    public void Interact()
    {
        if (_writer._canStart)
            return;
        _panel.SetActive(true);
        _writer._canStart = true;
        _camera.SetActive(true);
        _camera2.SetActive(false);
        _firstPersonController.enabled = false;
        _machine2.Starter();
        _audioSource.PlayOneShot(_audioClip);
    }

    public void ShowOutline()
    {
        if (_outline != null)
            _outline.enabled = true;
    }

    public void StopSound()
    {
        _audioSource.Stop();
    }
}
