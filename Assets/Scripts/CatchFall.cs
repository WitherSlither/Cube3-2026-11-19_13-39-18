using UnityEngine;
using UnityEngine.Rendering;

public class CatchFall : MonoBehaviour
{

    private Rigidbody rb;
    public Vector3 blockySpawn;
    public Vector3 rollySpawn;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        blockySpawn = new Vector3(.5f, 10f, -2.5f);
        rollySpawn = new Vector3(1.5f, 10f, -2.5f);
    }

    // Update is called once per frame
    void Update()
    {
        if (rb.transform.position.y <= -100)
        {
            if (gameObject.name == "Rolly")
            {
                transform.position = rollySpawn;
            }
            else if(gameObject.name == "Blocky")
            {
                
                transform.position = blockySpawn;
                gameObject.GetComponent<BlockyMovement>().movePoint.position = transform.position;
            }
            else
            {
                transform.position = blockySpawn;
            }
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.rotation = Quaternion.identity;
            
        }
    }
}
