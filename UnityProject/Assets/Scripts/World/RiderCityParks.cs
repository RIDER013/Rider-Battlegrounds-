using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

[DisallowMultipleComponent]
public sealed class RiderCityParks : MonoBehaviour
{
    [Header("Park layout")]
    [SerializeField, Range(1, 4)] private int parkCount = 2;
    [SerializeField, Range(4, 12)] private int treesPerPark = 7;
    [SerializeField, Range(3, 10)] private int shrubsPerPark = 6;
    [SerializeField] private float cityCenterX = 220f;
    [SerializeField] private float cityCenterZ = 12f;

    private readonly List<Material> ownedMaterials = new List<Material>();
    private Material groundMaterial;
    private Material pathMaterial;
    private Material trunkMaterial;
    private Material foliageMaterial;
    private Material shrubMaterial;
    private Material stoneMaterial;
    private Material waterMaterial;
    private Material accentMaterial;

    private void Start()
    {
        groundMaterial = MakeMaterial(new Color(0.12f, 0.25f, 0.17f), 0.02f, false);
        pathMaterial = MakeMaterial(new Color(0.24f, 0.29f, 0.31f), 0.08f, false);
        trunkMaterial = MakeMaterial(new Color(0.20f, 0.13f, 0.09f), 0.02f, false);
        foliageMaterial = MakeMaterial(new Color(0.12f, 0.38f, 0.25f), 0.08f, false);
        shrubMaterial = MakeMaterial(new Color(0.20f, 0.48f, 0.28f), 0.04f, false);
        stoneMaterial = MakeMaterial(new Color(0.30f, 0.38f, 0.42f), 0.18f, false);
        waterMaterial = MakeMaterial(new Color(0.02f, 0.42f, 0.58f), 1.0f, true);
        accentMaterial = MakeMaterial(new Color(0.02f, 0.72f, 1f), 2.0f, true);

        for (int i = 0; i < parkCount; i++)
        {
            float side = (i % 2 == 0) ? -1f : 1f;
            float z = cityCenterZ + (i / 2) * 190f;
            BuildPark(i + 1, cityCenterX + side * 58f, z);
        }
    }

    private void BuildPark(int index, float centerX, float centerZ)
    {
        Vector3 center = GroundPoint(centerX, centerZ);
        GameObject root = CreateRoot("Futuristic_City_Park_" + index, center, 310f, 45f);

        Part(root.transform, "Park_Landscape_Pad", Vector3.up * 0.10f,
            new Vector3(44f, 0.20f, 54f), groundMaterial);
        Part(root.transform, "Central_Walkway", new Vector3(0f, 0.23f, 0f),
            new Vector3(5.5f, 0.12f, 48f), pathMaterial);
        Part(root.transform, "Cross_Walkway", new Vector3(0f, 0.24f, 0f),
            new Vector3(38f, 0.12f, 4.2f), pathMaterial);

        for (int i = 0; i < treesPerPark; i++)
        {
            float x = ((i % 3) - 1) * 13f;
            float z = -18f + (i / 3) * 16f;
            if (Mathf.Abs(x) < 1f) x += (i % 2 == 0) ? -8f : 8f;
            BuildTree(root.transform, new Vector3(x, 0.25f, z), 0.85f + (i % 3) * 0.12f);
        }

        for (int i = 0; i < shrubsPerPark; i++)
        {
            float x = (i % 2 == 0) ? -17f : 17f;
            float z = -19f + i * 7f;
            BuildShrub(root.transform, new Vector3(x, 0.25f, z));
        }

        BuildFountain(root.transform, new Vector3(0f, 0.25f, 0f));
        BuildParkLighting(root.transform, new Vector3(-16f, 0.25f, -20f));
        BuildParkLighting(root.transform, new Vector3(16f, 0.25f, 20f));
        BuildParkBench(root.transform, new Vector3(-8f, 0.25f, 15f), 90f);
        BuildParkBench(root.transform, new Vector3(8f, 0.25f, -15f), -90f);

        AddLabel(root.transform, "NEXUS GREEN", new Vector3(0f, 2.8f, -25f), 0.22f);
    }

    private void BuildTree(Transform parent, Vector3 position, float scale)
    {
        GameObject tree = new GameObject("Park_Tree");
        tree.transform.SetParent(parent, false);
        tree.transform.localPosition = position;
        tree.transform.localScale = Vector3.one * scale;

        Part(tree.transform, "Tree_Trunk", new Vector3(0f, 2.1f, 0f),
            new Vector3(0.62f, 4.2f, 0.62f), trunkMaterial);
        Part(tree.transform, "Lower_Canopy", new Vector3(0f, 4.1f, 0f),
            new Vector3(4.2f, 3.4f, 4.2f), foliageMaterial, PrimitiveType.Sphere);
        Part(tree.transform, "Upper_Canopy", new Vector3(0f, 5.5f, 0f),
            new Vector3(2.8f, 2.6f, 2.8f), shrubMaterial, PrimitiveType.Sphere);
    }

    private void BuildShrub(Transform parent, Vector3 position)
    {
        Part(parent, "Landscape_Shrub", position + Vector3.up * 0.65f,
            new Vector3(2.8f, 1.3f, 2.1f), shrubMaterial, PrimitiveType.Sphere);
    }

