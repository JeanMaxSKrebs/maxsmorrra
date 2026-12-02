using UnityEngine;
using UnityEngine.XR;

public class DungeonBuildController : MonoBehaviour
{
    [SerializeField] DungeonGrid grid;
    [SerializeField] float maxRayDistance = 20f;

    DungeonBuildItem selectedItem;
    GameObject preview;
    DungeonPlacementPreview previewVisual;
    float rotationStep;

    void Awake()
    {
        if (grid == null) grid = GetComponentInChildren<DungeonGrid>();
    }

    public bool HasSelection => selectedItem != null;

    public void SelectItem(DungeonBuildItem item)
    {
        CancelPreview();
        if (item == null || item.PreviewPrefab == null) return;
        selectedItem = item;
        preview = Instantiate(item.PreviewPrefab);
        preview.name = item.ItemName + "_Preview";
        SetRenderers(preview, true);
        SetColliders(preview, false);
        previewVisual = preview.GetComponent<DungeonPlacementPreview>();
        if (previewVisual == null) previewVisual = preview.AddComponent<DungeonPlacementPreview>();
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
        if (preview == null || selectedItem == null || selectedItem.PreviewPrefab == null) return;
        Vector3 position = preview.transform.position;
        Quaternion rotation = preview.transform.rotation;
        if (grid != null && !grid.IsValid(position, selectedItem.Footprint, rotation)) return;

        GameObject placed = Instantiate(selectedItem.PreviewPrefab, position, rotation);
        placed.name = selectedItem.ItemName + "_Placed";
        SetRenderers(placed, true);
        SetColliders(placed, true);
        if (placed.GetComponent<DungeonPlacedObject>() == null)
            placed.AddComponent<DungeonPlacedObject>();
    }

    public void RemoveAtCenter()
    {
        Ray ray = GetAimRay();
        if (!Physics.Raycast(ray, out RaycastHit hit, maxRayDistance)) return;
        DungeonPlacedObject placed = hit.collider.GetComponentInParent<DungeonPlacedObject>();
        if (placed != null) Destroy(placed.gameObject);
    }

    void Update()
    {
        if (preview == null) return;
        preview.transform.rotation = Quaternion.Euler(0f, rotationStep, 0f);

        Ray ray = GetAimRay();
        Vector3 target;
        if (Physics.Raycast(ray, out RaycastHit hit, maxRayDistance))
        {
            target = hit.point;
        }
        else
        {
            Plane ground = new Plane(Vector3.up, Vector3.zero);
            if (!ground.Raycast(ray, out float distance)) return;
            target = ray.GetPoint(Mathf.Min(distance, maxRayDistance));
        }

        Vector3 position = grid != null ? grid.Snap(target) : target;
        preview.transform.position = position;
        bool valid = grid == null || grid.IsValid(position, selectedItem.Footprint, preview.transform.rotation);
        if (previewVisual != null) previewVisual.SetValid(valid);
    }

    void SetRenderers(GameObject target, bool enabled)
    {
        foreach (Renderer renderer in target.GetComponentsInChildren<Renderer>(true))
            renderer.enabled = enabled;
    }

    void SetColliders(GameObject target, bool enabled)
    {
        foreach (Collider collider in target.GetComponentsInChildren<Collider>(true))
            collider.enabled = enabled;
    }

    Ray GetAimRay()
    {
        InputDevice rightHand = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
        if (rightHand.isValid &&
            rightHand.TryGetFeatureValue(CommonUsages.devicePosition, out Vector3 localPosition) &&
            rightHand.TryGetFeatureValue(CommonUsages.deviceRotation, out Quaternion localRotation))
        {
            Transform origin = Camera.main != null ? Camera.main.transform.root : transform;
            return new Ray(origin.TransformPoint(localPosition), origin.rotation * localRotation * Vector3.forward);
        }

        Camera camera = Camera.main;
        return camera != null
            ? new Ray(camera.transform.position, camera.transform.forward)
            : new Ray(transform.position + Vector3.up, transform.forward);
    }
}
