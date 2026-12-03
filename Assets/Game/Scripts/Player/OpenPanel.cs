using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using UnityEngine.Localization;

public class OpenPanel : MonoBehaviour, Iinteractable
{
    public GameObject _panel;
    public TMP_Text _text;
    [SerializeField] private string[] _frases;
    //[SerializeField] private LocalizedString[] _sentences;
    int i = 0;
    private Outline _outline;
    private float _speed = 0.05f;
    private bool _istyping = false;
    private Coroutine _coroutine;
    private AudioSource _audioSource;
    [SerializeField] private AudioClip _audioClip;

    private bool _canInteract = true;

    private void Start()
    {
        _outline = GetComponent<Outline>();
        if (_outline != null) _outline.enabled = false;
        _audioSource = GetComponent<AudioSource>();
    }

    public void Interact()
    {
        if (!_canInteract)
            return;

        if (!_panel.activeSelf)
        {
            _panel.SetActive(true);
            i = 0;
            StartCoroutine(InteractionCooldown(0.4f)); 
            StartDialogue();
            return;
        }

        if (_istyping)
        {
            if (_coroutine != null)
            {
                StopCoroutine(_coroutine);
            }

            _text.maxVisibleCharacters = _text.text.Length;
            _istyping = false;

            if (_audioSource != null && _audioSource.isPlaying)
            {
                _audioSource.Stop();
            }

            StartCoroutine(InteractionCooldown(0.2f));
            return; 
        }

        {
            i++;
            if (i < _frases.Length)
            {
                StartDialogue();
            }
            else
            {
                _panel.SetActive(false);
                i = 0;
            }
        }

        StartCoroutine(InteractionCooldown(0.3f));
    }

    IEnumerator InteractionCooldown(float tempo)
    {
        _canInteract = false;
        yield return new WaitForSeconds(tempo);
        _canInteract = true;
    }

    private void StartDialogue()
    {
        if (_coroutine != null)
        {
            StopCoroutine(_coroutine);
        }

        _text.text = _frases[i].ToString();
        _coroutine = StartCoroutine(Delay());
    }

    public void HideOutline()
    {
        if (_outline != null) _outline.enabled = false;
    }

    public void ShowOutline()
    {
        if (_outline != null) _outline.enabled = true;
    }

    IEnumerator Delay()
    {
        _istyping = true;
        _text.maxVisibleCharacters = 0;

        foreach (char letra in _frases[i])
        {
            _text.maxVisibleCharacters++;

            if (letra != ' ' && _audioSource != null && _audioClip != null)
            {
                _audioSource.clip = _audioClip;
                _audioSource.Play();
            }

            yield return new WaitForSeconds(_speed);
        }

        if (_audioSource != null && _audioSource.isPlaying)
        {
            _audioSource.Stop();
        }

        _istyping = false;
    }
}