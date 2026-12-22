using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.InputSystem;
using System.Linq;
public class Dialouge : MonoBehaviour
{

    public TextMeshProUGUI textComponent;
    public string[] lines;
    public string[] speaker;
    public float speed;

    private InputAction skipButton;
    private InputAction ignoreButton;

    private int index;
    private bool waited = true;

    public AudioClip voice;
    public AudioClip voicePyramid;
    private AudioSource source;
    private float minPitch = 1.0f;
    private float maxPitch = 2.5f;
    private string currentSpeaker;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        skipButton = InputSystem.actions.FindAction("Skip");
        ignoreButton = InputSystem.actions.FindAction("Ignore");
        textComponent.text = string.Empty;
        source = GetComponent<AudioSource>();
        StartDialouge();
    }

    // Update is called once per frame
    void Update()
    {
        if (skipButton.IsPressed())
        {
            if (waited)// if the cooldown has passed then 
            {
                if (textComponent.text == lines[index])//get the next line.
                {
                    waited = false;
                    StartCoroutine(Wait());
                    NextLine();
                    
                }
                else
                {
                    
                    StopAllCoroutines();
                    waited = false;
                    StartCoroutine(Wait());
                    textComponent.text = lines[index];// change the text to currentLines text
                }
                
            }
        }
    }

    void StartDialouge()
    {
        index = 0;
        currentSpeaker = speaker[index];
        StartCoroutine(TypeLine());
    }

    IEnumerator TypeLine()
    {
        foreach (char c in lines[index].ToCharArray())
        {
            if (currentSpeaker == "Blocky")//change the pitch depending on the speaker.
            {
                source.pitch = Random.Range(minPitch, maxPitch - 1);
                source.PlayOneShot(voice, 0.3f);
            }
            else if ( currentSpeaker == "Rolly")
            {
                source.pitch = Random.Range(minPitch + 1, maxPitch);
                source.PlayOneShot(voice, 0.3f);
            }
            else
            {
                source.pitch = Random.Range(minPitch, maxPitch - 1);
                source.PlayOneShot(voicePyramid, 0.3f);
            }
                textComponent.text += c;
            yield return new WaitForSeconds(speed);
        }

    }

    IEnumerator Wait()
    {
        yield return new WaitForSeconds(1f);
        waited = true;//waits so the user cant skip right through all the dialogue.
    }

    void NextLine()
    {
        if (index < lines.Length - 1)
        {
            index++;
            currentSpeaker = speaker[index];//update the current Speaker.
            textComponent.text = string.Empty;
            StartCoroutine (TypeLine());//type the next line
        }
        else
        {
            gameObject.SetActive(false); // if theres no more lines set the object activeness to false;
        }
    }

    //the code to actually print out the lines is from BMO Dev youtube tutorial on dialogue boxes.

}
