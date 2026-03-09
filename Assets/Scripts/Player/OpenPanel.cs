using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class OpenPanel : MonoBehaviour, IInteractable
{
    public GameObject panel;

    public void Active()
    {
        print("ativou");
        panel.SetActive(true);
    }
}
