using TMPro;
using UnityEngine;

[RequireComponent(typeof(Outline))]
public class Cartomant : MonoBehaviour, IInteractable
{
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private string[] dialogue;
    private int indice = 0;
    private Outline _outline;
    public void Interact()
    {
        Dialogue();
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
    private void Dialogue()
    {
        dialogueText.text = dialogue[indice];
        indice++;
    }
}