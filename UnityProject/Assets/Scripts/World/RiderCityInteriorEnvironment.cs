using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

[DisallowMultipleComponent]
public sealed class RiderCityInteriorEnvironment : MonoBehaviour
{
    [Header("Interior layout")]
    [SerializeField, Range(1, 5)] private int interiorCount = 3;
    [SerializeField] private float roomWidth = 24f;
    [SerializeField] private float roomDepth = 18f;
    [SerializeField] private float roomHeight = 6f;
    [SerializeField] private float galleryWidth = 20f;
    [SerializeField] private float galleryDepth = 16f;

    private readonly List<Material> ownedMaterials = new List<Material>();
    private Material floorMaterial;
    private Material wallMaterial;
    private Material trimMaterial;
    private Material glassMaterial;
    private Material glowMaterial;
    private Material furnitureMaterial;

    private static readonly Vector2[] DefaultSites =
    {
        new Vector2(150f, -120f),
        new Vector2(315f, 55f),
        new Vector2(150f, 185f),
        new Vector2(285f, 185f),
        new Vector2(105f, -35f)
    };

    private void Start()
    {
        floorMaterial = MakeMaterial(new Color(0.20f, 0.25f, 0.29f), 0f);
        wallMaterial = MakeMaterial(new Color(0.075f, 0.12f, 0.16f), 0f);
        trimMaterial = MakeMaterial(new Color(0.25f, 0.34f, 0.39f), 0f);
        glassMaterial = MakeMaterial(new Color(0.025f, 0.28f, 0.38f), 0.7f);
        glowMaterial = MakeMaterial(new Color(0.025f, 0.70f, 1f), 2f);
        furnitureMaterial = MakeMaterial(new Color(0.16f, 0.21f, 0.25f), 0f);

        for (int i = 0; i < interiorCount; i++)
        {
            Vector2 site = DefaultSites[i];
            BuildInterior(i + 1, site.x, site.y);
        }
    }

    private void BuildInterior(int index, float x, float z)
    {
        GameObject root = new GameObject("City_Interior_Exploreable_Lobby_" + index);
        root.transform.SetParent(transform, false);
        root.transform.position = new Vector3(x, GroundHeight(x, z) + 0.08f, z);
        root.AddComponent<WorldDistanceVisibility>().Configure(260f, 35f);

        BuildRoomShell(root.transform);
        BuildExplorationGallery(root.transform);
        BuildInteriorLighting(root.transform);
        BuildReceptionArea(root.transform);
        BuildSeatingArea(root.transform);
        BuildInteractiveLookingDisplays(root.transform);
        BuildWayfinding(root.transform, index);
    }

