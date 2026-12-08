using UnityEngine;
using UnityEngine.InputSystem;

public class MiniRollyMove : MonoBehaviour
{
    [SerializeField] float playerSpeed = 5.0f;
    private InputAction moveInput;
    private InputAction clampInput;
    [SerializeField] GameObject miniControl;

    public bool currentSphere = false;

    private Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        miniControl.GetComponent<RollySwitch>().minisOut = true;
        rb = GetComponent<Rigidbody>();
        moveInput = InputSystem.actions.FindAction("SphereMove");
        clampInput = InputSystem.actions.FindAction("ClampSpeed");
    }

    // Update is called once per frame
    void Update()
    {
       
    }

    private void FixedUpdate()
    {
        if (currentSphere)
        {
            if (moveInput.IsPressed())
            {
                Vector3 v3 = new(moveInput.ReadValue<Vector2>().x, 0.0f, moveInput.ReadValue<Vector2>().y);
                rb.AddForce(v3 * playerSpeed);
                
            }

            if (clampInput.IsPressed())
            {
                rb.linearVelocity = new Vector3(0, -10, 0);
            }
        }
    }
}
