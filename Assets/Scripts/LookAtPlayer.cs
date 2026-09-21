using UnityEngine;

public class LookAtPlayer : MonoBehaviour
{
    [Header("Configurations")]
    public Transform playerTarget;
    public float rotationSpeed = 5f;
    public bool lockYAxis = true;

    void Update()
    {
        if (playerTarget == null) return;

        Vector3 direction = playerTarget.position - transform.position;

        if (lockYAxis)
        {
            direction.y = 0;
        }

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }
}