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
            StartCoroutine(TrocarCenaComDelay(1f));
        }
    }
    IEnumerator TrocarCenaComDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        SceneManager.LoadScene(NomeDaCena);
    }
}
