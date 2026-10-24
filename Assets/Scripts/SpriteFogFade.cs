using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class SpriteFogFade : MonoBehaviour
{
    [Header("Fog Settings")]
    [Tooltip("Distance where the monster starts becoming visible out of the fog.")]
    public float fogStartDistance = 10f;

    [Tooltip("Distance where the monster is 100% invisible inside the thick fog.")]
    public float fogEndDistance = 80f;

    private SpriteRenderer spriteRenderer;
    private Transform player;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        GameObject playerObj = GameObject.Find("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }

    void Update()
    {
        if (player == null || spriteRenderer == null) return;

        // Calculate the distance between the player and the monster along the Z axis
        float distance = Mathf.Abs(transform.position.z - player.position.z);

        // Mathf.InverseLerp maps the distance to a 0.0 to 1.0 range
        // At fogEndDistance (e.g. 60m), alpha is 0 (invisible).
        // At fogStartDistance (e.g. 45m), alpha is 1 (fully visible).
        float alpha = Mathf.InverseLerp(fogEndDistance, fogStartDistance, distance);

        // Apply the alpha to the sprite's color
        Color color = spriteRenderer.color;
        color.a = alpha;
        spriteRenderer.color = color;
    }
}