    private void BuildRoomShell(Transform parent)
    {
        float halfW = roomWidth * 0.5f;
        float halfD = roomDepth * 0.5f;
        float wallThickness = 0.45f;

        SolidPart(parent, "Interior_Floor", new Vector3(0f, 0f, 0f),
            new Vector3(roomWidth, 0.35f, roomDepth), floorMaterial);
        SolidPart(parent, "Interior_Ceiling", new Vector3(0f, roomHeight, 0f),
            new Vector3(roomWidth, 0.35f, roomDepth), wallMaterial);

        // Side walls and a split rear wall leave a central doorway into the gallery.
        SolidPart(parent, "Interior_Left_Wall", new Vector3(-halfW, roomHeight * 0.5f, 0f),
            new Vector3(wallThickness, roomHeight, roomDepth), wallMaterial);
        SolidPart(parent, "Interior_Right_Wall", new Vector3(halfW, roomHeight * 0.5f, 0f),
            new Vector3(wallThickness, roomHeight, roomDepth), wallMaterial);

        float wingWidth = (roomWidth - 5.5f) * 0.5f;
        SolidPart(parent, "Entrance_Left_Wing", new Vector3(-(5.5f + wingWidth) * 0.5f, roomHeight * 0.5f, -halfD),
            new Vector3(wingWidth, roomHeight, wallThickness), wallMaterial);
        SolidPart(parent, "Entrance_Right_Wing", new Vector3((5.5f + wingWidth) * 0.5f, roomHeight * 0.5f, -halfD),
            new Vector3(wingWidth, roomHeight, wallThickness), wallMaterial);
        SolidPart(parent, "Gallery_Door_Left_Wing", new Vector3(-(5.5f + wingWidth) * 0.5f, roomHeight * 0.5f, halfD),
            new Vector3(wingWidth, roomHeight, wallThickness), wallMaterial);
        SolidPart(parent, "Gallery_Door_Right_Wing", new Vector3((5.5f + wingWidth) * 0.5f, roomHeight * 0.5f, halfD),
            new Vector3(wingWidth, roomHeight, wallThickness), wallMaterial);

        // Glass bands and low-profile structural trim around the lobby.
        VisualPart(parent, "Rear_Glass_Band", new Vector3(0f, 3.9f, halfD - 0.27f),
            new Vector3(roomWidth - 2f, 1.3f, 0.08f), glassMaterial);
        VisualPart(parent, "Rear_Upper_Trim", new Vector3(0f, 4.65f, halfD - 0.18f),
            new Vector3(roomWidth - 1f, 0.12f, 0.16f), glowMaterial);
        VisualPart(parent, "Ceiling_Light_Recess", new Vector3(0f, roomHeight - 0.22f, 0f),
            new Vector3(roomWidth - 3f, 0.10f, 0.16f), glowMaterial);
        VisualPart(parent, "Entrance_Header", new Vector3(0f, roomHeight - 0.35f, -halfD),
            new Vector3(6.5f, 0.35f, 0.55f), trimMaterial);
    }

