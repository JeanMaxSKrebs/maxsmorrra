using UnityEngine;

public class DungeonBuildController : MonoBehaviour
{
    [SerializeField] DungeonGrid grid;
    [SerializeField] float maxRayDistance = 8f;

    DungeonBuildItem selectedItem;
    GameObject preview;
    DungeonPlacementPreview previewVisual;
    float rotationStep;

    public void SelectItem(DungeonBuildItem item)
    {
        CancelPreview();
        if (item == null) return;
        selectedItem = item;
        preview = Instantiate(item.PreviewPrefab);
        preview.name = item.ItemName + "_Preview";
        preview.SetActive(true);
        previewVisual = preview.GetComponent<DungeonPlacementPreview>();
        if (previewVisual == null) previewVisual = preview.AddComponent<DungeonPlacementPreview>();
        foreach (Collider collider in preview.GetComponentsInChildren<Collider>(true)) collider.enabled = false;
    }

    public void CancelPreview()
    {
        if (preview != null) Destroy(preview);
        preview = null;
        previewVisual = null;
        selectedItem = null;
    }

    public void RotatePreview()
    {
        rotationStep = (rotationStep + 90f) % 360f;
    }

    public void ConfirmPlacement()
    {
        if (preview == null || selectedItem == null) return;
        Vector3 position = preview.transform.position;
        if (grid != null && !grid.IsValid(position, selectedItem.Footprint, preview.transform.rotation)) return;
        GameObject placed = Instantiate(selectedItem.gameObject, position, preview.transform.rotation);
        placed.name = selectedItem.ItemName + "_Placed";
        placed.tag = "DungeonPlaced";
        foreach (Collider collider in placed.GetComponentsInChildren<Collider>(true)) collider.enabled = true;
    }

    public void RemoveAtCenter()
    {
        Camera camera = Camera.main;
        if (camera == null) return;
        Ray ray = camera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (!Physics.Raycast(ray, out RaycastHit hit, maxRayDistance)) return;
        if (hit.collider.CompareTag("DungeonPlaced") || hit.collider.GetComponentInParent<DungeonBuildItem>() != null)
            Destroy(hit.collider.transform.root.gameObject);
    }

    void Update()
    {
        if (preview == null) return;
        preview.transform.rotation = Quaternion.Euler(0f, rotationStep, 0f);
        Camera camera = Camera.main;
        if (camera == null) return;
        Ray ray = camera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (!Physics.Raycast(ray, out RaycastHit hit, maxRayDistance)) return;
        Vector3 position = grid != null ? grid.Snap(hit.point) : hit.point;
        preview.transform.position = position;
        bool valid = grid == null || grid.IsValid(position, selectedItem.Footprint, preview.transform.rotation);
        if (previewVisual != null) previewVisual.SetValid(valid);
    }
}
