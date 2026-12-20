using UnityEngine;

/// <summary>
/// Disables renderers on distant world props and restores them with a small
/// hysteresis margin to avoid rapid visibility toggling near the boundary.
/// Keep this on visual-only objects; do not use it on gameplay actors.
/// </summary>
[DisallowMultipleComponent]
public sealed class WorldDistanceVisibility : MonoBehaviour
{
    [SerializeField, Min(10f)] private float visibleDistance = 210f;
    [SerializeField, Min(0f)] private float hysteresis = 25f;
    [SerializeField, Min(0.05f)] private float checkInterval = 0.25f;
    [SerializeField] private Camera targetCamera;

    private Renderer[] cachedRenderers;
    private bool[] originalEnabled;
    private bool currentlyVisible = true;
    private float nextCheckTime;

    public void Configure(float distance, float visibilityHysteresis)
    {
        visibleDistance = Mathf.Max(10f, distance);
        hysteresis = Mathf.Max(0f, visibilityHysteresis);
        CacheRenderers();
        currentlyVisible = true;
        nextCheckTime = 0f;
    }

    private void Awake()
    {
        CacheRenderers();
    }

    private void OnEnable()
    {
        nextCheckTime = 0f;
    }

    private void LateUpdate()
    {
        if (Time.unscaledTime < nextCheckTime) return;
        nextCheckTime = Time.unscaledTime + checkInterval;

        if (targetCamera == null) targetCamera = Camera.main;
        if (targetCamera == null || cachedRenderers == null || cachedRenderers.Length == 0)
            return;

        float distance = Vector3.Distance(targetCamera.transform.position, transform.position);
        float limit = currentlyVisible ? visibleDistance + hysteresis : visibleDistance;
        bool shouldBeVisible = distance <= limit;

        if (shouldBeVisible == currentlyVisible) return;
        currentlyVisible = shouldBeVisible;

        for (int i = 0; i < cachedRenderers.Length; i++)
        {
            Renderer item = cachedRenderers[i];
            if (item != null)
                item.enabled = shouldBeVisible && originalEnabled[i];
        }
    }

    private void CacheRenderers()
    {
        cachedRenderers = GetComponentsInChildren<Renderer>(true);
        originalEnabled = new bool[cachedRenderers.Length];
        for (int i = 0; i < cachedRenderers.Length; i++)
            originalEnabled[i] = cachedRenderers[i] != null && cachedRenderers[i].enabled;
    }

    private void OnDisable()
    {
        if (cachedRenderers == null || originalEnabled == null) return;
        for (int i = 0; i < cachedRenderers.Length; i++)
            if (cachedRenderers[i] != null)
                cachedRenderers[i].enabled = originalEnabled[i];
        currentlyVisible = true;
    }
}
