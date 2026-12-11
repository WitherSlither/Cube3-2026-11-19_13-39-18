using UnityEngine;
using UnityEngine.InputSystem;

public class InputHandler : MonoBehaviour
{
    private MiniRollyMove Mini;
    private BlockyMovement Blocky;
    private RollyMovement Rolly;

    public GameObject EmptySphere;
    public GameObject RollySwitcher;
    private IControllable myCharacter;
    private PlayerInput  playerInput;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Blocky = GameObject.Find("CubeEmpty").GetComponent<BlockyMovement>();
        Rolly = GameObject.Find("SphereEmpty").GetComponent<RollyMovement>();
        
        playerInput = GetComponent<PlayerInput>();
        var Sphere = FindAnyObjectByType<RollyMovement>();
        var Cube = FindAnyObjectByType<BlockyMovement>();

        var index = playerInput.playerIndex;
        
        if(index < 1)
        {
            myCharacter = Blocky;
        }
        else
        {
            myCharacter = Rolly;
            EmptySphere = GameObject.Find("SphereEmpty");
            RollySwitcher = GameObject.Find("MiniRollySwitcher");
        }

    }

    private void Update()
    {
        if (EmptySphere != null)
            {
            if (EmptySphere.GetComponent<RollyMovement>().InputControl == null)
            {
                EmptySphere.GetComponent<RollyMovement>().InputControl = gameObject;
            }
        }

        if (RollySwitcher != null)
        {
            if (RollySwitcher.GetComponent<RollySwitch>().InputControl == null)
            {
                RollySwitcher.GetComponent<RollySwitch>().InputControl = gameObject;

            }
        }
    }
    void OnMove(InputValue value)
    {
        Vector2 inputDirection = value.Get<Vector2>();
        myCharacter.SetInputVector(inputDirection);
    }
    void OnLeftOne()
    {
        myCharacter.SetLeftOneButton();
    }
    void OnRightOne(InputValue value)
    {
        if (value.isPressed)
        {
            myCharacter.SetRightOneButton(true);
            Debug.Log("Right one pressed");
        }
        else
        {
            myCharacter.SetRightOneButton(false);
        }
    }
        void OnLeftTwo()
    {
        myCharacter.SetLeftTwoButton();
    }

    void OnRightTwo()
    {
        Debug.Log("FU");
        myCharacter.SetRightTwoButton();
    }

    public void BecomeMiniSphere()
    {
            myCharacter = GameObject.Find("MiniRollyMaja(Clone)").GetComponent<MiniRollyMove>();
        
    }

    public void SwitchSphere(GameObject currentBall)
    {
        myCharacter = currentBall.GetComponent<MiniRollyMove>() ;
    }

    public void BackToBigSphere()
    {
        myCharacter = GameObject.Find("SphereEmpty(Clone)").GetComponent<RollyMovement>();
        EmptySphere = GameObject.Find("SphereEmpty(Clone)");
        EmptySphere.GetComponent<RollyMovement>().InputControl = gameObject;
    }
}
