using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Decorative metro stations and pedestrian access structures.
/// No passenger AI, boarding, ticketing or train-stop logic is implemented.
/// </summary>
[DisallowMultipleComponent]
public sealed class RiderMetroStations : MonoBehaviour
{
    [SerializeField, Range(2, 4)] private int stationCount = 4;
    [SerializeField] private Vector2 routeCenter = new Vector2(220f, 12f);
    [SerializeField] private Vector2 routeRadii = new Vector2(108f, 172f);
    [SerializeField, Min(8f)] private float trackClearance = 19f;
    [SerializeField, Min(3f)] private float platformLength = 32f;

    private readonly List<Material> materials = new List<Material>();

    private void Start()
    {
        Material concrete = MakeMaterial(new Color(0.12f, 0.17f, 0.22f), Color.black);
        Material trim = MakeMaterial(new Color(0.22f, 0.34f, 0.4f), new Color(0.02f, 0.12f, 0.18f));
        Material glass = MakeMaterial(new Color(0.025f, 0.22f, 0.3f), new Color(0.01f, 0.13f, 0.2f));
        Material light = MakeMaterial(new Color(0.02f, 0.72f, 1f), new Color(0.02f, 0.72f, 1f) * 2.2f);
        Material amber = MakeMaterial(new Color(1f, 0.52f, 0.12f), new Color(1f, 0.25f, 0.04f) * 1.5f);

        for (int i = 0; i < stationCount; i++)
            BuildStation(i, concrete, trim, glass, light, amber);
    }

    private void BuildStation(int index, Material concrete, Material trim, Material glass, Material light, Material amber)
    {
        float angle = index * Mathf.PI * 2f / stationCount;
        Vector3 track = RoutePoint(angle);
        Vector3 tangent = (RoutePoint(angle + 0.01f) - RoutePoint(angle - 0.01f)).normalized;
        Vector3 outward = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)).normalized;
        Vector3 center = track + outward * 12f;
        Quaternion rotation = Quaternion.LookRotation(tangent, Vector3.up);

        GameObject station = new GameObject("Metro_Station_" + (index + 1));
        station.transform.SetParent(transform, false);
        station.transform.position = center;
        station.transform.rotation = rotation;

        Part(station.transform, "Raised_Platform", new Vector3(0f, -1.1f, 0f),
            new Vector3(9f, 0.8f, platformLength), concrete);
        Part(station.transform, "Platform_Edge_Safety_Band", new Vector3(-4.15f, -0.64f, 0f),
            new Vector3(0.22f, 0.08f, platformLength - 1f), amber);
        Part(station.transform, "Platform_Edge_Safety_Band", new Vector3(4.15f, -0.64f, 0f),
            new Vector3(0.22f, 0.08f, platformLength - 1f), amber);

        // Slim canopy with open sides keeps the station silhouette lightweight.
        Part(station.transform, "Station_Canopy_Roof", new Vector3(0f, 4.2f, 0f),
            new Vector3(10.5f, 0.55f, platformLength), trim);
        for (int side = -1; side <= 1; side += 2)
        {
            Part(station.transform, "Canopy_Support", new Vector3(side * 4.7f, 1.45f, -platformLength * 0.38f),
                new Vector3(0.28f, 5.1f, 0.28f), trim);
            Part(station.transform, "Canopy_Support", new Vector3(side * 4.7f, 1.45f, platformLength * 0.38f),
                new Vector3(0.28f, 5.1f, 0.28f), trim);
            Part(station.transform, "Station_Glass_Screen", new Vector3(side * 4.55f, 1.25f, 0f),
                new Vector3(0.12f, 3.1f, platformLength * 0.68f), glass);
        }

        for (int z = -1; z <= 1; z++)
        {
            Part(station.transform, "Ceiling_Light", new Vector3(0f, 3.86f, z * platformLength * 0.28f),
                new Vector3(0.35f, 0.12f, 5.5f), light);
        }

        // Two stair flights descend from the platform toward the city ground.
        for (int side = -1; side <= 1; side += 2)
        {
            Transform stairs = new GameObject("Station_Access_Stairs").transform;
            stairs.SetParent(station.transform, false);
            stairs.localPosition = new Vector3(side * 6.2f, -3.2f, -platformLength * 0.32f);
            stairs.localRotation = Quaternion.Euler(0f, side * 90f, 0f);
            for (int step = 0; step < 8; step++)
            {
                float progress = step / 7f;
                Part(stairs, "Stair_Step", new Vector3(0f, -progress * 3.8f, step * 0.72f),
                    new Vector3(2.2f, 0.22f, 0.82f), concrete);
            }
        }

        Part(station.transform, "Station_Name_Sign", new Vector3(0f, 5.2f, -platformLength * 0.44f),
            new Vector3(6.8f, 1.25f, 0.18f), glass);
        GameObject label = new GameObject("Station_Label");
        label.transform.SetParent(station.transform, false);
        label.transform.localPosition = new Vector3(0f, 5.2f, -platformLength * 0.44f - 0.12f);
        TextMesh text = label.AddComponent<TextMesh>();
        text.text = "NEXUS " + (index + 1);
        text.anchor = TextAnchor.MiddleCenter;
        text.alignment = TextAlignment.Center;
        text.characterSize = 0.28f;
        text.fontSize = 48;
        text.color = new Color(0.35f, 0.9f, 1f);
    }

    private Vector3 RoutePoint(float angle)
    {
        float x = routeCenter.x + Mathf.Cos(angle) * routeRadii.x;
        float z = routeCenter.y + Mathf.Sin(angle) * routeRadii.y;
        return new Vector3(x, HeightAt(x, z) + trackClearance, z);
    }

    private static void Part(Transform parent, string name, Vector3 localPosition, Vector3 localScale, Material material)
    {
        GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
        part.name = name;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPosition;
        part.transform.localScale = localScale;
        Renderer renderer = part.GetComponent<Renderer>();
        renderer.sharedMaterial = material;
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.receiveShadows = false;
        Collider collider = part.GetComponent<Collider>();
        if (collider != null) Destroy(collider);
    }

    private Material MakeMaterial(Color baseColor, Color emission)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader == null) return null;
        Material material = new Material(shader);
        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", baseColor);
        else material.color = baseColor;
        if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", 0.68f);
        if (emission.maxColorComponent > 0f && material.HasProperty("_EmissionColor"))
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", emission);
        }
        material.enableInstancing = true;
        materials.Add(material);
        return material;
    }

    private static float HeightAt(float x, float z)
    {
        const float scale = 0.008f;
        float broad = Mathf.PerlinNoise((x + 1200f) * scale, (z - 700f) * scale);
        float detail = Mathf.PerlinNoise((x - 340f) * scale * 3.4f, (z + 900f) * scale * 3.4f);
        float ridge = 1f - Mathf.Abs(2f * Mathf.PerlinNoise((x + 80f) * scale * 0.48f, (z - 220f) * scale * 0.48f) - 1f);
        return (broad * 0.70f + detail * 0.12f + ridge * 0.18f) * 34f;
    }

    private void OnDestroy()
    {
        foreach (Material material in materials)
            if (material != null) Destroy(material);
        materials.Clear();
    }
}
