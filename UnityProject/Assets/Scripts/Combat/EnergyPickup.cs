using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SphereCollider))]
public sealed class EnergyPickup : MonoBehaviour
{
    [SerializeField, Min(1f)] private float energyValue = 20f;
    [SerializeField] private float hoverHeight = 0.35f;
    [SerializeField] private float spinSpeed = 75f;
    private Vector3 startPosition;

    private void Awake()
    {
        SphereCollider trigger = GetComponent<SphereCollider>();
        trigger.isTrigger = true;
        trigger.radius = 1.5f;
    }

    private IEnumerator Start()
    {
        yield return null;
        Vector3 rayOrigin = transform.position + Vector3.up * 150f;
        if (Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit hit, 300f, ~0, QueryTriggerInteraction.Ignore))
            transform.position = hit.point + Vector3.up * 1.5f;
        startPosition = transform.position;
    }

    private void Update()
    {
        transform.Rotate(Vector3.up, spinSpeed * Time.deltaTime, Space.World);
        transform.position = startPosition + Vector3.up * (Mathf.Sin(Time.time * 2.2f) * hoverHeight);
    }

    private void OnTriggerEnter(Collider other)
    {
        RiderSkillController skills = other.GetComponentInParent<RiderSkillController>();
        if (skills == null) return;
        skills.AddEnergy(energyValue);
        Destroy(gameObject);
    }
}
