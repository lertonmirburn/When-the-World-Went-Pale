using UnityEngine;

public interface IShootable { void OnShot(); }
public interface IHearNoise { void OnNoiseDetected(Vector3 noiseLocation); }

public enum EnemyLane
{
    Left,
    Center,
    Right,
    Besides
}

public abstract class BaseEnemy : MonoBehaviour
{
    [HideInInspector] public bool isAttacking = false;

    public EnemyLane CurrentLane { get; private set; }
    protected AudioSource enemyAudio;
    protected Transform player;

    public void SetLane(EnemyLane lane)
    {
        CurrentLane = lane;
    }

    protected virtual void Awake()
    {
        enemyAudio = GetComponent<AudioSource>();
        if (enemyAudio == null)
        {
            enemyAudio = gameObject.AddComponent<AudioSource>();
        }
        enemyAudio.playOnAwake = false;
        enemyAudio.spatialBlend = 1f;
        enemyAudio.minDistance = 5f;
        enemyAudio.maxDistance = 70f;
    }

    virtual protected void Start()
    {
        player = GameObject.Find("Player").transform;
    }

    protected abstract void ExecutePlayerInteraction();

    // ---------------------------STRUGGLE MECHANIC---------------------------

    protected void TriggerStruggleAttack(Sprite attackSprite, AudioClip attackSound, int requiredPresses, float timeLimit, int failDamage = 2, bool hide3DSprite = true)
    {
        if (isAttacking) return;
        isAttacking = true;

        if (PlayerScript.Instance != null)
        {
            PlayerScript.Instance.isStruggling = true;
            PlayerScript.Instance.stop = true; 
        }

        if (hide3DSprite)
        {
            SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>();
            if (sr != null) sr.enabled = false;
        }

        StopLoopingSound();

        if (EnemySpawner.Instance != null)
            EnemySpawner.Instance.RemoveFromLane(CurrentLane, this);

        // Uses the +0.1f safety buffer so the UI doesn't hide too early!
        if (AttackUI.Instance != null && attackSprite != null)
            AttackUI.Instance.TriggerAttack(attackSprite, timeLimit + 0.1f);

        if (SoundManager.Instance != null && attackSound != null)
            SoundManager.Instance.PlayAttackLoop(attackSound);
                if (SoundManager.Instance != null)
            SoundManager.Instance.PlayPlayerStruggle();
        StartCoroutine(StruggleRoutine(requiredPresses, timeLimit, failDamage));
    }

    private System.Collections.IEnumerator StruggleRoutine(int requiredPresses, float timeLimit, int failDamage)
    {
        float timer = timeLimit;
        int currentPresses = 0;
        if (AttackUI.Instance != null)
            AttackUI.Instance.ShowStruggle();

        while (timer > 0)
        {
            timer -= Time.deltaTime;

            if (Input.GetKeyDown(KeyCode.F))
            {
                currentPresses++;
                Debug.Log($"F Pressed! ({currentPresses}/{requiredPresses})");

                if (AttackUI.Instance != null)
                {
                    float progress = (float)currentPresses / requiredPresses;
                    AttackUI.Instance.UpdateStruggle(progress);
                }

                if (currentPresses >= requiredPresses)
                {
                    EndStruggle(true, failDamage);
                    yield break;
                }
            }
            yield return null;
        }

        EndStruggle(false, failDamage);
    }
    [Header("UI Info")]
    public string enemyName = "Unknown Entity";
    private void EndStruggle(bool playerWon, int failDamage)
    {
        isAttacking = false;

        if (PlayerScript.Instance != null)
        {
            PlayerScript.Instance.isStruggling = false;
            PlayerScript.Instance.stop = false; // (Unfreeze movement)
        }

        if (AttackUI.Instance != null)
            AttackUI.Instance.HideStruggle();
        if (SoundManager.Instance != null)
            SoundManager.Instance.StopAttackLoop();
        if (SoundManager.Instance != null)
            SoundManager.Instance.StopPlayerStruggle();
        
        // Deal damage 1st
        if (playerWon)
        {
            Debug.Log($"{gameObject.name} struggle WON! -1 health.");
            if (PlayerScript.Instance != null)
            {
                PlayerScript.Instance.TakeDamage(1, enemyName);
            }
        }
        else
        {
            Debug.Log($"{gameObject.name} struggle LOST! Took {failDamage} damage.");
            if (PlayerScript.Instance != null)
            {
                PlayerScript.Instance.TakeDamage(failDamage, enemyName);
            }
        }

        // Stop the UI 2nd
        if (AttackUI.Instance != null)
            AttackUI.Instance.StopAttackEarly();

        Destroy(gameObject);
    }

    public void PlayLoopingSound(AudioClip clip, float volume = 1f)
    {
        if (enemyAudio == null || clip == null) return;
        enemyAudio.clip = clip;
        enemyAudio.volume = volume;
        enemyAudio.loop = true;
        if (!enemyAudio.isPlaying) enemyAudio.Play();
    }

    public void StopLoopingSound()
    {
        if (enemyAudio != null) enemyAudio.Stop();
    }

    public void PlayMonsterOneShot(AudioClip clip)
    {
        if (enemyAudio != null && clip != null)
            enemyAudio.PlayOneShot(clip,1.5f);
    }

    public virtual void StopWorking()
    {
        if (isAttacking) return;

        StopAllCoroutines();

        if (enemyAudio != null)
        {
            enemyAudio.Stop();
        }

        Destroy(gameObject);
    }
}

//The Frightened
//A frightened creature that charges at sounds.

//The Vermin
//Weak individually, dangerous as a pack.

//The Homesick
//A lost giant whose behavior makes movement dangerous.

//The Watcher
//Kills when you stop watching it.

//The Uninvited
//Walks beside you, making you wonder when it will become hostile.