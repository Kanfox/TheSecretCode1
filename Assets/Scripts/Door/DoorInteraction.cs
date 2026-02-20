using UnityEngine;

public class DoorInteraction : MonoBehaviour
{
    [SerializeField] private Transform doorPivot; // O pivot da porta
    [SerializeField] private float rotationAngle = 90f; // Ângulo de rotação (90 graus)
    [SerializeField] private float rotationSpeed = 2f; // Velocidade da rotação

    private Quaternion targetRotation;
    private bool isRotating = false;
    private Quaternion initialRotation;

    private void Start()
    {
        if (doorPivot == null)
        {
            doorPivot = transform;
        }

        initialRotation = doorPivot.localRotation;
        targetRotation = initialRotation;
    }

    private void Update()
    {
        if (isRotating)
        {
            RotateDoor();
        }
    }

    public void OpenDoor()
    {
        if (!isRotating)
        {
            // Calcula a rotação alvo (alterna entre aberta e fechada)
            targetRotation = Quaternion.Euler(
                doorPivot.localEulerAngles.x,
                doorPivot.localEulerAngles.y + rotationAngle,
                doorPivot.localEulerAngles.z
            );

            isRotating = true;
        }
    }

    private void RotateDoor()
    {
        // Rotaciona suavemente até o alvo
        doorPivot.localRotation = Quaternion.Lerp(
            doorPivot.localRotation,
            targetRotation,
            Time.deltaTime * rotationSpeed
        );

        // Para a rotação quando chegar perto do alvo
        if (Quaternion.Angle(doorPivot.localRotation, targetRotation) < 0.1f)
        {
            doorPivot.localRotation = targetRotation;
            isRotating = false;
        }
    }
}