using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public class DoorChangeScenes : MonoBehaviour
{
    public RaycastHit hit;
    public Camera _MainCamera;
    public float _interactionRange;
    public LayerMask LayerMask;
    public string _nomeDaCena;


    public void Interação()
    {
        if (Physics.Raycast(_MainCamera.transform.position, _MainCamera.transform.forward, out RaycastHit hit, _interactionRange, LayerMask))
        {
            SceneManager.LoadScene(_nomeDaCena);
        }
    }

    public void OnChangeDoor(inputValue value)
    {
        Interação();
    }
}
