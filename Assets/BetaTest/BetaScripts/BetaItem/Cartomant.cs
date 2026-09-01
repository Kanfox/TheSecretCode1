using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Outline))]
public class Cartomant : MonoBehaviour, IInteractable
{
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private string[] dialogue;
    [SerializeField] private string scene;
    private int indice = 0;
    private Outline _outline;
    public void Interact()
    {
        if (indice >= dialogue.Length)
            return;
        TextIncriser();
        dialogueText.text = " ";
        dialogueText.text = dialogue[indice];
        indice++;
        print(indice);
        if (indice == 2)
        {
            StartCoroutine(SwitchScene());
        }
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
    void Start()
    {
        _outline = GetComponentInChildren<Outline>();
        _outline.enabled = false;
    }
    private void TextIncriser()
    {
        if (indice < 1)
            return;
        dialogueText.rectTransform.anchoredPosition = new Vector2(0,15);
        dialogueText.fontSize = 100;
        dialogueText.color = Color.red;
    }
    private IEnumerator SwitchScene()
    {
        yield return new WaitForSeconds(1.3f);
        SceneManager.LoadScene(scene);
    }
}