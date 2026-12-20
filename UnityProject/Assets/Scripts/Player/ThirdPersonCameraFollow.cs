using UnityEngine;

public sealed class ThirdPersonCameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 pivotOffset = new Vector3(0f, 1.55f, 0f);
    [SerializeField] private float distance = 5.4f;
    [SerializeField] private float sensitivity = 0.16f;
    [SerializeField] private float minPitch = -25f;
    [SerializeField] private float maxPitch = 62f;
    [SerializeField] private float followSmoothTime = 0.10f;
    [SerializeField] private LayerMask collisionMask = ~0;
    [SerializeField, Min(0.05f)] private float collisionRadius = 0.22f;
    [SerializeField, Min(0.05f)] private float collisionPadding = 0.18f;
    [SerializeField, Min(0.1f)] private float minimumDistance = 0.65f;

    private static readonly RaycastHit[] collisionHits = new RaycastHit[24];
    private float yaw;
    private float pitch = 12f;
    private Vector3 followVelocity;
    private Vector2 lookInput;

    private void LateUpdate()
    {
        if (target == null) return;
        yaw += lookInput.x * sensitivity;
        pitch = Mathf.Clamp(pitch - lookInput.y * sensitivity, minPitch, maxPitch);
        lookInput = Vector2.zero;

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 pivot = target.position + pivotOffset;
        Vector3 desired = pivot - rotation * Vector3.forward * distance;
        Vector3 ray = desired - pivot;
        bool obstructed = false;

        if (ray.sqrMagnitude > 0.0001f)
        {
            int hitCount = Physics.SphereCastNonAlloc(
                pivot, collisionRadius, ray.normalized, collisionHits,
                ray.magnitude, collisionMask, QueryTriggerInteraction.Ignore);

            float nearestDistance = ray.magnitude;
            for (int i = 0; i < hitCount; i++)
            {
                Transform hitTransform = collisionHits[i].transform;
                if (hitTransform == null || hitTransform == target ||
                    hitTransform.IsChildOf(target))
                    continue;

                if (collisionHits[i].distance < nearestDistance)
                {
                    nearestDistance = collisionHits[i].distance;
                    obstructed = true;
                }
            }

            if (obstructed)
                desired = pivot + ray.normalized *
                    Mathf.Max(minimumDistance, nearestDistance - collisionPadding);
        }

        // Move inward immediately when a wall is close; smooth only the unobstructed follow.
        if (obstructed)
        {
            transform.position = desired;
            followVelocity = Vector3.zero;
        }
        else
        {
            transform.position = Vector3.SmoothDamp(
                transform.position, desired, ref followVelocity, followSmoothTime);
        }

        transform.rotation = rotation;
    }

    public void SetTarget(Transform value)
    {
        target = value;
        if (value != null) yaw = value.eulerAngles.y;
    }

    public void AddLookInput(Vector2 delta) => lookInput += delta;
}
