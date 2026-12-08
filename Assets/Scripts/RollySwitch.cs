using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class RollySwitch : MonoBehaviour
{

    private InputAction switchInput;
    private InputAction absorbInput;

    public bool minisOut = true;
    private bool found = false;
    private bool waited = true;

    private Rigidbody currentBall;
    private Vector3 currentPos;

    [SerializeField] GameObject Rolly;

    private GameObject Jenny;
    [SerializeField] GameObject Maja;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        switchInput = InputSystem.actions.FindAction("MiniSwitch");
        absorbInput = InputSystem.actions.FindAction("RollyAbsorb");
        Maja.GetComponent<MiniRollyMove>().currentSphere = true;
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
   
                currentBall = Maja.GetComponent<Rigidbody>();
                minisOut = true;
            }
            
        }

        currentPos = currentBall.position;
        
        if (switchInput.IsPressed())
        {
            if (waited == true)
            {
                if (Maja.GetComponent<MiniRollyMove>().currentSphere == true)
                {
                    Maja.GetComponent<MiniRollyMove>().currentSphere = false;
                    Maja.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
                    Jenny.GetComponent<MiniRollyMove>().currentSphere = true;
                    currentPos = Jenny.GetComponent<Rigidbody>().position;
                }
                else
                {
                    Maja.GetComponent<MiniRollyMove>().currentSphere = true;
                    Jenny.GetComponent<MiniRollyMove>().currentSphere = false;
                    Jenny.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
                    currentPos = Maja.GetComponent<Rigidbody>().position;
                }
                waited = false;
                StartCoroutine(SwitchCooldown());
            }
        }

        if (minisOut == true)
        {
            if (absorbInput.IsPressed())
            {
                if ((Maja.GetComponent<Rigidbody>().position.x - Jenny.GetComponent<Rigidbody>().position.x < 1f && Maja.GetComponent<Rigidbody>().position.z - Jenny.GetComponent<Rigidbody>().position.z < 1f) && (Maja.GetComponent<Rigidbody>().position.x - Jenny.GetComponent<Rigidbody>().position.x > -1f && Maja.GetComponent<Rigidbody>().position.z - Jenny.GetComponent<Rigidbody>().position.z > -1f))
                {
                    Instantiate(Rolly, new Vector3(currentPos.x, currentPos.y, currentPos.z), Maja.GetComponent<Rigidbody>().rotation);
                    minisOut = false;
                    found = false;
                    Destroy(Maja);
                    Destroy(Jenny);
                    
                }
                
            }
        }
    }
    
    IEnumerator SwitchCooldown()
    {
        yield return new WaitForSeconds(1);
        waited = true;
    }
}
