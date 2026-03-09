using UnityEngine;

public class Interaction : MonoBehaviour
{
    private IInteractable Target;

    void Update()
    {
        if (Target == null)
            return;
        if (Input.GetButtonDown("Fire1"))
        {
            Target.Active();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Target))
        {

        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        Target = null;
    }
}
