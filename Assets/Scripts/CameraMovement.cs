using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Camera))]
public class CameraMovement : MonoBehaviour
{
    private Camera cam;
    [SerializeField] GameObject Player;
    [SerializeField] GameObject MiniControl;

    private InputAction switchInput;
    private InputAction absorbInput;

    private bool waited = true;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        switchInput = InputSystem.actions.FindAction("MiniSwitch");
        absorbInput = InputSystem.actions.FindAction("RollyAbsorb");
        cam = GetComponent<Camera>();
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
            if (switchInput.IsPressed())
            {
                if (!Player.CompareTag("Blocky"))
                {
                    Player = null;
                    waited = false;
                    StartCoroutine(WaitForCooldown());
                }
            }
        }

        if (Player != null)
        {
            transform.position = new Vector3(Player.transform.position.x, Player.transform.position.y + 2, Player.transform.position.z - 3);
        }
        else
        {
            Player = MiniControl.GetComponent<RollySwitch>().currentBall;
       
        }

    }

    public void ChangeBackToBig(GameObject ball)
    {
        Player = ball;
    }

    public void BallSwitch(GameObject ball)
    {
        Player = ball;
    }

    IEnumerator WaitForCooldown()
    {
        yield return new WaitForSeconds(1);
        waited = true;
    }
}
