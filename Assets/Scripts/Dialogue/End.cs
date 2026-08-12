using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class End : MonoBehaviour
{
    public TMP_Text textoEndFrase;
    public string[] frasesEnd;
    private int indiceEnd = 0;
    [SerializeField] private UnityEvent botao;
    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        if (frasesEnd != null && frasesEnd.Length > 0)
        {
            indiceEnd = 0;
            textoEndFrase.text = frasesEnd[0];
        }
        else
        {
            Debug.LogWarning("Nenhuma frase foi atribuida ao dialogo!");
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            ProximaFrase();
        }
    }
    void ProximaFrase()
    {
        indiceEnd++;
        if (indiceEnd < frasesEnd.Length)
        {
            textoEndFrase.text = frasesEnd[indiceEnd];
        }
        else
        {
            botao.Invoke();
        }
    }
}
