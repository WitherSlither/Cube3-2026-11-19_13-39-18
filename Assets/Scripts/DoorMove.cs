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

    [SerializeField] PureStay pureStay1;
    [SerializeField] PureStay pureStay2;
    [SerializeField] PureStay pureStay3;
    [SerializeField] PureStay pureStay4;
    [SerializeField] PureStay pureStay5;//refernces to the potential blocks the door needs triggered to open



    // Start is called once before the first execution of Update after the MonoBehaviour is created

    // Update is called once per frame
    void Update()
    {
        if (gameObject.name == "Door1")//if this object  is the first door
        {
            if (triggerOne.triggerPushed == true && triggerTwo.triggerPushed == true)//checks if the related triggers are pushed
            {
                if (transform.position.y >= -1)//if the doors y pos if above -1
                { //move down
                    transform.position = Vector3.MoveTowards(transform.position, new Vector3(transform.position.x, transform.position.y - 2, transform.position.z), 1 * Time.deltaTime);

                }
            }
        }
        else if (gameObject.name == "Door2")//if its the second door
        {
            if (stayOne.triggerPushed != false && stayTwo.triggerPushed != false && stayThree.triggerPushed != false && stayFour.triggerPushed != false && stayFive.triggerPushed != false)
            {
                stayOne.allTriggered();
                stayTwo.allTriggered();
                stayThree.allTriggered();
                stayFour.allTriggered();
                stayFive.allTriggered(); //if all related triggers are pushed, set them all to stay pushed
                if (transform.position.y >= -1)
                {//move down
                    transform.position = Vector3.MoveTowards(transform.position, new Vector3(transform.position.x, transform.position.y - 2, transform.position.z), 1 * Time.deltaTime);

                }
            }
        }
        else if (gameObject.name == "Door3")
        {
            if ((pureStay1.triggerPushed && pureStay2.triggerPushed && pureStay3.triggerPushed && pureStay4.triggerPushed) || pureStay5.triggerPushed)
            {
                if (transform.position.y >= -1)
                {//move down
                    transform.position = Vector3.MoveTowards(transform.position, new Vector3(transform.position.x, transform.position.y - 2, transform.position.z), 1 * Time.deltaTime);
                }
            }
            else
            {
                if (transform.position.y <= 1)
                {
                    transform.position = Vector3.MoveTowards(transform.position, new Vector3(transform.position.x, transform.position.y +2, transform.position.z), 1 * Time.deltaTime);
                }
            }
        }
    }
}
