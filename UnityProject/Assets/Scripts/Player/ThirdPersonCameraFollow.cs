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
        if (Physics.SphereCast(pivot, 0.22f, ray.normalized, out RaycastHit hit,
            ray.magnitude, collisionMask, QueryTriggerInteraction.Ignore))
            desired = pivot + ray.normalized * Mathf.Max(0.65f, hit.distance - 0.18f);

        transform.position = Vector3.SmoothDamp(transform.position, desired, ref followVelocity, followSmoothTime);
        transform.rotation = rotation;
    }

    public void SetTarget(Transform value)
    {
        target = value;
        if (value != null) yaw = value.eulerAngles.y;
    }

    public void AddLookInput(Vector2 delta) => lookInput += delta;
}
