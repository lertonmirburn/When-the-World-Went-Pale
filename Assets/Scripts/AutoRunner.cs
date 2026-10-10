using UnityEngine;

public class AutoRunner : MonoBehaviour
{
    [Header("Travel Settings")]
    public float moveSpeed = 3f; // Slow, dreadful walking pace
    public float distanceToBunker = 20f; // Total distance to win

    [Header("Runtime Info")]
    public float distanceTraveled = 0f;
    public bool stop = true;

    void Update()
    {
        if (stop) return;
        if (Input.GetKey(KeyCode.Space))
            return;

        transform.Translate(Vector3.forward * moveSpeed * Time.deltaTime, Space.World);
        distanceTraveled += moveSpeed * Time.deltaTime;

        if (distanceTraveled >= distanceToBunker)
        {
            ReachBunker();
        }

    }

    void ReachBunker()
    {
        stop = true;
        Debug.Log("Reached the safe zone!");
    }
}