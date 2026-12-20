using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

[DisallowMultipleComponent]
public sealed class RiderCityCentralPlaza : MonoBehaviour
{
    [Header("Central plaza")]
    [SerializeField, Min(24f)] private float plazaWidth = 72f;
    [SerializeField, Min(24f)] private float plazaDepth = 58f;
    [SerializeField, Range(4, 12)] private int landmarkPillars = 8;

    private readonly List<Material> ownedMaterials = new List<Material>();
    private Material paving;
    private Material darkTrim;
    private Material metal;
    private Material glass;
    private Material glow;
    private Transform hologramCore;
    private Transform orbitRingA;
    private Transform orbitRingB;
    private float phase;

    private void Start()
    {
        paving = MakeMaterial(new Color(0.20f, 0.27f, 0.31f), 0f);
        darkTrim = MakeMaterial(new Color(0.045f, 0.075f, 0.095f), 0f);
        metal = MakeMaterial(new Color(0.30f, 0.39f, 0.43f), 0f);
        glass = MakeMaterial(new Color(0.035f, 0.28f, 0.38f), 0.8f);
        glow = MakeMaterial(new Color(0.025f, 0.68f, 1f), 2.1f);

        float x = 220f;
        float z = 12f;
        Vector3 centre = new Vector3(x, GroundHeight(x, z) + 0.12f, z);
        GameObject root = new GameObject("Central_Plaza_Environment");
        root.transform.SetParent(transform, false);
        root.transform.position = centre;
        root.AddComponent<WorldDistanceVisibility>().Configure(390f, 42f);

        BuildPaving(root.transform);
        BuildLandmark(root.transform);
        BuildPillars(root.transform);
        BuildApproaches(root.transform);
        BuildSeating(root.transform);
    }

    private void BuildPaving(Transform parent)
    {
        Part(parent, "Plaza_Main_Paved_Square", Vector3.zero,
            new Vector3(plazaWidth, 0.55f, plazaDepth), paving);
        Part(parent, "Plaza_Outer_Base", new Vector3(0f, -0.31f, 0f),
            new Vector3(plazaWidth + 2.4f, 0.18f, plazaDepth + 2.4f), darkTrim);

        float halfW = plazaWidth * 0.5f;
        float halfD = plazaDepth * 0.5f;
        for (int side = -1; side <= 1; side += 2)
        {
            Part(parent, "Plaza_Long_Edge_Light", new Vector3(side * (halfW - 0.65f), 0.31f, 0f),
                new Vector3(0.12f, 0.07f, plazaDepth - 1.2f), glow);
            Part(parent, "Plaza_Short_Edge_Light", new Vector3(0f, 0.31f, side * (halfD - 0.65f)),
                new Vector3(plazaWidth - 1.2f, 0.07f, 0.12f), glow);
        }

        for (int i = -2; i <= 2; i++)
        {
            Part(parent, "Paving_Grid_Line", new Vector3(i * 10f, 0.29f, 0f),
                new Vector3(0.045f, 0.025f, plazaDepth - 4f), metal);
            Part(parent, "Paving_Grid_Line", new Vector3(0f, 0.29f, i * 8f),
                new Vector3(plazaWidth - 4f, 0.025f, 0.045f), metal);
        }
    }

    private void BuildLandmark(Transform parent)
    {
        Part(parent, "Landmark_Base_Plinth", new Vector3(0f, 0.55f, 0f),
            new Vector3(13f, 0.65f, 13f), darkTrim);
        Part(parent, "Landmark_Illuminated_Plinth", new Vector3(0f, 0.91f, 0f),
            new Vector3(11.8f, 0.12f, 11.8f), glow);
        Part(parent, "Landmark_Core_Support", new Vector3(0f, 3.3f, 0f),
            new Vector3(1.0f, 4.7f, 1.0f), metal);

        GameObject core = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        core.name = "Central_Holographic_Core";
        core.transform.SetParent(parent, false);
        core.transform.localPosition = new Vector3(0f, 6.0f, 0f);
        core.transform.localScale = Vector3.one * 4.2f;
        SetVisual(core, glow);
        hologramCore = core.transform;

        orbitRingA = CreateRing(parent, "Hologram_Orbit_Ring_A", 6.7f, 0.10f,
            new Vector3(0f, 6.0f, 0f), glass);
        orbitRingB = CreateRing(parent, "Hologram_Orbit_Ring_B", 8.4f, 0.08f,
            new Vector3(0f, 6.0f, 0f), glow);
        orbitRingA.localRotation = Quaternion.Euler(28f, 0f, 12f);
        orbitRingB.localRotation = Quaternion.Euler(-34f, 0f, -18f);

        for (int i = 0; i < 4; i++)
        {
            float angle = i * 90f;
            GameObject fin = Part(parent, "Landmark_Vertical_Fin",
                new Vector3(Mathf.Sin(angle * Mathf.Deg2Rad) * 5.1f, 2.1f,
                    Mathf.Cos(angle * Mathf.Deg2Rad) * 5.1f),
                new Vector3(0.22f, 3.2f, 0.55f), metal);
            fin.transform.localRotation = Quaternion.Euler(0f, angle, 0f);
        }
    }

