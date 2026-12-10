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
    private bool leftOnePressed = false;
    private bool rightOnePressed = false;
    private bool rightTwoPressed = false;


    public void SetInputVector(Vector2 direction)
    {
        inputDirection = direction;
    }
    public void SetLeftOneButton()
    {
        leftOnePressed = true;//miniControl.GetComponent<RollySwitch>().SwitchBall();
    }
    public void SetRightOneButton(bool pressed)
    {
        if (pressed)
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
        //
    }
    public void SetRightTwoButton()
    {
        rightTwoPressed = true;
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
    void Update()
    {
       if (leftOnePressed)
        { 
            miniControl.GetComponent<RollySwitch>().SwitchBalls();
            leftOnePressed=false;
        }

        if (rightTwoPressed)
        {
            Debug.Log(miniControl.GetComponent<RollySwitch>().Maja);
            miniControl.GetComponent<RollySwitch>().JoinBalls();
            rightTwoPressed=false;
        }
    }

    private void FixedUpdate()
    {
        if (currentSphere)
        {
            if (inputDirection.magnitude > 0)//(moveInput.IsPressed())
            {
                Vector3 v3 = new Vector3(inputDirection.x, 0.0f, inputDirection.y);// new(moveInput.ReadValue<Vector2>().x, 0.0f, moveInput.ReadValue<Vector2>().y);
                rb.AddForce(v3 * playerSpeed);
                
            }

            if (rightOnePressed)
            {

                rb.linearVelocity = new Vector3(0, -10, 0);
                rightOnePressed = false;
                rb.linearVelocity = new Vector3(0, -10, 0);
            }
        }
    }
}
