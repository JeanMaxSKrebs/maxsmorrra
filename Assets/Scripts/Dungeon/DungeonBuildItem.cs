using UnityEngine;

public class DungeonBuildItem : MonoBehaviour
{
    [SerializeField] string itemName = "Estrutura";
    [SerializeField] Vector3 footprint = Vector3.one;
    [SerializeField] GameObject previewPrefab;

    public string ItemName => itemName;
    public Vector3 Footprint => footprint;
    public GameObject PreviewPrefab => previewPrefab != null ? previewPrefab : gameObject;

    public void SetPublicData(string name, Vector3 size)
    {
        itemName = name;
        footprint = size;
        previewPrefab = gameObject;
    }

    public void SetPublicData(string name, Vector3 size, GameObject preview)
    {
        itemName = name;
        footprint = size;
        previewPrefab = preview;
    }

    [ContextMenu("Use Stone Color")]
    public void SetStoneTag()
    {
        gameObject.tag = "DungeonPlaced";
    }
}
