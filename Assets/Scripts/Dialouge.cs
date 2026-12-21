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
            if (waited)
            {
                if (textComponent.text == lines[index])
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
                    textComponent.text = lines[index];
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
            if (currentSpeaker == "Blocky")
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
        waited = true;
    }

    void NextLine()
    {
        if (index < lines.Length - 1)
        {
            index++;
            currentSpeaker = speaker[index];
            textComponent.text = string.Empty;
            StartCoroutine (TypeLine());
        }
        else
        {
            gameObject.SetActive(false);
        }
    }

}
