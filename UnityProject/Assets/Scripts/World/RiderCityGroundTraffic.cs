using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Lightweight decorative ground traffic on a closed route through the city.
/// Vehicles are visual ambience only and have no colliders or driving controls.
/// </summary>
[DisallowMultipleComponent]
public sealed class RiderCityGroundTraffic : MonoBehaviour
{
    [SerializeField, Range(1, 10)] private int vehicleCount = 6;
    [SerializeField, Min(1f)] private float trafficSpeed = 7f;
    [SerializeField, Min(20f)] private float routeRadiusX = 92f;
    [SerializeField, Min(20f)] private float routeRadiusZ = 142f;
    [SerializeField] private Vector2 routeCenter = new Vector2(220f, 12f);

    private readonly List<TrafficUnit> vehicles = new List<TrafficUnit>();
    private readonly List<Material> materials = new List<Material>();

    private sealed class TrafficUnit
    {
        public Transform root;
        public float phase;
        public float speedFactor;
    }

    private void Start()
    {
        Material bodyA = MakeMaterial(new Color(0.08f, 0.15f, 0.22f), Color.black);
        Material bodyB = MakeMaterial(new Color(0.22f, 0.25f, 0.29f), Color.black);
        Material glass = MakeMaterial(new Color(0.025f, 0.18f, 0.25f), new Color(0.01f, 0.12f, 0.2f));
        Material light = MakeMaterial(new Color(0.04f, 0.7f, 1f), new Color(0.02f, 0.65f, 1f) * 2f);

        for (int i = 0; i < vehicleCount; i++)
            CreateVehicle(i, i % 2 == 0 ? bodyA : bodyB, glass, light);
    }

    private void Update()
    {
        float time = Time.time;
        foreach (TrafficUnit vehicle in vehicles)
        {
            float angle = time * trafficSpeed * vehicle.speedFactor * 0.01f + vehicle.phase;
            float nextAngle = angle + 0.008f;
            Vector3 position = RoutePoint(angle);
            Vector3 next = RoutePoint(nextAngle);
            vehicle.root.position = position;
            vehicle.root.rotation = Quaternion.LookRotation((next - position).normalized, Vector3.up);
        }
    }

    private void CreateVehicle(int index, Material body, Material glass, Material light)
    {
        GameObject rootObject = new GameObject("City_Autonomous_Ground_Vehicle_" + (index + 1));
        rootObject.transform.SetParent(transform, false);
        Transform root = rootObject.transform;

        CreatePart(root, "Vehicle_Chassis", PrimitiveType.Cube,
            new Vector3(0f, 0.85f, 0f), new Vector3(2.1f, 0.75f, 4.5f), body);
        CreatePart(root, "Passenger_Cabin", PrimitiveType.Cube,
            new Vector3(0f, 1.48f, -0.15f), new Vector3(1.75f, 0.72f, 2.25f), glass);
        CreatePart(root, "Front_Light_Left", PrimitiveType.Sphere,
            new Vector3(-0.72f, 0.92f, 2.22f), new Vector3(0.22f, 0.16f, 0.12f), light);
        CreatePart(root, "Front_Light_Right", PrimitiveType.Sphere,
            new Vector3(0.72f, 0.92f, 2.22f), new Vector3(0.22f, 0.16f, 0.12f), light);
        CreatePart(root, "Rear_Light_Left", PrimitiveType.Sphere,
            new Vector3(-0.72f, 0.92f, -2.22f), new Vector3(0.22f, 0.16f, 0.12f), light);
        CreatePart(root, "Rear_Light_Right", PrimitiveType.Sphere,
            new Vector3(0.72f, 0.92f, -2.22f), new Vector3(0.22f, 0.16f, 0.12f), light);

        vehicles.Add(new TrafficUnit
        {
            root = root,
            phase = index * Mathf.PI * 2f / Mathf.Max(1, vehicleCount),
            speedFactor = 0.82f + (index % 4) * 0.12f
        });
    }

    private Vector3 RoutePoint(float angle)
    {
        float x = routeCenter.x + Mathf.Cos(angle) * routeRadiusX;
        float z = routeCenter.y + Mathf.Sin(angle) * routeRadiusZ;
        return new Vector3(x, HeightAt(x, z) + 0.35f, z);
    }

    private static void CreatePart(Transform parent, string name, PrimitiveType shape,
        Vector3 localPosition, Vector3 localScale, Material material)
    {
        GameObject part = GameObject.CreatePrimitive(shape);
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
        if (shader == null)
        {
            Debug.LogError("RIDER ground traffic could not find a compatible shader.");
            return null;
        }

        Material material = new Material(shader);
        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", baseColor);
        else material.color = baseColor;
        if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", 0.72f);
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
        const float noiseScale = 0.008f;
        const float heightScale = 34f;
        float broad = Mathf.PerlinNoise((x + 1200f) * noiseScale, (z - 700f) * noiseScale);
        float detail = Mathf.PerlinNoise((x - 340f) * noiseScale * 3.4f, (z + 900f) * noiseScale * 3.4f);
        float ridge = 1f - Mathf.Abs(2f * Mathf.PerlinNoise((x + 80f) * noiseScale * 0.48f, (z - 220f) * noiseScale * 0.48f) - 1f);
        return (broad * 0.70f + detail * 0.12f + ridge * 0.18f) * heightScale;
    }

    private void OnDestroy()
    {
        foreach (Material material in materials)
            if (material != null) Destroy(material);
        materials.Clear();
    }
}
