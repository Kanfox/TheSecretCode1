using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class OpenPanel : MonoBehaviour, IInteractable
{
    public GameObject panel;
    public TMP_Text texto;
    public string[] frases;

    int i = 0;

    public void Active()
    {
        // abre o painel se estiver fechado
        if (!panel.activeSelf)
        {
            panel.SetActive(true);
            i = 0;
        }
        else
        {
            i++;
        }

        // verifica se ainda tem frase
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
}