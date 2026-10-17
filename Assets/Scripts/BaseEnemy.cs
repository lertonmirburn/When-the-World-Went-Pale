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

    public void SetLane(EnemyLane lane)
    {
        CurrentLane = lane;
    }

    protected Transform player;

    virtual protected void Start()
    {
        player = GameObject.Find("Player").transform;
    }


    protected abstract void ExecutePlayerInteraction();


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