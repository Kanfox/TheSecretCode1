using UnityEngine;

public class Carta : MonoBehaviour
{
    [SerializeField] GameObject _button;
    [SerializeField] GameObject _button2;
    [SerializeField] GameObject _paper;
    public void Open()
    {
        _button.SetActive(false);
        _button2.SetActive(true);
    }
    public void OpenPaper()
    {
        _paper.SetActive(true);
    }
}
