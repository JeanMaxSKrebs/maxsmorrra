using UnityEngine;

[DisallowMultipleComponent]
public class DungeonBuildItem : MonoBehaviour
{
    [SerializeField] private string itemName = "Estrutura";
    [SerializeField] private Vector3 footprint = Vector3.one;
    [SerializeField] private GameObject previewPrefab;

    public string ItemName => itemName;
    public Vector3 Footprint => footprint;
    public GameObject PreviewPrefab => previewPrefab != null ? previewPrefab : gameObject;

    public void SetPublicData(string displayName, Vector3 size, GameObject prefab = null)
    {
        itemName = string.IsNullOrWhiteSpace(displayName) ? "Item" : displayName;
        footprint = new Vector3(Mathf.Max(0.1f, size.x), Mathf.Max(0.1f, size.y), Mathf.Max(0.1f, size.z));
        previewPrefab = prefab;
    }

    private void OnValidate()
    {
        footprint.x = Mathf.Max(0.1f, footprint.x);
        footprint.y = Mathf.Max(0.1f, footprint.y);
        footprint.z = Mathf.Max(0.1f, footprint.z);
    }
}
