using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class TribunalDialogue : MonoBehaviour
{
    [SerializeField] private string[] dialogues;
    [SerializeField] private string[] names;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private TMP_Text namesText;
    private int index = 1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        dialogueText.text = dialogues[0];
        namesText.text = names[0];
    }
    public void OnInteract(InputValue value)
    {
        if (index >= dialogues.Length)
        dialogueText.text = dialogues[index];
        namesText.text = names[index];
        index++;
    }
}
