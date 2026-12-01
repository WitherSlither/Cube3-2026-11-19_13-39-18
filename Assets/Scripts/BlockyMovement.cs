using UnityEngine;
using UnityEngine.InputSystem;

public class BlockyMovement : MonoBehaviour
{
    [SerializeField] float playerSpeed = 5.0f;
    private InputAction moveInput;
    private Rigidbody rb;
    public Transform movePoint;
    private Vector3 initPosMovePoint;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        moveInput = InputSystem.actions.FindAction("BlockMove");
        initPosMovePoint = movePoint.position;
        movePoint.parent = null;
    }

    // Update is called once per frame
    void Update()
    {

    }

    void FixedUpdate()
    {
        movePoint.position = new Vector3(movePoint.position.x, transform.position.y, movePoint.position.z);
        transform.position = Vector3.MoveTowards(transform.position, movePoint.position, playerSpeed * Time.deltaTime);
        if (Vector3.Distance(transform.position, movePoint.position) <= 0.5f)
        {
            if (moveInput.IsPressed())
            {
                Vector3 v3 = new(moveInput.ReadValue<Vector2>().x, 0.0f, moveInput.ReadValue<Vector2>().y);
                movePoint.position += new Vector3(v3.x, 0, v3.z);

            }
        }
    }

    public void resetCube()
    {
        movePoint.position = initPosMovePoint;
    }
}
