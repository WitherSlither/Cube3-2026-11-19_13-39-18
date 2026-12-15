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
    private bool rightTwoPressed = false;// these change when the corresponding button is pressed

    public void SetInputVector(Vector2 direction)
    {
        inputDirection = direction; //changes the inputdirection to the direction from the device the user inputs from
    }
    //public void SetLookVector(Vector2 direction)
    //{
       // inputDirection = direction;
    //}

    public void SetLeftOneButton()
    {
        leftOnePressed = true;
    }
    public void SetRightOneButton(bool pressed)// this one has a value passes in because "RollyMovement" needs it. this one doesnt so it just does what it normally does.
    {
        if (pressed)
        {
            rightOnePressed = true; //sets the variable to true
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
        initPosMovePoint = movePoint.position;//sets the initial movepoint pos to where it is when the game starts
        movePoint.parent = null;// this is lowkey kinda pointless. it sets the parent of movepoint to null, this is only here because the tutorial i used did it like this. (GamesPlusJames grid movement tut)
    }

    void FixedUpdate()
    {
        movePoint.position = new Vector3(movePoint.position.x, transform.position.y, movePoint.position.z);//this sets movepoint postion to where it is currently with the same y as the game object this scripts on
        transform.position = Vector3.MoveTowards(transform.position, movePoint.position, playerSpeed * Time.deltaTime); //this moves Blocky towards the movepoint, it looks like he slides over thanks to vector3.moveTowards
        if (Vector3.Distance(transform.position, movePoint.position) <= 0.5f)//this means the player can only move again if the distance between blocky and the movepoint isnt far away
        {
            //if (moveInput.IsPressed())
            if(inputDirection.magnitude > 0) //im not sure what this does, Gaz put this here to help with dual control movement so thank you Gaz :> it looks like it just checking if there is an input or something similar
            {
                if (moveWaited == true) //this checks to see if the 1/2 second movement cooldown has passed
                {
                    moveWaited = false;
                    playerInput = new Vector3(inputDirection.x, 0.0f, inputDirection.y);//this takes the vector2 player input and converts it to a vector3 // new(moveInput.ReadValue<Vector2>().x, 0.0f, moveInput.ReadValue<Vector2>().y);
                    movePoint.position += new Vector3(playerInput.x, 0, playerInput.z);// this updates the movepoint position by the input. since the input from a key press is 1. it goes up or down by 1.
                    StartCoroutine(MoveHalfSecondCooldown()); //this starts the cooldown for moving
                    //blockAni.SetBool("moving", true); //i couldnt get the animation to look right so i left it out
                }
            }
            //blockAni.SetBool("moving", false);
        }

        if (leftOnePressed) //if L1 is pressed
        {
            if (turnWaited == true) //makes sure the cooldown has passed
            {
                transform.Rotate(0, 90, 0);// rotates blocky by 90 degrees
                StartCoroutine(TurnOneSecondCooldown());
                turnWaited = false;
            }
            leftOnePressed = false;
        }

        if (rightOnePressed)
        {
            if (turnWaited == true)
            {
                transform.Rotate(0, -90, 0); //this does exactly the same as the code for L1 but rotates the other way
                StartCoroutine(TurnOneSecondCooldown());
                turnWaited = false;
            }
            rightOnePressed = false;
        }
        if (leftTwoPressed)//(spawnInput.IsPressed())
        {
            if (cubesInWorld == false) //this checks to see if the minicubes are already in the world
            {
                JohnnyBlock = Instantiate(Minicube, Vector3.zero, transform.rotation);
                RobertBlock = Instantiate(Minicube, Vector3.zero, transform.rotation); //if they're not it spawns in the two miniblocks

                JohnnyBlock.transform.parent = transform;
                RobertBlock.transform.parent = transform; //it sets their parent to blocky so  they spawn infront of him no matter which way he is facing

                JohnnyBlock.transform.localPosition = new Vector3(1,0,-1); //spawns them in this position relative to blocky instead of real space
                RobertBlock.transform.localPosition = new Vector3(1,0,1);

                JohnnyBlock.transform.parent = null;//makes their parent null
                RobertBlock.transform.parent = null;


                cubesInWorld = true; //makes it so the script knows they're still spawned and cant spawn more
                leftTwoPressed = false;
             
            }
        }

        if (rightTwoPressed)
        {
            if (cubesInWorld == true)//checks if the cubes are in the world
            {
                cubesInWorld= false;//allows script to know they no longer exist in the world
                Destroy(JohnnyBlock); //deletes the two miniblocks
                Destroy(RobertBlock);
                
                rightTwoPressed = false;
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Rolly"))
        {
            movePoint.position = transform.position; //if he collides with rolly he will stop going forward
        }
        else if (!collision.gameObject.CompareTag("Untagged"))//if he collides with something that has no tag, he goes back to where he was before moving.
        {
            movePoint.position -= playerInput;
        }
    }

    IEnumerator TurnOneSecondCooldown()
    {
        yield return new WaitForSeconds(1.0f);
        turnWaited = true;//waits a second then sets turn waited back to true
    }
    IEnumerator MoveHalfSecondCooldown()
    {
        yield return new WaitForSeconds(.5f);
        moveWaited = true; //same but for movewaited
    }

    public int GetPlayerIndex()
    {
        return playerIndex; //this allows the input handler to find blockys index
    }

}
