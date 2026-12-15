using System.Collections;
using System.Diagnostics.CodeAnalysis;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ChangeScene : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnTriggerEnter(Collider other)
    {
        StartCoroutine(WaitThree());//when this object collides with a player start this coroutine
    }

    IEnumerator WaitThree()
    {
        yield return new WaitForSeconds(3);//wait 3 seconds then load the next scene
        SceneManager.LoadScene("Level2");
    }
}
