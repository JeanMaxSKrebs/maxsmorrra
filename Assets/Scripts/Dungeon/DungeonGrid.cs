using UnityEngine;

public class DungeonGrid : MonoBehaviour
{
    [SerializeField] float cellSize = 1f;
    [SerializeField] float placementRadius = 0.45f;
    [SerializeField] LayerMask blockedLayers = ~0;

    public float CellSize => cellSize;

    public Vector3 Snap(Vector3 position)
    {
        return new Vector3(
            Mathf.Round(position.x / cellSize) * cellSize,
            Mathf.Round(position.y / cellSize) * cellSize,
            Mathf.Round(position.z / cellSize) * cellSize);
    }

    public bool IsValid(Vector3 position, Vector3 size, Quaternion rotation)
    {
        Collider[] hits = Physics.OverlapBox(position, size * 0.5f * 0.9f, rotation, blockedLayers);
        foreach (Collider hit in hits)
        {
            if (!hit.transform.IsChildOf(transform) && hit.CompareTag("DungeonPlaced") == false)
                continue;
            if (hit.CompareTag("DungeonPlaced") == false)
                return false;
        }

        return position.y >= -placementRadius;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.55f, 0.35f, 1f, 0.35f);
        Vector3 origin = transform.position;
        for (int x = -10; x <= 10; x++)
        {
            for (int z = -10; z <= 10; z++)
            {
                Vector3 p = origin + new Vector3(x * cellSize, 0f, z * cellSize);
                Gizmos.DrawWireCube(p, new Vector3(cellSize * 0.98f, 0.015f, cellSize * 0.98f));
            }
        }
    }
}
