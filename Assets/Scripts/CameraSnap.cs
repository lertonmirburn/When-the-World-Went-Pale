using UnityEngine;

public class CameraSnap : MonoBehaviour
{
    public static CameraSnap Instance { get; private set; }
    public Transform player;
    private float snapSpeed = 50f;

    // The four distinct viewing angles on the Y axis
    private readonly float angleCenter = 0f;
    private readonly float angleRight = 30f;
    private readonly float angleBeside = -120f; 
    private readonly float angleLeft = -30f;

    private float targetYRotation;
    private float currentAngle;


    void Start()
    {
        targetYRotation = angleCenter;
        player = GameObject.Find("Player").transform;
    }
    public EnemyLane GetAimedLane()
    {
        if (currentAngle == angleCenter) return EnemyLane.Center;
        if (currentAngle == angleLeft) return EnemyLane.Left;
        if (currentAngle == angleRight) return EnemyLane.Right;
        if (currentAngle == angleBeside) return EnemyLane.Besides;
        return EnemyLane.Besides;
    }

    void Update()
    {
        if (player == null) return;
        transform.position = player.position;
        HandleInput();
        currentAngle = targetYRotation;
        UpdateRotation();
    }

    void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.W))
            targetYRotation = angleCenter;
        if (Input.GetKeyDown(KeyCode.S))
            targetYRotation = angleBeside;
        if (Input.GetKeyDown(KeyCode.A))
        {
            if (targetYRotation == angleRight)
                targetYRotation = angleCenter;  
            else if (targetYRotation == angleCenter || targetYRotation == angleBeside)
                targetYRotation = angleLeft;  
        }

        if (Input.GetKeyDown(KeyCode.D))
        {
            if (targetYRotation == angleLeft)
                targetYRotation = angleCenter;  
            else if (targetYRotation == angleCenter || targetYRotation == angleBeside)
                targetYRotation = angleRight;   
        }

    }


    void UpdateRotation()
    {
        // Define the target rotation based on input
        Quaternion targetRotation = Quaternion.Euler(0f, targetYRotation, 0f);

        // Interpolate current rotation to target rotation
        transform.localRotation = Quaternion.Slerp(transform.localRotation, targetRotation, Time.deltaTime * snapSpeed);
    }
    public float getCurrentAngle()
    {
        return currentAngle;
    }
}