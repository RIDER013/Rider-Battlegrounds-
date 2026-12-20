using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Lightweight ambient sky traffic for the futuristic city. Vehicles follow
/// wide elliptical routes above the playable ground and have no colliders.
/// </summary>
[DisallowMultipleComponent]
public sealed class RiderSkyTraffic : MonoBehaviour
{
    [SerializeField, Range(1, 8)] private int vehicleCount = 4;
    [SerializeField, Min(20f)] private float routeRadiusX = 245f;
    [SerializeField, Min(20f)] private float routeRadiusZ = 190f;
    [SerializeField, Min(55f)] private float flightAltitude = 112f;
    [SerializeField, Min(1f)] private float flightSpeed = 10f;

    private readonly List<FlightUnit> units = new List<FlightUnit>();
    private Material hullMaterial;
    private Material canopyMaterial;
    private Material engineMaterial;

    private sealed class FlightUnit
    {
        public Transform root;
        public float phase;
        public float altitudeOffset;
        public float speedFactor;
        public float bankFactor;
    }

    private void Start()
    {
        hullMaterial = CreateMaterial(new Color(0.12f, 0.19f, 0.27f), 0.42f, Color.black);
        canopyMaterial = CreateMaterial(new Color(0.025f, 0.18f, 0.25f), 0.72f, new Color(0.02f, 0.24f, 0.36f) * 0.45f);
        engineMaterial = CreateMaterial(new Color(0.08f, 0.72f, 1f), 0.2f, new Color(0.03f, 0.62f, 1f) * 2.4f);

        for (int i = 0; i < vehicleCount; i++)
            CreateVehicle(i);
    }

    private void Update()
    {
        float time = Time.time;
        foreach (FlightUnit unit in units)
        {
            float angle = time * flightSpeed * unit.speedFactor * 0.01f + unit.phase;
            float nextAngle = angle + 0.012f;
            Vector3 position = new Vector3(
                Mathf.Cos(angle) * routeRadiusX,
                flightAltitude + unit.altitudeOffset + Mathf.Sin(time * 0.35f + unit.phase) * 3.5f,
                Mathf.Sin(angle) * routeRadiusZ);

            Vector3 next = new Vector3(
                Mathf.Cos(nextAngle) * routeRadiusX,
                position.y,
                Mathf.Sin(nextAngle) * routeRadiusZ);

            unit.root.position = position;
            unit.root.rotation = Quaternion.LookRotation((next - position).normalized, Vector3.up)
                * Quaternion.Euler(0f, 0f, Mathf.Sin(angle * 1.7f) * unit.bankFactor);
        }
    }

    private void CreateVehicle(int index)
    {
        GameObject rootObject = new GameObject("Ambient_Sky_Vehicle_" + (index + 1));
        rootObject.transform.SetParent(transform, false);
        Transform root = rootObject.transform;

        CreatePart(root, "Main_Fuselage", PrimitiveType.Cube,
            new Vector3(0f, 0f, 0f), new Vector3(8.2f, 1.05f, 2.1f), hullMaterial);
        CreatePart(root, "Forward_Nose", PrimitiveType.Sphere,
            new Vector3(3.55f, 0.02f, 0f), new Vector3(1.65f, 0.78f, 1.55f), hullMaterial);
        CreatePart(root, "Cockpit", PrimitiveType.Sphere,
            new Vector3(0.95f, 0.62f, 0f), new Vector3(2.25f, 0.72f, 1.28f), canopyMaterial);
        CreatePart(root, "Left_Wing", PrimitiveType.Cube,
            new Vector3(-0.15f, -0.12f, -3.4f), new Vector3(3.9f, 0.24f, 3.25f), hullMaterial);
        CreatePart(root, "Right_Wing", PrimitiveType.Cube,
            new Vector3(-0.15f, -0.12f, 3.4f), new Vector3(3.9f, 0.24f, 3.25f), hullMaterial);
        CreatePart(root, "Left_Engine_Glow", PrimitiveType.Sphere,
            new Vector3(-3.9f, -0.08f, -1.15f), new Vector3(0.65f, 0.46f, 0.46f), engineMaterial);
        CreatePart(root, "Right_Engine_Glow", PrimitiveType.Sphere,
            new Vector3(-3.9f, -0.08f, 1.15f), new Vector3(0.65f, 0.46f, 0.46f), engineMaterial);

        units.Add(new FlightUnit
        {
            root = root,
            phase = index * Mathf.PI * 2f / Mathf.Max(1, vehicleCount),
            altitudeOffset = (index % 3) * 13f,
            speedFactor = 0.82f + (index % 4) * 0.13f,
            bankFactor = 5f + index * 0.7f
        });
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

    private static Material CreateMaterial(Color baseColor, float smoothness, Color emission)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader == null)
        {
            Debug.LogError("RIDER sky traffic could not find a compatible shader.");
            return null;
        }

        Material material = new Material(shader);
        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", baseColor);
        else material.color = baseColor;
        if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", smoothness);
        if (emission.maxColorComponent > 0f && material.HasProperty("_EmissionColor"))
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", emission);
        }
        material.enableInstancing = true;
        return material;
    }

    private void OnDestroy()
    {
        if (hullMaterial != null) Destroy(hullMaterial);
        if (canopyMaterial != null) Destroy(canopyMaterial);
        if (engineMaterial != null) Destroy(engineMaterial);
    }
}
