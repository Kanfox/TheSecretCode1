using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class Diologues : MonoBehaviour
{
    [SerializeField] private string cena;
    [Header("Introdução")]
    [Space(20)]
    [SerializeField] private TMP_Text textoDialogoInicio;
    [SerializeField] private TMP_Text textoNomeInicio;
    [SerializeField] private string[] frasesInicio;
    [SerializeField] private string[] nomesInicio;
    private int indiceInicio = 0;
    private bool finaldaIntrodução = false;
    [Space(60)]
    [SerializeField] private UnityEvent opcaoDireto;
    [SerializeField] private UnityEvent opcaoProlongar;
    [Space(20)]
    [Header("Direto/Falar a verdade")]
    [Space (20)]
    private int indiceDireto = 0;
    [SerializeField] private string[] nomesDireto;
    [SerializeField] private string[] frasesDireto;
    [SerializeField] private TMP_Text textoDialogoDireto;
    [SerializeField] private TMP_Text textoNomeDireto;
    private bool finaldaIntroduçãoDireto = true;
    [Header("Prolongar")]
    [Space(20)]
    private int indiceProlongar = 0;
    [SerializeField] private string[] nomesProlongar;
    [SerializeField] private string[] frasesProlongar;
    [SerializeField] private TMP_Text textoDialogoProlongar;
    [SerializeField] private TMP_Text textoNomeProlongar;
    private bool finaldaProlongacao = true;
    [SerializeField] private UnityEvent opcaoFalarAVerdade;
    [SerializeField] private UnityEvent opcaoBlefar;
    [Header("Falar a Verdade")]
    [Space(20)]
    private int indiceVerdade = 0;
    [SerializeField] private string[] nomesVerdade;
    [SerializeField] private string[] frasesVerdade;
    [SerializeField] private TMP_Text textoDialogoVerdade;
    [SerializeField] private TMP_Text textoNomeVerdade;
    private bool finaldaVerdade = true;
    [Header("Blefar")]
    [Space(20)]
    private int indiceBlefar = 0;
    [SerializeField] private string[] nomesBlefar;
    [SerializeField] private string[] frasesBlefar;
    [SerializeField] private TMP_Text textoDialogoBlefar;
    [SerializeField] private TMP_Text textoNomeBlefar;
    private bool finaldaBlefar = true;
    [Header("final")]
    [SerializeField] private UnityEvent end;
    [SerializeField] private TMP_Text tuturial;

    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        if (frasesInicio != null && frasesInicio.Length > 0)
        {
            indiceInicio = 0;
            textoNomeInicio.text = nomesInicio[0];
            textoDialogoInicio.text = frasesInicio[0];
        }
        else
        {
            Debug.LogWarning("Nenhuma frase foi atribuida ao dialogo!");
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && finaldaIntrodução == false)
        {
            tuturial.text = " ";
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
            finaldaIntrodução = true;
        }
    }
    public void Opcao1()
    {
        finaldaIntroduçãoDireto = false;
        if (indiceDireto < frasesDireto.Length)
        {
            textoNomeDireto.text = nomesDireto[indiceDireto];
            textoDialogoDireto.text = frasesDireto[indiceDireto];
            indiceDireto++;
        }
        else
        {
            end.Invoke();
        }
    }
    public void Opcao2()
    {
        finaldaProlongacao = false;
        if (indiceProlongar < frasesProlongar.Length)
        {
            textoNomeProlongar.text = nomesProlongar[indiceProlongar];
            textoDialogoProlongar.text = frasesProlongar[indiceProlongar];
            indiceProlongar++;
        }
        else
        {
            opcaoFalarAVerdade.Invoke();
            opcaoBlefar.Invoke();
            finaldaProlongacao = true;
        }
        indiceProlongar++;
    }
    public void FalarAVerdade()
    {
        finaldaVerdade = false;
        if (indiceVerdade < frasesVerdade.Length)
        {
            textoNomeVerdade.text = nomesVerdade[indiceVerdade];
            textoDialogoVerdade.text = frasesVerdade[indiceVerdade];
            indiceVerdade++;
        }
        else
        {
            finaldaVerdade = true;
            end.Invoke();
        }

    }
    public void Blefar()
    {
        finaldaBlefar = false;
        if (indiceBlefar < frasesBlefar.Length)
        {
            textoNomeBlefar.text = nomesBlefar[indiceBlefar];
            textoDialogoBlefar.text = frasesBlefar[indiceBlefar];
            indiceBlefar++;
        }
        else
        {
            finaldaBlefar = true;
            SceneManager.LoadScene(cena);
        } 
    }
    public void Resetar()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}