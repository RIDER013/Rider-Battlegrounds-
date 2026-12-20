using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Decorative elevated metro loop with moving multi-car trains.
/// No stations, boarding, passenger interaction or transport gameplay is implemented.
/// </summary>
[DisallowMultipleComponent]
public sealed class RiderCityMetro : MonoBehaviour
{
    [SerializeField, Range(1, 3)] private int trainCount = 1;
    [SerializeField, Range(2, 5)] private int carsPerTrain = 3;
    [SerializeField, Min(1f)] private float trainSpeed = 9f;
    [SerializeField, Min(8)] private int trackSegments = 96;
    [SerializeField] private Vector2 routeCenter = new Vector2(220f, 12f);
    [SerializeField] private Vector2 routeRadii = new Vector2(108f, 172f);
    [SerializeField, Min(8f)] private float clearance = 19f;

    private readonly List<TrainUnit> trains = new List<TrainUnit>();
    private readonly List<Material> materials = new List<Material>();

    private sealed class TrainUnit
    {
        public Transform[] cars;
        public float phase;
        public float speedFactor;
    }

    private void Start()
    {
        Material track = MakeMaterial(new Color(0.055f, 0.075f, 0.095f), Color.black);
        Material rail = MakeMaterial(new Color(0.12f, 0.34f, 0.43f), new Color(0.02f, 0.2f, 0.3f));
        Material support = MakeMaterial(new Color(0.12f, 0.16f, 0.2f), Color.black);
        Material body = MakeMaterial(new Color(0.055f, 0.13f, 0.19f), Color.black);
        Material window = MakeMaterial(new Color(0.015f, 0.24f, 0.31f), new Color(0.01f, 0.16f, 0.22f));
        Material glow = MakeMaterial(new Color(0.03f, 0.72f, 1f), new Color(0.02f, 0.72f, 1f) * 2f);

        BuildElevatedTrack(track, rail, support);
        for (int i = 0; i < trainCount; i++)
            BuildTrain(i, body, window, glow);
    }

    private void Update()
    {
        foreach (TrainUnit train in trains)
        {
            float baseAngle = Time.time * trainSpeed * train.speedFactor * 0.01f + train.phase;
            for (int carIndex = 0; carIndex < train.cars.Length; carIndex++)
            {
                float angle = baseAngle - carIndex * 0.105f;
                Vector3 point = RoutePoint(angle);
                Vector3 tangent = RoutePoint(angle + 0.004f) - RoutePoint(angle - 0.004f);
                Transform car = train.cars[carIndex];
                car.position = point;
                car.rotation = Quaternion.LookRotation(tangent.normalized, Vector3.up);
            }
        }
    }

    private void BuildElevatedTrack(Material deck, Material rail, Material support)
    {
        List<Vector3> centerline = new List<Vector3>();
        List<Vector3> leftRail = new List<Vector3>();
        List<Vector3> rightRail = new List<Vector3>();

        for (int i = 0; i <= trackSegments; i++)
        {
            float angle = i * Mathf.PI * 2f / trackSegments;
            Vector3 point = RoutePoint(angle);
            Vector3 tangent = RoutePoint(angle + 0.003f) - RoutePoint(angle - 0.003f);
            Vector3 side = Vector3.Cross(Vector3.up, tangent.normalized).normalized;
            centerline.Add(point);
            leftRail.Add(point + side * 2.1f + Vector3.up * 0.45f);
            rightRail.Add(point - side * 2.1f + Vector3.up * 0.45f);
        }

        CreateRibbon("Elevated_Metro_Track_Bed", centerline, 5.4f, deck, 0.2f);
        CreateLine("Metro_Rail_Left", leftRail, rail, 0.28f);
        CreateLine("Metro_Rail_Right", rightRail, rail, 0.28f);

        int supportCount = Mathf.Max(12, trackSegments / 6);
        for (int i = 0; i < supportCount; i++)
        {
            float angle = i * Mathf.PI * 2f / supportCount;
            Vector3 top = RoutePoint(angle) - Vector3.up * 0.3f;
            float ground = HeightAt(top.x, top.z);
            float height = Mathf.Max(3f, top.y - ground);
            GameObject pillar = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pillar.name = "Metro_Elevated_Support_Pylon";
            pillar.transform.SetParent(transform, false);
            pillar.transform.position = new Vector3(top.x, ground + height * 0.5f, top.z);
            pillar.transform.localScale = new Vector3(2.4f, height, 2.4f);
            AssignVisual(pillar, support);
        }
    }

