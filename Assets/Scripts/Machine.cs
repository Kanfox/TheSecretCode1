using TMPro;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class Machine : MonoBehaviour, Iinteractable
{
    public GameObject panel;

    [Header("Sistema de Código")]
    public string[] palavras = { "VAMOS", "ATACAR", "AGORA", "TROPA", "AEREA", "CHEGANDO" };

    public TMP_Text textoEmbaralhado;
    public TMP_InputField input;

    [Header("UI Feedback")]
    public TMP_Text resultadoTexto;

    [Header("Botão de Minigame")]
    public GameObject botaoMinigame;
    public GameObject botaoMinigame2;
    [SerializeField] private GameObject botãodeConclusão;
    public string nomeCena;

    private string palavraAtual;
    private int indiceAtual = 0;
    private Outline _outline;
    [SerializeField]private GameObject _panel;
    public void HideOutline()
    {
        if(_outline != null)
        _outline.enabled = false;
    }

    public void Interact()
    {
        _panel.SetActive(false);
        if (!panel.activeSelf)
        {
            panel.SetActive(true);
            indiceAtual = 0;
            ProximaPalavra();
            resultadoTexto.text = "";
            botaoMinigame.SetActive(false); // garante que tá escondido
            botaoMinigame2.SetActive(false);
        }
    }

    public void ShowOutline()
    {
       if(_outline != null)
        _outline.enabled = true;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        resultadoTexto.text = "";
        botaoMinigame.SetActive(false); // começa escondido
        botaoMinigame2.SetActive(false);
        _outline = GetComponent<Outline>();
        _outline.enabled = false;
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


                botaoMinigame.SetActive(true);
                botaoMinigame2.SetActive(true);
                botãodeConclusão.SetActive(false);
            }
        }
        else
        {
            resultadoTexto.text = "Errou! Tente novamente.";
        }
    }
}
