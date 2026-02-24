using UnityEngine;
using UnityEngine.SceneManagement;

public class ChangerScenesDoor : MonoBehaviour
{
    public string NomeDaCena;
    public float time = 3f;
   
    public void TrocarCena()
    {
        SceneManager.LoadScene(NomeDaCena);
    }
}
