#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class RiderCharacterPipelineValidator
{
    private const string SourceFolder = "Assets/Characters/Player/Source";

    [MenuItem("RIDER/Characters/Validate Human Character Source")]
    public static void ValidateHumanCharacterSource()
    {
        if (!AssetDatabase.IsValidFolder(SourceFolder))
        {
            ShowReport("RIDER Character Validation",
                "SOURCE FOLDER MISSING\n" + SourceFolder +
                "\n\nCreate the folder and place a licensed humanoid FBX inside it. No character asset is currently available to validate.");
            return;
        }

        string[] modelPaths = AssetDatabase.FindAssets("t:Model", new[] { SourceFolder })
            .Select(AssetDatabase.GUIDToAssetPath)
            .Where(path => path.EndsWith(".fbx", StringComparison.OrdinalIgnoreCase))
            .ToArray();

        if (modelPaths.Length == 0)
        {
            ShowReport("RIDER Character Validation",
                "NO FBX FOUND\n\nAdd a licensed humanoid FBX to " + SourceFolder +
                ". The validator will not treat the capsule fallback as a finished human character.");
            return;
        }

        var report = new System.Text.StringBuilder();
        report.AppendLine("RIDER HUMAN CHARACTER SOURCE CHECK");
        report.AppendLine("FBX files found: " + modelPaths.Length);
        report.AppendLine();

        foreach (string path in modelPaths)
        {
            ModelImporter importer = AssetImporter.GetAtPath(path) as ModelImporter;
            GameObject model = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            Avatar avatar = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Avatar>().FirstOrDefault();
            AnimationClip[] clips = AssetDatabase.LoadAllAssetsAtPath(path)
                .OfType<AnimationClip>()
                .Where(clip => !clip.name.StartsWith("__preview__", StringComparison.OrdinalIgnoreCase))
                .ToArray();
            Material[] materials = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Material>().ToArray();
            string[] dependencies = AssetDatabase.GetDependencies(path, true);
            int textureCount = dependencies.Count(IsTexturePath);

            bool humanoid = importer != null &&
                importer.animationType == ModelImporterAnimationType.Human &&
                avatar != null && avatar.isValid && avatar.isHuman;
            bool hasIdle = HasClip(clips, "idle", "stand");
            bool hasWalk = HasClip(clips, "walk");
            bool hasRun = HasClip(clips, "run", "sprint");
            bool hasJump = HasClip(clips, "jump");
            bool hasFall = HasClip(clips, "fall");
            bool hasLand = HasClip(clips, "land");

            report.AppendLine("FILE: " + path);
            report.AppendLine("  Model loaded: " + (model != null ? "YES" : "NO"));
            report.AppendLine("  Valid Humanoid avatar: " + (humanoid ? "YES" : "NO"));
            report.AppendLine("  Animation clips: " + clips.Length);
            report.AppendLine("  Idle/Stand: " + YesNo(hasIdle) + " | Walk: " + YesNo(hasWalk) +
                " | Run/Sprint: " + YesNo(hasRun));
            report.AppendLine("  Jump: " + YesNo(hasJump) + " | Fall: " + YesNo(hasFall) +
                " | Land: " + YesNo(hasLand));
            report.AppendLine("  Imported materials: " + materials.Length + " | Texture dependencies: " + textureCount);

            if (materials.Length > 0)
            {
                string shaderNames = string.Join(", ", materials.Select(m =>
                    m != null && m.shader != null ? m.shader.name : "Missing Shader").Distinct().ToArray());
                report.AppendLine("  Material shaders: " + shaderNames);
            }

            if (!humanoid) report.AppendLine("  ACTION: Set Rig > Animation Type to Humanoid and configure a valid Avatar.");
            if (!hasIdle) report.AppendLine("  ACTION: Add an Idle or Stand animation clip; the prefab builder requires one.");
            if (materials.Length == 0) report.AppendLine("  CHECK: No embedded materials found; verify external material/texture files and import settings.");
            report.AppendLine();
        }

        report.AppendLine("This is an import/source check only. It does not prove visual realism, animation quality, shader correctness, or Android performance.");
        ShowReport("RIDER Character Validation", report.ToString());
    }

    private static bool HasClip(AnimationClip[] clips, params string[] keywords)
    {
        return clips.Any(clip => keywords.Any(keyword =>
            clip.name.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0));
    }

    private static bool IsTexturePath(string path)
    {
        string extension = System.IO.Path.GetExtension(path).ToLowerInvariant();
        return extension == ".png" || extension == ".jpg" || extension == ".jpeg" ||
            extension == ".tga" || extension == ".tif" || extension == ".tiff" ||
            extension == ".psd" || extension == ".exr" || extension == ".bmp";
    }

    private static string YesNo(bool value)
    {
        return value ? "YES" : "NO";
    }

    private static void ShowReport(string title, string message)
    {
        Debug.Log(message);
        EditorUtility.DisplayDialog(title, message, "OK");
    }
}
#endif
