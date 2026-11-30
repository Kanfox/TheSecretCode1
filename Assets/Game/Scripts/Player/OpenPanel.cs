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
    [SerializeField] private LocalizedString[] _sentences;
    int i = 0;
    private Outline _outline;
    private float _speed = 0.05f;
    private bool _istyping = false;
    private Coroutine _coroutine;

    private void Start()
    {
        _outline = GetComponent<Outline>();
        _outline.enabled = false;
    }
    public void Interact()
    {
        if (!_panel.activeSelf)
        {
            _panel.SetActive(true);
            i = 0;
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
        }
        else
        {
            i++;
            if(i < _frases.Length)
            {
                StartDialogue();
            }
            else
            {
                _panel.SetActive(false);
                i = 0;
            }
        }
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
       if(_outline  != null)
        _outline.enabled = false;
    }

    public void ShowOutline()
    {
        if(_outline != null)
        _outline.enabled = true;
    }

    IEnumerator Delay()
    {
        _istyping = true;

        _text.maxVisibleCharacters = 0;

        foreach (char letra in _frases[i])
        {
            _text.maxVisibleCharacters++;

            yield return new WaitForSeconds(_speed);
        }
        _istyping = false;
    }
}