using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DoorScenes : MonoBehaviour, Iinteractable
{
    [SerializeField] private string _name;
    [SerializeField] private float _fadeDuration = 1f;
    [SerializeField] private SceneTransition _sceneTransition;
    private AudioSource _audioSource;
    [SerializeField]private AudioClip _audioClip;

    private Outline _outline;
    private bool _isTransitioning;

    private void Awake()
    {
        _outline = GetComponent<Outline>();
        _audioSource = GetComponent<AudioSource>();
        if (_outline != null)
        {
            _outline.enabled = false;
        }
    }

    private void Start()
    {
        Time.timeScale = 1f;
    }

    public void HideOutline()
    {
        if (_outline != null)
        {
            _outline.enabled = false;
        }
    }

    public void ShowOutline()
    {
        if (_outline != null)
        {
            _outline.enabled = true;
        }
    }

    public void Interact()
    {
        if (_isTransitioning) return;
        _audioSource.PlayOneShot(_audioClip);

        if (_sceneTransition != null)
        {
            _sceneTransition.ChangeScene(_name);
        }
    }
}