using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class TribunalDialogueManeger : MonoBehaviour
{
    [SerializeField] private string[] dialogues;
    [SerializeField] private string[] Birfucação;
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
            return;
        index++;
        dialogueText.text = dialogues[index];
        namesText.text = names[index];
    }
    public void IndexChanger(int indexValue)
    {
        index = indexValue;
        dialogueText.text = dialogues[index];
        namesText.text = names[index];
    }
}
