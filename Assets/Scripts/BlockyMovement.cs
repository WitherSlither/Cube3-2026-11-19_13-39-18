using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public interface IControllable //this is the functions all the icontrollables must have, allowing for dual controls :>
{
    public void SetInputVector(Vector2 direction); //this one needs to have a direction so the script can take in the direction from the players input
    //public void SetLookVector(Vector2 direction);
    public void SetLeftOneButton();
    public void SetRightOneButton(bool pressed);
    public void SetLeftTwoButton();
    public void SetRightTwoButton();

    
    //public void SetWestButton();
   // public void SetEastButton();
    //public void SetNorthButton();
    
}

public class BlockyMovement : MonoBehaviour, IControllable
{
    [SerializeField] float playerSpeed = 5.0f; //player speed is 5
    [SerializeField] bool turnWaited = true; //the two waited variables are used so the player cant spam move or turning
    [SerializeField] bool moveWaited = true;
    [SerializeField] bool cubesInWorld = false; //this checks if the minicubes are currently spawned in


    public Vector3 playerInput; //this takes in the player input
    private int playerIndex = 0; //Blockys index is 0, rollys is . this is used so the input handler knows which is player 1 and which is player 2

    //private InputAction moveInput;
    //private InputAction turnInput;
    //private InputAction spawnInput;
    //private InputAction recallInput;

    private Rigidbody rb; //refernce to rigidbody
    //private Animator blockAni;
    public GameObject Minicube; //minicube is the prefab for Johnny & robert blocky
    private GameObject JohnnyBlock; //these are the two mini blocks that blocky can spawn.
    private GameObject RobertBlock;
    public Transform movePoint; //move point is the point in space that blocky moves too when movement input is pressed
    private Vector3 initPosMovePoint; //this is the initial position of the movepoint, before taking in the users input.
    private Vector2 inputDirection; //this is the direction of the users input

    private bool leftOnePressed = false;
    private bool rightOnePressed = false;
    private bool leftTwoPressed = false;
    private bool rightTwoPressed = false;

    public void SetInputVector(Vector2 direction)
    {
        inputDirection = direction;
    }
    public void SetLookVector(Vector2 direction)
    {
       // inputDirection = direction;
    }

    public void SetLeftOneButton()
    {
        leftOnePressed = true;
    }
    public void SetRightOneButton(bool pressed)
    {
        if (pressed)
        {
            rightOnePressed = true;
        }
        
    }
    public void SetLeftTwoButton()
    {
        leftTwoPressed = true;
    }
    public void SetRightTwoButton()
    {
        rightTwoPressed = true;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        //moveInput = InputSystem.actions.FindAction("BlockMove");
        //turnInput = InputSystem.actions.FindAction("BlockyTurn");
        //spawnInput = InputSystem.actions.FindAction("CubeSpawn");
        //recallInput = InputSystem.actions.FindAction("CubeRecall");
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
            //if (moveInput.IsPressed())
            if(inputDirection.magnitude > 0)
            {
                if (moveWaited == true)
                {
                    moveWaited = false;
                    playerInput = new Vector3(inputDirection.x, 0.0f, inputDirection.y); // new(moveInput.ReadValue<Vector2>().x, 0.0f, moveInput.ReadValue<Vector2>().y);
                    movePoint.position += new Vector3(playerInput.x, 0, playerInput.z);
                    StartCoroutine(MoveHalfSecondCooldown());
                    //blockAni.SetBool("moving", true);
                }
            }
            //blockAni.SetBool("moving", false);
        }

        if (leftOnePressed)
        {
            if (turnWaited == true)
            {
                transform.Rotate(0, 90, 0);
                StartCoroutine(TurnOneSecondCooldown());
                turnWaited = false;
            }
            leftOnePressed = false;
        }

        if (rightOnePressed)
        {
            if (turnWaited == true)
            {
                transform.Rotate(0, -90, 0);
                StartCoroutine(TurnOneSecondCooldown());
                turnWaited = false;
            }
            rightOnePressed = false;
        }
        if (leftTwoPressed)//(spawnInput.IsPressed())
        {
            if (cubesInWorld == false)
            {
                JohnnyBlock = Instantiate(Minicube, Vector3.zero, transform.rotation);
                RobertBlock = Instantiate(Minicube, Vector3.zero, transform.rotation);

                JohnnyBlock.transform.parent = transform;
                RobertBlock.transform.parent = transform;

                JohnnyBlock.transform.localPosition = new Vector3(1,0,-1);
                RobertBlock.transform.localPosition = new Vector3(1,0,1);

                JohnnyBlock.transform.parent = null;
                RobertBlock.transform.parent = null;


                cubesInWorld = true;
                leftTwoPressed = false;
             
            }
        }

        if (rightTwoPressed)
        {
            if (cubesInWorld == true)
            {
                cubesInWorld= false;
                Destroy(JohnnyBlock);
                Destroy(RobertBlock);
                
                rightTwoPressed = false;
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Rolly"))
        {
            movePoint.position = transform.position;
        }
        else if (!collision.gameObject.CompareTag("Untagged"))
        {
            movePoint.position -= playerInput;
        }
    }

    IEnumerator TurnOneSecondCooldown()
    {
        yield return new WaitForSeconds(1.0f);
        turnWaited = true;
    }
    IEnumerator MoveHalfSecondCooldown()
    {
        yield return new WaitForSeconds(.5f);
        moveWaited = true;
    }

    public int GetPlayerIndex()
    {
        return playerIndex;
    }

}
