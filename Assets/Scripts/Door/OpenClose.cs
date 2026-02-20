using System.Collections;
using UnityEngine;

public class OpenClose : MonoBehaviour
{
    public float fullOpenAngle = 180f;
    public float altOpenAngle = 90f;
    public float openDuration = 1.0f;
    public float startDelay = 0.15f;
    // Estado interno
    private Quaternion closedLocalRotation;
    private Coroutine currentCoroutine;
    private bool isOpen = false;
    private float lastOpenedAngle = 0f; // guarda qual ângulo foi usado na última abertura

    void Awake()
    {
        // Guarda rotação local fechada como referência
        closedLocalRotation = transform.localRotation;
    }

    public void Interact(bool useAlt)
    {
        float targetAngle = useAlt ? altOpenAngle : fullOpenAngle;

        // Se já está aberta com o mesmo ângulo, fecha
        if (isOpen && Mathf.Approximately(lastOpenedAngle, targetAngle))
        {
            // Fecha para a rotação fechada
            StartRotation(closedLocalRotation);
            isOpen = false;
            lastOpenedAngle = 0f;
        }
        else
        {
            // Abre para o ângulo relativo pedido
            Quaternion targetRotation = closedLocalRotation * Quaternion.Euler(0f, targetAngle, 0f);
            StartRotation(targetRotation);
            isOpen = true;
            lastOpenedAngle = targetAngle;
        }
    }

    private void StartRotation(Quaternion target)
    {
        // cancela coroutine atual
        if (currentCoroutine != null)
            StopCoroutine(currentCoroutine);

        currentCoroutine = StartCoroutine(RotateCoroutine(target));
    }

    private IEnumerator RotateCoroutine(Quaternion target)
    {
        // pequeno delay antes de começar a girar para simular alguém iniciando a ação
        if (startDelay > 0f)
            yield return new WaitForSeconds(startDelay);

        Quaternion startRot = transform.localRotation;
        float elapsed = 0f;

        if (openDuration <= 0f)
        {
            transform.localRotation = target;
            yield break;
        }

        while (elapsed < openDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / openDuration);
            // suaviza a animação (ease)
            float smooth = Mathf.SmoothStep(0f, 1f, t);
            transform.localRotation = Quaternion.Slerp(startRot, target, smooth);
            yield return null;
        }

        transform.localRotation = target;
        currentCoroutine = null;
    }
}