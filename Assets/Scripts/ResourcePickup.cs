using System.Resources;
using UnityEngine;

public class ResourcePickup : MonoBehaviour
{
    public enum ResourceType { Wood, Metal, Ammo }
    public ResourceType type;
    public int amount = 5;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            ResourceManager.instance.AddResource(type.ToString(), amount);
            Destroy(gameObject);
        }
    }

    void Update()
    {
        // Gentle rotation and bob for visibility
        transform.Rotate(Vector3.up * 30f * Time.deltaTime);
        transform.position += Vector3.up * Mathf.Sin(Time.time * 2f) * 0.001f;
    }
}