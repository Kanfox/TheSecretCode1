using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class OpenPanel : MonoBehaviour, Iinteractable
{
    public GameObject panel;
    public TMP_Text texto;
    public string[] frases;
    int i = 0;
    private Outline _outline;

    private void Start()
    {
        _outline = GetComponent<Outline>();
        _outline.enabled = false;
    }
    public void Interact()
    {
        if (!panel.activeSelf)
        {
            panel.SetActive(true);
            i = 0;
        }
        else
        {
            i++;
        }

        if (i < frases.Length)
        {
            texto.text = frases[i];
        }
        else
        {
            panel.SetActive(false);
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
}