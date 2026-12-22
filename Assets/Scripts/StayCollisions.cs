using UnityEngine;

public class StayCollisions : MonoBehaviour
{

    private Renderer renderer;
    private AudioSource source;
    public AudioClip woom;
    public bool triggerPushed = false;
    private bool played = false;

    private bool allOn = false; //this is use to keep them all on if all are triggered at same time

    public Material newMat;
    public Material defMat;
    private float minPitch = 1.0f;
    private float maxPitch = 3.0f;
    [SerializeField] GameObject SpeechBox;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        source = GetComponent<AudioSource>();
        renderer = GetComponent<Renderer>();
    }

    // Update is called once per frame

    private void OnCollisionEnter(Collision collision)
    {
        float currentPitch = Random.Range(minPitch, maxPitch);
        source.pitch = currentPitch;
        source.PlayOneShot(woom, 1.0f); //plays sound for triggers
        if (SpeechBox)//if this stay collision block has a speech box
        {
            if (!played)
            {
                played = true; //activate the speech box.
                SpeechBox.SetActive(true);
                SpeechBox.GetComponent<PartTwoScripts>().StartDialouge();
            }
        }
    }

    private void OnCollisionStay(Collision collision)
    {
        if ((!allOn)) //if allOn isnt true
        {//if a player or mini block collides with it
            if (collision.gameObject.CompareTag("Blocky") || collision.gameObject.CompareTag("Rolly") || collision.gameObject.CompareTag("Jenny") || collision.gameObject.CompareTag("Maja"))
            {
                renderer.material = newMat; //trigger pushed is set to true and change the material 
                triggerPushed = true;
            }
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (!allOn) //if allOn isnt true
        {
            //when the player leaves the collision
            if (collision.gameObject.CompareTag("Blocky") || collision.gameObject.CompareTag("Rolly") || collision.gameObject.CompareTag("Jenny") || collision.gameObject.CompareTag("Maja"))
            {
                renderer.material = defMat;//reset material and set trigger Pushed to false
                triggerPushed = false;
            }
        }
    }

    public void allTriggered()
    {
        allOn = true;//sets all on to true, changes default mat and sets triggerpushed to true
        triggerPushed = true;
        defMat = newMat;
    }
}
