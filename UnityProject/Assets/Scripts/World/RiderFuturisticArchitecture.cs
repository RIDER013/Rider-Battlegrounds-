using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class RiderFuturisticArchitecture : MonoBehaviour
{
    [Header("Architecture detail")]
    [SerializeField] private int maximumTowers = 8;
    [SerializeField] private float visibilityDistance = 360f;
    [SerializeField] private float visibilityHysteresis = 45f;

    private readonly List<Material> ownedMaterials = new List<Material>();

    private void Start()
    {
        Material frame = CreateMaterial(new Color(0.12f, 0.20f, 0.27f), 0.18f, false);
        Material glass = CreateMaterial(new Color(0.035f, 0.16f, 0.22f), 0.48f, false);
        Material cyan = CreateMaterial(new Color(0.04f, 0.72f, 0.98f), 2.1f, true);
        Material amber = CreateMaterial(new Color(1f, 0.38f, 0.12f), 1.45f, true);

        int built = 0;
        Transform[] all = GetComponentsInChildren<Transform>(true);
        for (int i = 0; i < all.Length && built < maximumTowers; i++)
        {
            Transform tower = all[i];
            if (!tower.name.StartsWith("Neo_City_Tower_")) continue;
            if (tower.Find("RIDER_Architecture_Detail") != null) continue;
            BuildTowerDetail(tower, frame, glass, cyan, amber);
            built++;
        }
    }

    private void BuildTowerDetail(Transform tower, Material frame, Material glass, Material cyan, Material amber)
    {
        Vector3 size = tower.localScale;
        float halfX = 0.505f;
        float halfZ = 0.505f;

        GameObject root = new GameObject("RIDER_Architecture_Detail");
        root.transform.SetParent(tower, false);
        WorldDistanceVisibility visibility = root.AddComponent<WorldDistanceVisibility>();

        // A recessed-looking sky lobby belt and two slim framing rails on each face.
        GameObject lobby = CreatePart(root.transform, "Sky_Lobby_Glass_Belt",
            new Vector3(0f, 0.12f, 0f), new Vector3(1.025f, 0.105f, 1.025f), glass);
        CreatePart(root.transform, "Sky_Lobby_Upper_Frame",
            new Vector3(0f, 0.18f, 0f), new Vector3(1.045f, 0.018f, 1.045f), cyan);
        CreatePart(root.transform, "Sky_Lobby_Lower_Frame",
            new Vector3(0f, 0.065f, 0f), new Vector3(1.035f, 0.014f, 1.035f), frame);

        for (int side = 0; side < 4; side++)
        {
            float angle = side * 90f;
            GameObject rail = CreatePart(root.transform, "Facade_Outer_Frame",
                new Vector3(0f, 0f, halfZ), new Vector3(0.035f, 0.94f, 0.025f), frame);
            rail.transform.localRotation = Quaternion.Euler(0f, angle, 0f);

            GameObject lightStrip = CreatePart(root.transform, "Facade_Accent_Light",
                new Vector3(0.36f, 0f, halfZ + 0.004f), new Vector3(0.012f, 0.82f, 0.009f), cyan);
            lightStrip.transform.localRotation = Quaternion.Euler(0f, angle, 0f);
        }

        // Rooftop service deck, equipment housings and a compact beacon mast.
        CreatePart(root.transform, "Rooftop_Service_Deck",
            new Vector3(0f, 0.515f, 0f), new Vector3(0.78f, 0.035f, 0.78f), frame);
        CreatePart(root.transform, "Rooftop_Equipment_Housing",
            new Vector3(-0.16f, 0.56f, 0.08f), new Vector3(0.22f, 0.075f, 0.20f), glass);
        CreatePart(root.transform, "Rooftop_Equipment_Housing_2",
            new Vector3(0.17f, 0.55f, -0.12f), new Vector3(0.16f, 0.06f, 0.14f), frame);
        CreatePart(root.transform, "Rooftop_Beacon",
            new Vector3(0f, 0.60f, 0f), new Vector3(0.035f, 0.12f, 0.035f), amber);

        visibility.Configure(visibilityDistance, visibilityHysteresis);
    }

    private GameObject CreatePart(Transform parent, string partName, Vector3 localPosition,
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
        return part;
    }

    private Material CreateMaterial(Color color, float emission, bool emissive)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader == null)
        {
            Debug.LogWarning("RIDER architecture could not find a supported material shader.");
            return null;
        }

        Material material = new Material(shader);
        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
        else material.color = color;
        if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", 0.28f);
        if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", 0.72f);
        if (emissive && material.HasProperty("_EmissionColor"))
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", color * emission);
        }
        material.enableInstancing = true;
        ownedMaterials.Add(material);
        return material;
    }

    private void OnDestroy()
    {
        foreach (Material material in ownedMaterials)
            if (material != null) Destroy(material);
    }
}