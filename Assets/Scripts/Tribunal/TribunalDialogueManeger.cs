using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.Localization;

public class TribunalDialogueManeger : MonoBehaviour
{
    [SerializeField] private UnityEvent OnTribunalEnd;
    [SerializeField] private LocalizedString[] _originLocalizedDialogue;
    [SerializeField] private LocalizedString[] _originLocalizedName;
    [SerializeField] private string[] _dialogues;
    [SerializeField] private string[] _localizedDialogues;
    [SerializeField] private string[] _birfucação;
    [SerializeField] private string[] _names;
    [SerializeField] private string[] _localizedNames;
    [SerializeField] private TMP_Text _dialogueText;
    [SerializeField] private TMP_Text _namesText;
    private int index = 1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 0; i < _originLocalizedDialogue.Length; i++)
        {
            _localizedDialogues[i] = _originLocalizedDialogue[i].GetLocalizedString();
        }
        _localizedNames[0] = _originLocalizedName[0].GetLocalizedString();
        _localizedNames[1] = _originLocalizedName[0].GetLocalizedString();
        _localizedNames[2] = _originLocalizedName[2].GetLocalizedString();
        _localizedNames[3] = _originLocalizedName[2].GetLocalizedString();
        _localizedNames[4] = _originLocalizedName[2].GetLocalizedString();
        _localizedNames[5] = _originLocalizedName[2].GetLocalizedString();
        _localizedNames[6] = _originLocalizedName[0].GetLocalizedString();
        _localizedNames[7] = _originLocalizedName[0].GetLocalizedString();
        _localizedNames[8] = _originLocalizedName[1].GetLocalizedString();
        _localizedNames[9] = _originLocalizedName[0].GetLocalizedString();
        _localizedNames[10] = _originLocalizedName[0].GetLocalizedString();
        _localizedNames[11] = _originLocalizedName[0].GetLocalizedString();
        _localizedNames[12] = _originLocalizedName[0].GetLocalizedString();
        _localizedNames[13] = _originLocalizedName[1].GetLocalizedString();
        _localizedNames[14] = _originLocalizedName[0].GetLocalizedString();
        _dialogueText.text = _localizedDialogues[0];
        _namesText.text = _localizedNames[0];
    }
    public void OnInteract(InputValue value)
    {
        if (index >= _originLocalizedDialogue.Length)
        {
            Destroy(this);
            OnTribunalEnd.Invoke();
            return;
        }
        _dialogueText.text = _localizedDialogues[index];
        _namesText.text = _localizedNames[index];
        index++;
    }
    public void IndexChanger(int indexValue)
    {
        index = indexValue;
        _dialogueText.text = _localizedDialogues[index];
        _namesText.text = _localizedNames[index];
    }
}
