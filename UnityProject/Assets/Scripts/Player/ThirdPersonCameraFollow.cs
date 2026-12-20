using UnityEngine;

public sealed class ThirdPersonCameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 localOffset = new Vector3(0f, 2.4f, -5.2f);
    [SerializeField] private float followSmoothTime = 0.12f;
    [SerializeField] private float lookHeight = 1.45f;

    private Vector3 followVelocity;

    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPosition = target.TransformPoint(localOffset);
        transform.position = Vector3.SmoothDamp(
            transform.position, desiredPosition, ref followVelocity, followSmoothTime);

        Vector3 lookPoint = target.position + Vector3.up * lookHeight;
        Vector3 lookDirection = lookPoint - transform.position;
        if (lookDirection.sqrMagnitude > 0.001f)
            transform.rotation = Quaternion.LookRotation(lookDirection.normalized, Vector3.up);
    }

    public void SetTarget(Transform value) => target = value;
}
