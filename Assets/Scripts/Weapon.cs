using UnityEngine;

public class Weapon : MonoBehaviour
{
    public float damage = 25f;
    public float range = 100f;
    public float fireRate = 0.15f;
    public Camera playerCamera;

    private float nextFireTime = 0f;

    void Update()
    {
        // Don't shoot during build phase
        if (GameManager.instance.currentPhase == GameManager.GamePhase.Build)
            return;

        if (Input.GetButton("Fire1") && Time.time >= nextFireTime)
        {
            if (ResourceManager.instance.ammo > 0)
            {
                nextFireTime = Time.time + fireRate;
                Shoot();
            }
        }
    }

    void Shoot()
    {
        ResourceManager.instance.AddResource("Ammo", -1);

        RaycastHit hit;
        if (Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out hit, range))
        {
            Zombie zombie = hit.transform.GetComponent<Zombie>();
            if (zombie != null)
            {
                zombie.TakeDamage(damage);
            }
        }
        CameraShake.instance.Shake(0.05f, 0.05f);
    }
}