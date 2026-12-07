using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class RollySwitch : MonoBehaviour
{

    private InputAction switchInput;
    private bool found = false;
    private bool waited = true;
    private GameObject Jenny;
    private GameObject Maja;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        switchInput = InputSystem.actions.FindAction("MiniSwitch");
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
            }
        }

        
        if (switchInput.IsPressed())
        {
            if (waited == true)
            {
                if (Maja.GetComponent<MiniRollyMove>().currentSphere == true)
                {
                    Maja.GetComponent<MiniRollyMove>().currentSphere = false;
                    Maja.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
                    Jenny.GetComponent<MiniRollyMove>().currentSphere = true;
                }
                else
                {
                    Maja.GetComponent<MiniRollyMove>().currentSphere = true;
                    Jenny.GetComponent<MiniRollyMove>().currentSphere = false;
                    Jenny.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
                }
                waited = false;
                StartCoroutine(SwitchCooldown());
            }
        }
    }
    
    IEnumerator SwitchCooldown()
    {
        yield return new WaitForSeconds(1);
        waited = true;
    }
}
