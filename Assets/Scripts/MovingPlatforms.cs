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
    [SerializeField] private Transform defaultPos;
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
            if ((stayBlockOne == null && stayBlockTwo == null) || stayBlockOne.GetComponent<PureStay>().triggerPushed == true || stayBlockTwo.GetComponent<PureStay>().triggerPushed == true)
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
                targetPos = defaultPos.position;
                platform.transform.position = Vector3.MoveTowards(platform.transform.position, targetPos, 1 * Time.deltaTime);
                yield return new WaitForSeconds(delay);
            }
           
        }
    }

}


