#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public sealed class RiderCharacterMaterialAssignmentWindow : EditorWindow
{
    private const string MaterialFolder = "Assets/Characters/Materials";
    private GameObject prefab;
    private readonly List<SlotEntry> slots = new List<SlotEntry>();
    private Vector2 scroll;
    private bool scanned;

    private sealed class SlotEntry
    {
        public string rendererPath;
        public int slotIndex;
        public string currentName;
        public Material replacement;
    }

    [MenuItem("RIDER/Characters/Assign Character Materials")]
    public static void Open()
    {
        GetWindow<RiderCharacterMaterialAssignmentWindow>("RIDER Materials");
    }

    private void OnGUI()
    {
        EditorGUILayout.LabelField("Character Material Assignment", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "Select a character prefab, scan its Renderer material slots, then manually choose a preset for each slot. Nothing changes until Apply is pressed and confirmed.",
            MessageType.Info);

        prefab = (GameObject)EditorGUILayout.ObjectField("Character Prefab", prefab, typeof(GameObject), false);
        using (new EditorGUILayout.HorizontalScope())
        {
            if (GUILayout.Button("Scan Material Slots")) Scan();
            GUI.enabled = scanned && slots.Count > 0;
            if (GUILayout.Button("Clear Mapping")) { slots.Clear(); scanned = false; }
            GUI.enabled = true;
        }

        if (!scanned) return;
        if (slots.Count == 0)
        {
            EditorGUILayout.HelpBox("No Renderer material slots found in this prefab.", MessageType.Warning);
            return;
        }

        scroll = EditorGUILayout.BeginScrollView(scroll);
        foreach (SlotEntry slot in slots)
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField(slot.rendererPath + "  |  Slot " + slot.slotIndex, EditorStyles.boldLabel);
            EditorGUILayout.LabelField("Current: " + slot.currentName);
            slot.replacement = (Material)EditorGUILayout.ObjectField("Assign Preset", slot.replacement, typeof(Material), false);
            EditorGUILayout.EndVertical();
        }
        EditorGUILayout.EndScrollView();

        int assignments = 0;
        foreach (SlotEntry slot in slots) if (slot.replacement != null) assignments++;
        EditorGUILayout.LabelField("Slots scanned: " + slots.Count + " | Slots selected for replacement: " + assignments);

        GUI.enabled = assignments > 0;
        if (GUILayout.Button("Apply Selected Material Assignments")) Apply();
        GUI.enabled = true;
    }

    private void Scan()
    {
        slots.Clear();
        scanned = false;
        if (!IsValidPrefab(prefab)) return;

        string path = AssetDatabase.GetAssetPath(prefab);
        GameObject root = PrefabUtility.LoadPrefabContents(path);
        try
        {
            Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
            foreach (Renderer renderer in renderers)
            {
                Material[] materials = renderer.sharedMaterials;
                for (int i = 0; i < materials.Length; i++)
                {
                    slots.Add(new SlotEntry
                    {
                        rendererPath = GetPath(renderer.transform, root.transform),
                        slotIndex = i,
                        currentName = materials[i] != null ? materials[i].name : "Missing",
                        replacement = null
                    });
                }
            }
            scanned = true;
            Repaint();
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    private void Apply()
    {
        if (!IsValidPrefab(prefab)) return;
        int count = 0;
        foreach (SlotEntry slot in slots) if (slot.replacement != null) count++;
        if (count == 0) return;

        if (!EditorUtility.DisplayDialog("Confirm Material Assignments",
            "Apply " + count + " manually selected material replacement(s) to " + prefab.name + "?\n\n" +
            "Only selected slots will change. Other slots and source FBX files remain untouched.",
            "Apply", "Cancel")) return;

        string path = AssetDatabase.GetAssetPath(prefab);
        GameObject root = PrefabUtility.LoadPrefabContents(path);
        try
        {
            int applied = 0;
            foreach (SlotEntry slot in slots)
            {
                if (slot.replacement == null) continue;
                Transform target = FindByPath(root.transform, slot.rendererPath);
                if (target == null) continue;
                Renderer renderer = target.GetComponent<Renderer>();
                if (renderer == null) continue;
                Material[] materials = renderer.sharedMaterials;
                if (slot.slotIndex < 0 || slot.slotIndex >= materials.Length) continue;
                materials[slot.slotIndex] = slot.replacement;
                renderer.sharedMaterials = materials;
                EditorUtility.SetDirty(renderer);
                applied++;
            }

            PrefabUtility.SaveAsPrefabAsset(root, path);
            AssetDatabase.SaveAssets();
            Debug.Log("RIDER assigned " + applied + " material slot(s) in " + path);
            EditorUtility.DisplayDialog("RIDER Materials",
                "Applied " + applied + " material assignment(s). Inspect the prefab in Scene/Prefab view before use.", "OK");
            slots.Clear();
            scanned = false;
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    private static bool IsValidPrefab(GameObject candidate)
    {
        if (candidate == null) return false;
        string path = AssetDatabase.GetAssetPath(candidate);
        if (!string.IsNullOrEmpty(path) && PrefabUtility.GetPrefabAssetType(candidate) != PrefabAssetType.NotAPrefab)
            return true;
        EditorUtility.DisplayDialog("RIDER Materials", "Select a saved character prefab asset from the Project window.", "OK");
        return false;
    }

    private static Transform FindByPath(Transform root, string path)
    {
        if (string.IsNullOrEmpty(path) || path == root.name) return root;
        string[] parts = path.Split('/');
        int start = parts.Length > 0 && parts[0] == root.name ? 1 : 0;
        Transform current = root;
        for (int i = start; i < parts.Length; i++)
        {
            current = current.Find(parts[i]);
            if (current == null) return null;
        }
        return current;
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
