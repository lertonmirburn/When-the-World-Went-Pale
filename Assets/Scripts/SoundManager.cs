using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    [Header("Audio Sources (On GameManager)")]
    public AudioSource sfxSource;      // For one-shots (Shoot, Reload, Shush, Monster Attacks)
    public AudioSource footstepSource; // For looping player walking sound
    public AudioSource loopingAttackSource;
    public AudioSource playerVoiceSource; // A dedicated audio source for grunts/breathing
    public AudioSource ambienceSource;
    [Header("Player Sounds")]
    public AudioClip shootSound;
    public AudioClip reloadOpenSound;
    public AudioClip reloadInsertSound;
    public AudioClip reloadCloseSound;
    public AudioClip shushSound;
    public AudioClip playerWalkLoop;
    public AudioClip playerStruggleLoop;
    public AudioClip playerRelive;
    public AudioClip ambienceClip;
    [Header("Footstep Audio Settings")]
    public float walkVolume = 0.3f;
    public float runVolume = 1.0f;   // Much louder when sprinting!
    public float walkPitch = 1.0f;
    public float runPitch = 1.4f;   // Makes the footsteps play faster

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(this);
    }

    void Start()
    {
        if (footstepSource != null && playerWalkLoop != null)
        {
            footstepSource.clip = playerWalkLoop;
            footstepSource.loop = true;
        }
        if (ambienceSource == null || ambienceClip == null) return;

        ambienceSource.clip = ambienceClip;
        ambienceSource.loop = true; 
        ambienceSource.volume = 0.1f; 

        if (!ambienceSource.isPlaying)
        {
            ambienceSource.Play();
        }
    }

    // Plays any one-shot sound that won't get cut off if an object is destroyed
    public void PlaySFX(AudioClip clip, float volume = 1f)
    {
        if (sfxSource != null && clip != null)
        {
            sfxSource.PlayOneShot(clip, volume);
        }
    }

    // Helper for Fright, NPC, and Uninvited to grab a random wild sound
    public AudioClip GetRandomRandomSound(AudioClip[] randomSounds)
    {
        if (randomSounds == null || randomSounds.Length == 0) return null;
        return randomSounds[Random.Range(0, randomSounds.Length)];
    }

    // Starts/stops player footsteps based on AutoRunner movement
    public void SetPlayerWalking(bool isMoving, bool isRunning)
    {
        if (footstepSource == null) return;

        if (!isMoving || PlayerScript.Instance.stop == true)
        {
            footstepSource.Pause(); 
            return;
        }

        if (!footstepSource.isPlaying)
        {
            footstepSource.Play();
        }

        if (isRunning)
        {
            footstepSource.volume = runVolume;
            footstepSource.pitch = runPitch;
        }
        else
        {
            footstepSource.volume = walkVolume;
            footstepSource.pitch = walkPitch;
        }
    }
    public void PlayAttackLoop(AudioClip clip)
    {
        if (loopingAttackSource == null || clip == null) return;

        loopingAttackSource.clip = clip;
        loopingAttackSource.loop = true;
        loopingAttackSource.Play();
    }

    public void StopAttackLoop()
    {
        if (loopingAttackSource != null)
        {
            loopingAttackSource.Stop();
        }
    }
    public void PlayPlayerStruggle()
    {
        if (playerVoiceSource == null || playerStruggleLoop == null) return;

        playerVoiceSource.clip = playerStruggleLoop;
        playerVoiceSource.loop = true; // Make sure it repeats!

        if (!playerVoiceSource.isPlaying)
        {
            playerVoiceSource.Play();
        }
    }

    // Call this when you win or lose the struggle
    public void StopPlayerStruggle()
    {
        if (playerVoiceSource != null && playerVoiceSource.isPlaying)
        {
            playerVoiceSource.Stop();
        }
        if (PlayerScript.Instance.currentHealth > 0)
            PlaySFX(playerRelive);
    }
    public void StopAllAudio()
    {
        // Stops all individual audio sources managed by SoundManager
        if (sfxSource != null) sfxSource.Stop();
        if (footstepSource != null) footstepSource.Stop();
        if (loopingAttackSource != null) loopingAttackSource.Stop();
        if (playerVoiceSource != null) playerVoiceSource.Stop();
        if (ambienceSource != null) ambienceSource.Stop();
    }
}