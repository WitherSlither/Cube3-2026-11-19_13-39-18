using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraMovement : MonoBehaviour
{

    private Camera cam;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        cam = GetComponent<Camera>();
        SetupCamera();
        
    }

    void SetupCamera()
    {
        if (gameObject.name == "bCam")
        {
            cam.rect = new Rect(0, 0, 0.5f, 1);
        }
        else
        {

            {
                cam.rect = new Rect(0.5f, 0, 0.5f, 1);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
