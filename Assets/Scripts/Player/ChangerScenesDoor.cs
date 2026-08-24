using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class ChangerScenesDoor : MonoBehaviour, IActivate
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
