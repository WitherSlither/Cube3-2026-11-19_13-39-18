using UnityEngine;
using UnityEngine.InputSystem;
//alrighttttt lets do this
public class InputHandler : MonoBehaviour
{
    private MiniRollyMove Mini;//the prefab for mini rolly, blocky and normal rolly
    private BlockyMovement Blocky;
    private RollyMovement Rolly;

    public GameObject EmptySphere;//refernce to rolly emptysphere parent
    public GameObject RollySwitcher; //the rollyswitcher object
    private IControllable myCharacter; //myCharacter is the character the input device controls
    private PlayerInput  playerInput;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Blocky = GameObject.Find("CubeEmpty").GetComponent<BlockyMovement>();
        Rolly = GameObject.Find("SphereEmpty").GetComponent<RollyMovement>(); //finds blocky and rolly's movement scripts
        
        playerInput = GetComponent<PlayerInput>();//gets the input script
        var Sphere = FindAnyObjectByType<RollyMovement>();
        var Cube = FindAnyObjectByType<BlockyMovement>();//temp variables set to the actual blocky and rolly

        var index = playerInput.playerIndex;//gets the index of the players
        
        if(index < 1)
        {
            myCharacter = Blocky;//whatever device is pressed first is blocky
        }
        else
        {
            myCharacter = Rolly;//whatever device is pressed second is rolly
            EmptySphere = GameObject.Find("SphereEmpty");
            RollySwitcher = GameObject.Find("MiniRollySwitcher");//and then it will find the emptysphere and rollyswitcher
        }

    }

    private void Update()
    {
        if (EmptySphere != null) //if the empty sphere isnt null (so this only runs for rolly)
            {
            if (EmptySphere.GetComponent<RollyMovement>().InputControl == null) //if the rollymovements input control is null
            {
                EmptySphere.GetComponent<RollyMovement>().InputControl = gameObject; //set it to this game object
            }
        }

        if (RollySwitcher != null) //if rolly switcher isnt null
        {
            if (RollySwitcher.GetComponent<RollySwitch>().InputControl == null)//if its input control is null
            {
                RollySwitcher.GetComponent<RollySwitch>().InputControl = gameObject; //set it to this gameobject

            }
        }
    }
    void OnMove(InputValue value)//when movement inputs are detected
    {
        Vector2 inputDirection = value.Get<Vector2>();
        myCharacter.SetInputVector(inputDirection); //get the direction and call the corresponding characters movement function
    }
    void OnLeftOne()
    {
        myCharacter.SetLeftOneButton(); //calls this function for the corresponding character when L1 or keyboard equivelant is pressed
    }
    void OnRightOne(InputValue value)
    {
        if (value.isPressed) //this one has a value passed in because rolly movement needs it.
        {
            myCharacter.SetRightOneButton(true);
            Debug.Log("Right one pressed");
        }
        else
        {
            myCharacter.SetRightOneButton(false);
        }
    }
        void OnLeftTwo()//the rest are all the same
    {
        myCharacter.SetLeftTwoButton();
    }

    void OnRightTwo()
    {
        Debug.Log("FU");
        myCharacter.SetRightTwoButton();
    }

    public void BecomeMiniSphere()//when a split happens this will be called
    {
            myCharacter = GameObject.Find("MiniRollyMaja(Clone)").GetComponent<MiniRollyMove>(); //initally sets the character that used to be rolly to Mini rolly Maja
        
    }

    public void SwitchSphere(GameObject currentBall)
    {
        myCharacter = currentBall.GetComponent<MiniRollyMove>() ; //if a switch happens, character will become the new mini rolly
    }

    public void BackToBigSphere()
    {
        myCharacter = GameObject.Find("SphereEmpty(Clone)").GetComponent<RollyMovement>();//set character to Rolly by finding an object with rolly movement
        EmptySphere = GameObject.Find("SphereEmpty(Clone)");
        EmptySphere.GetComponent<RollyMovement>().SetControl(gameObject);//there are Three places where i try set rollys inputcontrol, im not sure which one works because it was very
                                                                           //confusing and took a long time. this is the second, the first was in update and the third is in "RollyMovement"
    }
}
