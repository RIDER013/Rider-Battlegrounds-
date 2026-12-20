using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

[DisallowMultipleComponent]
public sealed class RiderCityStreetFurniture : MonoBehaviour
{
    [Header("Street furniture")]
    [SerializeField, Range(2, 8)] private int busShelterCount = 4;
    [SerializeField, Range(4, 16)] private int benchCount = 8;
    [SerializeField, Range(6, 24)] private int streetLampCount = 16;
    [SerializeField, Range(2, 8)] private int informationKioskCount = 4;
    [SerializeField] private float cityCenterX = 220f;
    [SerializeField] private float cityCenterZ = 12f;

    private readonly List<Material> ownedMaterials = new List<Material>();
    private Material darkMetal;
    private Material lightMetal;
    private Material glass;
    private Material glow;
    private Material seatMaterial;
    private Material textMaterial;

    private void Start()
    {
        darkMetal = MakeMaterial(new Color(0.035f, 0.065f, 0.09f), 0.35f, false);
        lightMetal = MakeMaterial(new Color(0.20f, 0.29f, 0.36f), 0.55f, false);
        glass = MakeMaterial(new Color(0.08f, 0.30f, 0.39f), 0.9f, true);
        glow = MakeMaterial(new Color(0.02f, 0.72f, 1f), 2.0f, true);
        seatMaterial = MakeMaterial(new Color(0.12f, 0.18f, 0.23f), 0.18f, false);
        textMaterial = MakeMaterial(new Color(0.35f, 0.88f, 1f), 2.2f, true);

        BuildBusShelters();
        BuildBenches();
        BuildStreetLamps();
        BuildInformationKiosks();
    }

    private void BuildBusShelters()
    {
        for (int i = 0; i < busShelterCount; i++)
        {
            float z = cityCenterZ - 112f + i * 72f;
            Vector3 position = GroundPoint(cityCenterX + 10.2f, z);
            GameObject root = CreateRoot("Futuristic_Bus_Shelter_" + (i + 1), position,
                Quaternion.identity, 230f, 32f);
            float width = 5.8f;
            Part(root.transform, "Shelter_Base", new Vector3(0f, 0.12f, 0f),
                new Vector3(width, 0.24f, 2.4f), darkMetal);
            Part(root.transform, "Canopy_Roof", new Vector3(0f, 2.85f, 0f),
                new Vector3(width, 0.22f, 2.7f), lightMetal);
            Part(root.transform, "Rear_Glass", new Vector3(0f, 1.55f, 1.05f),
                new Vector3(width - 0.25f, 2.35f, 0.08f), glass);
            for (int side = -1; side <= 1; side += 2)
            {
                Part(root.transform, "Canopy_Support", new Vector3(side * (width * 0.5f - 0.12f), 1.48f, 0f),
                    new Vector3(0.16f, 2.75f, 0.16f), lightMetal);
                Part(root.transform, "Roof_Guide_Light", new Vector3(side * (width * 0.5f - 0.18f), 2.70f, 0f),
                    new Vector3(0.07f, 0.06f, 2.5f), glow);
            }
            Part(root.transform, "Bench_Seat", new Vector3(0f, 0.78f, 0.72f),
                new Vector3(3.0f, 0.16f, 0.55f), seatMaterial);
            Part(root.transform, "Route_Display", new Vector3(-1.85f, 1.85f, -0.35f),
                new Vector3(0.72f, 1.0f, 0.10f), darkMetal);
            AddLabel(root.transform, "NEXUS TRANSIT", new Vector3(-1.85f, 1.9f, -0.415f), 0.12f);
        }
    }

    private void BuildBenches()
    {
        for (int i = 0; i < benchCount; i++)
        {
            bool boulevardSide = (i % 2) == 0;
            float z = cityCenterZ - 125f + i * 34f;
            float x = cityCenterX + (boulevardSide ? -10.1f : 10.1f);
            GameObject root = CreateRoot("City_Bench_" + (i + 1), GroundPoint(x, z),
                Quaternion.Euler(0f, boulevardSide ? 90f : -90f, 0f), 150f, 24f);
            Part(root.transform, "Bench_Seat", new Vector3(0f, 0.62f, 0f),
                new Vector3(2.5f, 0.18f, 0.72f), seatMaterial);
            Part(root.transform, "Bench_Back", new Vector3(0f, 1.12f, 0.30f),
                new Vector3(2.5f, 0.82f, 0.13f), lightMetal);
            for (int leg = -1; leg <= 1; leg += 2)
            {
                Part(root.transform, "Bench_Leg", new Vector3(leg * 0.92f, 0.31f, 0f),
                    new Vector3(0.16f, 0.62f, 0.62f), darkMetal);
            }
        }
    }

