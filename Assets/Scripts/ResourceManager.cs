using UnityEngine;
using TMPro;

public class ResourceManager : MonoBehaviour
{
    public static ResourceManager instance;

    public int wood = 0;
    public int metal = 0;
    public int ammo = 50;

    public TextMeshProUGUI resourceText;

    void Awake()
    {
        instance = this;
        UpdateUI();
    }

    public void AddResource(string type, int amount)
    {
        if (type == "Wood") wood += amount;
        else if (type == "Metal") metal += amount;
        else if (type == "Ammo") ammo += amount;

        // Clamp to prevent negatives displaying
        wood = Mathf.Max(0, wood);
        metal = Mathf.Max(0, metal);
        ammo = Mathf.Max(0, ammo);

        UpdateUI();
    }


    public bool SpendResources(int woodCost, int metalCost)
    {
        if (wood >= woodCost && metal >= metalCost)
        {
            wood -= woodCost;
            metal -= metalCost;
            UpdateUI();
            return true;
        }
        return false;
    }

    void UpdateUI()
    {
        resourceText.text = $"Wood: {wood}  Metal: {metal}  Ammo: {ammo}";
    }
}