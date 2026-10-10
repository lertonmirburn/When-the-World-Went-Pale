using UnityEngine;

public class CameraSnap : MonoBehaviour
{
    public Transform player;
    private float snapSpeed = 50f;

    // The four distinct viewing angles on the Y axis
    private readonly float angleCenter = 0f;
    private readonly float angleRight = 30f;
    private readonly float angleBeside = 120f; // Looking back/beside
    private readonly float angleLeft = -30f;

    private float targetYRotation;

    void Start()
    {
        targetYRotation = angleCenter; // Start looking forward
    }

    void Update()
    {
        transform.position = player.position;
        HandleInput();
        UpdateRotation();
    }

    void HandleInput()
    {
        // Standard WASD bindings for intuitive view snapping
        if (Input.GetKeyDown(KeyCode.W))
            targetYRotation = angleCenter;

        if (Input.GetKeyDown(KeyCode.A))
            targetYRotation = angleLeft;

        if (Input.GetKeyDown(KeyCode.D))
            targetYRotation = angleRight;

        if (Input.GetKeyDown(KeyCode.S))
            targetYRotation = angleBeside;
            
    }

    void UpdateRotation()
    {
        // Define the target rotation based on input
        Quaternion targetRotation = Quaternion.Euler(0f, targetYRotation, 0f);

        // Interpolate current rotation to target rotation
        transform.localRotation = Quaternion.Slerp(transform.localRotation, targetRotation, Time.deltaTime * snapSpeed);
    }
}