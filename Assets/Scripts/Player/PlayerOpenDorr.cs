using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class PlayerOpenDorr : MonoBehaviour
{
    public Camera cam;
    public float maxDistance = 3f;
    public LayerMask interactLayer = ~0;
    public string doorTag = "";
    public KeyCode legacyKey = KeyCode.E;

    void Start()
    {
        if (cam == null) cam = Camera.main;
    }

    void Update()
    {
        if (cam == null) return;

        bool pressedE = false;

        // Tenta Input System se disponível
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null)
        {
            if (Keyboard.current.eKey.wasPressedThisFrame)
                pressedE = true;
        }
#endif

        // Fallback para o sistema antigo
        if (!pressedE && Input.GetKeyDown(legacyKey))
            pressedE = true;

        if (!pressedE) return;

        Debug.Log("[DEBUG] Tecla E detectada", this);

        Vector3 origin = cam.ScreenPointToRay(new Vector3(Screen.width / 2f, Screen.height / 2f)).origin;
        Vector3 dir = cam.transform.forward;
        Debug.DrawRay(origin, dir * maxDistance, Color.cyan, 2f);

        Ray ray = cam.ScreenPointToRay(new Vector3(Screen.width / 2f, Screen.height / 2f));
        RaycastHit hit;
        // Força checar triggers também
        if (Physics.Raycast(ray, out hit, maxDistance, interactLayer, QueryTriggerInteraction.Collide))
        {
            Debug.Log($"[DEBUG] Raycast HIT: {hit.collider.name} (distance {hit.distance})", hit.collider);

            // mostra hierarquia do hit
            Transform t = hit.collider.transform;
            string path = t.name;
            Transform p = t.parent;
            while (p != null)
            {
                path = p.name + "/" + path;
                p = p.parent;
            }
            Debug.Log($"[DEBUG] Hierarchy path: {path}");

            // checa tag (se configurada)
            if (!string.IsNullOrEmpty(doorTag) && !hit.collider.CompareTag(doorTag))
            {
                Debug.Log($"[DEBUG] Hit não tem tag '{doorTag}' (tag atual: '{hit.collider.tag}') — ignorando.");
                return;
            }

            // tenta achar DoorController em pais
            var door = hit.collider.GetComponentInParent<OpenClose>();
            if (door != null)
            {
                Debug.Log("[DEBUG] DoorController encontrado em um pai, chamando Interact.", door);
                // Chama sem modifier (apenas para teste). Você pode ajustar para detectar Alt.
                door.Interact(false);
            }
            else
            {
                Debug.Log("[DEBUG] DoorController NÃO encontrado nos pais do collider.", hit.collider);
            }
        }
        else
        {
            Debug.Log("[DEBUG] Raycast NÃO acertou nada.", this);
        }
    }
}