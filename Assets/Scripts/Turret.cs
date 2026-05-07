using UnityEngine;

public class Turret : MonoBehaviour
{
    public float range = 15f;
    public float fireRate = 1f;
    public float damage = 15f;

    private float nextFireTime = 0f;

    void Update()
    {
        if (Time.time >= nextFireTime)
        {
            FindAndShootZombie();
            nextFireTime = Time.time + fireRate;
        }
    }

    void FindAndShootZombie()
    {
        GameObject[] zombies = GameObject.FindGameObjectsWithTag("Enemy");

        foreach (GameObject zombieObj in zombies)
        {
            float distance = Vector3.Distance(transform.position, zombieObj.transform.position);

            if (distance <= range)
            {
                Zombie zombie = zombieObj.GetComponent<Zombie>();
                if (zombie != null)
                {
                    zombie.TakeDamage(damage);
                    // You can add a line renderer here later for laser effect
                }
                break; // Only shoot one zombie per shot
            }
        }
    }
}