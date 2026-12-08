using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ChangeScene : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnTriggerEnter(Collider other)
    {
        StartCoroutine(WaitThree());
    }

    IEnumerator WaitThree()
    {
        yield return new WaitForSeconds(3);
        SceneManager.LoadScene("Level2");
    }
}
