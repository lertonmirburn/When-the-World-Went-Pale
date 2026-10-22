using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PointBlankUI : MonoBehaviour
{
    public static PointBlankUI Instance { get; private set; }

    [Header("UI References")]
    public Image attackImage;       // The MonsterAttackImage on your Canvas
    public Image redDamageFlash;    // Optional: full-screen red Image for hit feedback

    [Header("Attack Effect Settings")]
    public float attackDuration = 0.45f;
    public float shakeIntensity = 25f; // How violently the PNG shakes on screen
    public float startScale = 0.7f;    // Starts slightly smaller...
    public float endScale = 1.25f;     // ...and lunges right into your face!

    private RectTransform attackRect;
    private Vector2 originalAnchoredPos;
    private Coroutine activeAttackRoutine;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(this);

        if (attackImage != null)
        {
            attackRect = attackImage.GetComponent<RectTransform>();
            originalAnchoredPos = attackRect.anchoredPosition;
            attackImage.enabled = false;
        }

        if (redDamageFlash != null)
        {
            redDamageFlash.enabled = false;
        }
    }

    // Monsters call this right before Destroy(gameObject)!
    public void TriggerAttack(Sprite monsterAttackSprite)
    {
        if (attackImage == null || monsterAttackSprite == null) return;

        // If two monsters hit you at almost the same time, restart the visual cleanly
        if (activeAttackRoutine != null)
            StopCoroutine(activeAttackRoutine);

        activeAttackRoutine = StartCoroutine(PlayPointBlankRoutine(monsterAttackSprite));
    }

    private IEnumerator PlayPointBlankRoutine(Sprite spriteToDisplay)
    {
        // 1. Stop spawner and wipe active street monsters immediately
        if (EnemySpawner.Instance != null)
        {
            EnemySpawner.Instance.StopAllSpawningAndMonsters();
        }

        attackImage.sprite = spriteToDisplay;
        attackImage.enabled = true;

        if (redDamageFlash != null)
            redDamageFlash.enabled = true;

        float elapsed = 0f;

        while (elapsed < attackDuration)
        {
            elapsed += Time.deltaTime;
            float progress = elapsed / attackDuration;

            float currentScale = Mathf.Lerp(startScale, endScale, progress);
            attackRect.localScale = new Vector3(currentScale, currentScale, 1f);

            Vector2 randomShake = Random.insideUnitCircle * shakeIntensity;
            attackRect.anchoredPosition = originalAnchoredPos + randomShake;

            if (redDamageFlash != null && progress > 0.4f)
                redDamageFlash.enabled = false;

            yield return null;
        }

        // 2. Hide the attack UI
        attackImage.enabled = false;
        if (redDamageFlash != null) redDamageFlash.enabled = false;
        attackRect.anchoredPosition = originalAnchoredPos;
        attackRect.localScale = Vector3.one;

        // 3. Everything goes back to normal (as long as the player didn't die!)
        if (EnemySpawner.Instance != null && PlayerScript.Instance != null && PlayerScript.Instance.currentHealth > 0)
        {
            EnemySpawner.Instance.ResumeSpawning();
        }
    }
}