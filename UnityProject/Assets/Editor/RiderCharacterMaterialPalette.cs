#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

public static class RiderCharacterMaterialPalette
{
    private const string Folder = "Assets/Characters/Materials";

    private struct Preset
    {
        public string Name;
        public Color BaseColor;
        public Color Emission;
        public float Metallic;
        public float Smoothness;

        public Preset(string name, Color baseColor, Color emission, float metallic, float smoothness)
        {
            Name = name;
            BaseColor = baseColor;
            Emission = emission;
            Metallic = metallic;
            Smoothness = smoothness;
        }
    }

    [MenuItem("RIDER/Characters/Create Character Material Palette")]
    public static void CreatePalette()
    {
        EnsureFolder();
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader == null)
        {
            Debug.LogError("RIDER: No compatible Lit shader found. Character materials were not created.");
            return;
        }

        Preset[] presets =
        {
            new Preset("RIDER_Skin_Base", new Color(0.48f, 0.29f, 0.20f), Color.black, 0f, 0.28f),
            new Preset("RIDER_Eyes_Dark", new Color(0.035f, 0.022f, 0.016f), Color.black, 0f, 0.72f),
            new Preset("RIDER_Hair_Dark", new Color(0.035f, 0.026f, 0.022f), Color.black, 0f, 0.38f),
            new Preset("RIDER_Fabric_Graphite", new Color(0.055f, 0.068f, 0.082f), Color.black, 0f, 0.24f),
            new Preset("RIDER_Armor_Titanium", new Color(0.24f, 0.30f, 0.35f), Color.black, 0.72f, 0.68f),
            new Preset("RIDER_Armor_EnergyAccent", new Color(0.025f, 0.28f, 0.38f), new Color(0.02f, 0.55f, 0.85f) * 1.8f, 0.35f, 0.48f)
        };

        int created = 0;
        foreach (Preset preset in presets)
        {
            string path = Folder + "/" + preset.Name + ".mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(shader);
                AssetDatabase.CreateAsset(material, path);
                created++;
            }
            else if (material.shader != shader)
            {
                material.shader = shader;
            }

            SetColor(material, "_BaseColor", "_Color", preset.BaseColor);
            SetFloat(material, "_Metallic", preset.Metallic);
            SetFloat(material, "_Smoothness", preset.Smoothness);
            if (preset.Emission.maxColorComponent > 0f)
            {
                material.EnableKeyword("_EMISSION");
                SetColor(material, "_EmissionColor", "_EmissionColor", preset.Emission);
            }
            EditorUtility.SetDirty(material);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("RIDER character material palette ready. Created " + created +
            " new materials in " + Folder + ". Existing palette assets were updated, not duplicated.");
        EditorUtility.DisplayDialog("RIDER Character Materials",
            "Six reusable character material presets are ready in " + Folder +
            ". Assign them to the imported character's skin, eyes, hair, fabric and armor renderers after visual inspection.",
            "OK");
    }

    private static void SetColor(Material material, string primary, string fallback, Color value)
    {
        if (material.HasProperty(primary)) material.SetColor(primary, value);
        else if (material.HasProperty(fallback)) material.SetColor(fallback, value);
    }

    private static void SetFloat(Material material, string property, float value)
    {
        if (material.HasProperty(property)) material.SetFloat(property, value);
    }

    private static void EnsureFolder()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Characters"))
            AssetDatabase.CreateFolder("Assets", "Characters");
        if (!AssetDatabase.IsValidFolder(Folder))
            AssetDatabase.CreateFolder("Assets/Characters", "Materials");
    }
}
#endif
