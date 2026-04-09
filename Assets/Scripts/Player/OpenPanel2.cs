using UnityEngine;
using TMPro;

public class OpenPanel2 : MonoBehaviour, IInteractable
{
    public GameObject panel;

    [Header("Sistema de Código")]
    public string[] palavras = { "GUERRA", "CODIGO", "TURING", "SENHA" };

    public TMP_Text textoEmbaralhado;
    public TMP_InputField input;

    private string palavraAtual;

    public void Active()
    {
        // Só abre, nunca fecha aqui
        if (!panel.activeSelf)
        {
            panel.SetActive(true);
            GerarCodigo();
        }
    }

    void GerarCodigo()
    {
        palavraAtual = palavras[Random.Range(0, palavras.Length)];

        string embaralhada;

        do
        {
            embaralhada = Embaralhar(palavraAtual);
        }
        while (embaralhada == palavraAtual);

        textoEmbaralhado.text = embaralhada;
        input.text = "";
    }

    string Embaralhar(string palavra)
    {
        char[] letras = palavra.ToCharArray();

        for (int i = 0; i < letras.Length; i++)
        {
            int randomIndex = Random.Range(0, letras.Length);

            char temp = letras[i];
            letras[i] = letras[randomIndex];
            letras[randomIndex] = temp;
        }

        return new string(letras);
    }

    public void Verificar()
    {
        if (input.text.ToUpper() == palavraAtual)
        {
            Debug.Log("Acertou!");
            LiberarMinigame();
            panel.SetActive(false); // fecha só aqui
        }
        else
        {
            Debug.Log("Errou!");
        }
    }

    void LiberarMinigame()
    {
        Debug.Log("Minigame liberado!");
    }
}