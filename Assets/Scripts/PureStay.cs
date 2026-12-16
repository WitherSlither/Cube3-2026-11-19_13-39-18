using UnityEngine;

public class PureStay : MonoBehaviour
{

    private Renderer renderer;
    private AudioSource source;
    public AudioClip woom;
    public bool triggerPushed = false;

    public Material newMat;
    public Material defMat;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        source = GetComponent<AudioSource>();
        renderer = GetComponent<Renderer>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Blocky") || collision.gameObject.CompareTag("Rolly") || collision.gameObject.CompareTag("Jenny") || collision.gameObject.CompareTag("Maja"))
        {
            source.PlayOneShot(woom, 1.0f); //plays sound for triggers
            renderer.material = newMat; //trigger pushed is set to true and change the material 
            triggerPushed = true;
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Blocky") || collision.gameObject.CompareTag("Rolly") || collision.gameObject.CompareTag("Jenny") || collision.gameObject.CompareTag("Maja"))
        {
            renderer.material = defMat;//reset material and set trigger Pushed to false
            triggerPushed = false;
        }
    }
}
