using System.Collections;
using UnityEngine;

public class SpawnChanger : MonoBehaviour
{
    private AudioSource source;
    private Renderer renderer;

    public Material newMat;
    public Material defMat;
    public AudioClip checkPointSound;
    private float minPitch = 1.0f;
    private float maxPitch = 3.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        renderer = GetComponent<Renderer>();
        source = GetComponent<AudioSource>();
    }

    // Update is called once per frame


    private void OnCollisionEnter(Collision collision)
    {
        float currentPitch = Random.Range(minPitch, maxPitch);
        source.pitch = currentPitch;
        source.PlayOneShot(checkPointSound, .5f);//play the checkpoint sound
        collision.gameObject.GetComponent<CatchFall>().checkpointReached(transform.position); //change spawnpoint to the position of this game object
        renderer.material = newMat; //change material
        StartCoroutine(ResetMaterial());
    }

    IEnumerator ResetMaterial()
    {
        yield return new WaitForSeconds(1f);
        renderer.material = defMat; //wait one second then change back.
    }
}
