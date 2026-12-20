#if UNITY_EDITOR
using System.Text;
using UnityEditor;
using UnityEngine;

public static class RiderCharacterMeshOptimizer
{
    [MenuItem("RIDER/Characters/Analyze Selected Character Mesh")]
    public static void AnalyzeSelectedMesh()
    {
        string path = GetSelectedAssetPath();
        if (string.IsNullOrEmpty(path)) return;

        ModelImporter importer = AssetImporter.GetAtPath(path) as ModelImporter;
        Mesh[] meshes = AssetDatabase.LoadAllAssetsAtPath(path) as Mesh[];
        Object[] assets = AssetDatabase.LoadAllAssetsAtPath(path);
        var report = new StringBuilder();
        report.AppendLine("RIDER CHARACTER MESH REPORT");
        report.AppendLine("Asset: " + path);

        if (importer != null)
        {
            report.AppendLine("Mesh compression: " + importer.meshCompression);
            report.AppendLine("Optimize mesh polygons: " + importer.optimizeMeshPolygons);
            report.AppendLine("Optimize mesh vertices: " + importer.optimizeMeshVertices);
            report.AppendLine("Read/Write enabled: " + importer.isReadable);
            report.AppendLine("Import blend shapes: " + importer.importBlendShapes);
        }

        int meshCount = 0;
        foreach (Object asset in assets)
        {
            Mesh mesh = asset as Mesh;
            if (mesh == null) continue;
            meshCount++;
            report.AppendLine();
            report.AppendLine("Mesh: " + mesh.name);
            report.AppendLine("  Vertices: " + mesh.vertexCount);
            report.AppendLine("  Submeshes: " + mesh.subMeshCount);
            report.AppendLine("  Triangles: " + GetTriangleCount(mesh));
            report.AppendLine("  Blend shapes: " + mesh.blendShapeCount);
            report.AppendLine("  Index format: " + mesh.indexFormat);
            report.AppendLine("  Bounds size: " + mesh.bounds.size);
        }

        if (meshCount == 0)
            report.AppendLine("No Mesh asset was found at this path. Select an imported FBX model asset.");
        report.AppendLine();
        report.AppendLine("Analysis only. Counts do not determine visual quality or runtime cost by themselves.");
        Debug.Log(report.ToString());
        EditorUtility.DisplayDialog("RIDER Character Mesh Analysis", report.ToString(), "OK");
    }

    [MenuItem("RIDER/Characters/Apply Safe Mesh Import Optimization")]
    public static void ApplySafeMeshImportOptimization()
    {
        string path = GetSelectedAssetPath();
        if (string.IsNullOrEmpty(path)) return;

        ModelImporter importer = AssetImporter.GetAtPath(path) as ModelImporter;
        if (importer == null)
        {
            EditorUtility.DisplayDialog("RIDER Mesh Optimization",
                "Select an FBX model asset. This command does not edit standalone mesh files.", "OK");
            return;
        }

        if (!EditorUtility.DisplayDialog("Confirm Mesh Import Optimization",
            "Selected FBX sathi:\n\n" +
            "• Optimize Mesh Polygons: On\n" +
            "• Optimize Mesh Vertices: On\n" +
            "• Preserve current mesh compression setting\n" +
            "• Preserve Read/Write, blend shapes, rig and animation import settings\n\n" +
            "Unity FBX reimport hoil. Continue?",
            "Optimize & Reimport", "Cancel")) return;

        importer.optimizeMeshPolygons = true;
        importer.optimizeMeshVertices = true;
        importer.SaveAndReimport();
        EditorUtility.DisplayDialog("RIDER Mesh Optimization",
            "Mesh import optimization enabled and FBX reimport requested. Check the Console and compare the character in Unity.", "OK");
    }

    private static string GetSelectedAssetPath()
    {
        Object selected = Selection.activeObject;
        string path = selected != null ? AssetDatabase.GetAssetPath(selected) : null;
        if (string.IsNullOrEmpty(path) || !path.EndsWith(".fbx", System.StringComparison.OrdinalIgnoreCase))
        {
            EditorUtility.DisplayDialog("RIDER Character Mesh",
                "Project window madhun character FBX asset select kara, mag command run kara.", "OK");
            return null;
        }
        return path;
    }

    private static long GetTriangleCount(Mesh mesh)
    {
        long total = 0;
        for (int i = 0; i < mesh.subMeshCount; i++)
        {
            if (mesh.GetTopology(i) == MeshTopology.Triangles)
                total += (long)mesh.GetIndexCount(i) / 3L;
        }
        return total;
    }
}
#endif
