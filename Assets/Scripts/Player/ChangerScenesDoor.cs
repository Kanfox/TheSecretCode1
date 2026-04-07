using UnityEngine;
using UnityEngine.SceneManagement;

public class ChangerScenesDoor : MonoBehaviour
{
    public string NomeDaCena;
   
    public void Active()
    {
        if (gameObject.CompareTag("Door"))
        {
            SceneManager.LoadScene(NomeDaCena);
        }
    }
}
