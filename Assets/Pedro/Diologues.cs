using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class Diologues : MonoBehaviour
{
    public string cena;
    [Header("Introduçaõ")]
    [Space(20)]
    public TMP_Text textoDialogoInicio;
    public TMP_Text textoNomeInicio;
    public string[] frasesInicio;
    public string[] nomesInicio;
    private int indiceInicio = 0;
    private bool finaldaIntrodução = false;
    [Space(60)]
    [SerializeField] private UnityEvent opcaoDireto;
    [SerializeField] private UnityEvent opcaoProlongar;
    [Space(20)]
    [Header("Direto/Falar a verdade")]
    [Space (20)]
    private int indiceDireto = 0;
    public string[] nomesDireto;
    public string[] frasesDireto;
    public TMP_Text textoDialogoDireto;
    public TMP_Text textoNomeDireto;
    private bool finaldaIntroduçãoDireto = false;
    [Header("Prolongar")]
    [Space(20)]
    private int indiceProlongar = 0;
    public string[] nomesProlongar;
    public string[] frasesProlongar;
    public TMP_Text textoDialogoProlongar;
    public TMP_Text textoNomeProlongar;
    private bool finaldaProlongacao = false;
    [SerializeField] private UnityEvent opcaoFalarAVerdade;
    [SerializeField] private UnityEvent opcaoBlefar;
    [Header("Falar a Verdade")]
    [Space(20)]
    private int indiceVerdade = 0;
    public string[] nomesVerdade;
    public string[] frasesVerdade;
    public TMP_Text textoDialogoVerdade;
    public TMP_Text textoNomeVerdade;
    private bool finaldaVerdade = false;
    [Header("Blefar")]
    [Space(20)]
    private int indiceBlefar = 0;
    public string[] nomesBlefar;
    public string[] frasesBlefar;
    public TMP_Text textoDialogoBlefar;
    public TMP_Text textoNomeBlefar;
    private bool finaldaBlefar = false;
    void Start()
    {
        if (frasesInicio != null && frasesInicio.Length > 0)
        {
            indiceInicio = 0;
            textoNomeInicio.text = nomesInicio[0];
            textoDialogoInicio.text = frasesInicio[0];
        }
        else
        {
            Debug.LogWarning("Nenhuma frase foi atribu�da ao di�logo!");
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && finaldaIntrodução == false)
        {
            ProximaFrase();
        }
        else if (Input.GetKeyDown(KeyCode.E) && finaldaIntroduçãoDireto == false)
        {
            Opcao1();
        }
        else if (Input.GetKeyDown(KeyCode.E) && finaldaProlongacao == false)
        {
            Opcao2();
        }
        else if (Input.GetKeyDown(KeyCode.E) && finaldaVerdade == false)
        {
            FalarAVerdade();
        }
        else if (Input.GetKeyDown(KeyCode.E) && finaldaBlefar == false)
        {
            Blefar();
        }
    }

    void ProximaFrase()
    {
        indiceInicio++;

        if (indiceInicio < frasesInicio.Length)
        {
            textoNomeInicio.text = nomesInicio[indiceInicio];
            textoDialogoInicio.text = frasesInicio[indiceInicio];
        }
        else
        {
            opcaoDireto.Invoke();
            opcaoProlongar.Invoke();
        }
    }
    public void Opcao1()
    {
        finaldaIntroduçãoDireto = true;
        if (frasesDireto != null && frasesDireto.Length >= 0)
        {
            indiceDireto = 0;
            textoNomeDireto.text = nomesDireto[0];
            textoDialogoDireto.text = frasesDireto[0];
        }
        else
        {
            Debug.LogWarning("Nenhuma frase foi atribu�da ao di�logo!2.1");
        }
        finaldaIntrodução = true;
        if (indiceDireto < frasesDireto.Length)
        {
            textoNomeDireto.text = nomesDireto[indiceInicio];
            textoDialogoDireto.text = frasesDireto[indiceInicio];
        }
        else
        {
            Debug.Log("Você o socou");
        }
        indiceDireto++;
    }
    public void Opcao2()
    {
        finaldaProlongacao = true;
        if (frasesProlongar != null && frasesProlongar.Length > 0)
        {
            indiceProlongar = 0;
            textoNomeProlongar.text = nomesProlongar[0];
            textoDialogoProlongar.text = frasesProlongar[0];
        }
        else
        {
            Debug.LogWarning("Nenhuma frase foi atribuida ao dialogo!op2");
        }

        finaldaIntrodução = true;
        if (indiceProlongar < frasesProlongar.Length)
        {
            textoNomeProlongar.text = nomesProlongar[indiceProlongar];
            textoDialogoProlongar.text = frasesProlongar[indiceProlongar];
        }
        else
        {
            opcaoFalarAVerdade.Invoke();
            opcaoBlefar.Invoke();
            finaldaProlongacao = false;
        }
        indiceProlongar++;
    }
    public void FalarAVerdade()
    {
        finaldaVerdade = true;
        if (frasesVerdade != null && frasesVerdade.Length > 0)
        {
            indiceVerdade = 0;
            textoNomeVerdade.text = nomesVerdade[0];
            textoDialogoVerdade.text = frasesVerdade[0];
        }
        else
        {
            Debug.LogWarning("Nenhuma frase foi atribuida ao dialogo!Verdade");
        }

        finaldaProlongacao = true;
        if (indiceVerdade < frasesVerdade.Length)
        {
            textoNomeVerdade.text = nomesVerdade[indiceVerdade];
            textoDialogoVerdade.text = frasesVerdade[indiceVerdade];
        }
        else
        {
            finaldaVerdade = false;
        }
        indiceVerdade++;
    }
    public void Blefar()
    {
        finaldaBlefar = true;
        if (frasesBlefar != null && frasesBlefar.Length > 0)
        {
            indiceBlefar = 0;
            textoNomeBlefar.text = nomesBlefar[0];
            textoDialogoBlefar.text = frasesBlefar[0];
        }
        else
        {
            Debug.LogWarning("Nenhuma frase foi atribuida ao dialogo!Blefar");
        }

        finaldaProlongacao = true;
        if (indiceBlefar < frasesBlefar.Length)
        {
            textoNomeBlefar.text = nomesBlefar[indiceBlefar];
            textoDialogoBlefar.text = frasesBlefar[indiceBlefar];
        }
        else
        {
            finaldaBlefar = false;
            SceneManager.LoadScene("cena");

        }
        indiceBlefar++;
    }
}
