using System.Collections.Generic;
using UnityEngine;

public class PrefabSpawner : MonoBehaviour
{
    [Header("Spawner Settings")]
    [Tooltip("List of prefabs available to choose from.")]
    [SerializeField] private List<GameObject> prefabList = new List<GameObject>();

    [Tooltip("How many times to spawn the chosen prefab.")]
    [SerializeField] private int spawnCount = 5;

    [Header("Spawn Area Settings")]
    [Tooltip("The range around the spawner where items can appear.")]
    [SerializeField] private Vector3 spawnAreaSize = new Vector3(10f, 0f, 10f);

    [Header("Scale Settings")]
    [Tooltip("Minimum scale multiplier for the spawned objects.")]
    [SerializeField] private float minScale = 0.8f;

    [Tooltip("Maximum scale multiplier for the spawned objects.")]
    [SerializeField] private float maxScale = 1.2f;

    [Header("Execution Settings")]
    [Tooltip("Should it spawn objects immediately on Start?")]
    [SerializeField] private bool spawnOnStart = true;

    private void Start()
    {
        if (spawnOnStart)
        {
            SpawnSelectedPrefab();
        }
    }

    /// <summary>
    /// Chooses one prefab from the list and spawns it the designated number of times with randomized scale.
    /// </summary>
    public void SpawnSelectedPrefab()
    {
        // 1. Validation checks
        if (prefabList == null || prefabList.Count == 0)
        {
            Debug.LogWarning("PrefabSpawner: No prefabs assigned in the list!", this);
            return;
        }

        if (spawnCount <= 0)
        {
            Debug.LogWarning("PrefabSpawner: Spawn count must be greater than zero.", this);
            return;
        }

        // 2. Choose ONE prefab randomly from the list
        int randomIndex = Random.Range(0, prefabList.Count);
        GameObject selectedPrefab = prefabList[randomIndex];

        if (selectedPrefab == null)
        {
            Debug.LogError($"PrefabSpawner: The prefab at index {randomIndex} is null!", this);
            return;
        }

        Debug.Log($"Selected prefab to spawn: {selectedPrefab.name} (Amount: {spawnCount})");

        // 3. Spawn the selected prefab the specified amount of times
        for (int i = 0; i < spawnCount; i++)
        {
            Vector3 randomSpawnPosition = GetRandomPositionInArea();
            
            // Instantiate the prefab at the random position
            GameObject spawnedObject = Instantiate(selectedPrefab, randomSpawnPosition, Quaternion.identity);

            // Apply a random uniform scale within the min/max range
            float randomScale = Random.Range(minScale, maxScale);
            spawnedObject.transform.localScale = new Vector3(randomScale, randomScale, randomScale);
        }
    }

    /// <summary>
    /// Generates a random position within the defined spawn area box.
    /// </summary>
    private Vector3 GetRandomPositionInArea()
    {
        float randomX = Random.Range(-spawnAreaSize.x / 2f, spawnAreaSize.x / 2f);
        float randomY = Random.Range(-spawnAreaSize.y / 2f, spawnAreaSize.y / 2f);
        float randomZ = Random.Range(-spawnAreaSize.z / 2f, spawnAreaSize.z / 2f);

        return transform.position + new Vector3(randomX, randomY, randomZ);
    }

    // Draw the spawn area box in the Unity Editor for visualization
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0f, 1f, 0f, 0.3f);
        Gizmos.DrawCube(transform.position, spawnAreaSize);
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(transform.position, spawnAreaSize);
    }
}