using UnityEngine;

public class Turret : MonoBehaviour
{
    public float range = 15f;
    public float fireRate = 1f;
    public float damage = 15f;
    private float nextFireTime = 0f;
    private float searchInterval = 0.5f; // only search every 0.5s
    private float nextSearchTime = 0f;
    private GameObject[] cachedZombies;

    void Update()
    {
        if (Time.time >= nextSearchTime)
        {
            cachedZombies = GameObject.FindGameObjectsWithTag("Enemy");
            nextSearchTime = Time.time + searchInterval;
        }

        if (Time.time >= nextFireTime)
        {
            FindAndShootZombie();
            nextFireTime = Time.time + fireRate;
        }
    }

    void FindAndShootZombie()
    {
        if (cachedZombies == null) return;
        foreach (GameObject zombieObj in cachedZombies)
        {
            if (zombieObj == null) continue; // zombie might be dead
            float distance = Vector3.Distance(transform.position, zombieObj.transform.position);
            if (distance <= range)
            {
                Zombie zombie = zombieObj.GetComponent<Zombie>();
                if (zombie != null) zombie.TakeDamage(damage);
                break;
            }
        }
    }
}