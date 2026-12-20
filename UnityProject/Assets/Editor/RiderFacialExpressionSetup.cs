#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class RiderFacialExpressionSetup
{
    private sealed class Candidate
    {
        public string label;
        public int index = -1;
        public string shapeName = "Not detected";
    }

    [MenuItem("RIDER/Characters/Analyze Facial Blend Shapes")]
    public static void Analyze()
    {
        GameObject selected = Selection.activeGameObject;
        if (selected == null)
        {
            EditorUtility.DisplayDialog("RIDER Facial Setup", "Select a character prefab or model in the Project window.", "OK");
            return;
        }

        SkinnedMeshRenderer[] renderers = selected.GetComponentsInChildren<SkinnedMeshRenderer>(true);
        if (renderers.Length == 0)
        {
            Debug.LogWarning("RIDER facial analysis: no SkinnedMeshRenderer found on " + selected.name);
            return;
        }

        foreach (SkinnedMeshRenderer renderer in renderers)
        {
            Mesh mesh = renderer.sharedMesh;
            if (mesh == null) continue;
            Debug.Log("RIDER facial scan: " + GetPath(renderer.transform, selected.transform) +
                " | mesh=" + mesh.name + " | blend shapes=" + mesh.blendShapeCount);
            for (int i = 0; i < mesh.blendShapeCount; i++)
                Debug.Log("  [" + i + "] " + mesh.GetBlendShapeName(i));
        }
    }

    [MenuItem("RIDER/Characters/Configure Facial Expression Controller")]
    public static void Configure()
    {
        GameObject selected = Selection.activeGameObject;
        if (selected == null)
        {
            EditorUtility.DisplayDialog("RIDER Facial Setup", "Select a saved character prefab asset in the Project window.", "OK");
            return;
        }

        string path = AssetDatabase.GetAssetPath(selected);
        if (string.IsNullOrEmpty(path) || PrefabUtility.GetPrefabAssetType(selected) == PrefabAssetType.NotAPrefab)
        {
            EditorUtility.DisplayDialog("RIDER Facial Setup", "Select a saved prefab asset from the Project window.", "OK");
            return;
        }

        GameObject root = PrefabUtility.LoadPrefabContents(path);
        try
        {
            SkinnedMeshRenderer face = FindFaceRenderer(root);
            if (face == null || face.sharedMesh == null || face.sharedMesh.blendShapeCount == 0)
            {
                EditorUtility.DisplayDialog("RIDER Facial Setup",
                    "No blend shapes were found. This tool will not invent facial animation data. Import a licensed face mesh with facial blend shapes first.", "OK");
                return;
            }

            if (!EditorUtility.DisplayDialog("Confirm Facial Setup",
                "Add or update a facial expression controller on " + selected.name +
                " using detected blend-shape names? Review the mapping in the Inspector afterwards.",
                "Configure", "Cancel")) return;

            RiderFacialExpressionController controller = root.GetComponent<RiderFacialExpressionController>();
            if (controller == null) controller = root.AddComponent<RiderFacialExpressionController>();

            int smile = FindShape(face.sharedMesh, "smile", "mouthsmile");
            int leftBlink = FindShape(face.sharedMesh, "blinkleft", "eyeblinkleft", "eyecloseleft", "lidcloseleft");
            int rightBlink = FindShape(face.sharedMesh, "blinkright", "eyeblinkright", "eyecloseright", "lidcloseright");
            int brow = FindShape(face.sharedMesh, "browup", "browraise", "eyebrowup");
            int jaw = FindShape(face.sharedMesh, "jawopen", "mouthopen");

            Undo.RegisterCompleteObjectUndo(controller, "Configure RIDER facial expression controller");
            controller.EditorConfigure(face, smile, leftBlink, rightBlink, brow, jaw);
            EditorUtility.SetDirty(controller);
            PrefabUtility.SaveAsPrefabAsset(root, path);

            Debug.Log("RIDER facial mapping for " + selected.name +
                ": smile=" + Describe(face.sharedMesh, smile) +
                ", blinkLeft=" + Describe(face.sharedMesh, leftBlink) +
                ", blinkRight=" + Describe(face.sharedMesh, rightBlink) +
                ", browRaise=" + Describe(face.sharedMesh, brow) +
                ", jawOpen=" + Describe(face.sharedMesh, jaw) +
                ". Unmatched channels remain disabled.");
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    private static SkinnedMeshRenderer FindFaceRenderer(GameObject root)
    {
        return root.GetComponentsInChildren<SkinnedMeshRenderer>(true)
            .Where(r => r.sharedMesh != null && r.sharedMesh.blendShapeCount > 0)
            .OrderByDescending(r => CountFaceKeywords(r.sharedMesh))
            .FirstOrDefault();
    }

    private static int CountFaceKeywords(Mesh mesh)
    {
        int score = 0;
        for (int i = 0; i < mesh.blendShapeCount; i++)
        {
            string n = Normalize(mesh.GetBlendShapeName(i));
            if (ContainsAny(n, "smile", "blink", "eye", "brow", "jaw", "mouth", "face")) score++;
        }
        return score;
    }

    private static int FindShape(Mesh mesh, params string[] keywords)
    {
        for (int i = 0; i < mesh.blendShapeCount; i++)
        {
            string n = Normalize(mesh.GetBlendShapeName(i));
            if (keywords.Any(k => n.Contains(Normalize(k)))) return i;
        }
        return -1;
    }

    private static string Normalize(string value)
    {
        return new string((value ?? "").ToLowerInvariant().Where(char.IsLetterOrDigit).ToArray());
    }

    private static bool ContainsAny(string value, params string[] keywords)
    {
        return keywords.Any(k => value.Contains(Normalize(k)));
    }

    private static string Describe(Mesh mesh, int index)
    {
        return index >= 0 ? index + ":" + mesh.GetBlendShapeName(index) : "not detected";
    }

    private static string GetPath(Transform target, Transform root)
    {
        if (target == root) return root.name;
        string path = target.name;
        while (target.parent != null && target.parent != root)
        {
            target = target.parent;
            path = target.name + "/" + path;
        }
        return root.name + "/" + path;
    }
}
#endif