    private Transform CreateRing(Transform parent, string name, float diameter,
        float thickness, Vector3 position, Material material)
    {
        GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        ring.name = name;
        ring.transform.SetParent(parent, false);
        ring.transform.localPosition = position;
        ring.transform.localScale = new Vector3(diameter, thickness, diameter);
        SetVisual(ring, material);
        return ring.transform;
    }

    private void BuildPillars(Transform parent)
    {
        float radiusX = plazaWidth * 0.43f;
        float radiusZ = plazaDepth * 0.40f;
        for (int i = 0; i < landmarkPillars; i++)
        {
            float angle = i * Mathf.PI * 2f / landmarkPillars;
            Vector3 p = new Vector3(Mathf.Cos(angle) * radiusX, 1.9f,
                Mathf.Sin(angle) * radiusZ);
            Part(parent, "Plaza_Light_Pillar", p, new Vector3(0.65f, 3.8f, 0.65f), metal);
            Part(parent, "Plaza_Pillar_Light", p + Vector3.up * 1.8f,
                new Vector3(0.82f, 0.18f, 0.82f), glow);
        }
    }

    private void BuildApproaches(Transform parent)
    {
        float halfW = plazaWidth * 0.5f;
        float halfD = plazaDepth * 0.5f;
        Part(parent, "North_Approach", new Vector3(0f, -0.02f, halfD + 6f),
            new Vector3(13f, 0.32f, 12f), darkTrim);
        Part(parent, "South_Approach", new Vector3(0f, -0.02f, -halfD - 6f),
            new Vector3(13f, 0.32f, 12f), darkTrim);
        Part(parent, "East_Approach", new Vector3(halfW + 6f, -0.02f, 0f),
            new Vector3(12f, 0.32f, 13f), darkTrim);
        Part(parent, "West_Approach", new Vector3(-halfW - 6f, -0.02f, 0f),
            new Vector3(12f, 0.32f, 13f), darkTrim);
    }

    private void BuildSeating(Transform parent)
    {
        for (int i = 0; i < 4; i++)
        {
            float angle = i * 90f * Mathf.Deg2Rad;
            Vector3 p = new Vector3(Mathf.Cos(angle) * 21f, 0.55f,
                Mathf.Sin(angle) * 16f);
            GameObject bench = Part(parent, "Plaza_Bench_Seat", p,
                new Vector3(4.2f, 0.22f, 0.85f), metal);
            bench.transform.localRotation = Quaternion.Euler(0f, -i * 90f, 0f);
            Part(parent, "Plaza_Bench_Base", p + Vector3.down * 0.35f,
                new Vector3(3.6f, 0.45f, 0.5f), darkTrim);
        }
    }

    private GameObject Part(Transform parent, string name, Vector3 localPosition,
        Vector3 scale, Material material)
    {
        GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
        part.name = name;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPosition;
        part.transform.localScale = scale;
        SetVisual(part, material);
        return part;
    }

    private void SetVisual(GameObject obj, Material material)
    {
        Renderer renderer = obj.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
        }
        Collider collider = obj.GetComponent<Collider>();
        if (collider != null) Destroy(collider);
    }

    private Material MakeMaterial(Color color, float emission)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader == null)
        {
            Debug.LogWarning("RIDER central plaza could not find a supported shader.");
            return null;
        }
        Material material = new Material(shader);
        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
        else material.color = color;
        if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", 0.28f);
        if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", 0.7f);
        if (emission > 0f && material.HasProperty("_EmissionColor"))
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", color * emission);
        }
        material.enableInstancing = true;
        ownedMaterials.Add(material);
        return material;
    }

    private void Update()
    {
        if (hologramCore == null) return;
        phase += Time.deltaTime;
        hologramCore.localScale = Vector3.one * (4.0f + Mathf.Sin(phase * 1.7f) * 0.18f);
        orbitRingA.Rotate(Vector3.up, 24f * Time.deltaTime, Space.Self);
        orbitRingB.Rotate(Vector3.up, -17f * Time.deltaTime, Space.Self);
    }

    private static float GroundHeight(float x, float z)
    {
        const float scale = 0.008f;
        float broad = Mathf.PerlinNoise((x + 1200f) * scale, (z - 700f) * scale);
        float detail = Mathf.PerlinNoise((x - 340f) * scale * 3.4f, (z + 900f) * scale * 3.4f);
        float ridge = 1f - Mathf.Abs(2f * Mathf.PerlinNoise((x + 80f) * scale * 0.48f,
            (z - 220f) * scale * 0.48f) - 1f);
        return (broad * 0.70f + detail * 0.12f + ridge * 0.18f) * 34f;
    }

    private void OnDestroy()
    {
        foreach (Material material in ownedMaterials)
            if (material != null) Destroy(material);
        ownedMaterials.Clear();
    }
}