    private void BuildFountain(Transform parent, Vector3 position)
    {
        Part(parent, "Fountain_Basin", position + Vector3.up * 0.28f,
            new Vector3(7.0f, 0.55f, 7.0f), stoneMaterial, PrimitiveType.Cylinder);
        Part(parent, "Fountain_Water", position + Vector3.up * 0.58f,
            new Vector3(5.8f, 0.10f, 5.8f), waterMaterial, PrimitiveType.Cylinder);
        Part(parent, "Fountain_Center_Pillar", position + Vector3.up * 1.0f,
            new Vector3(0.55f, 1.0f, 0.55f), stoneMaterial, PrimitiveType.Cylinder);
        Part(parent, "Fountain_Glow_Ring", position + Vector3.up * 1.52f,
            new Vector3(1.2f, 0.12f, 1.2f), accentMaterial, PrimitiveType.Cylinder);
        Part(parent, "Fountain_Upper_Bowl", position + Vector3.up * 1.72f,
            new Vector3(2.2f, 0.22f, 2.2f), stoneMaterial, PrimitiveType.Cylinder);
    }

    private void BuildParkLighting(Transform parent, Vector3 position)
    {
        Part(parent, "Park_Light_Pole", position + new Vector3(0f, 2.0f, 0f),
            new Vector3(0.16f, 4f, 0.16f), stoneMaterial);
        Part(parent, "Park_Light_Head", position + new Vector3(0f, 4.05f, 0f),
            new Vector3(0.9f, 0.18f, 0.9f), accentMaterial);
    }

    private void BuildParkBench(Transform parent, Vector3 position, float yaw)
    {
        GameObject bench = new GameObject("Park_Bench");
        bench.transform.SetParent(parent, false);
        bench.transform.localPosition = position;
        bench.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
        Part(bench.transform, "Seat", new Vector3(0f, 0.7f, 0f),
            new Vector3(2.7f, 0.18f, 0.72f), stoneMaterial);
        Part(bench.transform, "Back", new Vector3(0f, 1.15f, 0.30f),
            new Vector3(2.7f, 0.8f, 0.14f), trunkMaterial);
        Part(bench.transform, "Support_Left", new Vector3(-1f, 0.35f, 0f),
            new Vector3(0.14f, 0.7f, 0.58f), darkSupportMaterial);
        Part(bench.transform, "Support_Right", new Vector3(1f, 0.35f, 0f),
            new Vector3(0.14f, 0.7f, 0.58f), darkSupportMaterial);
    }

    private Material darkSupportMaterial => trunkMaterial;

    private GameObject CreateRoot(string objectName, Vector3 position, float visibleDistance, float interval)
    {
        GameObject root = new GameObject(objectName);
        root.transform.SetParent(transform, false);
        root.transform.position = position;
        root.AddComponent<WorldDistanceVisibility>().Configure(visibleDistance, interval);
        return root;
    }

    private void Part(Transform parent, string partName, Vector3 localPosition,
        Vector3 localScale, Material material, PrimitiveType primitive = PrimitiveType.Cube)
    {
        GameObject part = GameObject.CreatePrimitive(primitive);
        part.name = partName;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPosition;
        part.transform.localScale = localScale;
        Renderer renderer = part.GetComponent<Renderer>();
        renderer.sharedMaterial = material;
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        renderer.receiveShadows = false;
        Collider collider = part.GetComponent<Collider>();
        if (collider != null) Destroy(collider);
    }

    private void AddLabel(Transform parent, string value, Vector3 localPosition, float size)
    {
        GameObject labelObject = new GameObject("Park_District_Label");
        labelObject.transform.SetParent(parent, false);
        labelObject.transform.localPosition = localPosition;
        TextMesh label = labelObject.AddComponent<TextMesh>();
        label.text = value;
        label.anchor = TextAnchor.MiddleCenter;
        label.alignment = TextAlignment.Center;
        label.characterSize = size;
        label.fontSize = 48;
        label.color = new Color(0.42f, 0.92f, 1f);
        labelObject.GetComponent<MeshRenderer>().sharedMaterial = accentMaterial;
    }

    private Material MakeMaterial(Color color, float emission, bool emissive)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader == null)
        {
            Debug.LogWarning("RIDER parks could not find a supported shader.");
            return null;
        }
        Material material = new Material(shader);
        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
        else material.color = color;
        if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", 0.12f);
        if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", 0.48f);
        if (emissive && material.HasProperty("_EmissionColor"))
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", color * emission);
        }
        material.enableInstancing = true;
        ownedMaterials.Add(material);
        return material;
    }

    private static Vector3 GroundPoint(float x, float z)
    {
        return new Vector3(x, HeightAt(x, z) + 0.06f, z);
    }

    private static float HeightAt(float x, float z)
    {
        const float noiseScale = 0.008f;
        const float heightScale = 34f;
        float broad = Mathf.PerlinNoise((x + 1200f) * noiseScale, (z - 700f) * noiseScale);
        float detail = Mathf.PerlinNoise((x - 340f) * noiseScale * 3.4f, (z + 900f) * noiseScale * 3.4f);
        float ridge = 1f - Mathf.Abs(2f * Mathf.PerlinNoise((x + 80f) * noiseScale * 0.48f, (z - 220f) * noiseScale * 0.48f) - 1f);
        return (broad * 0.70f + detail * 0.12f + ridge * 0.18f) * heightScale;
    }

    private void OnDestroy()
    {
        foreach (Material material in ownedMaterials)
            if (material != null) Destroy(material);
        ownedMaterials.Clear();
    }
}
