using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class RollySwitch : MonoBehaviour
{

    private InputAction switchInput;
    private InputAction absorbInput;

    public bool minisOut = true;
    public bool found = false;
    private bool waited = true;

    public GameObject currentBall;
    private Vector3 currentPos;

    [SerializeField] GameObject Rolly;
    [SerializeField] Camera cam;

    public GameObject Jenny;
    public GameObject Maja;
    public GameObject InputControl;

    private AudioSource source;
    public AudioClip pop;
    public AudioClip change;
    private float minPitch = 1.0f;
    private float maxPitch = 3.0f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        switchInput = InputSystem.actions.FindAction("MiniSwitch");
        absorbInput = InputSystem.actions.FindAction("RollyAbsorb");
        found = false;//initialise found to false, it used to see if the small balls are out
        source = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if (found == false)
        {
            //search for the balls if found = false
            if ( Maja != null )
            {
                found = true;
                Maja.GetComponent<MiniRollyMove>().currentSphere = true;
                float currentPitch = Random.Range(minPitch, maxPitch);
                source.pitch = currentPitch;
                source.PlayOneShot(pop, 1.0f);

                currentBall = Maja;//when the maja ball is found set that ball to the current ball and play the pop sound
                minisOut = true; //set minis out to true
                currentPos = currentBall.transform.position;//current position = the pos of currentball
            }
            
        }

    }
    
    IEnumerator SwitchCooldown()
    {
        yield return new WaitForSeconds(1);
        waited = true;//one second cooldown for switching
    }

    public void SwitchBalls()
    {
        if (waited == true)//if  second has passed
        {
            
            if (Maja.GetComponent<MiniRollyMove>().currentSphere == true) //if maja is the current ball
            {
                    Maja.GetComponent<MiniRollyMove>().currentSphere = false; //make maja not the current ball
                    Maja.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
                    Jenny.GetComponent<MiniRollyMove>().currentSphere = true;//set jenny to current ball
                    currentBall = Jenny;//current ball and current Pos = Jenny and jennys pos
                    currentPos = currentBall.transform.position;
                    InputControl.GetComponent<InputHandler>().SwitchSphere(currentBall); //call inputcontrols switchSphere function
                cam.GetComponent<CameraMovement>().BallSwitch(currentBall); //chnage the camera to Jenny
                float currentPitch = Random.Range(minPitch, maxPitch);
                source.pitch = currentPitch;
                source.PlayOneShot(change, 1.0f); //play the switching sound
            }
            else
            { //exactly the same but switching to Jenny instead of Maja
                    Maja.GetComponent<MiniRollyMove>().currentSphere = true;
                    Jenny.GetComponent<MiniRollyMove>().currentSphere = false;
                    Jenny.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
                    currentBall = Maja;
                    currentPos = currentBall.transform.position;
                    InputControl.GetComponent<InputHandler>().SwitchSphere(currentBall);
                cam.GetComponent<CameraMovement>().BallSwitch(currentBall);
                float currentPitch = Random.Range(minPitch, maxPitch);
                source.pitch = currentPitch;
                source.PlayOneShot(change, 1.0f);
            }
            waited = false;
            StartCoroutine(SwitchCooldown());
        }
    }

    public void SetupBalls(GameObject maja, GameObject jenny)
    {
        Maja = maja;
        Jenny = jenny;
        
    }
    public void JoinBalls()
    {
        if (minisOut == true)//if the Minis are out
        {
            if ((Maja.GetComponent<Rigidbody>().position.x - Jenny.GetComponent<Rigidbody>().position.x < 1f && Maja.GetComponent<Rigidbody>().position.z - Jenny.GetComponent<Rigidbody>().position.z < 1f) && (Maja.GetComponent<Rigidbody>().position.x - Jenny.GetComponent<Rigidbody>().position.x > -1f && Maja.GetComponent<Rigidbody>().position.z - Jenny.GetComponent<Rigidbody>().position.z > -1f))
            {//if the two mini balls are close together
                currentPos = currentBall.transform.position; //currentPos = position of the current ball
                GameObject newRolly = Instantiate(Rolly, new Vector3(currentPos.x, currentPos.y, currentPos.z), Maja.GetComponent<Rigidbody>().rotation);
                //create an instance of the Big Rolly
                minisOut = false;
                found = false;
                Destroy(Maja);//destroy the minis, set minis out to false and found to false
                Destroy(Jenny);
                InputControl.GetComponent<InputHandler>().BackToBigSphere(); //inputcontrols back to big sphere function
                newRolly.GetComponent<RollyMovement>().InputControl = InputControl;
                cam.GetComponent<CameraMovement>().ChangeBackToBig(newRolly); //set camera back to big rolly
            }
        }
    }
}
