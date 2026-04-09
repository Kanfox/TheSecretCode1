using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class OpenPanel2 : MonoBehaviour, IInteractable
{
    public GameObject panel;

    [Header("Sistema de Código")]
    public string[] palavras = { "GUERRA", "CODIGO", "TURING", "SENHA" };

    public TMP_Text textoEmbaralhado;
    public TMP_InputField input;

    [Header("UI Feedback")]
    public TMP_Text resultadoTexto;

    [Header("Botão de Minigame")]
    public GameObject botaoMinigame; // 👈 botão que aparece no final
    public string nomeCena; // 👈 nome da cena do minigame

    private string palavraAtual;
    private int indiceAtual = 0;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        resultadoTexto.text = "";
        botaoMinigame.SetActive(false); // começa escondido
    }

    void Update()
    {
        GameObject[] paineis = GameObject.FindGameObjectsWithTag("UI");

        bool algumAtivo = false;

        foreach (GameObject p in paineis)
        {
            if (p.activeInHierarchy)
            {
                algumAtivo = true;
                break;
            }
        }

        if (algumAtivo)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    public void Active()
    {
        if (!panel.activeSelf)
        {
            panel.SetActive(true);
            indiceAtual = 0;
            ProximaPalavra();
            resultadoTexto.text = "";
            botaoMinigame.SetActive(false); // garante que tá escondido
        }
    }

    void ProximaPalavra()
    {
        palavraAtual = palavras[indiceAtual];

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
            resultadoTexto.text = "Acertou!";
            indiceAtual++;

            if (indiceAtual < palavras.Length)
            {
                ProximaPalavra();
            }
            else
            {
                resultadoTexto.text = "Você completou tudo!";
                LiberarMinigame();

                // 👇 mostra o botão ao invés de fechar
                botaoMinigame.SetActive(true);
            }
        }
        else
        {
            resultadoTexto.text = "Errou! Tente novamente.";
        }
    }

    // 👇 CHAMAR NO BOTÃO
    public void IrParaMinigame()
    {
        SceneManager.LoadScene(nomeCena);
    }

    void LiberarMinigame()
    {
        Debug.Log("Minigame liberado!");
    }
}