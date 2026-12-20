#if UNITY_EDITOR
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

public static class RiderCharacterRigOptimizer
{
    [MenuItem("RIDER/Characters/Analyze Selected Character Rig")]
    public static void AnalyzeSelectedRig()
    {
        GameObject selected = GetSelectedPrefab();
        if (selected == null) return;

        GameObject root = PrefabUtility.LoadPrefabContents(AssetDatabase.GetAssetPath(selected));
        try
        {
            Transform[] transforms = root.GetComponentsInChildren<Transform>(true);
            SkinnedMeshRenderer[] renderers = root.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            var report = new StringBuilder();
            report.AppendLine("RIDER CHARACTER RIG REPORT");
            report.AppendLine("Prefab: " + AssetDatabase.GetAssetPath(selected));
            report.AppendLine("Hierarchy transforms: " + transforms.Length);
            report.AppendLine("Skinned mesh renderers: " + renderers.Length);
            report.AppendLine("Maximum hierarchy depth: " + transforms.Max(GetDepth));
            report.AppendLine();

            foreach (SkinnedMeshRenderer renderer in renderers)
            {
                Mesh mesh = renderer.sharedMesh;
                report.AppendLine("Renderer: " + GetPath(renderer.transform, root.transform));
                report.AppendLine("  Mesh: " + (mesh != null ? mesh.name : "MISSING"));
                report.AppendLine("  Assigned bones: " + (renderer.bones != null ? renderer.bones.Length : 0));
                report.AppendLine("  Mesh bind poses: " + (mesh != null ? mesh.bindposeCount : 0));
                report.AppendLine("  Root bone: " + (renderer.rootBone != null ? renderer.rootBone.name : "NOT SET"));
                report.AppendLine("  Update when offscreen: " + renderer.updateWhenOffscreen);
                report.AppendLine("  Skin quality override: " + renderer.quality);
                report.AppendLine("  Skinned motion vectors: " + renderer.skinnedMotionVectors);
                report.AppendLine();
            }

            report.AppendLine("Analysis only: bone count and hierarchy depth do not alone determine performance.");
            report.AppendLine("Do not delete bones without checking the rig, weights, attachments and animation retargeting.");
            Debug.Log(report.ToString(), selected);
            EditorUtility.DisplayDialog("RIDER Character Rig Analysis", report.ToString(), "OK");
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    [MenuItem("RIDER/Characters/Apply Safe Skinning Settings To Selected Prefab")]
    public static void ApplySafeSkinningSettings()
    {
        GameObject selected = GetSelectedPrefab();
        if (selected == null) return;

        if (!EditorUtility.DisplayDialog("Confirm Skinning Settings",
            "Selected prefab madhil SkinnedMeshRenderer components sathi:\n\n" +
            "• Update When Offscreen: Off\n" +
            "• Skin Quality: Auto (project quality settings)\n" +
            "• Skinned Motion Vectors: Off\n\n" +
            "Bones, weights, mesh, materials ani animations badalnar nahit. " +
            "Offscreen pose/shadow behaviour project madhye verify kara. Continue?",
            "Apply Settings", "Cancel")) return;

        string path = AssetDatabase.GetAssetPath(selected);
        GameObject root = PrefabUtility.LoadPrefabContents(path);
        try
        {
            SkinnedMeshRenderer[] renderers = root.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            foreach (SkinnedMeshRenderer renderer in renderers)
            {
                renderer.updateWhenOffscreen = false;
                renderer.quality = SkinQuality.Auto;
                renderer.skinnedMotionVectors = false;
                EditorUtility.SetDirty(renderer);
            }

            PrefabUtility.SaveAsPrefabAsset(root, path);
            AssetDatabase.SaveAssets();
            Debug.Log("RIDER skinning settings applied to " + renderers.Length +
                " SkinnedMeshRenderer component(s): " + path, selected);
            EditorUtility.DisplayDialog("RIDER Rig Optimization",
                "Settings applied to " + renderers.Length +
                " renderer(s). Verify character visibility, shadows and animation on the target device.", "OK");
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    private static GameObject GetSelectedPrefab()
    {
        GameObject selected = Selection.activeObject as GameObject;
        string path = selected != null ? AssetDatabase.GetAssetPath(selected) : null;
        if (string.IsNullOrEmpty(path) || !PrefabUtility.IsPartOfPrefabAsset(selected))
        {
            EditorUtility.DisplayDialog("RIDER Character Rig",
                "Project window madhun character prefab select kara, mag command run kara.", "OK");
            return null;
        }
        return selected;
    }

    private static int GetDepth(Transform target)
    {
        int depth = 0;
        while (target.parent != null)
        {
            depth++;
            target = target.parent;
        }
        return depth;
    }

    private static string GetPath(Transform target, Transform root)
    {
        string path = target.name;
        while (target.parent != null && target.parent != root)
        {
            target = target.parent;
            path = target.name + "/" + path;
        }
        return path;
    }
}
#endif
