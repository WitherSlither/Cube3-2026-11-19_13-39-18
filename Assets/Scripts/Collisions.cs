using UnityEngine;

public class Collisions : MonoBehaviour
{

    private Renderer renderer;

    public bool triggerPushed = false;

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

    bool GetTriggersPushed()
    {
        return triggerPushed;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Blocky") || collision.gameObject.CompareTag("Rolly") || collision.gameObject.CompareTag("Jenny") || collision.gameObject.CompareTag("Maja"))
        {
            renderer.material = newMat;
            triggerPushed = true;
        }
        
    }
}
