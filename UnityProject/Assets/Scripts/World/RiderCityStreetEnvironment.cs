using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class RiderCityStreetEnvironment : MonoBehaviour
{
    [Header("Street layout")]
    [SerializeField, Range(1, 4)] private int districtLoops = 2;
    [SerializeField, Min(5f)] private float roadWidth = 12f;
    [SerializeField, Min(1f)] private float sidewalkWidth = 2.6f;
    [SerializeField, Min(0.1f)] private float segmentLength = 18f;
    [SerializeField] private float cityCenterX = 220f;
    [SerializeField] private float cityCenterZ = 12f;

    private readonly List<Material> ownedMaterials = new List<Material>();
    private readonly List<Renderer> laneMarkers = new List<Renderer>();
    private readonly List<MaterialPropertyBlock> markerBlocks = new List<MaterialPropertyBlock>();

    private void Start()
    {
        Material asphalt = MakeMaterial(new Color(0.035f, 0.052f, 0.072f), 0.12f, false);
        Material sidewalk = MakeMaterial(new Color(0.18f, 0.23f, 0.28f), 0.08f, false);
        Material curb = MakeMaterial(new Color(0.10f, 0.16f, 0.21f), 0.25f, false);
        Material lane = MakeMaterial(new Color(0.02f, 0.62f, 0.92f), 1.8f, true);
        Material accent = MakeMaterial(new Color(0.04f, 0.78f, 1f), 2.1f, true);

        for (int loop = 0; loop < districtLoops; loop++)
        {
            float scale = 1f + loop * 0.32f;
            Vector2[] corners =
            {
                new Vector2(cityCenterX - 115f * scale, cityCenterZ - 155f * scale),
                new Vector2(cityCenterX + 115f * scale, cityCenterZ - 155f * scale),
                new Vector2(cityCenterX + 115f * scale, cityCenterZ + 155f * scale),
                new Vector2(cityCenterX - 115f * scale, cityCenterZ + 155f * scale)
            };
            BuildPath("District_Perimeter_Road_" + (loop + 1), corners, true, asphalt, sidewalk, curb, lane, accent);
        }

        Vector2[] centralSpine =
        {
            new Vector2(cityCenterX, cityCenterZ - 145f),
            new Vector2(cityCenterX, cityCenterZ - 70f),
            new Vector2(cityCenterX, cityCenterZ + 65f),
            new Vector2(cityCenterX, cityCenterZ + 145f)
        };
        BuildPath("Central_City_Boulevard", centralSpine, false, asphalt, sidewalk, curb, lane, accent);

        Vector2[] crossStreet =
        {
            new Vector2(cityCenterX - 105f, cityCenterZ),
            new Vector2(cityCenterX - 45f, cityCenterZ),
            new Vector2(cityCenterX + 45f, cityCenterZ),
            new Vector2(cityCenterX + 105f, cityCenterZ)
        };
        BuildPath("City_Cross_Street", crossStreet, false, asphalt, sidewalk, curb, lane, accent);
    }

    private void BuildPath(string pathName, Vector2[] points, bool closed,
        Material asphalt, Material sidewalk, Material curb, Material lane, Material accent)
    {
        int count = closed ? points.Length : points.Length - 1;
        for (int i = 0; i < count; i++)
        {
            Vector2 a = points[i];
            Vector2 b = points[(i + 1) % points.Length];
            Vector2 delta = b - a;
            int pieces = Mathf.Max(1, Mathf.CeilToInt(delta.magnitude / segmentLength));
            for (int piece = 0; piece < pieces; piece++)
            {
                float t0 = (float)piece / pieces;
                float t1 = (float)(piece + 1) / pieces;
                Vector2 p0 = Vector2.Lerp(a, b, t0);
                Vector2 p1 = Vector2.Lerp(a, b, t1);
                BuildRoadPiece(pathName, p0, p1, asphalt, sidewalk, curb, lane, accent);
            }
        }
    }

    private void BuildRoadPiece(string pathName, Vector2 a, Vector2 b,
        Material asphalt, Material sidewalk, Material curb, Material lane, Material accent)
    {
        Vector3 start = GroundPoint(a);
        Vector3 end = GroundPoint(b);
        Vector3 direction = end - start;
        float length = direction.magnitude;
        if (length < 0.1f) return;
        Vector3 forward = direction.normalized;
        Vector3 side = Vector3.Cross(Vector3.up, forward).normalized;
        Vector3 midpoint = (start + end) * 0.5f;

        GameObject root = new GameObject(pathName + "_Segment");
        root.transform.SetParent(transform, false);
        root.transform.position = midpoint;
        root.transform.rotation = Quaternion.LookRotation(forward, Vector3.up);
        WorldDistanceVisibility visibility = root.AddComponent<WorldDistanceVisibility>();

        CreatePart(root.transform, "Road_Surface", new Vector3(0f, 0.10f, 0f),
            new Vector3(roadWidth, 0.20f, length + 0.25f), asphalt);

        float edge = roadWidth * 0.5f + sidewalkWidth * 0.5f;
        for (int sign = -1; sign <= 1; sign += 2)
        {
            Vector3 offset = side * edge * sign;
            CreatePart(root.transform, "Raised_Sidewalk", offset + Vector3.up * 0.22f,
                new Vector3(sidewalkWidth, 0.44f, length + 0.25f), sidewalk);
            CreatePart(root.transform, "Curb_Edge", side * (roadWidth * 0.5f * sign) + Vector3.up * 0.28f,
                new Vector3(0.24f, 0.34f, length + 0.2f), curb);
            CreatePart(root.transform, "Sidewalk_Guide_Light",
                offset + Vector3.up * 0.47f, new Vector3(0.055f, 0.045f, length + 0.15f), accent);
        }

        // Short center dashes keep the lane readable without a dense decal mesh.
        int dashCount = Mathf.Max(1, Mathf.FloorToInt(length / 7.5f));
        for (int dash = 0; dash < dashCount; dash++)
        {
            float z = -length * 0.5f + (dash + 0.5f) * length / dashCount;
            Renderer marker = CreatePart(root.transform, "Lane_Guide_Dash",
                new Vector3(0f, 0.215f, z), new Vector3(0.12f, 0.025f, 2.2f), lane);
            laneMarkers.Add(marker);
            markerBlocks.Add(new MaterialPropertyBlock());
        }

        visibility.Configure(310f, 42f);
    }

    private Vector3 GroundPoint(Vector2 point)
    {
        return new Vector3(point.x, HeightAt(point.x, point.y) + 0.04f, point.y);
    }

    private Renderer CreatePart(Transform parent, string partName, Vector3 localPosition,
        Vector3 localScale, Material material)
    {
        GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
        part.name = partName;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPosition;
        part.transform.localScale = localScale;
        Renderer renderer = part.GetComponent<Renderer>();
        renderer.sharedMaterial = material;
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.receiveShadows = false;
        Collider collider = part.GetComponent<Collider>();
        if (collider != null) Destroy(collider);
        return renderer;
    }

    private Material MakeMaterial(Color color, float emission, bool emissive)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader == null)
        {
            Debug.LogWarning("RIDER street environment could not find a supported shader.");
            return null;
        }

        Material material = new Material(shader);
        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
        else material.color = color;
        if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", 0.18f);
        if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", 0.62f);
        if (emissive && material.HasProperty("_EmissionColor"))
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", color * emission);
        }
        material.enableInstancing = true;
        ownedMaterials.Add(material);
        return material;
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
