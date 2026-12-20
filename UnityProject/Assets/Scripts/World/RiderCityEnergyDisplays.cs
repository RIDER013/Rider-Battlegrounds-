using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Lightweight decorative energy kiosks for the futuristic city.
/// These displays are visual set dressing, not interactive gameplay objects.
/// </summary>
[DisallowMultipleComponent]
public sealed class RiderCityEnergyDisplays : MonoBehaviour
{
    [SerializeField, Range(1, 5)] private int displayCount = 3;
    [SerializeField, Min(0.1f)] private float rotationSpeed = 24f;

    private readonly List<Display> displays = new List<Display>();
    private static readonly Vector3[] Locations =
    {
        new Vector3(210f, 0f, -145f),
        new Vector3(270f, 0f, 55f),
        new Vector3(155f, 0f, 120f),
        new Vector3(235f, 0f, 185f),
        new Vector3(180f, 0f, -35f)
    };

    private sealed class Display
    {
        public Transform root;
        public Transform ringA;
        public Transform ringB;
        public Transform core;
        public Material coreMaterial;
        public float phase;
    }

    private void Start()
    {
        int count = Mathf.Clamp(displayCount, 1, Locations.Length);
        for (int i = 0; i < count; i++) CreateDisplay(i);
    }

    private void Update()
    {
        float t = Time.time;
        foreach (Display display in displays)
        {
            display.ringA.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.Self);
            display.ringB.Rotate(new Vector3(0.35f, 1f, 0.2f), -rotationSpeed * 0.72f * Time.deltaTime, Space.Self);
            float pulse = 1f + Mathf.Sin(t * 2.1f + display.phase) * 0.13f;
            display.core.localScale = Vector3.one * (1.15f * pulse);
            if (display.coreMaterial != null && display.coreMaterial.HasProperty("_EmissionColor"))
                display.coreMaterial.SetColor("_EmissionColor",
                    new Color(0.02f, 0.58f, 1f) * (1.7f + pulse * 0.55f));
        }
    }

    private void CreateDisplay(int index)
    {
        Vector3 position = Locations[index];
        position.y = TerrainHeightEstimate(position.x, position.z) + 2.4f;

        GameObject rootObject = new GameObject("City_Energy_Display_" + (index + 1));
        rootObject.transform.SetParent(transform, false);
        rootObject.transform.position = position;
        Transform root = rootObject.transform;

        Material metal = MakeMaterial(new Color(0.035f, 0.09f, 0.14f), Color.black);
        Material glow = MakeMaterial(new Color(0.04f, 0.55f, 0.85f),
            new Color(0.02f, 0.58f, 1f) * 2.2f);

        GameObject baseObject = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        baseObject.name = "Energy_Display_Base";
        baseObject.transform.SetParent(root, false);
        baseObject.transform.localPosition = new Vector3(0f, -1.65f, 0f);
        baseObject.transform.localScale = new Vector3(2.8f, 0.55f, 2.8f);
        AssignVisual(baseObject, metal);

        GameObject coreObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        coreObject.name = "Floating_Energy_Core";
        coreObject.transform.SetParent(root, false);
        coreObject.transform.localPosition = Vector3.zero;
        coreObject.transform.localScale = Vector3.one * 1.15f;
        AssignVisual(coreObject, glow);

        Transform ringA = CreateRing(root, "Energy_Ring_Outer", 2.15f, 0.075f, glow);
        ringA.localRotation = Quaternion.Euler(72f, 0f, 0f);
        Transform ringB = CreateRing(root, "Energy_Ring_Inner", 1.55f, 0.055f, glow);
        ringB.localRotation = Quaternion.Euler(18f, 58f, 24f);

        GameObject labelObject = new GameObject("Energy_Display_Label");
        labelObject.transform.SetParent(root, false);
        labelObject.transform.localPosition = new Vector3(0f, 2.55f, 0f);
        TextMesh label = labelObject.AddComponent<TextMesh>();
        label.text = index == 0 ? "CITY POWER // ONLINE" :
            index == 1 ? "RIDER GRID // ACTIVE" : "ENERGY NODE // STABLE";
        label.fontSize = 48;
        label.characterSize = 0.035f;
        label.anchor = TextAnchor.MiddleCenter;
        label.alignment = TextAlignment.Center;
        label.color = new Color(0.45f, 0.88f, 1f);
        label.fontStyle = FontStyle.Bold;
        label.GetComponent<MeshRenderer>().sharedMaterial = glow;

        displays.Add(new Display
        {
            root = root,
            ringA = ringA,
            ringB = ringB,
            core = coreObject.transform,
            coreMaterial = glow,
            phase = index * 1.17f
        });
    }

    private static Transform CreateRing(Transform parent, string name, float radius, float width, Material material)
    {
        GameObject ringObject = new GameObject(name);
        ringObject.transform.SetParent(parent, false);
        LineRenderer line = ringObject.AddComponent<LineRenderer>();
        const int segments = 64;
        line.positionCount = segments + 1;
        line.useWorldSpace = false;
        line.loop = false;
        line.widthMultiplier = width;
        line.sharedMaterial = material;
        line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        line.receiveShadows = false;
        for (int i = 0; i <= segments; i++)
        {
            float angle = i * Mathf.PI * 2f / segments;
            line.SetPosition(i, new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius));
        }
        return ringObject.transform;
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

    private static Material MakeMaterial(Color baseColor, Color emission)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader == null) return null;
        Material material = new Material(shader);
        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", baseColor);
        else material.color = baseColor;
        if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", 0.82f);
        if (emission.maxColorComponent > 0f && material.HasProperty("_EmissionColor"))
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", emission);
        }
        material.enableInstancing = true;
        return material;
    }

    private static float TerrainHeightEstimate(float x, float z)
    {
        float broad = Mathf.PerlinNoise((x + 1200f) * 0.008f, (z - 700f) * 0.008f);
        float detail = Mathf.PerlinNoise((x - 340f) * 0.0272f, (z + 900f) * 0.0272f);
        float ridge = 1f - Mathf.Abs(2f * Mathf.PerlinNoise((x + 80f) * 0.00384f, (z - 220f) * 0.00384f) - 1f);
        return (broad * 0.70f + detail * 0.12f + ridge * 0.18f) * 34f;
    }

    private void OnDestroy()
    {
        foreach (Display display in displays)
            if (display.coreMaterial != null) Destroy(display.coreMaterial);
        // Each display currently owns one shared metal material and one glow material.
        // Glow materials are released above; remove generated metal instances with the root.
        Material[] unused = System.Array.Empty<Material>();
    }
}
