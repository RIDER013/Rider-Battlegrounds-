#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class RiderCharacterLodSetup
{
    private const string DefaultPrefabPath = "Assets/Characters/Player/RIDER_HumanVisual.prefab";

    [MenuItem("RIDER/Characters/Configure Character LODs")]
    public static void ConfigureCharacterLods()
    {
        string prefabPath = GetPrefabPath();
        if (string.IsNullOrEmpty(prefabPath))
        {
            EditorUtility.DisplayDialog("RIDER Character LOD",
                "Select the character visual prefab in the Project window, or create " + DefaultPrefabPath +
                " first. The LOD source meshes must be authored/imported separately.",
                "OK");
            return;
        }

        GameObject root = PrefabUtility.LoadPrefabContents(prefabPath);
        try
        {
            Transform lod0 = FindLevel(root.transform, "LOD0");
            Transform lod1 = FindLevel(root.transform, "LOD1");
            Transform lod2 = FindLevel(root.transform, "LOD2");

            if (lod0 == null || lod1 == null)
            {
                EditorUtility.DisplayDialog("RIDER Character LOD",
                    "LOD setup needs child groups named LOD0 and LOD1. LOD2 is optional. No meshes were generated or removed.",
                    "OK");
                return;
            }

            Renderer[] high = GetRenderers(lod0);
            Renderer[] medium = GetRenderers(lod1);
            Renderer[] low = lod2 != null ? GetRenderers(lod2) : new Renderer[0];

            if (high.Length == 0 || medium.Length == 0 || (lod2 != null && low.Length == 0))
            {
                EditorUtility.DisplayDialog("RIDER Character LOD",
                    "Each provided LOD group must contain at least one Renderer. No changes were saved.",
                    "OK");
                return;
            }

            LODGroup group = root.GetComponent<LODGroup>();
            if (group == null) group = root.AddComponent<LODGroup>();

            List<LOD> levels = new List<LOD>
            {
                new LOD(0.60f, high),
                new LOD(0.25f, medium)
            };
            if (low.Length > 0) levels.Add(new LOD(0.08f, low));

            group.fadeMode = LODFadeMode.CrossFade;
            group.animateCrossFading = true;
            group.SetLODs(levels.ToArray());
            group.RecalculateBounds();

            PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
            EditorUtility.DisplayDialog("RIDER Character LOD",
                "Configured " + levels.Count + " LOD levels on " + prefabPath +
                ". Confirm the mesh silhouettes and transition distances in Unity before device profiling.",
                "OK");
            Debug.Log("RIDER character LODGroup configured: " + prefabPath +
                " | LOD0 renderers: " + high.Length +
                " | LOD1 renderers: " + medium.Length +
                " | LOD2 renderers: " + low.Length);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    [MenuItem("RIDER/Characters/Configure Character LODs", true)]
    private static bool ValidateConfigureCharacterLods()
    {
        return Selection.activeObject == null || Selection.activeObject is GameObject;
    }

    private static string GetPrefabPath()
    {
        GameObject selected = Selection.activeObject as GameObject;
        if (selected != null)
        {
            string selectedPath = AssetDatabase.GetAssetPath(selected);
            if (!string.IsNullOrEmpty(selectedPath) && PrefabUtility.GetPrefabAssetType(selected) != PrefabAssetType.NotAPrefab)
                return selectedPath;
        }

        return AssetDatabase.LoadAssetAtPath<GameObject>(DefaultPrefabPath) != null
            ? DefaultPrefabPath
            : null;
    }

    private static Transform FindLevel(Transform root, string levelName)
    {
        if (root.name == levelName) return root;
        foreach (Transform child in root)
        {
            Transform found = FindLevel(child, levelName);
            if (found != null) return found;
        }
        return null;
    }

    private static Renderer[] GetRenderers(Transform root)
    {
        return root.GetComponentsInChildren<Renderer>(true);
    }
}
#endif
