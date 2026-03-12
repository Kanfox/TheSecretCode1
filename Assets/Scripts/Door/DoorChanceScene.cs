using UnityEngine;
using UnityEngine.SceneManagement;

public class DoorChanceScene : MonoBehaviour, IInteractable
{
    public string NomeDaCena;

    public void Active()
    {  
      SceneManager.LoadScene(NomeDaCena); 
    }
}
