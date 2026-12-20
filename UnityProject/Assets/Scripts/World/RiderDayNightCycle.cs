using UnityEngine;

/// <summary>
/// Lightweight world day/night controller. Drives the scene's directional
/// light, ambient gradient, fog and procedural skybox without per-frame
/// allocations. Time is normalized from 0 (midnight) to 1 (next midnight).
/// </summary>
[DisallowMultipleComponent]
public sealed class RiderDayNightCycle : MonoBehaviour
{
    [Header("Cycle")]
    [SerializeField, Min(60f)] private float fullDayDurationSeconds = 720f;
    [SerializeField, Range(0f, 1f)] private float startTime = 0.30f;
    [SerializeField] private bool runAutomatically = true;

    [Header("Sun")]
    [SerializeField] private Light sun;
    [SerializeField] private float maximumSunIntensity = 1.45f;
    [SerializeField] private float sunYaw = -32f;

    [Header("Atmosphere")]
    [SerializeField] private Color daySky = new Color(0.34f, 0.48f, 0.66f);
    [SerializeField] private Color duskSky = new Color(0.62f, 0.30f, 0.22f);
    [SerializeField] private Color nightSky = new Color(0.025f, 0.045f, 0.10f);
    [SerializeField] private Color dayFog = new Color(0.30f, 0.39f, 0.49f);
    [SerializeField] private Color nightFog = new Color(0.025f, 0.035f, 0.075f);

    public float TimeOfDay { get; private set; }

    private Material skyboxMaterial;
    private Color originalSunColor = Color.white;

    private void Awake()
    {
        if (sun == null) sun = GetComponent<Light>();
        if (sun == null) sun = FindFirstObjectByType<Light>();

        if (sun != null) originalSunColor = sun.color;
        skyboxMaterial = RenderSettings.skybox;
        TimeOfDay = startTime;
        ApplyLighting();
    }

    private void Update()
    {
        if (!runAutomatically) return;

        TimeOfDay += Time.deltaTime / fullDayDurationSeconds;
        if (TimeOfDay >= 1f) TimeOfDay -= 1f;
        ApplyLighting();
    }

    public void SetTime(float normalizedTime)
    {
        TimeOfDay = Mathf.Repeat(normalizedTime, 1f);
        ApplyLighting();
    }

    public void SetAutomatic(bool enabled)
    {
        runAutomatically = enabled;
    }

    private void ApplyLighting()
    {
        // A full rotation gives the world a continuous sun path. The smooth
        // daylight factor keeps sunrise and sunset transitions gradual.
        float sunAngle = TimeOfDay * 360f - 90f;
        float elevation = Mathf.Sin(sunAngle * Mathf.Deg2Rad);
        float daylight = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-0.12f, 0.18f, elevation));

        if (sun != null)
        {
            sun.transform.rotation = Quaternion.Euler(sunAngle, sunYaw, 0f);
            sun.intensity = maximumSunIntensity * daylight;
            sun.color = Color.Lerp(new Color(0.30f, 0.39f, 0.68f), originalSunColor, daylight);
            sun.shadows = daylight > 0.12f ? LightShadows.Soft : LightShadows.None;
        }

        Color skyColor;
        if (daylight > 0.55f)
            skyColor = Color.Lerp(duskSky, daySky, Mathf.InverseLerp(0.55f, 1f, daylight));
        else
            skyColor = Color.Lerp(nightSky, duskSky, Mathf.InverseLerp(0f, 0.55f, daylight));

        RenderSettings.ambientSkyColor = skyColor;
        RenderSettings.ambientEquatorColor = Color.Lerp(nightSky * 1.5f, daySky * 0.58f, daylight);
        RenderSettings.ambientGroundColor = Color.Lerp(nightSky * 0.65f, new Color(0.075f, 0.09f, 0.11f), daylight);
        RenderSettings.fogColor = Color.Lerp(nightFog, dayFog, daylight);
        RenderSettings.fogDensity = Mathf.Lerp(0.00085f, 0.00048f, daylight);
        RenderSettings.reflectionIntensity = Mathf.Lerp(0.28f, 0.72f, daylight);

        if (skyboxMaterial != null)
        {
            if (skyboxMaterial.HasProperty("_SkyTint"))
                skyboxMaterial.SetColor("_SkyTint", Color.Lerp(nightSky, new Color(0.42f, 0.57f, 0.72f), daylight));
            if (skyboxMaterial.HasProperty("_GroundColor"))
                skyboxMaterial.SetColor("_GroundColor", Color.Lerp(nightSky, new Color(0.16f, 0.19f, 0.22f), daylight));
            if (skyboxMaterial.HasProperty("_Exposure"))
                skyboxMaterial.SetFloat("_Exposure", Mathf.Lerp(0.35f, 1.1f, daylight));
        }
    }
}
