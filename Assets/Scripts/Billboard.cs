using UnityEngine;


public class Billboard : MonoBehaviour
{
    private Camera mainCamera;
    private void Start()
    {
        mainCamera = Camera.main;
    }

    private void LateUpdate()
    {
        Vector3 camForwardVector = new Vector3(mainCamera.transform.forward.x, 0f, mainCamera.transform.forward.z);
        Debug.DrawRay(mainCamera.transform.position, camForwardVector * 50f, Color.red);

        // Vector pointing from this object to the camera
        Vector3 directionToCamera = mainCamera.transform.position - transform.position;

        directionToCamera.y = 0f;
        transform.rotation = Quaternion.LookRotation(-directionToCamera);
    }

}

