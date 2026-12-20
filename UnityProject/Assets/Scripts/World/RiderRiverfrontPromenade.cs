using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

[DisallowMultipleComponent]
public sealed class RiderRiverfrontPromenade : MonoBehaviour
{
    [Header("Riverfront layout")]
    [SerializeField, Range(2, 6)] private int bridgeCount = 3;
    [SerializeField, Min(8f)] private float promenadeLength = 620f;
    [SerializeField, Min(3f)] private float walkwayWidth = 4.2f;
    [SerializeField, Min(8f)] private float segmentLength = 16f;

    private readonly List<Material> ownedMaterials = new List<Material>();
    private Material deckMaterial;
    private Material trimMaterial;
    private Material railMaterial;
    private Material glassMaterial;
    private Material glowMaterial;
    private Material stoneMaterial;

    private void Start()
    {
        deckMaterial = MakeMaterial(new Color(0.18f, 0.25f, 0.29f), 0.08f, false);
        trimMaterial = MakeMaterial(new Color(0.055f, 0.09f, 0.12f), 0.18f, false);
        railMaterial = MakeMaterial(new Color(0.25f, 0.37f, 0.42f), 0.32f, false);
        glassMaterial = MakeMaterial(new Color(0.04f, 0.34f, 0.45f), 0.75f, true);
        glowMaterial = MakeMaterial(new Color(0.02f, 0.72f, 1f), 2.0f, true);
        stoneMaterial = MakeMaterial(new Color(0.28f, 0.34f, 0.37f), 0.12f, false);

        BuildPromenadeBank(-1f);
        BuildPromenadeBank(1f);
        BuildBridges();
        BuildRiverLookouts();
    }

    private void BuildPromenadeBank(float side)
    {
        int pieces = Mathf.CeilToInt(promenadeLength / segmentLength);
        for (int i = 0; i < pieces; i++)
        {
            float z0 = -promenadeLength * 0.5f + i * segmentLength;
            float z1 = Mathf.Min(z0 + segmentLength, promenadeLength * 0.5f);
            float midZ = (z0 + z1) * 0.5f;
            float halfWidth = Mathf.Abs(z1 - z0) * 0.5f;
            float riverX = RiverCenterX(midZ);
            float bankX = riverX + side * 13.5f;
            Vector3 ground = GroundPoint(bankX, midZ);

            GameObject root = CreateRoot("Riverfront_Promenade_" + (side < 0f ? "West_" : "East_") + i,
                ground, 280f, 38f);
            Part(root.transform, "Promenade_Deck", Vector3.up * 0.22f,
                new Vector3(walkwayWidth, 0.44f, Mathf.Max(1f, halfWidth * 2f + 0.2f)), deckMaterial);
            Part(root.transform, "Outer_Edge_Trim", new Vector3(side * walkwayWidth * 0.5f, 0.48f, 0f),
                new Vector3(0.16f, 0.12f, halfWidth * 2f), trimMaterial);
            Part(root.transform, "River_Edge_Guide_Light", new Vector3(-side * walkwayWidth * 0.5f, 0.48f, 0f),
                new Vector3(0.07f, 0.06f, halfWidth * 2f), glowMaterial);

            if (i % 2 == 0)
                BuildPromenadeLamp(root.transform, new Vector3(side * walkwayWidth * 0.36f, 0.45f, 0f));
        }
    }

    private void BuildPromenadeLamp(Transform parent, Vector3 position)
    {
        Part(parent, "Promenade_Lamp_Pole", position + new Vector3(0f, 1.8f, 0f),
            new Vector3(0.14f, 3.6f, 0.14f), railMaterial);
        Part(parent, "Promenade_Lamp_Head", position + new Vector3(0f, 3.68f, 0f),
            new Vector3(0.72f, 0.16f, 0.52f), glowMaterial);
    }

