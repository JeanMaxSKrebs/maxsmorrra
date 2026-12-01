using UnityEngine;

public class DungeonBuildItem : MonoBehaviour
{
    [SerializeField] string itemName = "Estrutura";
    [SerializeField] Vector3 footprint = Vector3.one;
    [SerializeField] GameObject previewPrefab;

    public string ItemName => itemName;
    public Vector3 Footprint => footprint;
    public GameObject PreviewPrefab => previewPrefab != null ? previewPrefab : gameObject;

    [ContextMenu("Use Stone Color")]
    public void SetStoneTag()
    {
        gameObject.tag = "DungeonPlaced";
    }
}
