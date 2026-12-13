using UnityEngine;

public class DoorMove : MonoBehaviour
{

    [SerializeField] Collisions triggerOne;
    [SerializeField] Collisions triggerTwo;

    [SerializeField] StayCollisions stayOne;
    [SerializeField] StayCollisions stayTwo;
    [SerializeField] StayCollisions stayThree;
    [SerializeField] StayCollisions stayFour;
    [SerializeField] StayCollisions stayFive;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
     
    }

    // Update is called once per frame
    void Update()
    {
        if (gameObject.name == "Door1")
        {
            if (triggerOne.triggerPushed == true && triggerTwo.triggerPushed == true)
            {
                if (transform.position.y >= -1)
                {
                    transform.position = Vector3.MoveTowards(transform.position, new Vector3(transform.position.x, transform.position.y - 2, transform.position.z), 1 * Time.deltaTime);

                }
            }
        }
        else if (gameObject.name == "Door2")
        {
            if (stayOne.triggerPushed != false && stayTwo.triggerPushed != false && stayThree.triggerPushed != false && stayFour.triggerPushed != false && stayFive.triggerPushed != false)
            {
                stayOne.allTriggered();
                stayTwo.allTriggered();
                stayThree.allTriggered();
                stayFour.allTriggered();
                stayFive.allTriggered();
                if (transform.position.y >= -1)
                {
                    transform.position = Vector3.MoveTowards(transform.position, new Vector3(transform.position.x, transform.position.y - 2, transform.position.z), 1 * Time.deltaTime);

                }
            }
        }
    }
}
