using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    public void Active(string nomeDaCena)
    {
        SceneManager.LoadScene(nomeDaCena);
    }
}