using UnityEngine;

public class StayCollisions : MonoBehaviour
{

    private Renderer renderer;
    private AudioSource source;
    public AudioClip woom;
    public bool triggerPushed = false;

    private bool allOn = false;

    public Material newMat;
    public Material defMat;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        source = GetComponent<AudioSource>();
        renderer = GetComponent<Renderer>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter(Collision collision)
    {
        source.PlayOneShot(woom, 1.0f);
    }

    private void OnCollisionStay(Collision collision)
    {
        if ((!allOn))
        {
            if (collision.gameObject.CompareTag("Blocky") || collision.gameObject.CompareTag("Rolly") || collision.gameObject.CompareTag("Jenny") || collision.gameObject.CompareTag("Maja"))
            {
                renderer.material = newMat;
                triggerPushed = true;
            }
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (!allOn)
        {
            if (collision.gameObject.CompareTag("Blocky") || collision.gameObject.CompareTag("Rolly") || collision.gameObject.CompareTag("Jenny") || collision.gameObject.CompareTag("Maja"))
            {
                renderer.material = defMat;
                triggerPushed = false;
            }
        }
    }

    public void allTriggered()
    {
        allOn = true;
        triggerPushed = true;
        defMat = newMat;
    }
}
