using UnityEngine;

public class MovingPlat4 : MonoBehaviour
{
    [SerializeField] GameObject triggerBlock;
    [SerializeField] GameObject triggerBlock2;
    private bool active;
    private bool active2;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.position = new Vector3(0, -10, 0);
    }

    private void FixedUpdate()
    {
        if (!active)
        {
            if (triggerBlock.GetComponent<Collisions>().triggerPushed == true)
            {  
                    transform.position = Vector3.MoveTowards(transform.position, Vector3.zero, 3 * Time.deltaTime);
                    if (transform.position == Vector3.zero)
                    {
                    active = true;
                    }
            }
        }

        if (active)
        {
            if (active2 == false)
            {
                if (triggerBlock2.GetComponent<Collisions>().triggerPushed == true)
                {
                    transform.position = Vector3.MoveTowards(transform.position, new Vector3(0, -5, 0), 3 * Time.deltaTime);
                    if (transform.position == new Vector3(0, -5, 0))
                    {
                        active2 = true;
                    }
                }
            }
        }
    }

}
