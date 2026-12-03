using UnityEngine;
using UnityEngine.SceneManagement; // Necessário para trocar de cena

public class MudarCena : MonoBehaviour
{
    public void IrParaTitle()
    {
        SceneManager.LoadScene("Demo1");
    }
}