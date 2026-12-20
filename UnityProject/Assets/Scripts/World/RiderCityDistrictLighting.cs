using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class RiderCityDistrictLighting : MonoBehaviour
{
    [Header("District gateways")]
    [SerializeField, Range(2, 6)] private int gatewayCount = 4;
    [SerializeField, Min(10f)] private float lightRange = 30f;
    [SerializeField, Min(0f)] private float nightLightIntensity = 2.8f;

    private readonly List<Material> ownedMaterials = new List<Material>();
    private readonly List<Light> districtLights = new List<Light>();
    private readonly List<Renderer> beaconRenderers = new List<Renderer>();
    private readonly List<MaterialPropertyBlock> propertyBlocks = new List<MaterialPropertyBlock>();
    private RiderDayNightCycle dayNight;

    private static readonly Vector3[] Sites =
    {
        new Vector3(145f, 0f, -145f),
        new Vector3(285f, 0f, -45f),
        new Vector3(165f, 0f, 115f),
        new Vector3(275f, 0f, 175f),
        new Vector3(215f, 0f, 25f),
        new Vector3(125f, 0f, 30f)
    };

    private void Start()
    {
        dayNight = FindFirstObjectByType<RiderDayNightCycle>();
        Material structure = CreateMaterial(new Color(0.07f, 0.13f, 0.19f), 0f);
        Material glass = CreateMaterial(new Color(0.025f, 0.18f, 0.25f), 0.25f);
        Material beacon = CreateMaterial(new Color(0.04f, 0.68f, 1f), 2.4f);

        int count = Mathf.Clamp(gatewayCount, 2, Sites.Length);
        for (int i = 0; i < count; i++)
            BuildGateway(i, Sites[i], structure, glass, beacon);
    }

    private void BuildGateway(int index, Vector3 site, Material structure, Material glass, Material beacon)
    {
        Vector3 origin = site;
        RaycastHit hit;
        if (Physics.Raycast(site + Vector3.up * 220f, Vector3.down, out hit, 420f))
            origin.y = hit.point.y + 0.08f;
        else
            origin.y = 18f;

        GameObject root = new GameObject("RIDER_District_Gateway_" + (index + 1));
        root.transform.SetParent(transform, false);
        root.transform.position = origin;
        root.transform.rotation = Quaternion.Euler(0f, (index % 2) * 90f, 0f);
        WorldDistanceVisibility visibility = root.AddComponent<WorldDistanceVisibility>();

        CreatePart(root.transform, "Gateway_Base", new Vector3(0f, 0.22f, 0f),
            new Vector3(13f, 0.44f, 3.2f), structure);
        CreatePart(root.transform, "Gateway_Left_Pylon", new Vector3(-5.5f, 4.1f, 0f),
            new Vector3(0.9f, 7.8f, 1.1f), glass);
        CreatePart(root.transform, "Gateway_Right_Pylon", new Vector3(5.5f, 4.1f, 0f),
            new Vector3(0.9f, 7.8f, 1.1f), glass);
        CreatePart(root.transform, "Gateway_Upper_Beam", new Vector3(0f, 7.8f, 0f),
            new Vector3(12f, 0.65f, 1.35f), structure);
        Renderer strip = CreatePart(root.transform, "Gateway_Emissive_Signature",
            new Vector3(0f, 7.82f, 0.72f), new Vector3(8.5f, 0.12f, 0.08f), beacon);
        beaconRenderers.Add(strip);
        propertyBlocks.Add(new MaterialPropertyBlock());

        CreatePart(root.transform, "Gateway_Left_Guide_Light",
            new Vector3(-5.5f, 0.72f, 0.62f), new Vector3(0.13f, 0.08f, 1.1f), beacon);
        CreatePart(root.transform, "Gateway_Right_Guide_Light",
            new Vector3(5.5f, 0.72f, 0.62f), new Vector3(0.13f, 0.08f, 1.1f), beacon);

        GameObject lightObject = new GameObject("District_Area_Light");
        lightObject.transform.SetParent(root.transform, false);
        lightObject.transform.localPosition = new Vector3(0f, 7.2f, 1.8f);
        Light area = lightObject.AddComponent<Light>();
        area.type = LightType.Point;
        area.color = new Color(0.12f, 0.68f, 1f);
        area.range = lightRange;
        area.intensity = nightLightIntensity;
        area.shadows = LightShadows.None;
        districtLights.Add(area);

        visibility.Configure(300f, 40f);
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

    private Material CreateMaterial(Color color, float emission)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader == null) return null;

        Material material = new Material(shader);
        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
        else material.color = color;
        if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", 0.32f);
        if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", 0.68f);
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
        float night = 1f;
        if (dayNight != null)
        {
            float elevation = Mathf.Sin((dayNight.TimeOfDay * 360f - 90f) * Mathf.Deg2Rad);
            float daylight = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-0.12f, 0.18f, elevation));
            night = 1f - daylight;
        }

        float pulse = 0.82f + Mathf.Sin(Time.time * 1.35f) * 0.18f;
        for (int i = 0; i < districtLights.Count; i++)
            districtLights[i].intensity = nightLightIntensity * Mathf.Lerp(0.12f, 1f, night) * pulse;

        for (int i = 0; i < beaconRenderers.Count; i++)
        {
            MaterialPropertyBlock block = propertyBlocks[i];
            beaconRenderers[i].GetPropertyBlock(block);
            block.SetColor("_EmissionColor", new Color(0.04f, 0.68f, 1f) * (1.2f + night * 1.8f) * pulse);
            beaconRenderers[i].SetPropertyBlock(block);
        }
    }

    private void OnDestroy()
    {
        foreach (Material material in ownedMaterials)
            if (material != null) Destroy(material);
    }
}
