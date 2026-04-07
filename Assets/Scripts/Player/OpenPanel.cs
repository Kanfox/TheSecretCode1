using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class OpenPanel : MonoBehaviour, IInteractable
{
    public GameObject panel;

    public void Active()
    {
       panel.SetActive(!panel.activeSelf);

    }
}
