using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.InputSystem;
public class PartTwoScripts : MonoBehaviour
{
    public TextMeshProUGUI textComponent;
    public string[] lines;
    public float speed;

    private InputAction skipButton;

    private int index;
    private bool waited = true;
    private bool played = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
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

    private void OnCollisionEnter(Collision collision)
    {
        if (played == false)
        {
            played = true;
            StartDialouge();
            
        }
    }
    public void StartDialouge()
    {
        index = 0;
        StartCoroutine(TypeLine());
    }

    IEnumerator TypeLine()
    {
        foreach (char c in lines[index].ToCharArray())
        {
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
            textComponent.text = string.Empty;
            StartCoroutine(TypeLine());
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
}
