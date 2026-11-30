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

            // Exibe a palavra embaralhada na UI
            if (_textoEmbaralhado != null)
            {
                _textoEmbaralhado.text = _palavraEmbaralhada;
            }

            // Limpa o texto que o jogador está digitando
            if (_TXT != null)
            {
                _TXT.text = "";
            }
        }
        else
        {
            // O jogador completou todas as palavras!
            if (_textoEmbaralhado != null)
            {
                _textoEmbaralhado.text = "CONCLUÍDO!";
                StartCoroutine(End());
            }
        }
    }

    // Função para misturar as letras de uma palavra de forma aleatória
    private string EmbaralharPalavra(string palavra)
    {
        char[] letras = palavra.ToCharArray();

        // Algoritmo de Fisher-Yates para embaralhar
        for (int i = letras.Length - 1; i > 0; i--)
        {
            int rnd = Random.Range(0, i + 1);
            char temp = letras[i];
            letras[i] = letras[rnd];
            letras[rnd] = temp;
        }

        string resultado = new string(letras);

        // Evita que a palavra embaralhada seja igual à original por coincidência
        if (resultado == palavra && palavra.Length > 1)
        {
            return EmbaralharPalavra(palavra);
        }

        return resultado;
    }

    // Chamado quando o jogador aperta Enter
    public void VerificarResposta(string digitado)
    {
        // Remove espaços extras no começo/fim e garante que _palavraAtual não seja nula
        string textoLimpo = digitado != null ? digitado.Trim() : "";

        // Compara ignorando maiúsculas/minúsculas (Case-Insensitive)
        if (string.Equals(textoLimpo, _palavraAtual, System.StringComparison.OrdinalIgnoreCase))
        {
            Debug.Log("Acertou!");
            _indiceAtual++;
            ProximaPalavra();
        }
        else
        {
            Debug.Log("Errou! Tente novamente.");

            // Se errar, limpa o texto da folha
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
