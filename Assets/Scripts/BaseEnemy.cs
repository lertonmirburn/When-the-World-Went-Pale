// The Interfaces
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
// The Base Class
public abstract class BaseEnemy : MonoBehaviour
{
    public EnemyLane CurrentLane { get; private set; }
    protected AudioSource enemyAudio;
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
        enemyAudio = GetComponent<AudioSource>();
        enemyAudio.playOnAwake = false;
        enemyAudio.spatialBlend = 1f; // 1f = Full 3D directional audio (Left/Center/Right panning)
        enemyAudio.minDistance = 5f;
        enemyAudio.maxDistance = 70f;
    }
    protected Transform player;

    virtual protected void Start()
    {
        player = GameObject.Find("Player").transform;
    }


    protected abstract void ExecutePlayerInteraction();

    // continuous sound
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

    // one sound
    public void PlayMonsterOneShot(AudioClip clip)
    {
        if (enemyAudio != null && clip != null)
            enemyAudio.PlayOneShot(clip);
    }
    public virtual void StopWorking()
    {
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