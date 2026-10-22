using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    [Header("Audio Sources (On GameManager)")]
    public AudioSource sfxSource;      // For one-shots (Shoot, Reload, Shush, Monster Attacks)
    public AudioSource footstepSource; // For looping player walking sound

    [Header("Player Sounds")]
    public AudioClip shootSound;
    public AudioClip reloadOpenSound;
    public AudioClip reloadInsertSound;
    public AudioClip reloadCloseSound;
    public AudioClip shushSound;
    public AudioClip playerWalkLoop;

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
    public void SetPlayerWalking(bool isWalking)
    {
        if (footstepSource == null) return;

        if (isWalking && !footstepSource.isPlaying)
        {
            footstepSource.volume = 0.5f;
            footstepSource.Play();
        }
            
        else if (!isWalking && footstepSource.isPlaying)
            footstepSource.Pause();
    }
}