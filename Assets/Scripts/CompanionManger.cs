using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class CompanionManager : MonoBehaviour
{
    public static CompanionManager Instance { get; private set; }
    [Header("UI")]
    public TMP_Text companionCountText; // Drag your CompanionCountText here in the Inspector!
    [Header("Position beside Player (Angle -120)")]
    private Transform player;
    private List<CompanionAI> companionList = new List<CompanionAI>();
    private int currentIndex = 0;
    [Header("Switch Cooldown")]
    public float cycleCooldown = 1f;
    private float nextCycleTime = 0f;
    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        if (player == null) player = GameObject.Find("Player").transform;
        UpdateCompanionUI(); 
    }

    void Update()
    {
        if (companionList.Count == 0) return;
        UpdateCompanionUI();
    }

    public void AddCompanionToList(CompanionAI newCompanion)
    {
        companionList.Add(newCompanion);

        // If this is the very first companion added, show them beside the player immediately
        if (companionList.Count == 1)
        {
            currentIndex = 0;
            RefreshActiveCompanion();
        }
        else
        {
            newCompanion.SetBesideState(false);
        }
    }

    public void RemoveCompanion(CompanionAI companion)
    {
        companionList.Remove(companion);

        if (companionList.Count == 0)
        {
            currentIndex = 0;
            return;
        }

        // Wrap index safely so the next companion in the list steps up beside the player
        currentIndex %= companionList.Count;
        RefreshActiveCompanion();
    }

    public void CycleNextCompanion()
    {
        if (Time.time < nextCycleTime || companionList.Count <= 1) return;

        nextCycleTime = Time.time + cycleCooldown;

        currentIndex = (currentIndex + 1) % companionList.Count;
        RefreshActiveCompanion();
        Debug.Log($"Switched beside slot to: {companionList[currentIndex].name} ({currentIndex + 1}/{companionList.Count})");
    }

    private void RefreshActiveCompanion()
    {
        for (int i = 0; i < companionList.Count; i++)
        {
            companionList[i].SetBesideState(i == currentIndex);
        }
    }

    public CompanionAI GetActiveCompanion()
    {
        if (companionList.Count == 0) return null;
        return companionList[currentIndex];
    }
    public void AddAndShuffle(CompanionAI sneakyUninvited)
    {
        companionList.Add(sneakyUninvited);

        // Fisher-Yates shuffle to randomize the order of companions in the list
        for (int i = companionList.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);
            CompanionAI temp = companionList[i];
            companionList[i] = companionList[randomIndex];
            companionList[randomIndex] = temp;
        }

        // Refresh visuals so whoever landed on currentIndex is now shown beside the player
        RefreshActiveCompanion();
        Debug.Log("An Uninvited secretly slipped into the group and shuffled the order!");
    }
    public bool UninvitedReachesBunker()
    {
        foreach (CompanionAI comp in companionList)
        {
            if (comp != null && comp.isUninvited)
                return true;
        }
        return false;
    }
    public int GetCount() => companionList.Count;
    private void UpdateCompanionUI()
    {
        if (companionCountText == null) return;

        if (companionList.Count == 0)
        {
            companionCountText.text = "Recruited: 0";
        }
        else
        {
            // Shows total count AND which person you're currently looking at when pressing Tab!
            companionCountText.text = $"Recruited: {companionList.Count} (Viewing {currentIndex + 1}/{companionList.Count})";
        }
    }
}