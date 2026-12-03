using UnityEngine;

public class DungeonRoomBuilder : MonoBehaviour
{
    public enum RoomShape
    {
        Rectangle2x2,
        Rectangle4x4,
        Corridor
    }

    [SerializeField] RoomShape roomShape = RoomShape.Rectangle4x4;
    [SerializeField] float tileSize = 2f;
    [SerializeField] GameObject floorPrefab;
    [SerializeField] GameObject wallPrefab;
    [SerializeField] GameObject pillarPrefab;

    public RoomShape Shape => roomShape;
    public float TileSize => tileSize;

    [ContextMenu("Build Modular Room")]
    public void BuildRoom()
    {
        ClearChildren();

        Vector2Int size = roomShape == RoomShape.Rectangle2x2
            ? new Vector2Int(2, 2)
            : roomShape == RoomShape.Rectangle4x4
                ? new Vector2Int(4, 4)
                : new Vector2Int(6, 2);

        for (int x = 0; x < size.x; x++)
        {
            for (int z = 0; z < size.y; z++)
            {
                if (floorPrefab != null)
                {
                    GameObject floor = Instantiate(floorPrefab, transform);
                    floor.name = $"Floor_{x}_{z}";
                    floor.transform.localPosition = new Vector3(x * tileSize, 0f, z * tileSize);
                }
            }
        }

        for (int x = 0; x < size.x; x++)
        {
            PlaceWall(x, 0, 0f);
            PlaceWall(x, size.y - 1, 180f);
        }

        for (int z = 0; z < size.y; z++)
        {
            PlaceWall(0, z, 90f);
            PlaceWall(size.x - 1, z, -90f);
        }

        if (pillarPrefab != null)
        {
            PlaceAtGrid(pillarPrefab, 0, 0, 0f);
            PlaceAtGrid(pillarPrefab, size.x - 1, 0, 0f);
            PlaceAtGrid(pillarPrefab, 0, size.y - 1, 0f);
            PlaceAtGrid(pillarPrefab, size.x - 1, size.y - 1, 0f);
        }
    }

    [ContextMenu("Clear Built Room")]
    public void ClearRoom()
    {
        ClearChildren();
    }

    void PlaceWall(int x, int z, float yRotation)
    {
        if (wallPrefab == null) return;
        GameObject wall = Instantiate(wallPrefab, transform);
        wall.name = $"Wall_{x}_{z}";
        wall.transform.localPosition = new Vector3(x * tileSize, 0f, z * tileSize);
        wall.transform.localRotation = Quaternion.Euler(0f, yRotation, 0f);
    }

    void PlaceAtGrid(GameObject prefab, int x, int z, float yRotation)
    {
        GameObject obj = Instantiate(prefab, transform);
        obj.name = $"Pillar_{x}_{z}";
        obj.transform.localPosition = new Vector3(x * tileSize, 0f, z * tileSize);
        obj.transform.localRotation = Quaternion.Euler(0f, yRotation, 0f);
    }

    void ClearChildren()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
            DestroyImmediate(transform.GetChild(i).gameObject);
    }
}
