using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMV : MonoBehaviour
{
    [SerializeField] private float Speed = 5f;
    [SerializeField] private float JumpForce = 7f;
    [SerializeField] private float ShiftSpeed = 10f;
    private Rigidbody rb;
    private float Horizontal;
    private float Vertical;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        Horizontal = Input.GetAxisRaw("Horizontal");
        Vertical = Input.GetAxisRaw("Vertical");

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            rb.AddForce(new Vector3(0, JumpForce, 0), ForceMode.Impulse);
        }
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector3(Horizontal * Speed, rb.linearVelocity.y, Vertical * Speed);
    }
}