using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Decorative elevated pedestrian skybridges extending from metro stations.
/// These structures do not provide pathfinding or pedestrian gameplay.
/// </summary>
[DisallowMultipleComponent]
public sealed class RiderCitySkybridges : MonoBehaviour
{
    [SerializeField, Range(2, 4)] private int bridgeCount = 4;
    [SerializeField, Min(12f)] private float bridgeLength = 46f;
    [SerializeField, Min(2f)] private float bridgeWidth = 4.2f;
    [SerializeField] private Vector2 routeCenter = new Vector2(220f, 12f);
    [SerializeField] private Vector2 routeRadii = new Vector2(108f, 172f);
    [SerializeField, Min(8f)] private float trackClearance = 19f;

    private readonly List<Material> materials = new List<Material>();

    private void Start()
    {
        Material deck = MakeMaterial(new Color(0.13f, 0.19f, 0.24f), Color.black);
        Material frame = MakeMaterial(new Color(0.07f, 0.12f, 0.17f), Color.black);
        Material glass = MakeMaterial(new Color(0.025f, 0.27f, 0.34f), new Color(0.01f, 0.16f, 0.22f));
        Material cyan = MakeMaterial(new Color(0.03f, 0.72f, 1f), new Color(0.02f, 0.7f, 1f) * 2f);

        for (int i = 0; i < bridgeCount; i++)
            BuildBridge(i, deck, frame, glass, cyan);
    }

    private void BuildBridge(int index, Material deck, Material frame, Material glass, Material cyan)
    {
        float angle = index * Mathf.PI * 2f / bridgeCount;
        Vector3 radial = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)).normalized;
        Vector3 start = RoutePoint(angle) + radial * 12f;
        Vector3 end = start + radial * bridgeLength;
        float endY = HeightAt(end.x, end.z) + 13f;

        Vector3 startRaised = start + Vector3.up * 0.2f;
        Vector3 endRaised = new Vector3(end.x, Mathf.Max(start.y - 3f, endY), end.z);
        Vector3 direction = endRaised - startRaised;
        Vector3 midpoint = (startRaised + endRaised) * 0.5f;
        Quaternion rotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
        float span = direction.magnitude;

        GameObject bridge = new GameObject("City_Pedestrian_Skybridge_" + (index + 1));
        bridge.transform.SetParent(transform, false);
        bridge.transform.position = midpoint;
        bridge.transform.rotation = rotation;

        Part(bridge.transform, "Skybridge_Walkway_Deck", new Vector3(0f, -0.22f, 0f),
            new Vector3(bridgeWidth, 0.45f, span), deck);
        Part(bridge.transform, "Skybridge_Central_Light_Strip", new Vector3(0f, 0.025f, 0f),
            new Vector3(0.16f, 0.05f, span * 0.94f), cyan);

        for (int side = -1; side <= 1; side += 2)
        {
            Part(bridge.transform, "Skybridge_Side_Frame", new Vector3(side * bridgeWidth * 0.5f, 1.15f, 0f),
                new Vector3(0.22f, 2.3f, span), frame);
            Part(bridge.transform, "Skybridge_Glass_Railing", new Vector3(side * (bridgeWidth * 0.5f - 0.12f), 1.08f, 0f),
                new Vector3(0.08f, 1.9f, span * 0.96f), glass);

            int lightCount = Mathf.Max(4, Mathf.FloorToInt(span / 8f));
            for (int j = 0; j < lightCount; j++)
            {
                float z = -span * 0.44f + j * (span * 0.88f / Mathf.Max(1, lightCount - 1));
                Part(bridge.transform, "Skybridge_Railing_Light", new Vector3(side * (bridgeWidth * 0.5f - 0.2f), 2.12f, z),
                    new Vector3(0.18f, 0.12f, 0.8f), cyan);
            }
        }

        // Small destination landing pad makes each bridge terminate at a clear plaza.
        Part(bridge.transform, "Skybridge_Destination_Plaza", new Vector3(0f, -0.28f, span * 0.53f),
            new Vector3(bridgeWidth + 4f, 0.5f, 8f), deck);
        Part(bridge.transform, "Skybridge_Destination_Glow", new Vector3(0f, 0.02f, span * 0.53f),
            new Vector3(bridgeWidth + 2f, 0.08f, 0.18f), cyan);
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
        if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", 0.7f);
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
