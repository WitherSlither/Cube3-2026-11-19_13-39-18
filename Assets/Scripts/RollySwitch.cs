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


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        switchInput = InputSystem.actions.FindAction("MiniSwitch");
        absorbInput = InputSystem.actions.FindAction("RollyAbsorb");
        found = false;
        source = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if (found == false)
        {
            Maja = GameObject.FindGameObjectWithTag("Maja");
            Jenny = GameObject.FindGameObjectWithTag("Jenny");

            if ( Maja != null )
            {
                found = true;
                Maja.GetComponent<MiniRollyMove>().currentSphere = true;
                source.PlayOneShot(pop, 1.0f);

                currentBall = Maja;
                minisOut = true;
                currentPos = currentBall.transform.position;
            }
            
        }

    }
    
    IEnumerator SwitchCooldown()
    {
        yield return new WaitForSeconds(1);
        waited = true;
    }

    public void SwitchBalls()
    {
        if (waited == true)
        {
            if (Maja.GetComponent<MiniRollyMove>().currentSphere == true)
            {
                    Maja.GetComponent<MiniRollyMove>().currentSphere = false;
                    Maja.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
                    Jenny.GetComponent<MiniRollyMove>().currentSphere = true;
                    currentBall = Jenny;
                    currentPos = currentBall.transform.position;
                    InputControl.GetComponent<InputHandler>().SwitchSphere(currentBall);
                cam.GetComponent<CameraMovement>().BallSwitch(currentBall);
                source.PlayOneShot(change, 1.0f);
            }
            else
            {
                    Maja.GetComponent<MiniRollyMove>().currentSphere = true;
                    Jenny.GetComponent<MiniRollyMove>().currentSphere = false;
                    Jenny.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
                    currentBall = Maja;
                    currentPos = currentBall.transform.position;
                    InputControl.GetComponent<InputHandler>().SwitchSphere(currentBall);
                cam.GetComponent<CameraMovement>().BallSwitch(currentBall);
                source.PlayOneShot(change, 1.0f);
            }
            waited = false;
            StartCoroutine(SwitchCooldown());
        }
    }

    public void JoinBalls()
    {
        if (minisOut == true)
        {
            if ((Maja.GetComponent<Rigidbody>().position.x - Jenny.GetComponent<Rigidbody>().position.x < 1f && Maja.GetComponent<Rigidbody>().position.z - Jenny.GetComponent<Rigidbody>().position.z < 1f) && (Maja.GetComponent<Rigidbody>().position.x - Jenny.GetComponent<Rigidbody>().position.x > -1f && Maja.GetComponent<Rigidbody>().position.z - Jenny.GetComponent<Rigidbody>().position.z > -1f))
            {
                currentPos = currentBall.transform.position;
                GameObject newRolly = Instantiate(Rolly, new Vector3(currentPos.x, currentPos.y, currentPos.z), Maja.GetComponent<Rigidbody>().rotation);

                minisOut = false;
                found = false;
                Destroy(Maja);
                Destroy(Jenny);
                InputControl.GetComponent<InputHandler>().BackToBigSphere();
                newRolly.GetComponent<RollyMovement>().InputControl = InputControl;
                cam.GetComponent<CameraMovement>().ChangeBackToBig(newRolly);
            }
        }
    }
}
