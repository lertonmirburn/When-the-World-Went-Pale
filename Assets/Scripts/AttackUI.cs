using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class AttackUI : MonoBehaviour
{
    public static AttackUI Instance { get; private set; }

    [Header("UI References")]
    public Image attackImage;
    public Image redDamageFlash;
    public Image gunImage;
    [Header("Struggle UI")]
    public GameObject strugglePanel;
    public UnityEngine.UI.Image struggleCircleFill;

    [Header("Attack Effect Settings")]
    public float defaultDuration = 0.45f; // For quick hits (Vermin)
    public float shakeIntensity = 20f;
    public float startScale = 1f;
    public float endScale = 1.25f;

    private RectTransform attackRect;
    private RectTransform gunRect;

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
        if (gunImage == null)
        {
            gunRect = gunImage.GetComponent<RectTransform>();
            originalAnchoredPos = attackRect.anchoredPosition;
            gunImage.enabled = true;
        }
        if (redDamageFlash != null)
        {
            redDamageFlash.enabled = false;
        }
    }

    // Notice we added customDuration here!
    public void TriggerAttack(Sprite monsterAttackSprite, float customDuration = -1f)
    {
        if (attackImage == null || monsterAttackSprite == null) return;

        if (activeAttackRoutine != null)
            StopCoroutine(activeAttackRoutine);

        float durationToUse = (customDuration > 0f) ? customDuration : defaultDuration;
        activeAttackRoutine = StartCoroutine(PlayPointBlankRoutine(monsterAttackSprite, durationToUse));
    }

    private IEnumerator PlayPointBlankRoutine(Sprite spriteToDisplay, float duration)
    {
        if (EnemySpawner.Instance != null)
        {
            EnemySpawner.Instance.StopAllSpawningAndMonsters();
        }

        attackImage.sprite = spriteToDisplay;
        attackImage.enabled = true;

        if (redDamageFlash != null) redDamageFlash.enabled = false;

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float progress = elapsed / duration;

            float currentScale = Mathf.Lerp(startScale, endScale, progress);
            attackRect.localScale = new Vector3(currentScale, currentScale, 1f);

            Vector2 randomShake = Random.insideUnitCircle * shakeIntensity;
            attackRect.anchoredPosition = originalAnchoredPos + randomShake;

            if (redDamageFlash != null && progress > 0.7f)
                redDamageFlash.enabled = true;

            yield return null;
        }

        ResetUIAndResume();
    }

    public void StopAttackEarly()
    {
        if (activeAttackRoutine != null)
        {
            StopCoroutine(activeAttackRoutine);
            activeAttackRoutine = null;
        }

        ResetUIAndResume();
    }

    private void ResetUIAndResume()
    {
        attackImage.enabled = false;
        if (redDamageFlash != null) redDamageFlash.enabled = false;
        attackRect.anchoredPosition = originalAnchoredPos;
        attackRect.localScale = Vector3.one;

        if (EnemySpawner.Instance != null && PlayerScript.Instance != null && PlayerScript.Instance.currentHealth > 0)
        {
            EnemySpawner.Instance.ResumeSpawning();
        }
    }

    public void ShowStruggle()
    {
        if (strugglePanel != null) strugglePanel.SetActive(true);
        if (struggleCircleFill != null) struggleCircleFill.fillAmount = 0f;
        if (gunImage != null) gunImage.enabled = false;
    }

    public void UpdateStruggle(float progress)
    {
        if (struggleCircleFill != null) struggleCircleFill.fillAmount = progress;
    }

    public void HideStruggle()
    {
        if (strugglePanel != null) strugglePanel.SetActive(false);
        if (gunImage != null) gunImage.enabled = true;
    }
}