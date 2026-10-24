using System.Collections;
using UnityEngine;

public class EndlessRoadManager : MonoBehaviour
{
    [Header("Road Settings")]
    [SerializeField] private GameObject[] sectionsPrefabs;
    private Transform player;
    [SerializeField] private float sectionLength = 84.55f;

    [Header("Tree Spawning Settings")]
    [SerializeField] private GameObject[] treePrefabs;
    [SerializeField] private int maxTreesPerSection = 5;
    [SerializeField] private float avoidRoadWidth = 20f; // Keep trees this far from the center (so they don't block the road)
    [SerializeField] private float maxSpawnWidth = 80f; // How far into the forest they can spawn

    private GameObject[] sectionsPool = new GameObject[5];
    private GameObject[] sections = new GameObject[5];
    private WaitForSeconds waitInterval = new WaitForSeconds(0.1f);

    void Start()
    {
        player = GameObject.Find("Player").transform;

        if (sectionsPrefabs == null || sectionsPrefabs.Length == 0)
        {
            Debug.LogError("EndlessRoadManager: Assign road prefabs.");
            enabled = false;
            return;
        }

        // Create the reusable road objects.
        int prefabIndex = 0;

        for (int i = 0; i < sectionsPool.Length; i++)
        {
            if (sectionsPrefabs[prefabIndex] == null)
            {
                Debug.LogError("A road prefab is missing.");
                enabled = false;
                return;
            }

            sectionsPool[i] = Instantiate(sectionsPrefabs[prefabIndex]);

            // Generate hidden trees as children of this road segment 
            PopulateTrees(sectionsPool[i]);

            sectionsPool[i].SetActive(false);

            // Cycle through the available prefabs.
            prefabIndex = (prefabIndex + 1) % sectionsPrefabs.Length;
        }

        // Place the initial road segments.
        for (int i = 0; i < sections.Length; i++)
        {
            GameObject section = GetRandomSectionFromPool();

            Vector3 position = section.transform.position;
            position.z = i * sectionLength;

            section.transform.position = position;

            // --- NEW: Shuffle the trees for the starting roads ---
            RandomizeTrees(section);

            section.SetActive(true);
            sections[i] = section;
        }

        // Start checking and recycling road segments.
        StartCoroutine(UpdateLessOftenCO());
    }

    IEnumerator UpdateLessOftenCO()
    {
        while (true)
        {
            UpdateSectionPositions();
            yield return waitInterval;
        }
    }

    void UpdateSectionPositions()
    {
        for (int i = 0; i < sections.Length; i++)
        {
            GameObject oldSection = sections[i];

            // Is this segment far enough behind the player?
            if (oldSection.transform.position.z - player.position.z >= -(sectionLength * 2f))
            {
                continue;
            }

            // Remember its position and deactivate it.
            Vector3 oldPosition = oldSection.transform.position;
            oldSection.SetActive(false);

            // Find the farthest active segment.
            float farthestZ = float.MinValue;

            foreach (GameObject section in sections)
            {
                if (section != null && section.activeSelf)
                {
                    farthestZ = Mathf.Max(farthestZ, section.transform.position.z);
                }
            }

            // Reuse an inactive object from the pool.
            GameObject newSection = GetRandomSectionFromPool();

            if (newSection == null)
                return;

            // Place it one segment length beyond the road's end.
            Vector3 newPosition = oldPosition;
            newPosition.z = farthestZ + sectionLength;

            newSection.transform.position = newPosition;

            // NEW: Shuffle the trees every time the road recycles! 
            RandomizeTrees(newSection);

            newSection.SetActive(true);
            sections[i] = newSection;
        }
    }

    GameObject GetRandomSectionFromPool()
    {
        int startIndex = Random.Range(0, sectionsPool.Length);

        // Search the pool, starting at a random index.
        for (int i = 0; i < sectionsPool.Length; i++)
        {
            int index = (startIndex + i) % sectionsPool.Length;

            if (sectionsPool[index] != null && !sectionsPool[index].activeInHierarchy)
            {
                return sectionsPool[index];
            }
        }

        Debug.LogError("No inactive road sections are available.");
        return null;
    }

    // ------------------------------------ NEW TREE LOGIC ------------------------------------

    void PopulateTrees(GameObject section)
    {
        if (treePrefabs == null || treePrefabs.Length == 0) return;

        // Create a folder inside the road segment to hold the trees neatly
        Transform treeContainer = new GameObject("Trees").transform;
        treeContainer.SetParent(section.transform);
        treeContainer.localPosition = Vector3.zero;

        // Spawn the maximum possible trees and hide them
        for (int i = 0; i < maxTreesPerSection; i++)
        {
            GameObject tree = Instantiate(treePrefabs[Random.Range(0, treePrefabs.Length)], treeContainer);
            tree.SetActive(false);
        }
    }

    void RandomizeTrees(GameObject section)
    {
        Transform treeContainer = section.transform.Find("Trees");
        if (treeContainer == null) return;

        // Randomize how many trees actually appear on this specific segment (e.g., between 3 and Max)
        int treesToSpawn = Random.Range(3, maxTreesPerSection + 1);

        for (int i = 0; i < treeContainer.childCount; i++)
        {
            Transform tree = treeContainer.GetChild(i);

            if (i < treesToSpawn)
            {
                tree.gameObject.SetActive(true);

                // 1. Pick a random Z position along the length of the road
                float randomZ = Random.Range(0f, sectionLength);

                // 2. Decide if this tree goes on the Left (-1) or Right (1) side of the road
                float sideMultiplier = Random.value > 0.5f ? 1f : -1f;

                // 3. Pick a random X distance, making sure it stays OUTSIDE the avoidRoadWidth
                float randomX = Random.Range(avoidRoadWidth, maxSpawnWidth) * sideMultiplier;

                // Apply position
                tree.localPosition = new Vector3(randomX, 0f, randomZ);

                // Give it a random rotation so they don't all look identical
                tree.localRotation = Quaternion.Euler(0, Random.Range(0f, 360f), 0);
            }
            else
            {
                // Hide the extra trees we aren't using this time
                tree.gameObject.SetActive(false);
            }
        }
    }
}