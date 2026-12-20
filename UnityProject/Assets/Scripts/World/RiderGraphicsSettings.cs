using UnityEngine;

/// <summary>
/// Runtime graphics presets for Android devices. The automatic tier is a
/// conservative estimate based on reported hardware; it is not a benchmark.
/// </summary>
[DisallowMultipleComponent]
public sealed class RiderGraphicsSettings : MonoBehaviour
{
    public enum GraphicsProfile
    {
        Low,
        Medium,
        High
    }

    private const string PreferenceKey = "RIDER_GRAPHICS_PROFILE";
    private static RiderGraphicsSettings instance;

    public GraphicsProfile CurrentProfile { get; private set; } = GraphicsProfile.Medium;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void CreateRuntimeSettings()
    {
        if (instance != null) return;

        GameObject host = new GameObject("RIDER_Graphics_Settings");
        host.AddComponent<RiderGraphicsSettings>();
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        int saved = PlayerPrefs.GetInt(PreferenceKey, -1);
        GraphicsProfile selected = saved >= 0 && saved <= 2
            ? (GraphicsProfile)saved
            : DetectRecommendedProfile();

        ApplyProfile(selected, false);
    }

    public static void SetProfile(GraphicsProfile profile)
    {
        if (instance == null)
        {
            GameObject host = new GameObject("RIDER_Graphics_Settings");
            instance = host.AddComponent<RiderGraphicsSettings>();
        }

        instance.ApplyProfile(profile, true);
    }

    public static GraphicsProfile GetProfile()
    {
        return instance != null ? instance.CurrentProfile : GraphicsProfile.Medium;
    }

    private GraphicsProfile DetectRecommendedProfile()
    {
        if (Application.isMobilePlatform)
        {
            int ram = SystemInfo.systemMemorySize;
            int gpuMemory = SystemInfo.graphicsMemorySize;
            int cores = SystemInfo.processorCount;

            if (ram < 5000 || gpuMemory < 1500 || cores < 6)
                return GraphicsProfile.Low;

            if (ram >= 8000 && gpuMemory >= 3000 && cores >= 8)
                return GraphicsProfile.High;

            return GraphicsProfile.Medium;
        }

        return GraphicsProfile.High;
    }

    private void ApplyProfile(GraphicsProfile profile, bool save)
    {
        CurrentProfile = profile;

        switch (profile)
        {
            case GraphicsProfile.Low:
                QualitySettings.shadows = ShadowQuality.Disable;
                QualitySettings.shadowDistance = 28f;
                QualitySettings.lodBias = 0.65f;
                QualitySettings.maximumLODLevel = 1;
                QualitySettings.shadowResolution = ShadowResolution.Low;
                QualitySettings.shadowCascades = 0;
                QualitySettings.antiAliasing = 0;
                Application.targetFrameRate = 30;
                break;

            case GraphicsProfile.Medium:
                QualitySettings.shadows = ShadowQuality.HardOnly;
                QualitySettings.shadowDistance = 55f;
                QualitySettings.lodBias = 0.9f;
                QualitySettings.maximumLODLevel = 0;
                QualitySettings.shadowResolution = ShadowResolution.Medium;
                QualitySettings.shadowCascades = 2;
                QualitySettings.antiAliasing = 2;
                Application.targetFrameRate = 45;
                break;

            default:
                QualitySettings.shadows = ShadowQuality.All;
                QualitySettings.shadowDistance = 85f;
                QualitySettings.lodBias = 1.2f;
                QualitySettings.maximumLODLevel = 0;
                QualitySettings.shadowResolution = ShadowResolution.High;
                QualitySettings.shadowCascades = 2;
                QualitySettings.antiAliasing = 4;
                Application.targetFrameRate = 60;
                break;
        }

        QualitySettings.vSyncCount = 0;
        Screen.sleepTimeout = SleepTimeout.NeverSleep;

        if (save)
        {
            PlayerPrefs.SetInt(PreferenceKey, (int)profile);
            PlayerPrefs.Save();
        }

        Debug.Log("RIDER graphics profile applied: " + profile);
    }
}
