using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class Diologues : MonoBehaviour
{
    public TMP_Text textoDialogo;
    public TMP_Text textoNome;
    public string[] frases;
    public string[] nomes;
    private int indice = 0;
    private bool finaldaIntrodução = false;
    
    public string cena;
    [SerializeField] private UnityEvent opcao1;
    [SerializeField] private UnityEvent opcao2;
    [Header("Pos Primeiras Opcões")]
    [Space (20)]
    private int indice2_1 = 0;
    public string[] nomes2_1;
    public string[] frases2_1;
    public TMP_Text textoDialogo2_1;
    public TMP_Text textoNome2_1;
    private bool finaldaIntrodução2_1 = false;
    [Header("Pos Primeiras Opcões2")]
    [Space(20)]
    private int indice2_2 = 0;
    public string[] nomes2_2;
    public string[] frases2_2;
    public TMP_Text textoDialogo2_2;
    public TMP_Text textoNome2_2;
    


    void Start()
    {
        if (frases2_2 != null && frases2_2.Length > 0)
        {
            indice2_2 = 0;
            textoNome2_2.text = nomes2_2[0];
            textoDialogo2_2.text = frases2_2[0];
        }
        else
        {
            Debug.LogWarning("Nenhuma frase foi atribu�da ao di�logo!2.2");
        }
        if (frases != null && frases.Length > 0)
        {
            indice = 0;
            textoNome.text = nomes[0];
            textoDialogo.text = frases[0];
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
        else if (Input.GetKeyDown(KeyCode.E) && finaldaIntrodução2_1 == false)
        {
            Opcao1();
        }
    }

    void ProximaFrase()
    {
        indice++;

        if (indice < frases.Length)
        {
            textoNome.text = nomes[indice];
            textoDialogo.text = frases[indice];
        }
        else
        {
            opcao1.Invoke();
            opcao2.Invoke();
        }
    }
    public void Opcao1()
    {
        if (frases2_1 != null && frases2_1.Length > 0)
        {
            indice2_1 = 0;
            textoNome2_1.text = nomes2_1[0];
            textoDialogo2_1.text = frases2_1[0];
        }
        else
        {
            Debug.LogWarning("Nenhuma frase foi atribu�da ao di�logo!2.1");
        }
        finaldaIntrodução = true;
        indice2_1++;

        if (indice2_1 < frases2_1.Length)
        {
            textoNome2_1.text = nomes2_1[indice];
            textoDialogo2_1.text = frases2_1[indice];
        }
        else
        {
            Debug.Log("Você o socou");
        }
    }
    public void Opcao2()
    {
        finaldaIntrodução = true;

        if (frases2_2 != null && frases2_2.Length > 0)
        {
            indice2_2 = 0;
            textoNome2_2.text = nomes2_2[0];
            textoDialogo2_2.text = frases2_2[0];
        }
        Debug.Log("Ele fica visivelmente magoado");
    }
}
