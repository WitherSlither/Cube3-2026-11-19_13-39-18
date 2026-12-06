using UnityEngine;

public class Collisions : MonoBehaviour
{

    private Renderer renderer;

    private int triggersPushed;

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

    int GetTriggersPushed()
    {
        return triggersPushed;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Blocky") || collision.gameObject.CompareTag("Rolly"))
        {
            renderer.material = newMat;
            triggersPushed++;
        }
        
    }
}
