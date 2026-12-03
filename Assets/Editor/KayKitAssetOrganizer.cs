#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

public static class KayKitAssetOrganizer
{
    private const string KayKitRoot = "Assets/Art/ThirdParty/KayKit";
    private const string DungeonRoot = KayKitRoot + "/DungeonPack";
    private const string ToolsRoot = KayKitRoot + "/RPGToolsBits";
    private const string ForestRoot = KayKitRoot + "/ForestNaturePack";

    // Safe non-interactive entry point used by the APK build script.
    public static int OrganizeForBatch()
    {
        EnsureFolders();
        int created = 0;
        created += OrganizeDungeon();
        created += OrganizeTools();
        created += OrganizeForest();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("MAXSMORRA KayKit: prefabs criados/atualizados para Resources: " + created);
        return created;
    }

    [MenuItem("MAXSMORRA/KayKit/Organizar assets e gerar prefabs")]
    public static void Organize()
    {
        EnsureFolders();
        int created = 0;
        created += OrganizeDungeon();
        created += OrganizeTools();
        created += OrganizeForest();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorUtility.DisplayDialog("MAXSMORRA",
            "Organização concluída. Novos prefabs criados: " + created +
            "\nConfira Assets/Prefabs e o relatório KayKit_Import_Report.txt antes de iniciar o Play Mode.", "OK");
    }

    private static void EnsureFolders()
    {
        string[] folders =
        {
            "Assets/Art/ThirdParty", "Assets/Art/ThirdParty/KayKit",
            "Assets/Prefabs/Dungeon", "Assets/Prefabs/Dungeon/Structures",
            "Assets/Prefabs/Dungeon/Traps", "Assets/Prefabs/Dungeon/Rewards",
            "Assets/Prefabs/Dungeon/Environment", "Assets/Prefabs/Items",
            "Assets/Prefabs/Vegetation", "Assets/Resources", "Assets/Resources/KayKit",
            "Assets/Resources/KayKit/Dungeon", "Assets/Resources/KayKit/RPGTools",
            "Assets/Resources/KayKit/ForestNature"
        };
        foreach (string folder in folders) EnsureFolder(folder);
    }

    private static void EnsureFolder(string folder)
    {
        if (AssetDatabase.IsValidFolder(folder)) return;
        string parent = Path.GetDirectoryName(folder).Replace("\\", "/");
        string name = Path.GetFileName(folder);
        if (!AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, name);
    }

    private static int OrganizeDungeon()
    {
        int count = 0;
        foreach (string guid in AssetDatabase.FindAssets("t:Model", new[] { DungeonRoot }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            string name = Path.GetFileNameWithoutExtension(path).ToLowerInvariant();
            string target = "Assets/Prefabs/Dungeon/Environment";
            if (ContainsAny(name, "wall", "floor", "window", "door", "room", "corridor", "arch", "pillar", "column", "stairs", "ceiling", "bridge"))
                target = "Assets/Prefabs/Dungeon/Structures";
            if (ContainsAny(name, "trap", "spike", "blade", "saw", "pit", "grate", "snare"))
                target = "Assets/Prefabs/Dungeon/Traps";
            if (ContainsAny(name, "chest", "coin", "gold", "gem", "key", "potion", "loot", "treasure", "reward"))
                target = "Assets/Prefabs/Dungeon/Rewards";
            count += CreatePrefab(path, target, true, "Assets/Resources/KayKit/Dungeon");
        }
        return count;
    }

    private static int OrganizeTools()
    {
        int count = 0;
        foreach (string guid in AssetDatabase.FindAssets("t:Model", new[] { ToolsRoot }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            string name = Path.GetFileNameWithoutExtension(path).ToLowerInvariant();
            if (ContainsAny(name, "texture", "normal", "roughness", "metallic", "atlas")) continue;
            count += CreatePrefab(path, "Assets/Prefabs/Items", false, "Assets/Resources/KayKit/RPGTools");
        }
        return count;
    }

    private static int OrganizeForest()
    {
        int count = 0;
        foreach (string guid in AssetDatabase.FindAssets("t:Model", new[] { ForestRoot }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            string name = Path.GetFileNameWithoutExtension(path).ToLowerInvariant();
            if (ContainsAny(name, "texture", "normal", "roughness", "metallic", "atlas")) continue;
            count += CreatePrefab(path, "Assets/Prefabs/Vegetation", true, "Assets/Resources/KayKit/ForestNature");
        }
        return count;
    }

    private static int CreatePrefab(string modelPath, string targetFolder, bool addCollider, string resourcesFolder)
    {
        GameObject source = AssetDatabase.LoadAssetAtPath<GameObject>(modelPath);
        if (source == null) return 0;
        string baseName = Path.GetFileNameWithoutExtension(modelPath);
        string prefabPath = targetFolder + "/" + baseName + ".prefab";
        string resourcesPath = resourcesFolder + "/" + baseName + ".prefab";
        GameObject existingPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        if (existingPrefab != null)
        {
            if (AssetDatabase.LoadAssetAtPath<GameObject>(resourcesPath) == null)
                PrefabUtility.SaveAsPrefabAsset(existingPrefab, resourcesPath);
            return 0;
        }

        GameObject instance = Object.Instantiate(source);
        instance.name = baseName;
        RemoveExistingColliders(instance);
        if (addCollider) AddBoundsCollider(instance, baseName.ToLowerInvariant());
        PrefabUtility.SaveAsPrefabAsset(instance, prefabPath);
        if (AssetDatabase.LoadAssetAtPath<GameObject>(resourcesPath) == null)
            PrefabUtility.SaveAsPrefabAsset(instance, resourcesPath);
        Object.DestroyImmediate(instance);
        return 1;
    }

    private static void RemoveExistingColliders(GameObject root)
    {
        foreach (Collider collider in root.GetComponentsInChildren<Collider>(true))
            Object.DestroyImmediate(collider);
    }

    private static void AddBoundsCollider(GameObject root, string name)
    {
        Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
        if (renderers.Length == 0) return;
        Bounds bounds = renderers[0].bounds;
        foreach (Renderer renderer in renderers) bounds.Encapsulate(renderer.bounds);

        if (ContainsAny(name, "tree", "rock", "boulder", "cliff", "bush"))
        {
            CapsuleCollider capsule = root.AddComponent<CapsuleCollider>();
            capsule.center = root.transform.InverseTransformPoint(bounds.center);
            capsule.height = Mathf.Max(bounds.size.y, 0.25f);
            capsule.radius = Mathf.Max(Mathf.Min(bounds.size.x, bounds.size.z) * 0.25f, 0.08f);
        }
        else
        {
            BoxCollider box = root.AddComponent<BoxCollider>();
            box.center = root.transform.InverseTransformPoint(bounds.center);
            box.size = bounds.size;
        }
    }

    private static bool ContainsAny(string value, params string[] terms)
    {
        foreach (string term in terms) if (value.Contains(term)) return true;
        return false;
    }
}
#endif
