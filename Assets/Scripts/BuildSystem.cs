using UnityEngine;

public class BuildSystem : MonoBehaviour
{
    public GameObject barricadePrefab;
    public GameObject trapPrefab;
    public GameObject turretPrefab;

    public int barricadeCost = 10; // wood
    public int trapCost = 15; // metal
    public int turretCost = 20; // metal

    public float placementRange = 5f;
    public LayerMask groundLayer;

    private GameObject currentPreview;
    private string currentBuildType;
    private bool isBuilding = false;

    void Update()
    {
        if (GameManager.instance.currentPhase != GameManager.GamePhase.Build)
        {
            if (currentPreview != null)
            {
                Destroy(currentPreview);
                isBuilding = false;
            }
            return;
        }

        if (isBuilding && currentPreview != null)
        {
            UpdatePlacementPreview();

            if (Input.GetMouseButtonDown(0))
            {
                PlaceBuilding();
            }

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                CancelBuilding();
            }
        }
    }

    public void StartBuilding(string type)
    {
        if (currentPreview != null) Destroy(currentPreview);

        currentBuildType = type;
        isBuilding = true;

        if (type == "Barricade") currentPreview = Instantiate(barricadePrefab);
        else if (type == "Trap") currentPreview = Instantiate(trapPrefab);
        else if (type == "Turret") currentPreview = Instantiate(turretPrefab);

        // Make preview transparent
        SetPreviewTransparent(currentPreview, true);
    }

    void UpdatePlacementPreview()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 100f, groundLayer))
        {
            currentPreview.transform.position = hit.point;
        }
        // Rotate with Q/E keys
        if (Input.GetKey(KeyCode.Q))
            currentPreview.transform.Rotate(Vector3.up, -90f * Time.deltaTime);
        if (Input.GetKey(KeyCode.E))
            currentPreview.transform.Rotate(Vector3.up, 90f * Time.deltaTime);
    }

    void PlaceBuilding()
    {
        // Check costs
        bool canAfford = false;

        if (currentBuildType == "Barricade")
            canAfford = ResourceManager.instance.SpendResources(barricadeCost, 0);
        else if (currentBuildType == "Trap")
            canAfford = ResourceManager.instance.SpendResources(0, trapCost);
        else if (currentBuildType == "Turret")
            canAfford = ResourceManager.instance.SpendResources(0, turretCost);

        if (canAfford)
        {
            // Make real building
            SetPreviewTransparent(currentPreview, false);
            currentPreview = null;
            isBuilding = false;
        }
        else
        {
            Debug.Log("Not enough resources!");
        }
    }

    void CancelBuilding()
    {
        Destroy(currentPreview);
        isBuilding = false;
    }

    void SetPreviewTransparent(GameObject obj, bool transparent)
    {
        Renderer[] renderers = obj.GetComponentsInChildren<Renderer>();
        foreach (Renderer r in renderers)
        {
            Color c = r.material.color;
            c.a = transparent ? 0.5f : 1f;
            r.material.color = c;
        }
    }
}