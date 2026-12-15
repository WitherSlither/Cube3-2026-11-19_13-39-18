using UnityEngine;
using UnityEngine.InputSystem;

public class MiniBlockPush : MonoBehaviour
{
    [SerializeField] Vector3 PlayerInputFromBlocky;
    [SerializeField] Vector3 newPos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Blocky"))//if a mini block is hit by blocky
        {
            //newPos = transform.position;
            PlayerInputFromBlocky = collision.gameObject.GetComponent<BlockyMovement>().playerInput;//get the input from blocky
            //newPos += PlayerInputFromBlocky;
            //transform.position =  Vector3.MoveTowards(transform.position, new Vector3(newPos.x, 0f, newPos.z), 3 * Time.deltaTime);
            transform.position += PlayerInputFromBlocky;//move mini blocky by how much big blocky was meant to move
            //the commented out lines was me trying to get them to slide instead of snap to position, but it didnt work.
        }
    }
}
