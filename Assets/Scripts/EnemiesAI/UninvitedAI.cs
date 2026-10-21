using UnityEngine;

public class UninvitedAI : NpcAI
{
    [Header("Uninvited Anomaly Settings")]
    public Sprite normalSprite;
    public Sprite anomalySprite;
    public float minAnomalyInterval = 5f;
    public float maxAnomalyInterval = 12f;
    [Tooltip("How briefly the anomaly appears (in seconds)")]
    public float anomalyDuration = 1.2f;

    public override bool IsUninvited => true;

    private float anomalyTimer;
    private bool showingAnomaly = false;

    protected override void Start()
    {
        base.Start();
        if (spriteRenderer != null && normalSprite != null)
            spriteRenderer.sprite = normalSprite;

        ResetAnomalyTimer();
    }

    protected override void Update()
    {
        base.Update(); // Runs the normal NPC noise logic
        HandleAnomaly();
    }

    private void HandleAnomaly()
    {
        anomalyTimer -= Time.deltaTime;

        if (!showingAnomaly && anomalyTimer <= 0f)
        {
            // Trigger brief anomaly
            showingAnomaly = true;
            anomalyTimer = anomalyDuration;

            if (spriteRenderer != null && anomalySprite != null)
                spriteRenderer.sprite = anomalySprite;
        }
        else if (showingAnomaly && anomalyTimer <= 0f)
        {
            // Revert to normal human appearance
            showingAnomaly = false;
            if (spriteRenderer != null && normalSprite != null)
                spriteRenderer.sprite = normalSprite;

            ResetAnomalyTimer();
        }
    }

    private void ResetAnomalyTimer()
    {
        anomalyTimer = Random.Range(minAnomalyInterval, maxAnomalyInterval);
    }

    public override void OnShot()
    {
        Debug.Log("You eliminated the Uninvited!");
        EnemySpawner.Instance.RemoveFollower(this);
        Destroy(gameObject);
    }
}