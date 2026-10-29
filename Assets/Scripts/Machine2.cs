using TMPro;
using UnityEngine;

public class Machine2 : MonoBehaviour
{
    [Header("Sistema de Código")]
    public string[] _strings = { "VAMOS", "ATACAR", "AGORA", "TROPA", "AEREA", "CHEGANDO" };

    public TMP_Text _textoEmbaralhado;

    [Header("UI Feedback")]
    public TMP_Text _TXT;

    public string _nomeCena;

    private string _palavraAtual;
    private int _indiceAtual = 0;

    public void Starter()
    {
         _indiceAtual = 0;
         ProximaPalavra();
         _TXT.text = "";
    }

    void ProximaPalavra()
    {
        _palavraAtual = _strings[_indiceAtual];

        string embaralhada;

        do
        {
            embaralhada = Embaralhar(_palavraAtual);
        }
        while (embaralhada == _palavraAtual);

        _textoEmbaralhado.text = embaralhada;
       _TXT.text = "";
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
        if (Input.GetKey(KeyCode.W))
        {
            if (_TXT.text.ToUpper() == _palavraAtual)
            {
                _TXT.text = "Acertou!";
                _indiceAtual++;

                if (_indiceAtual < _strings.Length)
                {
                    ProximaPalavra();
                }
                else
                {
                    _TXT.text = "Você completou tudo!";
                }
            }
            else
            {
                _TXT.text = "Errou! Tente novamente.";
            }
        }
    }
}
