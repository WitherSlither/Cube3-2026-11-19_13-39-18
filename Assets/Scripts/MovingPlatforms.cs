using System.Collections;
using UnityEditor;
using UnityEngine;

public class MovingPlatforms : MonoBehaviour
    //Script from maxodidilly moving platforms on Youtube ;>
{

    [SerializeField] private Transform pointB;
    [SerializeField] private Transform pointA;
    [SerializeField] private GameObject platform;
    [SerializeField] private GameObject stayBlockOne;
    [SerializeField] private GameObject stayBlockTwo;
    private int delay = 3;
    private Vector3 targetPos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        platform.transform.position = pointA.position;
        targetPos = pointB.position;
        StartCoroutine(MovePlatform());
    }

    // Update is called once per frame
    IEnumerator MovePlatform()
    { 
        while (true)
        {
            if (stayBlockOne == null && stayBlockTwo == null)
            {
                while ((targetPos - platform.transform.position).sqrMagnitude > 0.01f)
                {
                    platform.transform.position = Vector3.MoveTowards(platform.transform.position, targetPos, 1 * Time.deltaTime);
                    yield return null;
                }
                if (targetPos == pointA.position)
                {
                    targetPos = pointB.position;
                }
                else
                {
                    targetPos = pointA.position;
                }
                yield return new WaitForSeconds(delay);
            }
            else
            {
                var temp1 = stayBlockOne.GetComponent<PureStay>().triggerPushed;
                var temp2 = stayBlockTwo.GetComponent<PureStay>().triggerPushed;
                if (temp1 == true || temp2 == true)
                {
                    while ((targetPos - platform.transform.position).sqrMagnitude > 0.01f)
                    {
                        platform.transform.position = Vector3.MoveTowards(platform.transform.position, targetPos, 1 * Time.deltaTime);
                        yield return null;
                    }
                    if (targetPos == pointA.position)
                    {
                        targetPos = pointB.position;
                    }
                    else
                    {
                        targetPos = pointA.position;
                    }
                    yield return new WaitForSeconds(delay);
                }
                else
                {
                    targetPos = pointA.position + pointB.position;
                    platform.transform.position = Vector3.MoveTowards(platform.transform.position, targetPos, 1 * Time.deltaTime);
                    yield return null;
                }
            }
        }
    }

}