    private void BuildExplorationGallery(Transform parent)
    {
        float halfW = galleryWidth * 0.5f;
        float halfD = galleryDepth * 0.5f;
        float startZ = roomDepth * 0.5f + halfD;

        GameObject gallery = new GameObject("Connected_Research_Exploration_Gallery");
        gallery.transform.SetParent(parent, false);
        gallery.transform.localPosition = new Vector3(0f, 0f, startZ);

        SolidPart(gallery.transform, "Gallery_Floor", Vector3.zero,
            new Vector3(galleryWidth, 0.35f, galleryDepth), floorMaterial);
        SolidPart(gallery.transform, "Gallery_Ceiling", new Vector3(0f, roomHeight, 0f),
            new Vector3(galleryWidth, 0.35f, galleryDepth), wallMaterial);
        SolidPart(gallery.transform, "Gallery_Left_Wall", new Vector3(-halfW, roomHeight * 0.5f, 0f),
            new Vector3(0.45f, roomHeight, galleryDepth), wallMaterial);
        SolidPart(gallery.transform, "Gallery_Right_Wall", new Vector3(halfW, roomHeight * 0.5f, 0f),
            new Vector3(0.45f, roomHeight, galleryDepth), wallMaterial);
        SolidPart(gallery.transform, "Gallery_Rear_Wall", new Vector3(0f, roomHeight * 0.5f, halfD),
            new Vector3(galleryWidth, roomHeight, 0.45f), wallMaterial);

        VisualPart(gallery.transform, "Gallery_Ceiling_Light", new Vector3(0f, roomHeight - 0.25f, 0f),
            new Vector3(galleryWidth - 3f, 0.10f, 0.18f), glowMaterial);
        VisualPart(gallery.transform, "Gallery_Floor_Centre_Guide", new Vector3(0f, 0.20f, 0f),
            new Vector3(0.12f, 0.04f, galleryDepth - 2f), glowMaterial);
        VisualPart(gallery.transform, "Central_Exhibit_Plinth", new Vector3(0f, 0.55f, 1.2f),
            new Vector3(4.8f, 0.8f, 4.8f), furnitureMaterial);
        VisualPart(gallery.transform, "Central_Exhibit_Hologram", new Vector3(0f, 2.25f, 1.2f),
            new Vector3(2.1f, 2.5f, 0.22f), glassMaterial);
        VisualPart(gallery.transform, "Central_Exhibit_Ring", new Vector3(0f, 1.05f, 1.2f),
            new Vector3(5.4f, 0.08f, 5.4f), glowMaterial);

        for (int side = -1; side <= 1; side += 2)
        {
            float x = side * (halfW - 2.2f);
            VisualPart(gallery.transform, "Research_Display_Bay", new Vector3(x, 1.75f, -1.2f),
                new Vector3(0.18f, 2.8f, 6.2f), glassMaterial);
            VisualPart(gallery.transform, "Research_Display_Frame", new Vector3(x - side * 0.12f, 3.25f, -1.2f),
                new Vector3(0.12f, 0.10f, 6.6f), glowMaterial);
            VisualPart(gallery.transform, "Gallery_Information_Console", new Vector3(x - side * 2.0f, 0.7f, 5.0f),
                new Vector3(2.2f, 1.4f, 1.1f), furnitureMaterial);
            VisualPart(gallery.transform, "Gallery_Console_Screen", new Vector3(x - side * 2.0f, 1.55f, 4.42f),
                new Vector3(1.8f, 0.65f, 0.06f), glassMaterial);
        }

        for (int i = -1; i <= 1; i++)
        {
            VisualPart(gallery.transform, "Gallery_Structural_Beam", new Vector3(i * 6.2f, roomHeight * 0.5f, -5.8f),
                new Vector3(0.32f, roomHeight - 0.8f, 0.32f), trimMaterial);
            VisualPart(gallery.transform, "Gallery_Beam_Light", new Vector3(i * 6.2f, roomHeight - 0.8f, -5.8f),
                new Vector3(0.08f, 0.12f, 0.45f), glowMaterial);
        }

        GameObject labelObject = new GameObject("Research_Gallery_Label");
        labelObject.transform.SetParent(gallery.transform, false);
        labelObject.transform.localPosition = new Vector3(0f, 4.9f, halfD - 0.35f);
        TextMesh label = labelObject.AddComponent<TextMesh>();
        label.text = "RESEARCH GALLERY";
        label.anchor = TextAnchor.MiddleCenter;
        label.alignment = TextAlignment.Center;
        label.characterSize = 0.22f;
        label.fontSize = 48;
        label.color = new Color(0.45f, 0.92f, 1f);
        labelObject.GetComponent<MeshRenderer>().sharedMaterial = glowMaterial;
    }

    private void BuildInteriorLighting(Transform parent)
    {
        for (int i = -1; i <= 1; i++)
        {
            VisualPart(parent, "Ceiling_Light_Panel", new Vector3(i * 6.5f, roomHeight - 0.42f, 0f),
                new Vector3(2.8f, 0.08f, 5.2f), glowMaterial);
            VisualPart(parent, "Floor_Guide_Strip", new Vector3(i * 4.8f, 0.20f, -2f),
                new Vector3(0.08f, 0.035f, roomDepth - 3f), glowMaterial);
        }

        for (int side = -1; side <= 1; side += 2)
        {
            VisualPart(parent, "Lobby_Column", new Vector3(side * 9.2f, roomHeight * 0.5f, -1f),
                new Vector3(0.55f, roomHeight - 0.6f, 0.55f), trimMaterial);
            VisualPart(parent, "Lobby_Column_Light", new Vector3(side * 9.2f, roomHeight * 0.5f, -1f),
                new Vector3(0.08f, roomHeight - 1.1f, 0.62f), glowMaterial);
        }
    }