    private void BuildBridges()
    {
        for (int i = 0; i < bridgeCount; i++)
        {
            float z = -promenadeLength * 0.34f + i * (promenadeLength * 0.68f / Mathf.Max(1, bridgeCount - 1));
            float riverX = RiverCenterX(z);
            float groundY = HeightAt(riverX, z);
            GameObject root = CreateRoot("Riverfront_View_Bridge_" + (i + 1),
                new Vector3(riverX, groundY + 2.1f, z), 360f, 40f);

            Part(root.transform, "Bridge_Deck", Vector3.zero,
                new Vector3(27f, 0.55f, 5.2f), deckMaterial);
            Part(root.transform, "Bridge_Center_Guide", new Vector3(0f, 0.31f, 0f),
                new Vector3(26f, 0.07f, 0.12f), glowMaterial);

            for (int side = -1; side <= 1; side += 2)
            {
                Part(root.transform, "Bridge_Railing_Base", new Vector3(0f, 0.62f, side * 2.42f),
                    new Vector3(27f, 0.14f, 0.18f), trimMaterial);
                Part(root.transform, "Bridge_Glass_Railing", new Vector3(0f, 1.18f, side * 2.42f),
                    new Vector3(26.6f, 0.95f, 0.07f), glassMaterial);
                for (int post = -1; post <= 1; post += 2)
                {
                    Part(root.transform, "Bridge_Railing_Post", new Vector3(post * 12.5f, 1.12f, side * 2.42f),
                        new Vector3(0.18f, 1.1f, 0.18f), railMaterial);
                }
            }

            BuildBridgeApproach(root.transform, -1f);
            BuildBridgeApproach(root.transform, 1f);
        }
    }

    private void BuildBridgeApproach(Transform parent, float side)
    {
        Part(parent, "Bridge_Approach_Ramp", new Vector3(side * 15.4f, -0.35f, 0f),
            new Vector3(4.2f, 0.42f, 5.2f), stoneMaterial);
        Part(parent, "Approach_Guide_Light", new Vector3(side * 15.4f, -0.10f, side * 2.25f),
            new Vector3(4.0f, 0.05f, 0.08f), glowMaterial);
    }

    private void BuildRiverLookouts()
    {
        float[] positions = { -190f, 0f, 190f };
        for (int i = 0; i < positions.Length; i++)
        {
            float z = positions[i];
            float riverX = RiverCenterX(z);
            for (int side = -1; side <= 1; side += 2)
            {
                float x = riverX + side * 19.5f;
                GameObject root = CreateRoot("Riverfront_Viewing_Deck_" + (i + 1) + "_" + side,
                    GroundPoint(x, z), 250f, 34f);
                Part(root.transform, "Viewing_Deck", new Vector3(-side * 1.2f, 0.28f, 0f),
                    new Vector3(7.2f, 0.5f, 8.5f), deckMaterial);
                Part(root.transform, "Viewing_Rail", new Vector3(-side * 3.8f, 1.05f, 0f),
                    new Vector3(0.12f, 1.5f, 8.1f), glassMaterial);
                Part(root.transform, "Viewing_Rail_Glow", new Vector3(-side * 3.8f, 1.82f, 0f),
                    new Vector3(0.16f, 0.06f, 8.1f), glowMaterial);
                Part(root.transform, "Deck_Edge_Guide", new Vector3(-side * 1.2f, 0.56f, -4.1f),
                    new Vector3(6.8f, 0.06f, 0.08f), glowMaterial);
            }
        }
    }

    private GameObject CreateRoot(string objectName, Vector3 position, float visibleDistance, float interval)
    {
        GameObject root = new GameObject(objectName);
        root.transform.SetParent(transform, false);
        root.transform.position = position;
        root.AddComponent<WorldDistanceVisibility>().Configure(visibleDistance, interval);
        return root;
    }

    private void Part(Transform parent, string partName, Vector3 localPosition,
        Vector3 localScale, Material material)
    {
        GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
        part.name = partName;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPosition;
        part.transform.localScale = localScale;
        Renderer renderer = part.GetComponent<Renderer>();
        renderer.sharedMaterial = material;
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        renderer.receiveShadows = false;
        Collider collider = part.GetComponent<Collider>();
        if (collider != null) Destroy(collider);
    }

    private Material MakeMaterial(Color color, float emission, bool emissive)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader == null)
        {
            Debug.LogWarning("RIDER riverfront could not find a supported shader.");
            return null;
        }
        Material material = new Material(shader);
        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
        else material.color = color;
        if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", 0.24f);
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

    private static float RiverCenterX(float z)
    {
        // Mirrors WorldBootstrap.BuildRiver's procedural river centreline.
        float normalized = (z + 900f * 0.46f) / (900f * 0.92f) * 40f;
        return Mathf.Sin(normalized * 0.34f) * 42f + Mathf.Sin(normalized * 0.11f) * 24f;
    }

    private static Vector3 GroundPoint(float x, float z)
    {
        return new Vector3(x, HeightAt(x, z) + 0.08f, z);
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
