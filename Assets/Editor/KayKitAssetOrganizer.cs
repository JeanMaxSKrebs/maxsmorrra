#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class KayKitAssetOrganizer
{
    const string DungeonRoot = "Assets/KayKit/Dungeon";
    const string ToolsRoot = "Assets/KayKit/RPGTools";
    const string ForestRoot = "Assets/KayKit/ForestNature";

    [MenuItem("MAXSMORRA/KayKit/Organizar Prefabs e Atlas")]
    public static void Organize()
    {
        EnsureFolders();
        OrganizeDungeon();
        OrganizeTools();
        OrganizeForest();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorUtility.DisplayDialog("MAXSMORRA", "Pacotes KayKit organizados em prefabs e categorias.", "OK");
    }

    static void EnsureFolders()
    {
        string[] folders =
        {
            "Assets/Prefabs/Dungeon/KayKit",
            "Assets/Prefabs/Dungeon/KayKit/Structures",
            "Assets/Prefabs/Dungeon/KayKit/Furniture",
            "Assets/Prefabs/Dungeon/KayKit/Props",
            "Assets/Prefabs/Dungeon/KayKit/Traps",
            "Assets/Prefabs/Dungeon/KayKit/Loot",
            "Assets/Prefabs/RPGTools",
            "Assets/Prefabs/Forest",
            "Assets/Prefabs/Forest/Trees",
            "Assets/Prefabs/Forest/Rocks",
            "Assets/Prefabs/Forest/Grass",
            "Assets/Prefabs/Forest/Bushes",
            "Assets/Resources/KayKit/Dungeon",
            "Assets/Resources/KayKit/RPGTools",
            "Assets/Resources/KayKit/ForestNature",
            "Assets/Materials/KayKit"
        };
        foreach (string folder in folders) EnsureFolder(folder);
    }

    static void EnsureFolder(string folder)
    {
        if (AssetDatabase.IsValidFolder(folder)) return;
        string parent = Path.GetDirectoryName(folder).Replace("\\", "/");
        string name = Path.GetFileName(folder);
        if (!AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, name);
    }

    static void OrganizeDungeon()
    {
        string[] guids = AssetDatabase.FindAssets("t:Model", new[] { DungeonRoot });
        foreach (string guid in guids)
        {
            string modelPath = AssetDatabase.GUIDToAssetPath(guid);
            string name = Path.GetFileNameWithoutExtension(modelPath).ToLowerInvariant();
            if (!name.Contains("_")) continue;

            string category = "Assets/Prefabs/Dungeon/KayKit/Props";
            if (name.StartsWith("wall") || name.StartsWith("floor") || name.StartsWith("stairs") || name.StartsWith("pillar") || name.StartsWith("column") || name.StartsWith("ceiling")) category = "Assets/Prefabs/Dungeon/KayKit/Structures";
            else if (name.StartsWith("table") || name.StartsWith("chair") || name.StartsWith("bed") || name.StartsWith("bookshelf") || name.StartsWith("barrel") || name.StartsWith("chair") || name.StartsWith("bench")) category = "Assets/Prefabs/Dungeon/KayKit/Furniture";
            else if (name.Contains("trap") || name.StartsWith("grate") || name.Contains("spikes") || name.StartsWith("brazier")) category = "Assets/Prefabs/Dungeon/KayKit/Traps";
            else if (name.StartsWith("chest") || name.StartsWith("coin") || name.StartsWith("gold") || name.StartsWith("gem") || name.StartsWith("key") || name.StartsWith("potion") || name.StartsWith("crate") || name.StartsWith("sack") || name.StartsWith("urn")) category = "Assets/Prefabs/Dungeon/KayKit/Loot";

            CreatePrefab(modelPath, category, false, category.Contains("Structures") || category.Contains("Furniture"));
        CreateResourcePrefab(modelPath, "Assets/Resources/KayKit/Dungeon", category.Contains("Structures") || category.Contains("Furniture"));
        }
    }

    static void OrganizeTools()
    {
        string[] guids = AssetDatabase.FindAssets("t:Model", new[] { ToolsRoot });
        foreach (string guid in guids)
        {
            string modelPath = AssetDatabase.GUIDToAssetPath(guid);
            string name = Path.GetFileNameWithoutExtension(modelPath).ToLowerInvariant();
            if (name.Contains("texture") || name.Contains("map") || name.Contains("blueprint") && !name.Contains("blueprint")) continue;
            CreatePrefab(modelPath, "Assets/Prefabs/RPGTools", true, false);
            CreateResourcePrefab(modelPath, "Assets/Resources/KayKit/RPGTools", false);
        }
    }

    static void OrganizeForest()
    {
        string[] guids = AssetDatabase.FindAssets("t:Model", new[] { ForestRoot });
        foreach (string guid in guids)
        {
            string modelPath = AssetDatabase.GUIDToAssetPath(guid);
            string name = Path.GetFileNameWithoutExtension(modelPath).ToLowerInvariant();
            if (name.Contains("texture")) continue;

            string category = "Assets/Prefabs/Forest";
            if (name.StartsWith("tree")) category = "Assets/Prefabs/Forest/Trees";
            else if (name.StartsWith("rock") || name.StartsWith("pebble") || name.StartsWith("cliff") || name.StartsWith("hill")) category = "Assets/Prefabs/Forest/Rocks";
            else if (name.StartsWith("grass")) category = "Assets/Prefabs/Forest/Grass";
            else if (name.StartsWith("bush")) category = "Assets/Prefabs/Forest/Bushes";

            bool collider = name.StartsWith("tree") || name.StartsWith("rock") || name.StartsWith("bush") || name.StartsWith("cliff") || name.StartsWith("hill");
            CreatePrefab(modelPath, category, false, collider);
            CreateResourcePrefab(modelPath, "Assets/Resources/KayKit/ForestNature", collider);
        }
    }

    static void CreatePrefab(string modelPath, string targetFolder, bool toolPivot, bool addCollider)
    {
        GameObject source = AssetDatabase.LoadAssetAtPath<GameObject>(modelPath);
        if (source == null) return;

        string baseName = Path.GetFileNameWithoutExtension(modelPath);
        string prefabPath = targetFolder + "/" + baseName + ".prefab";
        if (AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath) != null) return;

        GameObject instance = (GameObject)Object.Instantiate(source);
        instance.name = baseName;

        if (toolPivot)
        {
            Bounds bounds = CalculateBounds(instance);
            instance.transform.position = new Vector3(0f, -bounds.min.y, 0f);
        }

        Collider[] colliders = instance.GetComponentsInChildren<Collider>(true);
        foreach (Collider collider in colliders) Object.DestroyImmediate(collider);

        if (addCollider)
        {
            Renderer renderer = instance.GetComponentInChildren<Renderer>();
            if (renderer != null)
            {
                CapsuleCollider collider = instance.AddComponent<CapsuleCollider>();
                Bounds bounds = CalculateBounds(instance);
                collider.center = bounds.center - instance.transform.position;
                collider.height = Mathf.Max(bounds.size.y, 0.1f);
                collider.radius = Mathf.Max(Mathf.Min(bounds.size.x, bounds.size.z) * 0.25f, 0.05f);
            }
        }

        PrefabUtility.SaveAsPrefabAsset(instance, prefabPath);
        Object.DestroyImmediate(instance);
    }

    static void CreateResourcePrefab(string modelPath, string targetFolder, bool addCollider)
    {
        GameObject source = AssetDatabase.LoadAssetAtPath<GameObject>(modelPath);
        if (source == null) return;

        string baseName = Path.GetFileNameWithoutExtension(modelPath);
        string prefabPath = targetFolder + "/" + baseName + ".prefab";
        if (AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath) != null) return;

        GameObject instance = (GameObject)Object.Instantiate(source);
        instance.name = baseName;
        Collider[] colliders = instance.GetComponentsInChildren<Collider>(true);
        foreach (Collider collider in colliders) Object.DestroyImmediate(collider);
        if (addCollider)
        {
            instance.AddComponent<BoxCollider>();
        }
        PrefabUtility.SaveAsPrefabAsset(instance, prefabPath);
        Object.DestroyImmediate(instance);
    }

    static Bounds CalculateBounds(GameObject root)
    {
        Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
        if (renderers.Length == 0) return new Bounds(root.transform.position, Vector3.zero);
        Bounds bounds = renderers[0].bounds;
        foreach (Renderer renderer in renderers) bounds.Encapsulate(renderer.bounds);
        return bounds;
    }
}
#endif
