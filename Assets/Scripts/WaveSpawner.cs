using UnityEngine;
using System.Collections;

public class WaveSpawner : MonoBehaviour
{
    public GameObject zombiePrefab;
    public Transform[] spawnPoints;

    public void StartWave(int dayNumber)
    {
        int zombieCount = 5 + (dayNumber * 2);
        float zombieHealth = 50f + (dayNumber * 10f);

        StartCoroutine(SpawnWave(zombieCount, zombieHealth));
    }

    IEnumerator SpawnWave(int count, float health)
    {
        for (int i = 0; i < count; i++)
        {
            SpawnZombie(health);
            yield return new WaitForSeconds(2f);
        }
    }

    void SpawnZombie(float health)
    {
        if (spawnPoints.Length == 0) return;

        Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];
        GameObject zombie = Instantiate(zombiePrefab, spawnPoint.position, Quaternion.identity);

        Zombie zombieScript = zombie.GetComponent<Zombie>();
        if (zombieScript != null)
        {
            zombieScript.health = health;
        }
    }
}