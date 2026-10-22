using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    public static PlayerScript Instance { get; private set; }

    [Header("Travel Settings")]
    public float moveSpeed = 3f;
    public float distanceToBunker = 20f;
    public float currentSpeed;

    [Header("Runtime Info")]
    public float distanceTraveled = 0f;
    public bool stop = true;
    [Header("Health Settings")]
    public int maxHealth = 3;
    public int currentHealth;
    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(this);
    }
    void Start()
    {
        currentHealth = maxHealth; 
    }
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

        SoundManager.Instance.SetPlayerWalking(currentSpeed > 0f);

        transform.Translate(Vector3.forward * currentSpeed * Time.deltaTime, Space.World);
        distanceTraveled += currentSpeed * Time.deltaTime;

        if (distanceTraveled >= distanceToBunker)
        {
            ReachBunker();
        }

    }
    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        Debug.Log($"Player took damage! Health: {currentHealth}/{maxHealth}");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        stop = true;
        currentSpeed = 0f;
        Debug.Log("GAME OVER! You ran out of health.");
    }
    void ReachBunker()
    {
        stop = true;
        currentSpeed = 0f;
        Debug.Log("Reached the safe zone!");
    }
}