    private void BuildReceptionArea(Transform parent)
    {
        VisualPart(parent, "Reception_Desk_Base", new Vector3(0f, 0.85f, 4.2f),
            new Vector3(7.5f, 1.35f, 1.5f), furnitureMaterial);
        VisualPart(parent, "Reception_Desk_Front_Light", new Vector3(0f, 0.85f, 3.42f),
            new Vector3(6.7f, 0.16f, 0.08f), glowMaterial);
        VisualPart(parent, "Reception_Back_Display", new Vector3(0f, 3.15f, 8.35f),
            new Vector3(8.5f, 2.4f, 0.18f), glassMaterial);
        VisualPart(parent, "Reception_Display_Frame", new Vector3(0f, 4.42f, 8.25f),
            new Vector3(9f, 0.12f, 0.25f), glowMaterial);
    }

    private void BuildSeatingArea(Transform parent)
    {
        for (int i = 0; i < 3; i++)
        {
            float x = (i - 1) * 5.3f;
            VisualPart(parent, "Lobby_Seat", new Vector3(x, 0.62f, -4.8f),
                new Vector3(3.8f, 0.45f, 1.25f), furnitureMaterial);
            VisualPart(parent, "Lobby_Seat_Back", new Vector3(x, 1.35f, -4.25f),
                new Vector3(3.8f, 1.05f, 0.22f), trimMaterial);
            VisualPart(parent, "Lobby_Seat_Light", new Vector3(x, 0.9f, -5.42f),
                new Vector3(2.8f, 0.06f, 0.06f), glowMaterial);
        }
    }

    private void BuildInteractiveLookingDisplays(Transform parent)
    {
        for (int i = -1; i <= 1; i += 2)
        {
            float x = i * 8f;
            VisualPart(parent, "Information_Kiosk_Base", new Vector3(x, 0.9f, 1.8f),
                new Vector3(1.2f, 1.8f, 0.8f), furnitureMaterial);
            VisualPart(parent, "Information_Kiosk_Screen", new Vector3(x, 2.0f, 1.36f),
                new Vector3(1.0f, 1.1f, 0.06f), glassMaterial);
            VisualPart(parent, "Information_Kiosk_Status_Light", new Vector3(x, 2.62f, 1.31f),
                new Vector3(0.7f, 0.07f, 0.05f), glowMaterial);
        }
    }

    private void BuildWayfinding(Transform parent, int index)
    {
        GameObject labelObject = new GameObject("Lobby_District_Label");
        labelObject.transform.SetParent(parent, false);
        labelObject.transform.localPosition = new Vector3(0f, 5.0f, -8.65f);
        TextMesh label = labelObject.AddComponent<TextMesh>();
        label.text = "NEXUS LOBBY 0" + index;
        label.anchor = TextAnchor.MiddleCenter;
        label.alignment = TextAlignment.Center;
        label.characterSize = 0.24f;
        label.fontSize = 48;
        label.color = new Color(0.45f, 0.92f, 1f);
        labelObject.GetComponent<MeshRenderer>().sharedMaterial = glowMaterial;
    }

    private GameObject SolidPart(Transform parent, string name, Vector3 position,
        Vector3 scale, Material material)
    {
        GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
        part.name = name;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = position;
        part.transform.localScale = scale;
        ApplyMaterial(part, material);
        // Keep the primitive collider on floors and walls so the lobby can be entered and explored.
        return part;
    }

    private GameObject VisualPart(Transform parent, string name, Vector3 position,
        Vector3 scale, Material material)
    {
        GameObject part = SolidPart(parent, name, position, scale, material);
        Collider collider = part.GetComponent<Collider>();
        if (collider != null) Destroy(collider);
        return part;
    }

    private static void ApplyMaterial(GameObject part, Material material)
    {
        Renderer renderer = part.GetComponent<Renderer>();
        renderer.sharedMaterial = material;
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        renderer.receiveShadows = false;
    }

    private Material MakeMaterial(Color color, float emission)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader == null)
        {
            Debug.LogWarning("RIDER city interiors could not find a supported shader.");
            return null;
        }
        Material material = new Material(shader);
        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
        else material.color = color;
        if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", 0.22f);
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
