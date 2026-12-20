using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Creates lightweight animated holographic wayfinding signs around the city.
/// Signs are visual ambience and do not affect gameplay or navigation.
/// </summary>
[DisallowMultipleComponent]
public sealed class RiderHolographicBillboards : MonoBehaviour
{
    [SerializeField, Range(2, 8)] private int signCount = 5;
    [SerializeField, Min(10f)] private float pulseSpeed = 1.6f;
    [SerializeField, Min(0f)] private float pulseAmount = 0.18f;

    private readonly List<SignVisual> signs = new List<SignVisual>();
    private Material panelMaterial;
    private Material frameMaterial;
    private Material textMaterial;
    private Camera viewCamera;

    private sealed class SignVisual
    {
        public Transform root;
        public Renderer panel;
        public float phase;
        public float baseEmission;
    }

    private static readonly Vector3[] SignPositions =
    {
        new Vector3(185f, 62f, -190f),
        new Vector3(245f, 70f, -120f),
        new Vector3(165f, 58f, -65f),
        new Vector3(270f, 76f, -5f),
        new Vector3(190f, 65f, 70f),
        new Vector3(305f, 72f, 115f),
        new Vector3(125f, 59f, 145f),
        new Vector3(245f, 80f, 205f)
    };

    private static readonly string[] SignLabels =
    {
        "RIDER // NEXUS",
        "SKYPORT 07",
        "ENERGY DISTRICT",
        "RESEARCH SECTOR",
        "WELCOME TO NEO CITY",
        "TRANSIT // EAST",
        "RIDER NETWORK",
        "SAFE ZONE // CONTROL"
    };

    private void Start()
    {
        panelMaterial = CreateMaterial(new Color(0.015f, 0.16f, 0.22f, 0.78f),
            new Color(0.015f, 0.65f, 1f) * 1.8f, true);
        frameMaterial = CreateMaterial(new Color(0.04f, 0.34f, 0.46f),
            new Color(0.02f, 0.42f, 0.68f) * 1.4f, false);
        textMaterial = CreateMaterial(Color.white, new Color(0.25f, 0.85f, 1f) * 2.1f, false);

        int count = Mathf.Clamp(signCount, 2, SignPositions.Length);
        for (int i = 0; i < count; i++)
            CreateSign(i);
    }

    private void LateUpdate()
    {
        if (viewCamera == null) viewCamera = Camera.main;
        float time = Time.time;

        foreach (SignVisual sign in signs)
        {
            if (viewCamera != null)
            {
                Vector3 direction = viewCamera.transform.position - sign.root.position;
                direction.y = 0f;
                if (direction.sqrMagnitude > 0.01f)
                    sign.root.rotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
            }

            float pulse = 1f + Mathf.Sin(time * pulseSpeed + sign.phase) * pulseAmount;
            if (sign.panel != null && sign.panel.sharedMaterial != null)
            {
                Material material = sign.panel.material;
                if (material.HasProperty("_EmissionColor"))
                    material.SetColor("_EmissionColor", new Color(0.015f, 0.65f, 1f) * (sign.baseEmission * pulse));
            }
        }
    }

    private void CreateSign(int index)
    {
        GameObject rootObject = new GameObject("Holographic_Wayfinding_Sign_" + (index + 1));
        rootObject.transform.SetParent(transform, false);
        rootObject.transform.position = SignPositions[index];
        Transform root = rootObject.transform;

        GameObject frame = GameObject.CreatePrimitive(PrimitiveType.Cube);
        frame.name = "Holo_Frame";
        frame.transform.SetParent(root, false);
        frame.transform.localPosition = Vector3.zero;
        frame.transform.localScale = new Vector3(9.2f, 2.8f, 0.18f);
        SetVisualPart(frame, frameMaterial);

        GameObject panel = GameObject.CreatePrimitive(PrimitiveType.Cube);
        panel.name = "Holo_Display_Surface";
        panel.transform.SetParent(root, false);
        panel.transform.localPosition = new Vector3(0f, 0f, -0.12f);
        panel.transform.localScale = new Vector3(8.75f, 2.35f, 0.035f);
        Renderer panelRenderer = panel.GetComponent<Renderer>();
        panelRenderer.sharedMaterial = panelMaterial;
        panelRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        panelRenderer.receiveShadows = false;
        Collider panelCollider = panel.GetComponent<Collider>();
        if (panelCollider != null) Destroy(panelCollider);

        GameObject textObject = new GameObject("Holo_Text");
        textObject.transform.SetParent(root, false);
        textObject.transform.localPosition = new Vector3(0f, -0.08f, -0.17f);
        TextMesh text = textObject.AddComponent<TextMesh>();
        text.text = SignLabels[index % SignLabels.Length];
        text.fontSize = 72;
        text.characterSize = 0.045f;
        text.anchor = TextAnchor.MiddleCenter;
        text.alignment = TextAlignment.Center;
        text.color = new Color(0.58f, 0.91f, 1f);
        text.fontStyle = FontStyle.Bold;
        MeshRenderer textRenderer = text.GetComponent<MeshRenderer>();
        textRenderer.sharedMaterial = textMaterial;
        textRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        textRenderer.receiveShadows = false;

        signs.Add(new SignVisual
        {
            root = root,
            panel = panelRenderer,
            phase = index * 0.83f,
            baseEmission = 1.8f
        });
    }

    private static void SetVisualPart(GameObject part, Material material)
    {
        Renderer renderer = part.GetComponent<Renderer>();
        renderer.sharedMaterial = material;
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.receiveShadows = false;
        Collider collider = part.GetComponent<Collider>();
        if (collider != null) Destroy(collider);
    }

    private static Material CreateMaterial(Color baseColor, Color emission, bool transparent)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader == null)
        {
            Debug.LogError("RIDER holographic signage could not find a compatible shader.");
            return null;
        }

        Material material = new Material(shader);
        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", baseColor);
        else material.color = baseColor;
        if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", 0.72f);
        if (material.HasProperty("_EmissionColor"))
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", emission);
        }
        if (transparent)
        {
            if (material.HasProperty("_Surface")) material.SetFloat("_Surface", 1f);
            if (material.HasProperty("_SrcBlend")) material.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            if (material.HasProperty("_DstBlend")) material.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            if (material.HasProperty("_ZWrite")) material.SetFloat("_ZWrite", 0f);
            material.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
            material.SetOverrideTag("RenderType", "Transparent");
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.DisableKeyword("_SURFACE_TYPE_OPAQUE");
        }
        material.enableInstancing = true;
        return material;
    }

    private void OnDestroy()
    {
        if (panelMaterial != null) Destroy(panelMaterial);
        if (frameMaterial != null) Destroy(frameMaterial);
        if (textMaterial != null) Destroy(textMaterial);
    }
}
