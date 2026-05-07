using UnityEngine;

public class ResourceSpawner : MonoBehaviour
{
    public GameObject woodPrefab;
    public GameObject metalPrefab;
    public GameObject ammoPrefab;

    public int woodCount = 8;
    public int metalCount = 5;
    public int ammoCount = 3;

    public float spawnRadius = 20f;

    public void SpawnResources()
    {
        // Clear old resources
        ClearResources();

        // Spawn new resources randomly around the map
        SpawnResource(woodPrefab, woodCount);
        SpawnResource(metalPrefab, metalCount);
        SpawnResource(ammoPrefab, ammoCount);
    }

    void SpawnResource(GameObject prefab, int count)
    {
        for (int i = 0; i < count; i++)
        {
            Vector3 randomPos = Random.insideUnitSphere * spawnRadius;
            randomPos.y = 0.5f; // Above ground
            Instantiate(prefab, randomPos, Quaternion.identity);
        }
    }

    void ClearResources()
    {
        GameObject[] resources = GameObject.FindGameObjectsWithTag("Resource");
        foreach (GameObject resource in resources)
        {
            Destroy(resource);
        }
    }
}