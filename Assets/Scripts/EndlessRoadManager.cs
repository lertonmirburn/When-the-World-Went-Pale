using System.Collections;
using UnityEngine;

public class EndlessRoadManager : MonoBehaviour
{
    [Header("Road Settings")]
    [SerializeField] private GameObject[] sectionsPrefabs;
    private Transform player;
    [SerializeField] private float sectionLength = 84.55f;

    private GameObject[] sectionsPool = new GameObject[3];
    private GameObject[] sections = new GameObject[3];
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
            if (oldSection.transform.position.z - player.position.z>= -sectionLength)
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
                    farthestZ = Mathf.Max(
                        farthestZ,
                        section.transform.position.z
                    );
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

            if (sectionsPool[index] != null &&
                !sectionsPool[index].activeInHierarchy)
            {
                return sectionsPool[index];
            }
        }

        Debug.LogError("No inactive road sections are available.");
        return null;
    }
}