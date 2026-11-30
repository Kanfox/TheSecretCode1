using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] private float interactionRange = 3f;
    [SerializeField] private KeyCode interactionKey = KeyCode.E;

    private void Update()
    {
        if (Input.GetKeyDown(interactionKey))
        {
            CheckForInteractables();
        }
    }

    private void CheckForInteractables()
    {
        // Procura por objetos com o script DoorInteraction no raio de 3 metros
        Collider[] colliders = Physics.OverlapSphere(transform.position, interactionRange);

        foreach (Collider collider in colliders)
        {
            DoorInteraction door = collider.GetComponent<DoorInteraction>();

            if (door != null)
            {
                door.OpenDoor();
                break; // Abre apenas a primeira porta encontrada
            }
        }
    }
}