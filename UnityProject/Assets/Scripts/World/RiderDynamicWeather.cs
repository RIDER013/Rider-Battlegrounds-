using UnityEngine;

/// <summary>
/// Lightweight local weather controller for the procedural arena.
/// Weather is visual/atmospheric only; it does not change gameplay physics.
/// </summary>
[DisallowMultipleComponent]
public sealed class RiderDynamicWeather : MonoBehaviour
{
    public enum WeatherState { Clear, Cloudy, Rain }

    [Header("Weather")]
    [SerializeField] private WeatherState startingWeather = WeatherState.Clear;
    [SerializeField, Min(0.1f)] private float transitionSpeed = 0.35f;
    [SerializeField, Range(100, 1600)] private int rainParticlesPerSecond = 650;
    [SerializeField, Min(10f)] private float rainAreaSize = 34f;

    private ParticleSystem rain;
    private ParticleSystem.EmissionModule rainEmission;
    private WeatherState currentWeather;
    private WeatherState targetWeather;
    private float weatherBlend;
    private float targetBlend;
    private float clearFogDensity;
    private Color clearFogColor;
    private Camera weatherCamera;

    public WeatherState CurrentWeather => currentWeather;

    private void Awake()
    {
        clearFogDensity = RenderSettings.fogDensity;
        clearFogColor = RenderSettings.fogColor;
        currentWeather = startingWeather;
        targetWeather = startingWeather;
        weatherBlend = WeatherToBlend(startingWeather);
        targetBlend = weatherBlend;
        CreateRainSystem();
        ApplyWeather(true);
    }

    private void LateUpdate()
    {
        if (!Mathf.Approximately(weatherBlend, targetBlend))
        {
            weatherBlend = Mathf.MoveTowards(weatherBlend, targetBlend, Time.deltaTime * transitionSpeed);
            if (Mathf.Approximately(weatherBlend, targetBlend))
                currentWeather = targetWeather;
        }

        // LateUpdate runs after the day/night controller's Update, so weather
        // can layer fog without changing the day/night cycle's lighting logic.
        float fogMultiplier = Mathf.Lerp(1f, 2.15f, weatherBlend);
        RenderSettings.fogDensity = clearFogDensity * fogMultiplier;
        RenderSettings.fogColor = Color.Lerp(clearFogColor, new Color(0.24f, 0.29f, 0.34f), weatherBlend);
        UpdateRain();
    }

    public void SetWeather(WeatherState state)
    {
        targetWeather = state;
        targetBlend = WeatherToBlend(state);
        if (Mathf.Approximately(weatherBlend, targetBlend))
            currentWeather = state;
    }

    public void SetWeather(int stateIndex)
    {
        SetWeather((WeatherState)Mathf.Clamp(stateIndex, 0, 2));
    }

    private static float WeatherToBlend(WeatherState state)
    {
        switch (state)
        {
            case WeatherState.Cloudy: return 0.48f;
            case WeatherState.Rain: return 1f;
            default: return 0f;
        }
    }

    private void CreateRainSystem()
    {
        GameObject rainObject = new GameObject("RIDER_Rain_Particles");
        rainObject.transform.SetParent(transform, false);
        rain = rainObject.AddComponent<ParticleSystem>();

        var main = rain.main;
        main.loop = true;
        main.playOnAwake = false;
        main.duration = 5f;
        main.startLifetime = 1.25f;
        main.startSpeed = 0f;
        main.startSize = 0.045f;
        main.startColor = new Color(0.68f, 0.82f, 1f, 0.68f);
        main.maxParticles = 1800;
        main.simulationSpace = ParticleSystemSimulationSpace.Local;
        main.gravityModifier = 0f;

        var emission = rain.emission;
        emission.rateOverTime = 0f;
        rainEmission = emission;

        var shape = rain.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(rainAreaSize, 0.5f, rainAreaSize);

        var velocity = rain.velocityOverLifetime;
        velocity.enabled = true;
        velocity.space = ParticleSystemSimulationSpace.Local;
        velocity.y = new ParticleSystem.MinMaxCurve(-22f, -29f);
        velocity.x = new ParticleSystem.MinMaxCurve(-0.7f, 0.7f);

        var renderer = rain.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Stretch;
        renderer.lengthScale = 5f;
        Shader particleShader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (particleShader == null) particleShader = Shader.Find("Particles/Standard Unlit");
        if (particleShader != null)
        {
            Material rainMaterial = new Material(particleShader);
            if (rainMaterial.HasProperty("_BaseColor"))
                rainMaterial.SetColor("_BaseColor", new Color(0.68f, 0.82f, 1f, 0.68f));
            else if (rainMaterial.HasProperty("_Color"))
                rainMaterial.SetColor("_Color", new Color(0.68f, 0.82f, 1f, 0.68f));
            renderer.sharedMaterial = rainMaterial;
        }
        rain.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }

    private void UpdateRain()
    {
        if (weatherCamera == null) weatherCamera = Camera.main;
        if (weatherCamera != null)
        {
            rain.transform.position = weatherCamera.transform.position + Vector3.up * (rainAreaSize * 0.42f);
            rain.transform.rotation = Quaternion.identity;
        }

        float rainAmount = Mathf.InverseLerp(0.48f, 1f, weatherBlend);
        rainEmission.rateOverTime = rainParticlesPerSecond * rainAmount;
        if (rainAmount > 0.01f)
        {
            if (!rain.isPlaying) rain.Play();
        }
        else if (rain.isPlaying)
        {
            rain.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
    }

    private void ApplyWeather(bool immediate)
    {
        if (immediate)
        {
            weatherBlend = targetBlend;
            currentWeather = targetWeather;
        }
    }

    private void OnDestroy()
    {
        if (rain != null)
        {
            var renderer = rain.GetComponent<ParticleSystemRenderer>();
            if (renderer != null && renderer.sharedMaterial != null)
                Destroy(renderer.sharedMaterial);
        }
    }
}
