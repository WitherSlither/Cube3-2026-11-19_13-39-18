using UnityEngine;
using UnityEngine.InputSystem;

public class RollyMovement : MonoBehaviour
{
    [SerializeField] float playerSpeed = 5.0f;
    private InputAction moveInput;
    private InputAction clampInput;
    private Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        moveInput = InputSystem.actions.FindAction("SphereMove");
        clampInput = InputSystem.actions.FindAction("ClampSpeed");
    }

    // Update is called once per frame
    void Update()
    {

    }

    void FixedUpdate()
    {
        if (moveInput.IsPressed())
        {
            Vector3 v3 = new(moveInput.ReadValue<Vector2>().x, 0.0f, moveInput.ReadValue<Vector2>().y);
            rb.AddForce(v3 * playerSpeed);
            
        }

        if (clampInput.IsPressed())
        {
            rb.linearVelocity = new Vector3(0, -10 ,0);
        }
    }
}
