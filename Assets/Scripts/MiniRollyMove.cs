using UnityEditor.Build;
using UnityEngine;
using UnityEngine.InputSystem;

public class MiniRollyMove : MonoBehaviour, IControllable
{
    [SerializeField] float playerSpeed = 5.0f;
    private InputAction moveInput;
    private InputAction clampInput;
    [SerializeField] GameObject miniControl;

    public bool currentSphere = false;

    private Rigidbody rb;

    private Vector2 inputDirection;
    private bool rightOnePressed = false;


    public void SetInputVector(Vector2 direction)
    {
        inputDirection = direction;
    }
    public void SetLeftOneButton()
    {
        var temp = GameObject.Find("MiniRollySwitcher");
        temp.GetComponent<RollySwitch>().SwitchBalls();//calls the switchballs function from minirollyswitcher
    }
    public void SetRightOneButton(bool pressed)
    {
        if (pressed)
        {
            rightOnePressed = true;//this is here because i needed the ball to slow down more than it was. this makes it slow down if it was pressed and when its released
        }
        else
        {
            rightOnePressed = true;
        }

    }
    public void SetLeftTwoButton()
    {
        //
    }
    public void SetRightTwoButton()
    {
        var temp = GameObject.Find("MiniRollySwitcher");
        temp.GetComponent<RollySwitch>().JoinBalls();//calls rollyswitch's joinballs function
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        miniControl.GetComponent<RollySwitch>().minisOut = true;
        rb = GetComponent<Rigidbody>();
        moveInput = InputSystem.actions.FindAction("SphereMove");
        clampInput = InputSystem.actions.FindAction("ClampSpeed");
    }

    // Update is called once per frame

    private void FixedUpdate()
    {
        if (currentSphere)// if this sphere is the current sphere
        {
            if (inputDirection.magnitude > 0)//(moveInput.IsPressed())
            {
                Vector3 v3 = new Vector3(inputDirection.x, 0.0f, inputDirection.y);// new(moveInput.ReadValue<Vector2>().x, 0.0f, moveInput.ReadValue<Vector2>().y);
                rb.AddForce(v3 * playerSpeed);//adds the speed to the minirolly
                
            }

            if (rightOnePressed)
            {

                rb.linearVelocity = new Vector3(0, -10, 0);
                rightOnePressed = false;
                rb.linearVelocity = new Vector3(0, -10, 0);//this slows the ball down by pushing it into the ground. it happens twice because once wasnt slowing it down much
            }
        }
    }
}
