using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    public string nomeDaCena;

    public void TrocarCena()
    {
        SceneManager.LoadScene(nomeDaCena);
    }
}