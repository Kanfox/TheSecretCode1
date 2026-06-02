using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Outline))]
public class Peaces : MonoBehaviour, IAmACollectableItem
{
    private Outline _outline;

    public void Collect()
    {
        Destroy(gameObject);
    }

    public void ShowOutline()
    {
        if (_outline != null)
        {
            _outline.enabled = true;
        }
    }

    public void HideOutline()
    {
        if (_outline != null)
        {
            _outline.enabled = false;
        }
    }
    private void Start()
    {
        _outline = GetComponentInChildren<Outline>();
        _outline.enabled = false;
    }
}
