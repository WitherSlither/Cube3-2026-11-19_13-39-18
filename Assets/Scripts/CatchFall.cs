using Unity.VisualScripting;
using UnityEditor.Playables;
using UnityEngine;
using UnityEngine.Rendering;

public class CatchFall : MonoBehaviour
{

    private Rigidbody rb;
    public Vector3 checkPoint;//this is going to store the pos of the checkpoint block when we walk on it

    Transform movePoint;//stores blockys movepoint

    private AudioSource source; //reference to audiosource and the fall sound clip
    public AudioClip fall;

    private bool played = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        checkPoint = transform.position;//this sets the current checkpoint to the this gameobjects position

        var bm = gameObject.GetComponent<BlockyMovement>();
        if (bm!= null ) //checks if THIS object has a component called blockymovement
            movePoint = bm.movePoint; //and if it does it sets movepoint to blocky's movepoint

        if (gameObject.CompareTag("Jenny") || gameObject.CompareTag("Maja"))
        {
            checkPoint.y = transform.position.y + 20; //if this object is either Jenny or Maja, set their checkpoint spawn higher than normal.
        }

        source = GetComponent<AudioSource>(); //get the audiosource component
        if (gameObject.CompareTag("Jenny") || gameObject.CompareTag("Maja") || gameObject.name == "MiniBlocky(Clone)")
        {
            source.pitch = 2f;//if we are Jenny or Maja make the sounds pitch higher.
            
        }

    }

    // Update is called once per frame
    void Update()
    {

        if (rb.transform.position.y < -10 || rb.transform.position.y >= 20)//only play if we are below -10 or above 20
        {
            if (!played)//means it will only play once when falling
            {
                played = true;
                source.PlayOneShot(fall, 1.0f); //plays the sound
                
            }
        }
        if (rb.transform.position.y <10 && rb.transform.position.y > -5)
        {
            source.Stop();//when we get close to the ground again stop screaming
        }
        
        if (rb.transform.position.y <= -100)
        {
            transform.position = checkPoint;//if we go below -100 set the objects position to checkpoint
            
            if(movePoint != null)
            {
                movePoint.position = checkPoint;//if this game object has a movepoint then set it to checkpoint too.
            }
            
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero; //kill all velocity so we dont constantly accelrate and smash into the ground
            var bm = gameObject.GetComponent<BlockyMovement>();
            if (bm != null)
            {
                
                rb.rotation = Quaternion.identity; //if the gameobject has a blocky movement component then also kill its rotation
            }
            played = false;
            
        }
    }

    public void checkpointReached(Vector3 pos)
    {
        checkPoint = new Vector3(pos.x, pos.y + 20, pos.z);//updates checkpoints position when we walk over a checkpoint block
    }
}
