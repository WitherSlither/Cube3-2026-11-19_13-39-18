using UnityEngine;

public class DoorMove : MonoBehaviour
{

    [SerializeField] Collisions triggerOne;
    [SerializeField] Collisions triggerTwo;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
     
    }

    // Update is called once per frame
    void Update()
    {
        if (triggerOne.triggerPushed == true && triggerTwo.triggerPushed == true)
        {
            if (transform.position.y >= -1)
            {
                transform.position = Vector3.MoveTowards(transform.position, new Vector3(transform.position.x, transform.position.y - 2, transform.position.z), 1 * Time.deltaTime);

            }
        }
    }
}
