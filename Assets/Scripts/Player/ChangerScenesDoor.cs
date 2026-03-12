using UnityEngine;
using UnityEngine.SceneManagement;

public class ChangerScenesDoor : MonoBehaviour
{
    public string NomeDaCena;
   
    public void Active()
    {
        SceneManager.LoadScene(NomeDaCena);
    }
}
