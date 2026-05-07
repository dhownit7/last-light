using UnityEngine;

public class Trap : MonoBehaviour
{
    public int damage = 50;

    void OnTriggerEnter(Collider other)
    {
        Zombie zombie = other.GetComponent<Zombie>();
        if (zombie != null)
        {
            zombie.TakeDamage(damage);
        }
    }
}