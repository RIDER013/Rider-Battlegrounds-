#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class RiderCharacterTextureOptimizer
{
    private const string RootFolder = "Assets/Characters";

    [MenuItem("RIDER/Characters/Analyze Character Textures")]
    public static void Analyze()
    {
        List<string> report = new List<string>();
        int total = 0;
        int highDetail = 0;
        int standard = 0;

        foreach (string guid in AssetDatabase.FindAssets("t:Texture", new[] { RootFolder }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (!IsImageFile(path)) continue;
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) continue;

            bool faceOrSkin = IsHighDetailTexture(Path.GetFileNameWithoutExtension(path));
            total++;
            if (faceOrSkin) highDetail++; else standard++;
            report.Add(Path.GetFileName(path) + " | current max: " + importer.maxTextureSize +
                " | suggested max: " + (faceOrSkin ? 2048 : 1024) +
                " | mipmaps: " + (importer.mipmapEnabled ? "ON" : "OFF") +
                " | compression: " + importer.textureCompression);
        }

        string summary = "Character textures found: " + total +
            "\nFace/skin detail candidates (2048 max): " + highDetail +
            "\nOther character textures (1024 max): " + standard +
            "\n\n" + (report.Count == 0 ? "No external image textures found under " + RootFolder + "." :
            string.Join("\n", report.ToArray()));
        Debug.Log("RIDER CHARACTER TEXTURE ANALYSIS\n" + summary);
        EditorUtility.DisplayDialog("RIDER Texture Analysis",
            "Found " + total + " character image textures. Full details are in the Console.\n\n" +
            "Analysis does not modify any assets.",
            "OK");
    }

    [MenuItem("RIDER/Characters/Apply Mobile Character Texture Profile")]
    public static void ApplyMobileProfile()
    {
        if (!EditorUtility.DisplayDialog("Apply Character Texture Profile",
            "This updates import settings for image textures under " + RootFolder +
            ": face/skin-named textures get a 2048 maximum; other textures get 1024. " +
            "Mipmaps are enabled and texture compression is set to Compressed. Source image files are not changed.",
            "Apply Profile", "Cancel"))
            return;

        int updated = 0;
        int skipped = 0;
        foreach (string guid in AssetDatabase.FindAssets("t:Texture", new[] { RootFolder }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (!IsImageFile(path)) continue;
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) { skipped++; continue; }

            bool faceOrSkin = IsHighDetailTexture(Path.GetFileNameWithoutExtension(path));
            importer.maxTextureSize = faceOrSkin ? 2048 : 1024;
            importer.mipmapEnabled = true;
            importer.textureCompression = TextureImporterCompression.Compressed;
            importer.compressionQuality = 50;
            importer.SaveAndReimport();
            updated++;
        }

        AssetDatabase.SaveAssets();
        Debug.Log("RIDER mobile character texture profile applied. Updated: " + updated + ", skipped: " + skipped +
            ". Review visual quality and profile memory/GPU usage on the target Android device.");
        EditorUtility.DisplayDialog("RIDER Texture Profile",
            "Updated " + updated + " character textures. Skipped: " + skipped +
            ". Check skin/face detail, hair edges and material appearance in Unity before finalizing.",
            "OK");
    }

    private static bool IsHighDetailTexture(string name)
    {
        string lower = name.ToLowerInvariant();
        return lower.Contains("face") || lower.Contains("skin") || lower.Contains("head");
    }

    private static bool IsImageFile(string path)
    {
        string extension = Path.GetExtension(path).ToLowerInvariant();
        return extension == ".png" || extension == ".jpg" || extension == ".jpeg" ||
            extension == ".tga" || extension == ".tif" || extension == ".tiff" ||
            extension == ".psd" || extension == ".exr" || extension == ".bmp";
    }
}
#endif
