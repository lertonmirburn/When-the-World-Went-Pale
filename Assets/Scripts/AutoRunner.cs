using UnityEngine;

public class AutoRunner : MonoBehaviour
{
    [Header("Travel Settings")]
    public float moveSpeed = 3f;
    public float distanceToBunker = 20f;
    public float currentSpeed;

    [Header("Runtime Info")]
    public float distanceTraveled = 0f;
    public bool stop = true;

    void Update()
    {
        if (stop)
        {
            currentSpeed = 0f;
            return;
        }

        if (Input.GetKey(KeyCode.Space))
            currentSpeed = 0f;
        else
            currentSpeed = moveSpeed;

        transform.Translate(Vector3.forward * currentSpeed * Time.deltaTime, Space.World);
        distanceTraveled += currentSpeed * Time.deltaTime;

        if (distanceTraveled >= distanceToBunker)
        {
            ReachBunker();
        }

    }

    void ReachBunker()
    {
        stop = true;
        currentSpeed = 0f;
        Debug.Log("Reached the safe zone!");
    }
}