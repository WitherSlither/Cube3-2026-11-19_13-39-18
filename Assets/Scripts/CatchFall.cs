using UnityEngine;
using UnityEngine.Rendering;

public class CatchFall : MonoBehaviour
{

    private Rigidbody rb;
    public Vector3 checkPoint;

    Transform movePoint;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        checkPoint = transform.position;

        var bm = gameObject.GetComponent<BlockyMovement>();
        if (bm!= null )
            movePoint = bm.movePoint;

        if (gameObject.CompareTag("Jenny") || gameObject.CompareTag("Maja"))
        {
            checkPoint.y = transform.position.y + 20;
        }


    }

    // Update is called once per frame
    void Update()
    {
        if (rb.transform.position.y <= -100)
        {
            transform.position = checkPoint;
            
            if(movePoint != null)
            {
                movePoint.position = checkPoint;
            }
            
            rb.linearVelocity = Vector3.zero;
            
            var bm = gameObject.GetComponent<BlockyMovement>();
            if (bm != null)
            {
                rb.angularVelocity = Vector3.zero;
                rb.rotation = Quaternion.identity;
            }
            
        }
    }

    public void checkpointReached(Vector3 pos)
    {
        checkPoint = new Vector3(pos.x, pos.y + 20, pos.z);
    }
}
