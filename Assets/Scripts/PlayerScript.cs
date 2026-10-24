using TMPro;
using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    public static PlayerScript Instance { get; private set; }

    [Header("Travel Settings")]
    public float moveSpeed = 3f;
    public float runSpeed = 5f;
    public float distanceToBunker = 20f;
    public float currentSpeed;

    [Header("Runtime Info")]
    public float distanceTraveled = 0f;
    public bool stop = true;
    public bool isStruggling = false;
    [Header("Health Settings")]
    public int maxHealth = 3;
    public int currentHealth;
    [Header("UI")]
    public TMP_Text distanceText;
    public RectTransform gunTransform;
    public GunController gc;
    private Vector2 gunDefaultPos;
    private float bobTimer = 0f;
    private float currentBobDelay = 0f; 
    private bool wasReloading = false;
    public float postReloadBobDelay = 1f;
    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(this);
    }
    void Start()
    {
        currentHealth = maxHealth;
        UIManager.Instance?.UpdateHealth(currentHealth, maxHealth);

        if (gunTransform != null)
        {
            gunDefaultPos = gunTransform.anchoredPosition;
        }
    }
    void Update()
    {
        bool isRunning = currentSpeed == runSpeed;
        // -------------------------- WEAPON BOB LOGIC --------------------------
        if (gunTransform != null)
        {
            bool isReloading = (gc != null && gc.isReloading);
            if (wasReloading && !isReloading)
            {
                currentBobDelay = postReloadBobDelay;
            }
            wasReloading = isReloading;
            if (currentBobDelay > 0f)
            {
                currentBobDelay -= Time.deltaTime;
            }

            if (currentSpeed > 0f && !stop && !isStruggling && !isReloading && currentBobDelay <= 0f)
            {
                float bobSpeed = isRunning ? 3f : 1f;
                float multiplier = isRunning ? 1.5f : 1f;

                bobTimer += Time.deltaTime * bobSpeed;
                if (bobTimer > Mathf.PI * 2f)
                {
                    bobTimer -= Mathf.PI * 2f;
                }
                float newX = gunDefaultPos.x - (Mathf.Cos(bobTimer) * 5f * multiplier);
                float newY = gunDefaultPos.y - (Mathf.Sin(bobTimer * 2f) * 5f * multiplier);

                Vector3 targetPos = new Vector2(newX, newY);

                gunTransform.anchoredPosition = Vector2.Lerp(gunTransform.anchoredPosition, targetPos, Time.deltaTime * 10f);
            }
            else
            {
                bobTimer = 0f;
                gunTransform.anchoredPosition = Vector2.Lerp(gunTransform.anchoredPosition, gunDefaultPos, Time.deltaTime * 10f);
            }
        }

        // -------------------------- MOVEMENT LOGIC --------------------------
        if (stop)
        {
            currentSpeed = 0f;
            return;
        }

        if (Input.GetKey(KeyCode.Space))
            currentSpeed = 0f;
        else if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
        {
            currentSpeed = runSpeed;
        }
        else
            currentSpeed = moveSpeed;

        bool isMoving = currentSpeed > 0f;
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.SetPlayerWalking(isMoving, isRunning);
        }

        transform.Translate(Vector3.forward * currentSpeed * Time.deltaTime, Space.World);
        distanceTraveled += currentSpeed * Time.deltaTime;

        if (distanceText != null)
        {
            distanceText.text = distanceTraveled.ToString("F0") + "/ " + distanceToBunker.ToString("F0") + "miles";
        }
        if (distanceTraveled >= distanceToBunker)
        {
            ReachBunker();
        }
    }
    public void TakeDamage(int amount, string attacker)
    {
        currentHealth -= amount;
        Debug.Log($"Player took damage! Health: {currentHealth}/{maxHealth}");
        UIManager.Instance?.UpdateHealth(currentHealth, maxHealth);
        if (currentHealth <= 0)
        {
            Die(attacker);
        }
    }

    private void Die(string killer)
    {
        stop = true;
        currentSpeed = 0f;
        Debug.Log("GAME OVER! You ran out of health.");
        GameManager.Instance.TriggerLose(killer);

    }

    void ReachBunker()
    {
        stop = true;
        if (CompanionManager.Instance.UninvitedReachesBunker())
        {
            GameManager.Instance.TriggerLose("Uninvited");
        }
        currentSpeed = 0f;
        Debug.Log("Reached the safe zone!");
        if (GameManager.Instance != null)
        {
            GameManager.Instance.TriggerWin();
        }
    }
}