using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using static Unity.VisualScripting.Member;
public class PartTwoScripts : MonoBehaviour
{
    public TextMeshProUGUI textComponent;
    public string[] lines;
    public string[] speaker;
    private string currentSpeaker;
    public float speed;

    private float minPitch = 1.0f;
    private float maxPitch = 2.5f;

    private InputAction skipButton;

    private int index;
    private bool waited = true;

    private AudioSource source;
    public AudioClip voice;
    public AudioClip voicePyramid;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        source = GetComponent<AudioSource>();
        skipButton = InputSystem.actions.FindAction("Skip");
        textComponent.text = string.Empty;
        gameObject.SetActive(false);
        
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

    
    public void StartDialouge()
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
            else if (currentSpeaker == "Rolly")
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
            StartCoroutine(TypeLine());
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
}
