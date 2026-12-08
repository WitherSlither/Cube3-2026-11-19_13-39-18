using UnityEngine;
using UnityEngine.InputSystem;

public class RollyMovement : MonoBehaviour
{
    [SerializeField] float playerSpeed = 5.0f;
    private InputAction moveInput;
    private InputAction clampInput;
    private InputAction splitInput;
    private bool minisOut = false;

    public GameObject MiniRollyMaja;
    public GameObject MiniRollyJenny;
    private GameObject JennySphere;
    private GameObject MajaSphere;
    private Rigidbody rb;
    [SerializeField] GameObject miniControl;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        moveInput = InputSystem.actions.FindAction("SphereMove");
        clampInput = InputSystem.actions.FindAction("ClampSpeed");
        splitInput = InputSystem.actions.FindAction("RollySplit");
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
            rb.linearVelocity = new Vector3(0, -10, 0);
        }

        if (minisOut == false)
        { 
            if (splitInput.IsPressed())
            {
                MajaSphere = Instantiate(MiniRollyMaja, new Vector3(transform.position.x, transform.position.y + 1, transform.position.z - 1), transform.rotation);
                JennySphere = Instantiate(MiniRollyJenny, new Vector3(transform.position.x, transform.position.y + 1, transform.position.z + 1), transform.rotation);
                Debug.Log(miniControl.GetComponent<RollySwitch>().minisOut);
                miniControl.GetComponent<RollySwitch>().minisOut = true;
                Debug.Log(miniControl.GetComponent<RollySwitch>().minisOut);
                Destroy(gameObject);

            }
        }
    }
}
