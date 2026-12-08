using UnityEngine;
using UnityEngine.InputSystem;

public class MiniBlockPush : MonoBehaviour
{
    [SerializeField] Vector3 PlayerInputFromBlocky;
    [SerializeField] Vector3 newPos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {

    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Blocky"))
        {
            //newPos = transform.position;
            PlayerInputFromBlocky = collision.gameObject.GetComponent<BlockyMovement>().playerInput;
            //newPos += PlayerInputFromBlocky;
            //transform.position =  Vector3.MoveTowards(transform.position, new Vector3(newPos.x, 0f, newPos.z), 3 * Time.deltaTime);
            transform.position += PlayerInputFromBlocky;
        }
    }
}
