using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public sealed class SafeZoneController : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField, Min(10f)] private float startingRadius = 220f;
    [SerializeField, Min(10f)] private float finalRadius = 35f;
    [SerializeField, Min(30f)] private float shrinkDuration = 480f;
    [SerializeField, Range(24, 128)] private int circleSegments = 72;
    [SerializeField, Min(0f)] private float outsideDamagePerSecond = 5f;

    public bool IsPlayerInside { get; private set; } = true;
    public float CurrentRadius { get; private set; }
    public float ElapsedTime => elapsed;
    public float RemainingShrinkTime => Mathf.Max(0f, shrinkDuration - elapsed);

    private LineRenderer ring;
    private PlayerVitals playerVitals;
    private float elapsed;

    private void Awake()
    {
        ring = GetComponent<LineRenderer>();
        ring.useWorldSpace = true;
        ring.loop = true;
        ring.positionCount = circleSegments;
        ring.widthMultiplier = 1.8f;
        CurrentRadius = startingRadius;
        DrawRing();
    }

    private void Update()
    {
        elapsed += Time.deltaTime;
        float progress = Mathf.Clamp01(elapsed / shrinkDuration);
        CurrentRadius = Mathf.Lerp(startingRadius, finalRadius, progress);
        DrawRing();

        if (player != null)
        {
            Vector3 flatOffset = player.position - transform.position;
            flatOffset.y = 0f;
            IsPlayerInside = flatOffset.magnitude <= CurrentRadius;
            if (!IsPlayerInside && playerVitals != null)
                playerVitals.ApplyDamage(outsideDamagePerSecond * Time.deltaTime);
        }
    }

    private void DrawRing()
    {
        if (ring == null) return;
        for (int i = 0; i < circleSegments; i++)
        {
            float angle = (Mathf.PI * 2f * i) / circleSegments;
            Vector3 point = transform.position + new Vector3(
                Mathf.Cos(angle) * CurrentRadius, 0.25f,
                Mathf.Sin(angle) * CurrentRadius);
            ring.SetPosition(i, point);
        }
    }

    public void SetPlayer(Transform value)
    {
        player = value;
        playerVitals = value != null ? value.GetComponent<PlayerVitals>() : null;
    }
}