    private void BuildStreetLamps()
    {
        for (int i = 0; i < streetLampCount; i++)
        {
            bool eastSide = (i % 2) == 0;
            float z = cityCenterZ - 137f + (i / 2) * 35f;
            float x = cityCenterX + (eastSide ? 9.5f : -9.5f);
            GameObject root = CreateRoot("Futuristic_Street_Lamp_" + (i + 1),
                GroundPoint(x, z), Quaternion.identity, 185f, 28f);
            Part(root.transform, "Lamp_Base", new Vector3(0f, 0.22f, 0f),
                new Vector3(0.78f, 0.44f, 0.78f), darkMetal);
            Part(root.transform, "Lamp_Pole", new Vector3(0f, 3.0f, 0f),
                new Vector3(0.20f, 5.6f, 0.20f), lightMetal);
            Part(root.transform, "Lamp_Arm", new Vector3(eastSide ? -0.75f : 0.75f, 5.55f, 0f),
                new Vector3(1.65f, 0.16f, 0.20f), lightMetal);
            Part(root.transform, "Lamp_Head", new Vector3(eastSide ? -1.45f : 1.45f, 5.42f, 0f),
                new Vector3(0.72f, 0.18f, 0.58f), darkMetal);
            Part(root.transform, "Lamp_Emitter", new Vector3(eastSide ? -1.45f : 1.45f, 5.30f, 0f),
                new Vector3(0.56f, 0.045f, 0.42f), glow);
        }
    }

    private void BuildInformationKiosks()
    {
        for (int i = 0; i < informationKioskCount; i++)
        {
            float z = cityCenterZ - 95f + i * 62f;
            float x = cityCenterX - 10.2f;
            GameObject root = CreateRoot("Public_Information_Kiosk_" + (i + 1),
                GroundPoint(x, z), Quaternion.Euler(0f, 180f, 0f), 170f, 24f);
            Part(root.transform, "Kiosk_Pedestal", new Vector3(0f, 0.72f, 0f),
                new Vector3(1.25f, 1.44f, 0.72f), darkMetal);
            Part(root.transform, "Kiosk_Display_Frame", new Vector3(0f, 1.95f, -0.04f),
                new Vector3(1.5f, 1.12f, 0.18f), lightMetal);
            Part(root.transform, "Kiosk_Display", new Vector3(0f, 1.96f, -0.145f),
                new Vector3(1.28f, 0.88f, 0.035f), glass);
            Part(root.transform, "Kiosk_Status_Light", new Vector3(0f, 1.30f, -0.38f),
                new Vector3(0.68f, 0.055f, 0.035f), glow);
            AddLabel(root.transform, "CITY INFO", new Vector3(0f, 2.0f, -0.17f), 0.16f);
        }
    }

    private GameObject CreateRoot(string objectName, Vector3 position, Quaternion rotation,
        float visibleDistance, float checkInterval)
    {
        GameObject root = new GameObject(objectName);
        root.transform.SetParent(transform, false);
        root.transform.position = position;
        root.transform.rotation = rotation;
        root.AddComponent<WorldDistanceVisibility>().Configure(visibleDistance, checkInterval);
        return root;
    }

    private void Part(Transform parent, string partName, Vector3 localPosition,
        Vector3 localScale, Material material)
    {
        GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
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

    private void AddLabel(Transform parent, string value, Vector3 localPosition, float characterSize)
    {
        GameObject labelObject = new GameObject("Display_Label");
        labelObject.transform.SetParent(parent, false);
        labelObject.transform.localPosition = localPosition;
        TextMesh label = labelObject.AddComponent<TextMesh>();
        label.text = value;
        label.anchor = TextAnchor.MiddleCenter;
        label.alignment = TextAlignment.Center;
        label.characterSize = characterSize;
        label.fontSize = 48;
        label.color = new Color(0.35f, 0.9f, 1f);
        MeshRenderer renderer = labelObject.GetComponent<MeshRenderer>();
        renderer.sharedMaterial = textMaterial;
        renderer.shadowCastingMode = ShadowCastingMode.Off;
    }

    private Material MakeMaterial(Color color, float emission, bool emissive)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader == null)
        {
            Debug.LogWarning("RIDER street furniture could not find a supported shader.");
            return null;
        }

        Material material = new Material(shader);
        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
        else material.color = color;
        if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", 0.28f);
        if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", 0.68f);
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
