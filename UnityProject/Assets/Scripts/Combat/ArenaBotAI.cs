using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public sealed class ArenaBotAI : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 2.7f;
    [SerializeField] private float awarenessRange = 48f;
    [SerializeField] private float contactDamage = 8f;
    [SerializeField, Min(1f)] private float maxIntegrity = 70f;

    public float Integrity { get; private set; }
    public bool IsEliminated { get; private set; }

    private Transform target;
    private CharacterController controller;
    private float disabledUntil;
    private float attackCooldown;
    private float verticalSpeed;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        Integrity = maxIntegrity;
    }

    private void Start()
    {
        PlayerVitals player = FindFirstObjectByType<PlayerVitals>();
        if (player != null) target = player.transform;
    }

    private void Update()
    {
        if (IsEliminated) return;
        if (controller.isGrounded && verticalSpeed < 0f) verticalSpeed = -2f;
        verticalSpeed += Physics.gravity.y * Time.deltaTime;

        Vector3 movement = Vector3.up * verticalSpeed;
        if (target != null && Time.time >= disabledUntil)
        {
            Vector3 offset = target.position - transform.position;
            offset.y = 0f;
            if (offset.magnitude <= awarenessRange)
            {
                if (offset.sqrMagnitude > 3.5f * 3.5f)
                {
                    Vector3 direction = offset.normalized;
                    transform.rotation = Quaternion.Slerp(transform.rotation,
                        Quaternion.LookRotation(direction), 5f * Time.deltaTime);
                    movement += direction * moveSpeed;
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
        }
        controller.Move(movement * Time.deltaTime);
    }

    public void DisableFor(float seconds)
    {
        if (!IsEliminated) disabledUntil = Mathf.Max(disabledUntil, Time.time + seconds);
    }

    public void ApplyEnergyImpact(float amount)
    {
        if (IsEliminated || amount <= 0f) return;
        Integrity = Mathf.Max(0f, Integrity - amount);
        if (Integrity <= 0f)
        {
            IsEliminated = true;
            gameObject.SetActive(false);
        }
        else
        {
            DisableFor(1.2f);
        }
    }
}