    private void BuildTrain(int index, Material body, Material window, Material glow)
    {
        TrainUnit train = new TrainUnit
        {
            cars = new Transform[Mathf.Clamp(carsPerTrain, 2, 5)],
            phase = index * Mathf.PI * 2f / Mathf.Max(1, trainCount),
            speedFactor = 0.88f + index * 0.12f
        };

        for (int i = 0; i < train.cars.Length; i++)
        {
            GameObject carObject = new GameObject("Metro_Train_" + (index + 1) + "_Car_" + (i + 1));
            carObject.transform.SetParent(transform, false);
            Transform car = carObject.transform;
            train.cars[i] = car;

            CreatePart(car, "Metro_Car_Body", PrimitiveType.Cube,
                new Vector3(0f, 0f, 0f), new Vector3(3.5f, 2.7f, 10f), body);
            CreatePart(car, "Metro_Car_Window_Band", PrimitiveType.Cube,
                new Vector3(0f, 0.28f, 0f), new Vector3(3.56f, 1.05f, 7.8f), window);
            CreatePart(car, "Metro_Roof_Equipment", PrimitiveType.Cube,
                new Vector3(0f, 1.42f, 0f), new Vector3(1.8f, 0.22f, 4.8f), body);
            CreatePart(car, "Metro_Front_Light_Left", PrimitiveType.Sphere,
                new Vector3(-1.05f, -0.65f, 5.02f), new Vector3(0.28f, 0.2f, 0.12f), glow);
            CreatePart(car, "Metro_Front_Light_Right", PrimitiveType.Sphere,
                new Vector3(1.05f, -0.65f, 5.02f), new Vector3(0.28f, 0.2f, 0.12f), glow);
            CreatePart(car, "Metro_Underframe", PrimitiveType.Cube,
                new Vector3(0f, -1.34f, 0f), new Vector3(2.4f, 0.18f, 8.4f), body);
        }
        trains.Add(train);
    }

    private Vector3 RoutePoint(float angle)
    {
        float x = routeCenter.x + Mathf.Cos(angle) * routeRadii.x;
        float z = routeCenter.y + Mathf.Sin(angle) * routeRadii.y;
        return new Vector3(x, HeightAt(x, z) + clearance, z);
    }

    private void CreateRibbon(string name, List<Vector3> points, float width, Material material, float yOffset)
    {
        List<Vector3> vertices = new List<Vector3>();
        List<int> triangles = new List<int>();
        for (int i = 0; i < points.Count; i++)
        {
            Vector3 tangent = i == points.Count - 1 ? points[i] - points[i - 1] : points[i + 1] - points[i];
            Vector3 side = Vector3.Cross(tangent.normalized, Vector3.up).normalized * width * 0.5f;
            vertices.Add(points[i] - side + Vector3.up * yOffset);
            vertices.Add(points[i] + side + Vector3.up * yOffset);
            if (i < points.Count - 1)
            {
                int a = i * 2;
                triangles.Add(a); triangles.Add(a + 2); triangles.Add(a + 1);
                triangles.Add(a + 1); triangles.Add(a + 2); triangles.Add(a + 3);
            }
        }

        Mesh mesh = new Mesh { name = name + "_Mesh" };
        mesh.SetVertices(vertices);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateNormals();
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(transform, false);
        obj.AddComponent<MeshFilter>().sharedMesh = mesh;
        MeshRenderer renderer = obj.AddComponent<MeshRenderer>();
        renderer.sharedMaterial = material;
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    }

    private void CreateLine(string name, List<Vector3> points, Material material, float width)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(transform, false);
        LineRenderer line = obj.AddComponent<LineRenderer>();
        line.useWorldSpace = true;
        line.positionCount = points.Count;
        line.widthMultiplier = width;
        line.sharedMaterial = material;
        line.loop = true;
        line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        line.SetPositions(points.ToArray());
    }

    private static void CreatePart(Transform parent, string name, PrimitiveType shape,
        Vector3 localPosition, Vector3 localScale, Material material)
    {
        GameObject part = GameObject.CreatePrimitive(shape);
        part.name = name;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPosition;
        part.transform.localScale = localScale;
        AssignVisual(part, material);
    }

    private static void AssignVisual(GameObject obj, Material material)
    {
        Renderer renderer = obj.GetComponent<Renderer>();
        renderer.sharedMaterial = material;
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.receiveShadows = false;
        Collider collider = obj.GetComponent<Collider>();
        if (collider != null) Destroy(collider);
    }

    private Material MakeMaterial(Color baseColor, Color emission)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader == null)
        {
            Debug.LogError("RIDER metro could not find a compatible shader.");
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
