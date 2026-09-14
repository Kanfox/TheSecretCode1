using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class TribunalDialogueManeger : MonoBehaviour
{
    [SerializeField] private UnityEvent OnTribunalEnd;
    [SerializeField] private string[] _dialogues;
    [SerializeField] private string[] _birfucação;
    [SerializeField] private string[] _names;
    [SerializeField] private TMP_Text _dialogueText;
    [SerializeField] private TMP_Text _namesText;
    private int index = 1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _dialogueText.text = _dialogues[0];
        _namesText.text = _names[0];
    }
    public void OnInteract(InputValue value)
    {
        if (index >= _dialogues.Length)
        {
            Destroy(this);
            OnTribunalEnd.Invoke();
            return;
        }
        _dialogueText.text = _dialogues[index];
        _namesText.text = _names[index];
        index++;
    }
    public void IndexChanger(int indexValue)
    {
        index = indexValue;
        _dialogueText.text = _dialogues[index];
        _namesText.text = _names[index];
    }
}
