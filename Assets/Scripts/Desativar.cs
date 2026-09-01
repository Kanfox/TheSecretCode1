using UnityEngine;

public class Desativar : MonoBehaviour
{
    [SerializeField] private GameObject _panel;
    private void Start()
    {
        Invoke("DesativarObjeto", 5f);
    }

    private void DesativarObjeto()
    {
        _panel.SetActive(false);
    }
}