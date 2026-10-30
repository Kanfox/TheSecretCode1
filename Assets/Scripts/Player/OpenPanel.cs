using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class OpenPanel : MonoBehaviour, Iinteractable
{
    public GameObject _panel;
    public TMP_Text _text;
    public string[] _frases;
    int i = 0;
    private Outline _outline;
    private float _speed = 0.05f;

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
        }
        else
        {
            i++;
        }

        if (i < _frases.Length)
        {
            _text.text = _frases[i];
            StartCoroutine(Delay());
        }
        else
        {
            _panel.SetActive(false);
            i = 0;
        }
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
        _text.text = _frases[i];

        _text.maxVisibleCharacters = 0;

        foreach (char letra in _frases[i])
        {
            _text.maxVisibleCharacters++;

            yield return new WaitForSeconds(_speed);
        }
    }
}