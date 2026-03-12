using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    public string nomeDaCena;

    public void Active()
    {
        SceneManager.LoadScene(nomeDaCena);
    }
}