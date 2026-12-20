using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public sealed class ArenaBotAI : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 2.7f;
    [SerializeField] private float awarenessRange = 48f;
    [SerializeField] private float disableDuration = 4f;
    [SerializeField] private float contactDamage = 8f;
    private Transform target;
    private CharacterController controller;
    private float disabledUntil;
    private float attackCooldown;

    private void Awake() => controller = GetComponent<CharacterController>();

    private void Start()
    {
        PlayerVitals player = FindFirstObjectByType<PlayerVitals>();
        if (player != null) target = player.transform;
    }

    private void Update()
    {
        if (target == null || Time.time < disabledUntil) return;
        Vector3 offset = target.position - transform.position;
        offset.y = 0f;
        if (offset.magnitude > awarenessRange) return;

        if (offset.sqrMagnitude > 3.5f * 3.5f)
        {
            Vector3 direction = offset.normalized;
            transform.rotation = Quaternion.Slerp(transform.rotation,
                Quaternion.LookRotation(direction), 5f * Time.deltaTime);
            controller.Move((direction * moveSpeed + Vector3.down * 2f) * Time.deltaTime);
        }
        else
        {
            attackCooldown -= Time.deltaTime;
            if (attackCooldown <= 0f)
            {
                PlayerVitals vitals = target.GetComponent<PlayerVitals>();
                if (vitals != null) vitals.ApplyDamage(contactDamage);
                attackCooldown = 1.4f;
            }
        }
    }

    public void DisableFor(float seconds) => disabledUntil = Mathf.Max(disabledUntil, Time.time + seconds);
}
