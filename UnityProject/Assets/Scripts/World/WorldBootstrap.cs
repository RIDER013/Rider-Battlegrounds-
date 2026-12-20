using UnityEngine;

public sealed class WorldBootstrap : MonoBehaviour
{
    [Header("Terrain blockout")]
    [SerializeField, Min(100f)] private float worldSize = 600f;
    [SerializeField, Range(24, 160)] private int resolution = 96;
    [SerializeField] private float heightScale = 24f;
    [SerializeField] private float noiseScale = 0.012f;
    [SerializeField] private int seed = 613;

    [Header("Temporary materials")]
    [SerializeField] private Color terrainTint = new Color(0.16f, 0.20f, 0.22f);
    [SerializeField] private Color landmarkTint = new Color(0.12f, 0.18f, 0.24f);

    private void Start()
    {
        BuildTerrain();
        BuildLandmarkBlockout();
    }

    private void BuildTerrain()
    {
        GameObject terrain = new GameObject("World_Terrain_Blockout");
        terrain.transform.SetParent(transform, false);

        Mesh mesh = new Mesh { name = "Procedural_Open_World_Terrain" };
        int side = resolution + 1;
        Vector3[] vertices = new Vector3[side * side];
        Vector2[] uv = new Vector2[vertices.Length];
        int[] triangles = new int[resolution * resolution * 6];

        Random.InitState(seed);
        float offsetX = Random.Range(-10000f, 10000f);
        float offsetZ = Random.Range(-10000f, 10000f);

        for (int z = 0; z < side; z++)
        {
            for (int x = 0; x < side; x++)
            {
                int index = z * side + x;
                float nx = (float)x / resolution;
                float nz = (float)z / resolution;
                float broad = Mathf.PerlinNoise((x * worldSize / resolution + offsetX) * noiseScale,
                                                (z * worldSize / resolution + offsetZ) * noiseScale);
                float detail = Mathf.PerlinNoise((x * worldSize / resolution + offsetX) * noiseScale * 3f,
                                                 (z * worldSize / resolution + offsetZ) * noiseScale * 3f);
                float height = (broad * 0.78f + detail * 0.22f) * heightScale;
                vertices[index] = new Vector3((nx - 0.5f) * worldSize, height, (nz - 0.5f) * worldSize);
                uv[index] = new Vector2(nx * 8f, nz * 8f);
            }
        }

        int triangleIndex = 0;
        for (int z = 0; z < resolution; z++)
        {
            for (int x = 0; x < resolution; x++)
            {
                int a = z * side + x;
                int b = a + side;
                triangles[triangleIndex++] = a;
                triangles[triangleIndex++] = b;
                triangles[triangleIndex++] = a + 1;
                triangles[triangleIndex++] = a + 1;
                triangles[triangleIndex++] = b;
                triangles[triangleIndex++] = b + 1;
            }
        }

        mesh.vertices = vertices;
        mesh.uv = uv;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();

        MeshFilter filter = terrain.AddComponent<MeshFilter>();
        filter.sharedMesh = mesh;
        MeshRenderer renderer = terrain.AddComponent<MeshRenderer>();
        renderer.sharedMaterial = CreateMaterial(terrainTint);
        terrain.AddComponent<MeshCollider>().sharedMesh = mesh;
    }

    private void BuildLandmarkBlockout()
    {
        CreateLandmark("Ancient_Ruin_Blockout", new Vector3(-95f, 15f, 80f),
            new Vector3(34f, 30f, 18f), landmarkTint);
        CreateLandmark("Research_Tower_Blockout", new Vector3(115f, 28f, -70f),
            new Vector3(22f, 56f, 22f), new Color(0.18f, 0.28f, 0.34f));
        CreateLandmark("Mountain_Outpost_Blockout", new Vector3(20f, 20f, 170f),
            new Vector3(48f, 40f, 34f), new Color(0.20f, 0.22f, 0.25f));
    }

    private void CreateLandmark(string objectName, Vector3 position, Vector3 scale, Color tint)
    {
        GameObject landmark = GameObject.CreatePrimitive(PrimitiveType.Cube);
        landmark.name = objectName;
        landmark.transform.SetParent(transform, false);
        landmark.transform.localPosition = position;
        landmark.transform.localScale = scale;
        landmark.GetComponent<MeshRenderer>().sharedMaterial = CreateMaterial(tint);
    }

    private static Material CreateMaterial(Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        Material material = new Material(shader);
        material.color = color;
        return material;
    }
}
