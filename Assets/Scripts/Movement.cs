using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;



public class Movement : MonoBehaviour
{

    [SerializeField] float playerSpeed = 5.0f;
    private InputAction moveInput;
    private Rigidbody rb;
    public Transform movePoint;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (gameObject.CompareTag("Blocky"))
        {
            moveInput = InputSystem.actions.FindAction("BlockMove");
        }
        else
        {
            moveInput = InputSystem.actions.FindAction("SphereMove");
        }

        movePoint.parent = null;
    }

    // Update is called once per frame
    void Update()
    {

    }

    void FixedUpdate()
    { 
        transform.position = Vector3.MoveTowards(transform.position, movePoint.position, playerSpeed * Time.deltaTime);
        if (Vector3.Distance(transform.position, movePoint.position)  <= 0.5f)
        {
            if (moveInput.IsPressed())
             {
                Vector3 v3 = new(moveInput.ReadValue<Vector2>().x, 0.0f, moveInput.ReadValue<Vector2>().y);
                movePoint.position += new Vector3(v3.x, 0, v3.z);
                
            }
        }
    }
}
