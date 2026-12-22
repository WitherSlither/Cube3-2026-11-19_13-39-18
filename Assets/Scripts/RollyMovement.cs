using UnityEngine;
using UnityEngine.InputSystem;

public class RollyMovement : MonoBehaviour, IControllable
{
    [SerializeField] float playerSpeed = 5.0f;
    private InputAction moveInput;
    private InputAction clampInput;
    private InputAction splitInput;
    private bool minisOut = false;

    private int playerIndex = 1;

    public GameObject MiniRollyMaja;
    public GameObject MiniRollyJenny;
    private GameObject JennySphere;
    private GameObject MajaSphere;
    private Rigidbody rb;
    private Vector2 inputDirection;

    private bool rightOnePressed = false;
    private bool leftTwoPressed = false;

    [SerializeField] GameObject MiniControl;
    public GameObject InputControl;

    public void SetInputVector(Vector2 direction)
    {
        inputDirection = direction;
    }
    public void SetLeftOneButton()
    {
        //
    }
    public void SetRightOneButton(bool pressed)
    {
        if (pressed)//same clamp as the one for mini rollys
        {
            rightOnePressed = true;
        }
        else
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
        //
    }
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        moveInput = InputSystem.actions.FindAction("SphereMove");
        clampInput = InputSystem.actions.FindAction("ClampSpeed");
        splitInput = InputSystem.actions.FindAction("RollySplit");
        MiniControl = GameObject.Find("MiniRollySwitcher");//finds mini switcher
        
    }

    private void Update()
    {
        if (InputControl = null)//this is the third place i try set rollymovements input control
        {
            InputControl = GameObject.FindAnyObjectByType<InputHandler>().gameObject.GetComponent<InputHandler>().gameObject;
        }
    }

    void FixedUpdate()
    {
        if (inputDirection.magnitude>0)//(moveInput.IsPressed())
        {
            Vector3 v3 = new Vector3(inputDirection.x, 0.0f, inputDirection.y);// new(moveInput.ReadValue<Vector2>().x, 0.0f, moveInput.ReadValue<Vector2>().y);
            rb.AddForce(v3 * playerSpeed);//moves player

        }

        if (rightOnePressed)
        {
            rb.linearVelocity = new Vector3(0, -10, 0);
            rightOnePressed = false;
            rb.linearVelocity = new Vector3(0, -10, 0);
        }

        if (minisOut == false)//if the minirolly's aren't out
        {
            if (leftTwoPressed)//(splitInput.IsPressed())
            {
                //spawn the two minirollys
                MajaSphere = Instantiate(MiniRollyMaja, new Vector3(transform.position.x, transform.position.y + 1, transform.position.z - 1), transform.rotation);
                JennySphere = Instantiate(MiniRollyJenny, new Vector3(transform.position.x, transform.position.y + 1, transform.position.z + 1), transform.rotation);
                MiniControl.GetComponent<RollySwitch>().SetupBalls(MajaSphere, JennySphere);
                if (InputControl == null)//i guess there was 4 not 3
                {
                    InputControl = GameObject.FindAnyObjectByType<InputHandler>().gameObject;
                }
                InputControl = GameObject.FindAnyObjectByType<InputHandler>().gameObject;
                InputControl.GetComponent<InputHandler>().BecomeMiniSphere();//calls inout controls become mini sphere function when a split happens
                Debug.Log(MiniControl.GetComponent<RollySwitch>().minisOut);
                MiniControl.GetComponent<RollySwitch>().minisOut = true;//sets minis out to true
                MiniControl.GetComponent<RollySwitch>().found = false;//sets miniControls "found" function to false;
                Debug.Log(MiniControl.GetComponent<RollySwitch>().minisOut);
                Destroy(gameObject);//delete Big rolly
                leftTwoPressed = false;
            }
        }
    }

    public int GetPlayerIndex()
    {
        return playerIndex;//returns rollys index
    }

    public void SetControl(GameObject obj)
    {
        InputControl = obj;//this is called from the inputHandler script
    }
}
