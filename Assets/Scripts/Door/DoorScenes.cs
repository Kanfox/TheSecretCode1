using UnityEngine;

public class DoorScenes : MonoBehaviour, Iinteractable
{
    [SerializeField]private string _name;
    [SerializeField]private SceneTransition _sceneTransition;
    public void HideOutline()
    {
        
    }

    public void Interact()
    {
        _sceneTransition.ChangeScene(_name);
    }

    public void ShowOutline()
    {
      
    }
}
