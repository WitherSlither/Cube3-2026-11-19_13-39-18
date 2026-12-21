using UnityEngine;

public class Collisions : MonoBehaviour
{

    private Renderer renderer;//reference to the blocks renderer
    [SerializeField] GameObject SpeechBox;
    public bool triggerPushed = false;

    private AudioSource source;
    public AudioClip woom; //audioclip for when it collides witha player.

    public Material newMat; //two materials so it can change.
    public Material defMat;

    private float minPitch = 1.0f;
    private float maxPitch = 3.0f;
    private bool played = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        renderer = GetComponent<Renderer>();
        source = GetComponent<AudioSource>();//references to components
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Blocky") || collision.gameObject.CompareTag("Rolly") || collision.gameObject.CompareTag("Jenny") || collision.gameObject.CompareTag("Maja"))
        { //if this block collides with any of the players
            float currentPitch = Random.Range(minPitch, maxPitch);
            source.pitch = currentPitch;
            source.PlayOneShot(woom, 1.0f); //play the audio, change its material, and set its triggerpushed to true;
            renderer.material = newMat;
            triggerPushed = true;
            if (SpeechBox)
            {
                if (!played)
                {
                    played = true;
                    SpeechBox.SetActive(true);
                    SpeechBox.GetComponent<PartTwoScripts>().StartDialouge();
                }
            }
        }
        
    }
}
