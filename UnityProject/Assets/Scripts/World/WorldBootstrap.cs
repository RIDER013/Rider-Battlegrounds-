using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class WorldBootstrap : MonoBehaviour
{
    [Header("World scale")]
    [SerializeField, Min(300f)] private float worldSize = 900f;
    [SerializeField, Range(64, 180)] private int resolution = 128;
    [SerializeField] private float heightScale = 34f;
    [SerializeField] private float noiseScale = 0.008f;
    [SerializeField] private int seed = 613;

    [Header("World palette")]
    [SerializeField] private Color lowland = new Color(0.12f, 0.19f, 0.18f);
    [SerializeField] private Color highland = new Color(0.27f, 0.31f, 0.34f);
    [SerializeField] private Color rockColor = new Color(0.16f, 0.19f, 0.23f);
    [SerializeField] private Color cityColor = new Color(0.10f, 0.15f, 0.21f);

    private readonly List<Material> generatedMaterials = new List<Material>();

    private void Start()
    {
        BuildTerrain();
        BuildRiver();
        BuildRoadNetwork();
        BuildCliffRing();
        BuildForest();
        BuildFuturisticCity();
        BuildAncientRuins();
        BuildResearchOutpost();
    }

    private float HeightAt(float x, float z)
    {
        float broad = Mathf.PerlinNoise((x + 1200f) * noiseScale, (z - 700f) * noiseScale);
        float detail = Mathf.PerlinNoise((x - 340f) * noiseScale * 3.4f, (z + 900f) * noiseScale * 3.4f);
        float ridge = 1f - Mathf.Abs(2f * Mathf.PerlinNoise((x + 80f) * noiseScale * 0.48f, (z - 220f) * noiseScale * 0.48f) - 1f);
        return (broad * 0.70f + detail * 0.12f + ridge * 0.18f) * heightScale;
    }

    private void BuildTerrain()
    {
        // Split the world into independently culled terrain chunks. Each chunk
        // owns three render meshes and one stable high-detail collision mesh.
        const int chunksPerSide = 3;
        float chunkSize = worldSize / chunksPerSide;
        int highSegments = Mathf.Max(16, resolution / chunksPerSide);
        int mediumSegments = Mathf.Max(8, highSegments / 2);
        int lowSegments = Mathf.Max(4, highSegments / 4);
        Material terrainMaterial = CreateTerrainMaterial();

        for (int z = 0; z < chunksPerSide; z++)
        {
            for (int x = 0; x < chunksPerSide; x++)
            {
                float minX = -worldSize * 0.5f + x * chunkSize;
                float minZ = -worldSize * 0.5f + z * chunkSize;
                BuildTerrainChunk(x, z, minX, minZ, chunkSize,
                    highSegments, mediumSegments, lowSegments, terrainMaterial);
            }
        }
    }

    private void BuildTerrainChunk(
        int chunkX, int chunkZ, float minX, float minZ, float chunkSize,
        int highSegments, int mediumSegments, int lowSegments, Material material)
    {
        GameObject chunk = new GameObject("Terrain_Chunk_" + chunkX + "_" + chunkZ);
        chunk.transform.SetParent(transform, false);
        chunk.transform.position = new Vector3(minX + chunkSize * 0.5f, 0f, minZ + chunkSize * 0.5f);

        Mesh highMesh = CreateTerrainChunkMesh(
            "Terrain_High_" + chunkX + "_" + chunkZ, minX, minZ, chunkSize, highSegments);
        Mesh mediumMesh = CreateTerrainChunkMesh(
            "Terrain_Medium_" + chunkX + "_" + chunkZ, minX, minZ, chunkSize, mediumSegments);
        Mesh lowMesh = CreateTerrainChunkMesh(
            "Terrain_Low_" + chunkX + "_" + chunkZ, minX, minZ, chunkSize, lowSegments);

        MeshFilter highFilter = CreateTerrainLodObject(chunk.transform, "LOD0_High", highMesh, material);
        MeshFilter mediumFilter = CreateTerrainLodObject(chunk.transform, "LOD1_Medium", mediumMesh, material);
        MeshFilter lowFilter = CreateTerrainLodObject(chunk.transform, "LOD2_Low", lowMesh, material);

        MeshCollider collider = chunk.AddComponent<MeshCollider>();
        collider.sharedMesh = highMesh;

        LODGroup lodGroup = chunk.AddComponent<LODGroup>();
        lodGroup.fadeMode = LODFadeMode.None;
        lodGroup.animateCrossFading = false;
        lodGroup.SetLODs(new[]
        {
            new LOD(0.55f, new Renderer[] { highFilter.GetComponent<MeshRenderer>() }),
            new LOD(0.22f, new Renderer[] { mediumFilter.GetComponent<MeshRenderer>() }),
            new LOD(0.06f, new Renderer[] { lowFilter.GetComponent<MeshRenderer>() })
        });
        lodGroup.RecalculateBounds();
        lodGroup.size = chunkSize * 1.6f;
    }

    private MeshFilter CreateTerrainLodObject(Transform parent, string objectName, Mesh mesh, Material material)
    {
        GameObject level = new GameObject(objectName);
        level.transform.SetParent(parent, false);
        MeshFilter filter = level.AddComponent<MeshFilter>();
        filter.sharedMesh = mesh;
        MeshRenderer renderer = level.AddComponent<MeshRenderer>();
        renderer.sharedMaterial = material;
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
        renderer.receiveShadows = true;
        return filter;
    }

    private Mesh CreateTerrainChunkMesh(
        string meshName, float minX, float minZ, float chunkSize, int segments)
    {
        Mesh mesh = new Mesh { name = meshName };
        int side = segments + 1;
        Vector3[] vertices = new Vector3[side * side];
        Vector3[] normals = new Vector3[vertices.Length];
        Vector2[] uv = new Vector2[vertices.Length];
        Color[] colors = new Color[vertices.Length];
        int[] triangles = new int[segments * segments * 6];
        float sampleStep = Mathf.Max(0.5f, chunkSize / segments * 0.35f);

        for (int z = 0; z < side; z++)
        {
            for (int x = 0; x < side; x++)
            {
                int index = z * side + x;
                float wx = minX + (float)x / segments * chunkSize;
                float wz = minZ + (float)z / segments * chunkSize;
                float h = HeightAt(wx, wz);
                float left = HeightAt(wx - sampleStep, wz);
                float right = HeightAt(wx + sampleStep, wz);
                float back = HeightAt(wx, wz - sampleStep);
                float forward = HeightAt(wx, wz + sampleStep);

                vertices[index] = new Vector3(wx - (minX + chunkSize * 0.5f), h, wz - (minZ + chunkSize * 0.5f));
                normals[index] = new Vector3(left - right, sampleStep * 2f, back - forward).normalized;
                uv[index] = new Vector2(wx / 75f, wz / 75f);
                float blend = Mathf.InverseLerp(5f, heightScale * 0.88f, h);
                colors[index] = Color.Lerp(lowland, highland, blend);
            }
        }

        int ti = 0;
        for (int z = 0; z < segments; z++)
        {
            for (int x = 0; x < segments; x++)
            {
                int a = z * side + x;
                int b = a + side;
                triangles[ti++] = a;
                triangles[ti++] = b;
                triangles[ti++] = a + 1;
                triangles[ti++] = a + 1;
                triangles[ti++] = b;
                triangles[ti++] = b + 1;
            }
        }

        mesh.vertices = vertices;
        mesh.normals = normals;
        mesh.uv = uv;
        mesh.colors = colors;
        mesh.triangles = triangles;
        mesh.RecalculateBounds();
        return mesh;
    }

    private Material CreateTerrainMaterial()
    {
        Shader terrainShader = Shader.Find("RIDER/WorldTerrain");
        if (terrainShader != null)
        {
            Material material = new Material(terrainShader);
            material.SetColor("_BaseColor", Color.white);
            material.SetFloat("_Metallic", 0.04f);
            material.SetFloat("_Smoothness", 0.32f);
            material.enableInstancing = true;
            generatedMaterials.Add(material);
            return material;
        }

        Debug.LogWarning("RIDER/WorldTerrain shader not found; using the URP/Lit fallback. Vertex-color terrain blending will be unavailable.");
        return CreateMaterial(Color.white, 0f);
    }

    private void BuildRiver()
    {
        List<Vector3> points = new List<Vector3>();
        for (int i = 0; i <= 40; i++)
        {
            float z = -worldSize * 0.46f + i * worldSize * 0.92f / 40f;
            float x = Mathf.Sin(i * 0.34f) * 42f + Mathf.Sin(i * 0.11f) * 24f;
            points.Add(new Vector3(x, HeightAt(x, z) + 0.55f, z));
        }
        CreateRibbon("Azure_River", points, 15f, new Color(0.025f, 0.31f, 0.48f), true);
    }

    private void BuildRoadNetwork()
    {
        List<Vector3> mainRoad = new List<Vector3>();
        for (int i = 0; i <= 24; i++)
        {
            float z = -worldSize * 0.44f + i * worldSize * 0.88f / 24f;
            float x = -115f + Mathf.Sin(i * 0.22f) * 18f;
            mainRoad.Add(new Vector3(x, HeightAt(x, z) + 0.22f, z));
        }
        CreateRibbon("Main_Exploration_Road", mainRoad, 10f, new Color(0.075f, 0.09f, 0.12f), false);
    }

    private void BuildCliffRing()
    {
        for (int i = 0; i < 52; i++)
        {
            float angle = i * Mathf.PI * 2f / 52f;
            float radius = worldSize * 0.47f + Mathf.Sin(i * 1.7f) * 18f;
            Vector3 p = new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius);
            p.y = HeightAt(p.x, p.z) + 12f;
            GameObject cliff = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            cliff.name = "Perimeter_Rock_Cliff";
            cliff.transform.SetParent(transform, false);
            cliff.transform.position = p;
            cliff.transform.rotation = Quaternion.Euler(i * 13f, i * 29f, i * 7f);
            float size = Random.Range(24f, 48f);
            cliff.transform.localScale = new Vector3(size, size * Random.Range(1.1f, 2.2f), size * 0.72f);
            cliff.GetComponent<MeshRenderer>().sharedMaterial = CreateMaterial(rockColor * Random.Range(0.75f, 1.15f), 0f);
            Destroy(cliff.GetComponent<SphereCollider>());
            WorldDistanceVisibility cliffVisibility = cliff.AddComponent<WorldDistanceVisibility>();
            cliffVisibility.Configure(460f, 35f);
        }
    }

    private void BuildForest()
    {
        Random.InitState(seed);
        for (int i = 0; i < 190; i++)
        {
            float x = Random.Range(-worldSize * 0.42f, worldSize * 0.42f);
            float z = Random.Range(-worldSize * 0.42f, worldSize * 0.42f);
            if (Mathf.Abs(x + 115f) < 45f || Mathf.Abs(x) < 22f) continue;
            Vector3 p = new Vector3(x, HeightAt(x, z), z);
            float scale = Random.Range(0.75f, 1.6f);
            GameObject treeRoot = new GameObject("Forest_Tree_Visibility_Group");
            treeRoot.transform.SetParent(transform, false);
            treeRoot.transform.position = p;
            WorldDistanceVisibility treeVisibility = treeRoot.AddComponent<WorldDistanceVisibility>();

            GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            trunk.name = "Forest_Tree_Trunk";
            trunk.transform.SetParent(treeRoot.transform, false);
            trunk.transform.position = p + Vector3.up * (2.2f * scale);
            trunk.transform.localScale = new Vector3(0.42f, 2.2f, 0.42f) * scale;
            trunk.GetComponent<MeshRenderer>().sharedMaterial = CreateMaterial(new Color(0.19f, 0.13f, 0.10f), 0f);
            Destroy(trunk.GetComponent<Collider>());

            GameObject crown = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            crown.name = "Pine_Canopy";
            crown.transform.SetParent(treeRoot.transform, false);
            crown.transform.position = p + Vector3.up * (5.4f * scale);
            crown.transform.localScale = new Vector3(3.5f, 5.2f, 3.5f) * scale;
            crown.GetComponent<MeshRenderer>().sharedMaterial = CreateMaterial(new Color(0.055f, 0.20f, 0.16f), 0f);
            Destroy(crown.GetComponent<Collider>());
            treeVisibility.Configure(190f, 30f);
        }
    }

    private void BuildFuturisticCity()
    {
        Vector3[] sites =
        {
            new Vector3(185f, 0f, -190f), new Vector3(245f, 0f, -120f),
            new Vector3(165f, 0f, -65f), new Vector3(270f, 0f, -5f),
            new Vector3(190f, 0f, 70f), new Vector3(305f, 0f, 115f),
            new Vector3(125f, 0f, 145f), new Vector3(245f, 0f, 205f)
        };

        Material glass = CreateMaterial(new Color(0.035f, 0.085f, 0.13f), 0.12f);
        Material windowGlow = CreateMaterial(new Color(0.10f, 0.62f, 0.88f), 1.15f);
        Material trim = CreateMaterial(new Color(0.22f, 0.31f, 0.39f), 0.05f);
        Material warmWindows = CreateMaterial(new Color(0.95f, 0.48f, 0.18f), 0.75f);

        for (int i = 0; i < sites.Length; i++)
        {
            Vector3 p = sites[i];
            p.y = HeightAt(p.x, p.z);
            float h = 34f + (i % 4) * 14f;
            float w = 18f + (i % 3) * 5f;

            GameObject tower = GameObject.CreatePrimitive(PrimitiveType.Cube);
            tower.name = "Neo_City_Tower_" + (i + 1);
            tower.transform.SetParent(transform, false);
            tower.transform.position = p + Vector3.up * h * 0.5f;
            tower.transform.localScale = new Vector3(w, h, w);
            tower.GetComponent<MeshRenderer>().sharedMaterial = glass;
            WorldDistanceVisibility towerVisibility = tower.AddComponent<WorldDistanceVisibility>();
            towerVisibility.Configure(330f, 45f);

            GameObject podium = GameObject.CreatePrimitive(PrimitiveType.Cube);
            podium.name = "Tower_Architectural_Podium";
            podium.transform.SetParent(tower.transform, false);
            podium.transform.localPosition = new Vector3(0f, -0.43f, 0f);
            podium.transform.localScale = new Vector3(1.42f, 0.16f, 1.42f);
            podium.GetComponent<MeshRenderer>().sharedMaterial = trim;

            // Repeated illuminated facade panels give each tower a readable
            // architectural scale while keeping the procedural scene lightweight.
            for (int floor = 0; floor < 5; floor++)
            {
                float y = -0.34f + floor * 0.16f;
                for (int side = 0; side < 4; side++)
                {
                    GameObject band = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    band.name = "Facade_Window_Band";
                    band.transform.SetParent(tower.transform, false);
                    band.transform.localRotation = Quaternion.Euler(0f, side * 90f, 0f);
                    band.transform.localPosition = new Vector3(0f, y, 0.501f);
                    band.transform.localScale = new Vector3(0.78f, 0.035f, 0.012f);
                    band.GetComponent<MeshRenderer>().sharedMaterial =
                        ((floor + i) % 4 == 0) ? warmWindows : windowGlow;
                    Destroy(band.GetComponent<Collider>());
                }
            }

            for (int fin = 0; fin < 4; fin++)
            {
                GameObject verticalFin = GameObject.CreatePrimitive(PrimitiveType.Cube);
                verticalFin.name = "Tower_Exterior_Vertical_Fin";
                verticalFin.transform.SetParent(tower.transform, false);
                float angle = fin * 90f;
                verticalFin.transform.localRotation = Quaternion.Euler(0f, angle, 0f);
                verticalFin.transform.localPosition = new Vector3(w * 0.43f, 0f, w * 0.43f);
                verticalFin.transform.localScale = new Vector3(0.16f, 1.04f, 0.16f);
                verticalFin.GetComponent<MeshRenderer>().sharedMaterial = trim;
                Destroy(verticalFin.GetComponent<Collider>());
            }

            GameObject crown = GameObject.CreatePrimitive(PrimitiveType.Cube);
            crown.name = "Tower_Roof_Emitter";
            crown.transform.SetParent(tower.transform, false);
            crown.transform.localPosition = new Vector3(0f, 0.53f, 0f);
            crown.transform.localScale = new Vector3(0.7f, 0.12f, 0.7f);
            crown.GetComponent<MeshRenderer>().sharedMaterial = windowGlow;
            Destroy(crown.GetComponent<Collider>());
            towerVisibility.Configure(330f, 45f);
        }
    }

    private void BuildAncientRuins()
    {
        Vector3 p = new Vector3(-170f, HeightAt(-170f, 90f), 90f);
        GameObject ruinsRoot = new GameObject("Ancient_Ruins_Visibility_Group");
        ruinsRoot.transform.SetParent(transform, false);
        ruinsRoot.transform.position = p;
        WorldDistanceVisibility ruinsVisibility = ruinsRoot.AddComponent<WorldDistanceVisibility>();
        Material stone = CreateMaterial(new Color(0.23f, 0.25f, 0.28f), 0f);
        for (int i = 0; i < 3; i++)
        {
            GameObject pillar = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pillar.name = "Ancient_Ruin_Pillar";
            pillar.transform.SetParent(ruinsRoot.transform, false);
            pillar.transform.position = p + new Vector3(i * 15f, 7f, 0f);
            pillar.transform.localScale = new Vector3(3.2f, 14f, 3.5f);
            pillar.GetComponent<MeshRenderer>().sharedMaterial = stone;
        }
        GameObject lintel = GameObject.CreatePrimitive(PrimitiveType.Cube);
        lintel.name = "Ancient_Ruin_Arch_Lintel";
        lintel.transform.SetParent(ruinsRoot.transform, false);
        lintel.transform.position = p + new Vector3(15f, 14.8f, 0f);
        lintel.transform.localScale = new Vector3(33f, 3.2f, 4f);
        lintel.GetComponent<MeshRenderer>().sharedMaterial = stone;
        ruinsVisibility.Configure(240f, 35f);
    }

    private void BuildResearchOutpost()
    {
        Vector3 p = new Vector3(-255f, HeightAt(-255f, -175f), -175f);
        GameObject lab = GameObject.CreatePrimitive(PrimitiveType.Cube);
        lab.name = "Abandoned_Research_Lab";
        lab.transform.SetParent(transform, false);
        lab.transform.position = p + new Vector3(0f, 8f, 0f);
        lab.transform.localScale = new Vector3(42f, 16f, 30f);
        lab.GetComponent<MeshRenderer>().sharedMaterial = CreateMaterial(new Color(0.11f, 0.18f, 0.23f), 0f);
        WorldDistanceVisibility labVisibility = lab.AddComponent<WorldDistanceVisibility>();
        GameObject beacon = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        beacon.name = "Research_Beacon";
        beacon.transform.SetParent(lab.transform, false);
        beacon.transform.localPosition = new Vector3(0f, 1.15f, 0f);
        beacon.transform.localScale = new Vector3(0.7f, 1.4f, 0.7f);
        beacon.GetComponent<MeshRenderer>().sharedMaterial = CreateMaterial(new Color(0.05f, 0.65f, 0.95f), 2.8f);
        labVisibility.Configure(310f, 40f);
    }

    private void CreateRibbon(string objectName, List<Vector3> points, float width, Color tint, bool transparent)
    {
        List<Vector3> vertices = new List<Vector3>();
        List<int> triangles = new List<int>();
        for (int i = 0; i < points.Count; i++)
        {
            Vector3 tangent = i == points.Count - 1 ? points[i] - points[i - 1] : points[i + 1] - points[i];
            Vector3 side = Vector3.Cross(tangent.normalized, Vector3.up).normalized * width * 0.5f;
            vertices.Add(points[i] - side);
            vertices.Add(points[i] + side);
            if (i < points.Count - 1)
            {
                int a = i * 2;
                triangles.Add(a); triangles.Add(a + 2); triangles.Add(a + 1);
                triangles.Add(a + 1); triangles.Add(a + 2); triangles.Add(a + 3);
            }
        }
        Mesh mesh = new Mesh { name = objectName + "_Mesh" };
        mesh.SetVertices(vertices);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateNormals();
        GameObject ribbon = new GameObject(objectName);
        ribbon.transform.SetParent(transform, false);
        ribbon.AddComponent<MeshFilter>().sharedMesh = mesh;
        MeshRenderer renderer = ribbon.AddComponent<MeshRenderer>();
        renderer.sharedMaterial = CreateMaterial(tint, transparent ? 0.18f : 0f, transparent);
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    }

    private Material CreateMaterial(Color color, float emission, bool transparent = false)
    {
        // Prefer URP/Lit so generated world materials render correctly in the
        // project's Universal Render Pipeline; keep a built-in fallback for editor previews.
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader == null)
        {
            Debug.LogError("RIDER could not find a compatible material shader.");
            return null;
        }

        Material material = new Material(shader);
        material.color = transparent ? new Color(color.r, color.g, color.b, 0.78f) : color;
        material.enableInstancing = true;

        if (material.HasProperty("_Metallic"))
            material.SetFloat("_Metallic", transparent ? 0.08f : 0.22f);
        if (material.HasProperty("_Smoothness"))
            material.SetFloat("_Smoothness", transparent ? 0.92f : 0.62f);

        if (transparent)
        {
            // URP transparent surface settings for the river ribbon.
            if (material.HasProperty("_Surface")) material.SetFloat("_Surface", 1f);
            if (material.HasProperty("_Blend")) material.SetFloat("_Blend", 0f);
            if (material.HasProperty("_SrcBlend")) material.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            if (material.HasProperty("_DstBlend")) material.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            if (material.HasProperty("_ZWrite")) material.SetFloat("_ZWrite", 0f);
            material.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
            material.SetOverrideTag("RenderType", "Transparent");
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.DisableKeyword("_SURFACE_TYPE_OPAQUE");
        }

        if (emission > 0f)
        {
            material.EnableKeyword("_EMISSION");
            if (material.HasProperty("_EmissionColor"))
                material.SetColor("_EmissionColor", color * emission);
        }

        generatedMaterials.Add(material);
        return material;
    }

    private void OnDestroy()
    {
        foreach (Material material in generatedMaterials)
            if (material != null) Destroy(material);
    }
}
