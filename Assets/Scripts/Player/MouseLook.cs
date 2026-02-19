using UnityEngine;

public class MouseLook : MonoBehaviour
{
    public Transform playerBody; // referência ao corpo do player
    public float sensibilidade = 100f;

    private float rotX = 0f; // vertical
    private float rotY = 0f; // horizontal

    void Start()
    {
        // Travar o cursor no centro da tela
        Cursor.lockState = CursorLockMode.Locked;

        // 🔹 Resetar a visão do jogador no início:
        rotX = 0f;
        rotY = 0f;

        // 🔹 Deixar o corpo do player e a câmera virados "para frente"
        transform.localRotation = Quaternion.identity;     // câmera
        if (playerBody != null)
            playerBody.rotation = Quaternion.identity;     // corpo
    }

    void Update()
    {
        // Movimento do mouse
        float mouseX = Input.GetAxis("Mouse X") * sensibilidade * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * sensibilidade * Time.deltaTime;

        // Atualiza ângulos
        rotY += mouseX;      // gira horizontalmente
        rotX -= mouseY;      // gira verticalmente
        rotX = Mathf.Clamp(rotX, -80f, 80f); // limita o ângulo vertical

        // Aplica rotação à câmera
        transform.localRotation = Quaternion.Euler(rotX, rotY, 0f);

        // Faz o corpo seguir o giro lateral da câmera
        if (playerBody != null)
            playerBody.rotation = Quaternion.Euler(0f, rotY, 0f);
    }
}
