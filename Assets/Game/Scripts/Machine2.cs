using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Windows;

public class Machine2 : MonoBehaviour
{
    [Header("Palavras")]
    public string[] _strings = { "VAMOS", "ATACAR", "AGORA", "TROPA", "AEREA", "CHEGANDO" };

    [Header("UI Feedback")]
    public TMP_Text _TXT;                 
    public TMP_Text _textoEmbaralhado;    

    private string _palavraAtual;        
    private string _palavraEmbaralhada;  
    private int _indiceAtual = 0;
    [SerializeField] string _nameScenes;

    public void Starter()
    {
        _indiceAtual = 0;
        ProximaPalavra();
    }

    public void ProximaPalavra()
    {
        if (_indiceAtual < _strings.Length)
        {
            _palavraAtual = _strings[_indiceAtual];
            _palavraEmbaralhada = EmbaralharPalavra(_palavraAtual);

            if (_textoEmbaralhado != null)
            {
                _textoEmbaralhado.text = _palavraEmbaralhada;
            }

            if (_TXT != null)
            {
                _TXT.text = "";
            }
        }
        else
        {
            if (_textoEmbaralhado != null)
            {
                _textoEmbaralhado.text = "CONCLUÍDO!";
                StartCoroutine(End());
            }
        }
    }

    private string EmbaralharPalavra(string palavra)
    {
        char[] letras = palavra.ToCharArray();

        for (int i = letras.Length - 1; i > 0; i--)
        {
            int rnd = Random.Range(0, i + 1);
            char temp = letras[i];
            letras[i] = letras[rnd];
            letras[rnd] = temp;
        }

        string resultado = new string(letras);

        if (resultado == palavra && palavra.Length > 1)
        {
            return EmbaralharPalavra(palavra);
        }

        return resultado;
    }

    public void VerificarResposta(string digitado)
    {
        string textoLimpo = digitado != null ? digitado.Trim() : "";

        if (string.Equals(textoLimpo, _palavraAtual, System.StringComparison.OrdinalIgnoreCase))
        {
            Debug.Log("Acertou!");
            _indiceAtual++;
            ProximaPalavra();
        }
        else
        {
            Debug.Log("Errou! Tente novamente.");

            if (_TXT != null)
            {
                _TXT.text = "";
            }
        }
    }
    IEnumerator End()
    {
        yield return new WaitForSeconds(3);
        SceneManager.LoadScene(_nameScenes);
    }
}
