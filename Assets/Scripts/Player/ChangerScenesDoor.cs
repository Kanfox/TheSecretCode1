using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class ChangerScenesDoor : MonoBehaviour, IInteractable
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
