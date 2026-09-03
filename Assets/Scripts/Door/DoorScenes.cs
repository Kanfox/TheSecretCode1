using UnityEngine;

public class DoorScenes : MonoBehaviour, Iinteractable
{
    [SerializeField]private string _name;
    [SerializeField]private SceneTransition _sceneTransition;
    private Outline _outline;

    void Awake()
    {
        _outline = GetComponent<Outline>();
        _outline.enabled = false;
    }
    public void HideOutline()
    {
        if (_outline != null)
            _outline.enabled = false;
    }

    public void Interact()
    {
        _sceneTransition.ChangeScene(_name);
    }

    public void ShowOutline()
    {
      if(_outline != null)
      _outline.enabled = true;
    }
}
