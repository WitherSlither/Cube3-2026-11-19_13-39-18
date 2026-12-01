using UnityEngine;

public class CatchFall : MonoBehaviour
{

    private Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        if (rb.transform.position.y <= -100)
        {
            
            transform.position= new Vector3 (0, 10, 0);
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.rotation = Quaternion.identity;

            var comp = GetComponent<BlockyMovement>();
            if (comp)
                comp.resetCube();
            
        }
    }
}
