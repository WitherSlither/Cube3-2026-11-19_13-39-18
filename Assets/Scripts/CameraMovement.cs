using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Camera))]
public class CameraMovement : MonoBehaviour
{
    private Camera cam; //creates a camera object
    [SerializeField] GameObject Player; //gameobject for the player the camera is attached to
    [SerializeField] GameObject MiniControl; //gameobject for mini rollys mini controller

    private InputAction switchInput;
    private InputAction absorbInput;

    private bool waited = true;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        switchInput = InputSystem.actions.FindAction("MiniSwitch"); //get the switch and absorb input so we can switch what rolly the camera is on
        absorbInput = InputSystem.actions.FindAction("RollyAbsorb");
        cam = GetComponent<Camera>(); //sets the camera to the game object we are attached to's camera
        SetupCamera();
        
    }

    void SetupCamera()
    {

        //this function is from Faktory Studios Youtube tutorial on 2 - 4 player splitscreen, adapted to fit my game :D
        if (gameObject.name == "bCam")
        {
            cam.rect = new Rect(0, 0, 0.5f, 1);
        }
        else
        {

            {
                cam.rect = new Rect(0.5f, 0, 0.5f, 1);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (waited)
        {
            if (switchInput.IsPressed()) //if the user presses the switch input is pressed by the user, and the cooldown is wiated.
            {
                if (!Player.CompareTag("Blocky")) //makes sure this only runs on "Rolly" characters and not blocky
                {
                    Player = null; //sets the current player to null and waited to false;
                    waited = false;
                    StartCoroutine(WaitForCooldown());
                }
            }
        }

        if (Player != null)
        { //if the player isnt null, the camera follows the players position
            transform.position = new Vector3(Player.transform.position.x, Player.transform.position.y + 2, Player.transform.position.z - 3);
        }
        else //if the player is null, we set the player to the currentball from minicontrol
        {
            Player = MiniControl.GetComponent<RollySwitch>().currentBall;
       
        }

    }

    public void ChangeBackToBig(GameObject ball)
    {
        Player = ball; //we set the player back to the big ball when absorbs happen
    }

    public void BallSwitch(GameObject ball)
    {
        Player = ball; //if a switch happens we pass in the current ball and set player to that ball.
    }

    IEnumerator WaitForCooldown()
    {
        yield return new WaitForSeconds(1);
        waited = true;
    }
}
