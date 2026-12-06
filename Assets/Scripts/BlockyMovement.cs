using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class BlockyMovement : MonoBehaviour
{
    [SerializeField] float playerSpeed = 5.0f;
    [SerializeField] bool waited = true;
    [SerializeField] bool cubesInWorld = false;

    private InputAction moveInput;
    private InputAction turnInput;
    private InputAction spawnInput;
    private InputAction recallInput;

    private Rigidbody rb;
    //private Animator blockAni;
    public GameObject Minicube;
    private GameObject JohnnyBlock;
    private GameObject RobertBlock;
    public Transform movePoint;
    private Vector3 initPosMovePoint;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        moveInput = InputSystem.actions.FindAction("BlockMove");
        turnInput = InputSystem.actions.FindAction("BlockyTurn");
        spawnInput = InputSystem.actions.FindAction("CubeSpawn");
        recallInput = InputSystem.actions.FindAction("CubeRecall");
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
                //blockAni.SetBool("moving", true);

            }
            //blockAni.SetBool("moving", false);
        }

        if (turnInput.IsPressed())
        {
            if (waited == true)
            {
                transform.Rotate(0, 90, 0);
                StartCoroutine(OneSecondCooldown());
                waited = false;
            }
        }

        if (spawnInput.IsPressed())
        {
            if (cubesInWorld == false)
            {
                JohnnyBlock = Instantiate(Minicube, new Vector3(transform.position.x + 1, transform.position.y + 1, transform.position.z + 1), Quaternion.identity);
                RobertBlock = Instantiate(Minicube, new Vector3(transform.position.x + 1, transform.position.y + 1, transform.position.z - 1), Quaternion.identity);
                cubesInWorld = true;
            }
        }

        if (recallInput.IsPressed())
        {
            if (cubesInWorld == true)
            {
                Destroy(JohnnyBlock);
                Destroy(RobertBlock);
                cubesInWorld= false;
            }
        }
    }

    public void resetCube()
    {
        movePoint.position = initPosMovePoint;
    }

    IEnumerator OneSecondCooldown()
    {
        yield return new WaitForSeconds(1.0f);
        waited = true;
    }
}
