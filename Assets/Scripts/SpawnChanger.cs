using System.Collections;
using UnityEngine;

public class SpawnChanger : MonoBehaviour
{

    private Renderer renderer;

    public Material newMat;
    public Material defMat;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        renderer = GetComponent<Renderer>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter(Collision collision)
    {
        collision.gameObject.GetComponent<CatchFall>().checkpointReached(transform.position);
        renderer.material = newMat;
        StartCoroutine(ResetMaterial());
    }

    IEnumerator ResetMaterial()
    {
        yield return new WaitForSeconds(1f);
        renderer.material = defMat;
    }
}
