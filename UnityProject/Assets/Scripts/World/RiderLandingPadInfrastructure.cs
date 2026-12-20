using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Decorative landing pads and parked autonomous shuttles for the city district.
/// No flight control, player transport or collision gameplay is provided here.
/// </summary>
[DisallowMultipleComponent]
public sealed class RiderLandingPadInfrastructure : MonoBehaviour
{
    [SerializeField, Range(1, 4)] private int padCount = 2;
    [SerializeField, Min(0.1f)] private float beaconPulseSpeed = 2f;

    private readonly List<PadUnit> pads = new List<PadUnit>();
    private readonly List<Material> materials = new List<Material>();

    private static readonly Vector2[] Sites =
    {
        new Vector2(220f, -105f),
        new Vector2(225f, 150f),
        new Vector2(285f, 35f),
        new Vector2(155f, -150f)
    };

    private sealed class PadUnit
    {
        public Transform beacon;
        public Material beaconMaterial;
        public float phase;
    }

    private void Start()
    {
        int count = Mathf.Clamp(padCount, 1, Sites.Length);
        for (int i = 0; i < count; i++) BuildPad(i);
    }

    private void Update()
    {
        float time = Time.time;
        foreach (PadUnit pad in pads)
        {
            float pulse = 1.5f + (Mathf.Sin(time * beaconPulseSpeed + pad.phase) + 1f) * 0.8f;
            if (pad.beaconMaterial != null && pad.beaconMaterial.HasProperty("_EmissionColor"))
                pad.beaconMaterial.SetColor("_EmissionColor", new Color(0.02f, 0.72f, 1f) * pulse);
            pad.beacon.localScale = Vector3.one * (0.8f + pulse * 0.08f);
        }
    }

    private void BuildPad(int index)
    {
        Vector2 site = Sites[index];
        Vector3 position = new Vector3(site.x, HeightAt(site.x, site.y) + 0.8f, site.y);

        GameObject rootObject = new GameObject("City_Landing_Pad_" + (index + 1));
        rootObject.transform.SetParent(transform, false);
        rootObject.transform.position = position;
        Transform root = rootObject.transform;

        Material deck = MakeMaterial(new Color(0.055f, 0.085f, 0.12f), Color.black);
        Material trim = MakeMaterial(new Color(0.08f, 0.48f, 0.68f),
            new Color(0.02f, 0.38f, 0.72f) * 1.3f);
        Material beacon = MakeMaterial(new Color(0.03f, 0.65f, 0.9f),
            new Color(0.02f, 0.72f, 1f) * 2f);

        GameObject platform = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        platform.name = "Landing_Pad_Deck";
        platform.transform.SetParent(root, false);
        platform.transform.localPosition = Vector3.zero;
        platform.transform.localScale = new Vector3(19f, 0.65f, 19f);
        AssignVisual(platform, deck);

        CreateRing(root, "Pad_Outer_Glow_Ring", 9.0f, 0.16f, trim, 0.42f);
        CreateRing(root, "Pad_Inner_Marking", 6.5f, 0.075f, trim, 0.48f);
        CreateRing(root, "Pad_Center_Marking", 2.2f, 0.06f, trim, 0.5f);

        CreateMarking(root, "Landing_Crossbar_A", new Vector3(0f, 0.34f, 0f),
            new Vector3(0.22f, 0.035f, 11f), trim);
        CreateMarking(root, "Landing_Crossbar_B", new Vector3(0f, 0.35f, 0f),
            new Vector3(11f, 0.035f, 0.22f), trim);

        for (int lightIndex = 0; lightIndex < 8; lightIndex++)
        {
            float angle = lightIndex * Mathf.PI * 2f / 8f;
            Vector3 lampPosition = new Vector3(Mathf.Cos(angle) * 8.2f, 0.48f, Mathf.Sin(angle) * 8.2f);
            GameObject lamp = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            lamp.name = "Pad_Approach_Light_" + (lightIndex + 1);
            lamp.transform.SetParent(root, false);
            lamp.transform.localPosition = lampPosition;
            lamp.transform.localScale = Vector3.one * 0.34f;
            AssignVisual(lamp, beacon);
        }

        GameObject beaconObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        beaconObject.name = "Landing_Beacon";
        beaconObject.transform.SetParent(root, false);
        beaconObject.transform.localPosition = new Vector3(0f, 2.5f, 0f);
        beaconObject.transform.localScale = Vector3.one * 0.8f;
        AssignVisual(beaconObject, beacon);

        CreateParkedShuttle(root, deck, trim, beacon);

        pads.Add(new PadUnit
        {
            beacon = beaconObject.transform,
            beaconMaterial = beacon,
            phase = index * 1.3f
        });
    }

    private static void CreateParkedShuttle(Transform parent, Material hull, Material trim, Material glow)
    {
        GameObject shuttle = new GameObject("Docked_Autonomous_Shuttle");
        shuttle.transform.SetParent(parent, false);
        shuttle.transform.localPosition = new Vector3(0f, 1.25f, -3.4f);
        shuttle.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);

        CreatePart(shuttle.transform, "Shuttle_Fuselage", PrimitiveType.Cube,
            Vector3.zero, new Vector3(5.2f, 0.8f, 2.2f), hull);
        CreatePart(shuttle.transform, "Shuttle_Canopy", PrimitiveType.Sphere,
            new Vector3(0.15f, 0.47f, 0f), new Vector3(2.1f, 0.48f, 1.65f), trim);
        CreatePart(shuttle.transform, "Shuttle_Left_Wing", PrimitiveType.Cube,
            new Vector3(-0.35f, -0.08f, -2.2f), new Vector3(2.1f, 0.16f, 2.5f), hull);
        CreatePart(shuttle.transform, "Shuttle_Right_Wing", PrimitiveType.Cube,
            new Vector3(-0.35f, -0.08f, 2.2f), new Vector3(2.1f, 0.16f, 2.5f), hull);
        CreatePart(shuttle.transform, "Shuttle_Engine_Glow", PrimitiveType.Sphere,
            new Vector3(-2.55f, 0f, 0f), new Vector3(0.35f, 0.42f, 0.9f), glow);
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

    private static void CreateMarking(Transform parent, string name, Vector3 position,
        Vector3 scale, Material material)
    {
        GameObject marking = GameObject.CreatePrimitive(PrimitiveType.Cube);
        marking.name = name;
        marking.transform.SetParent(parent, false);
        marking.transform.localPosition = position;
        marking.transform.localScale = scale;
        AssignVisual(marking, material);
    }

    private static void CreateRing(Transform parent, string name, float radius, float width,
        Material material, float y)
    {
        GameObject ringObject = new GameObject(name);
        ringObject.transform.SetParent(parent, false);
        ringObject.transform.localPosition = new Vector3(0f, y, 0f);
        LineRenderer line = ringObject.AddComponent<LineRenderer>();
        const int segments = 72;
        line.positionCount = segments + 1;
        line.useWorldSpace = false;
        line.widthMultiplier = width;
        line.sharedMaterial = material;
        line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        for (int i = 0; i <= segments; i++)
        {
            float angle = i * Mathf.PI * 2f / segments;
            line.SetPosition(i, new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius));
        }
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
            Debug.LogError("RIDER landing pads could not find a compatible shader.");
            return null;
        }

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
