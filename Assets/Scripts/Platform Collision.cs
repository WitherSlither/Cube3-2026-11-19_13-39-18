using UnityEngine;

public class PlatformCollision : MonoBehaviour
{
    [SerializeField] Transform platform;
    [SerializeField] Transform movePoint;


    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Blocky"))
        {
            GameObject.Find("CubeEmpty").transform.parent = platform;
            movePoint.parent = platform;
        }
        else if  (other.gameObject.CompareTag("Rolly"))
        {
            GameObject.Find("SphereEmpty").transform.parent = platform;
        }
        else if (other.gameObject.CompareTag("Jenny"))
        {
            GameObject.Find("MiniRollyJenny 1(Clone)").transform.parent = platform;
        }
        else if (other.gameObject.CompareTag("Maja"))
        {
            GameObject.Find("MiniRollyMaja(Clone)").transform.parent = platform;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Blocky"))
        {
            GameObject.Find("CubeEmpty").transform.parent = null;
            movePoint.parent = null;
        }
        else if (other.gameObject.CompareTag("Rolly"))
        {
            GameObject.Find("SphereEmpty").transform.parent = null;
        }
        else if (other.gameObject.CompareTag("Jenny"))
        {
            GameObject.Find("MiniRollyJenny 1(Clone)").transform.parent = null;
        }
        else if (other.gameObject.CompareTag("Maja"))
        {
            GameObject.Find("MiniRollyMaja(Clone)").transform.parent = null;
        }
    }
}
