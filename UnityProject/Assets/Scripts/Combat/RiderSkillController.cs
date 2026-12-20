using UnityEngine;

public sealed class RiderSkillController : MonoBehaviour
{
    [SerializeField] private PlayerVitals vitals;
    [SerializeField] private CharacterController motor;
    [SerializeField] private float dashDistance = 8f;
    [SerializeField] private float dashCooldown = 5f;
    [SerializeField] private float empRadius = 18f;
    [SerializeField] private float blastRadius = 24f;

    public float Energy { get; private set; }
    public float EnergyMax => 100f;
    private float nextDashTime;

    private void Awake()
    {
        if (vitals == null) vitals = GetComponent<PlayerVitals>();
        if (motor == null) motor = GetComponent<CharacterController>();
    }

    public void AddEnergy(float amount) => Energy = Mathf.Clamp(Energy + amount, 0f, EnergyMax);

    public void UseShield()
    {
        if (Energy < 25f || vitals == null) return;
        Energy -= 25f;
        vitals.ActivateShield(4f);
    }

    public void UseDash()
    {
        if (Time.time < nextDashTime || Energy < 15f || motor == null) return;
        Energy -= 15f;
        nextDashTime = Time.time + dashCooldown;
        Vector3 direction = transform.forward;
        motor.Move(direction * dashDistance);
    }

    public void UseEMP()
    {
        if (Energy < 50f) return;
        Energy -= 50f;
        Collider[] hits = Physics.OverlapSphere(transform.position, empRadius);
        foreach (Collider hit in hits)
        {
            ArenaBotAI bot = hit.GetComponentInParent<ArenaBotAI>();
            if (bot != null) bot.DisableFor(5f);
        }
    }

    public void UseEnergyBlast()
    {
        if (Energy < 35f) return;
        Energy -= 35f;
        Collider[] hits = Physics.OverlapSphere(transform.position + transform.forward * 5f, blastRadius * 0.45f);
        foreach (Collider hit in hits)
        {
            ArenaBotAI bot = hit.GetComponentInParent<ArenaBotAI>();
            if (bot != null) bot.ApplyEnergyImpact(35f);
        }
    }
}
