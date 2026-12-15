using UnityEngine;

public class Collisions : MonoBehaviour
{

    private Renderer renderer;

    public bool triggerPushed = false;

    private AudioSource source;
    public AudioClip woom;

    public Material newMat;
    public Material defMat;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        renderer = GetComponent<Renderer>();
        source = GetComponent<AudioSource>();
    }

    // Update is called once per frame

    bool GetTriggersPushed()
    {
        return triggerPushed;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Blocky") || collision.gameObject.CompareTag("Rolly") || collision.gameObject.CompareTag("Jenny") || collision.gameObject.CompareTag("Maja"))
        {
            source.PlayOneShot(woom, 1.0f);
            renderer.material = newMat;
            triggerPushed = true;
        }
        
    }
}
