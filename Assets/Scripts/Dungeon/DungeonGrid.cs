using UnityEngine;

public class DungeonGrid : MonoBehaviour
{
    [SerializeField] float cellSize = 1f;
    [SerializeField] float placementRadius = 0.45f;
    [SerializeField] LayerMask blockedLayers = ~0;

    public float CellSize => cellSize;

    public Vector3 Snap(Vector3 position)
    {
        float safeCellSize = Mathf.Max(0.1f, cellSize);
        return new Vector3(
            Mathf.Round(position.x / safeCellSize) * safeCellSize,
            Mathf.Round(position.y / safeCellSize) * safeCellSize,
            Mathf.Round(position.z / safeCellSize) * safeCellSize);
    }

    public bool IsValid(Vector3 position, Vector3 size, Quaternion rotation)
    {
        Collider[] hits = Physics.OverlapBox(position, size * 0.45f, rotation, blockedLayers);
        foreach (Collider hit in hits)
        {
            if (hit == null || !hit.enabled) continue;
            if (hit.GetComponentInParent<DungeonPlacedObject>() != null)
                return false;
        }
        return position.y >= -placementRadius;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.55f, 0.35f, 1f, 0.35f);
        Vector3 origin = transform.position;
        float safeCellSize = Mathf.Max(0.1f, cellSize);
        for (int x = -10; x <= 10; x++)
            for (int z = -10; z <= 10; z++)
            {
                Vector3 p = origin + new Vector3(x * safeCellSize, 0f, z * safeCellSize);
                Gizmos.DrawWireCube(p, new Vector3(safeCellSize * 0.98f, 0.015f, safeCellSize * 0.98f));
            }
    }
}
