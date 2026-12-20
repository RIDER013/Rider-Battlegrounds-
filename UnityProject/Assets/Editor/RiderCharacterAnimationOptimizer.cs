#if UNITY_EDITOR
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

public static class RiderCharacterAnimationOptimizer
{
    [MenuItem("RIDER/Characters/Analyze Selected Character Prefab")]
    public static void AnalyzeSelectedPrefab()
    {
        GameObject selected = Selection.activeObject as GameObject;
        string path = selected != null ? AssetDatabase.GetAssetPath(selected) : null;
        if (string.IsNullOrEmpty(path) || !PrefabUtility.IsPartOfPrefabAsset(selected))
        {
            EditorUtility.DisplayDialog("RIDER Animation Analysis",
                "Project window madhun character prefab select kara, mag command run kara.", "OK");
            return;
        }

        GameObject root = PrefabUtility.LoadPrefabContents(path);
        try
        {
            Animator[] animators = root.GetComponentsInChildren<Animator>(true);
            SkinnedMeshRenderer[] meshes = root.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            var report = new StringBuilder();
            report.AppendLine("RIDER CHARACTER ANIMATION REPORT");
            report.AppendLine("Prefab: " + path);
            report.AppendLine("Animator components: " + animators.Length);
            report.AppendLine("Skinned mesh renderers: " + meshes.Length);
            report.AppendLine("Blend shapes: " + meshes.Sum(m => m.sharedMesh != null ? m.sharedMesh.blendShapeCount : 0));
            foreach (Animator animator in animators)
            {
                report.AppendLine();
                report.AppendLine("Animator: " + GetPath(animator.transform, root.transform));
                report.AppendLine("  Controller: " + (animator.runtimeAnimatorController != null ? animator.runtimeAnimatorController.name : "MISSING"));
                report.AppendLine("  Culling: " + animator.cullingMode);
                report.AppendLine("  Update mode: " + animator.updateMode);
                report.AppendLine("  Root motion: " + animator.applyRootMotion);
                if (animator.runtimeAnimatorController != null)
                    report.AppendLine("  Controller clips: " + animator.runtimeAnimatorController.animationClips.Length);
            }
            report.AppendLine();
            report.AppendLine("Report only. It does not measure runtime frame time or prove Android performance.");
            Debug.Log(report.ToString(), selected);
            EditorUtility.DisplayDialog("RIDER Animation Analysis", report.ToString(), "OK");
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    [MenuItem("RIDER/Characters/Apply Safe Animation Settings To Selected Prefab")]
    public static void ApplySafeSettings()
    {
        GameObject selected = Selection.activeObject as GameObject;
        string path = selected != null ? AssetDatabase.GetAssetPath(selected) : null;
        if (string.IsNullOrEmpty(path) || !PrefabUtility.IsPartOfPrefabAsset(selected))
        {
            EditorUtility.DisplayDialog("RIDER Animation Optimization",
                "Project window madhun character prefab select kara, mag command run kara.", "OK");
            return;
        }

        if (!EditorUtility.DisplayDialog("Confirm Character Settings",
            "Selected prefab madhil Animator components sathi he settings apply hotil:\n\n" +
            "• Apply Root Motion: Off\n" +
            "• Update Mode: Normal\n" +
            "• Culling Mode: Cull Update Transforms\n\n" +
            "Animation clips/controller delete kiwa replace honar nahit. Continue?",
            "Apply Settings", "Cancel")) return;

        GameObject root = PrefabUtility.LoadPrefabContents(path);
        try
        {
            Animator[] animators = root.GetComponentsInChildren<Animator>(true);
            foreach (Animator animator in animators)
            {
                animator.applyRootMotion = false;
                animator.updateMode = AnimatorUpdateMode.Normal;
                animator.cullingMode = AnimatorCullingMode.CullUpdateTransforms;
                EditorUtility.SetDirty(animator);
            }
            PrefabUtility.SaveAsPrefabAsset(root, path);
            AssetDatabase.SaveAssets();
            Debug.Log("RIDER animation settings applied to " + animators.Length +
                " Animator component(s): " + path, selected);
            EditorUtility.DisplayDialog("RIDER Animation Optimization",
                "Settings applied to " + animators.Length +
                " Animator component(s). Unity Editor/Android runtime testing is still required.", "OK");
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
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
