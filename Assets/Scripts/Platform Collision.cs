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
            movePoint.parent = platform;//when an object collides with the collision box of the platform. make the platform it's parent.
        }
        else if  (other.gameObject.CompareTag("Rolly"))
        {
            GameObject.Find("SphereEmpty").transform.parent = platform;
            GameObject.Find("SphereEmpty").transform.localScale = new Vector3(.6f,.6f,.6f);
        }
        else if (other.gameObject.CompareTag("Jenny"))
        {
            GameObject.Find("MiniRollyJenny 1(Clone)").transform.parent = platform;
            GameObject.Find("MiniRollyJenny 1(Clone)").transform.localScale = new Vector3(0.25f, 0.25f, 0.25f);
        }
        else if (other.gameObject.CompareTag("Maja"))
        {
            GameObject.Find("MiniRollyMaja(Clone)").transform.parent = platform;
            GameObject.Find("MiniRollyMaja(Clone)").transform.localScale= new Vector3(0.25f, 0.25f, 0.25f);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Blocky"))
        {
            GameObject.Find("CubeEmpty").transform.parent = null;
            movePoint.parent = null;//when the object leaves this collision the parent becomes null
        }
        else if (other.gameObject.CompareTag("Rolly"))
        {
            GameObject.Find("SphereEmpty").transform.parent = null;
            GameObject.Find("SphereEmpty").transform.localScale = new Vector3(0.7f,0.7f,0.7f);
        }
        else if (other.gameObject.CompareTag("Jenny"))
        {
            GameObject.Find("MiniRollyJenny 1(Clone)").transform.parent = null;
            GameObject.Find("MiniRollyJenny 1(Clone)").transform.localScale = new Vector3(0.25f, 0.25f, 0.25f);
        }
        else if (other.gameObject.CompareTag("Maja"))
        {
            GameObject.Find("MiniRollyMaja(Clone)").transform.parent = null;
            GameObject.Find("MiniRollyMaja(Clone)").transform.localScale = new Vector3(0.25f, 0.25f, 0.25f);
        }
    }
}
