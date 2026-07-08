using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Outline))]
public class Bombe : MonoBehaviour, IAmACollectableItem
{
    private Outline _outline;
    [SerializeField] private BetaInventory _inventory;

    public void Collect()
    {
        print(_inventory.components + "Foi!!!! dale");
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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _outline = GetComponentInChildren<Outline>();
        _outline.enabled = false;
    }
}
