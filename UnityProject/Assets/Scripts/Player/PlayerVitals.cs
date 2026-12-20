using System;
using UnityEngine;

public sealed class PlayerVitals : MonoBehaviour
{
    [SerializeField, Min(1f)] private float maxHealth = 100f;
    [SerializeField, Min(0f)] private float shieldDuration = 3.5f;
    public float Health { get; private set; }
    public bool IsShielded { get; private set; }
    public bool IsEliminated { get; private set; }
    public event Action<float, float> OnHealthChanged;
    public event Action OnEliminated;

    private float shieldTimer;

    private void Awake() => Health = maxHealth;

    private void Update()
    {
        if (!IsShielded) return;
        shieldTimer -= Time.deltaTime;
        if (shieldTimer <= 0f) IsShielded = false;
    }

    public void ActivateShield(float duration)
    {
        if (IsEliminated) return;
        shieldTimer = Mathf.Max(shieldDuration, duration);
        IsShielded = true;
    }

    public void ApplyDamage(float amount)
    {
        if (IsEliminated || IsShielded || amount <= 0f) return;
        Health = Mathf.Max(0f, Health - amount);
        OnHealthChanged?.Invoke(Health, maxHealth);
        if (Health <= 0f)
        {
            IsEliminated = true;
            OnEliminated?.Invoke();
        }
    }

    public void Restore(float amount)
    {
        if (IsEliminated) return;
        Health = Mathf.Min(maxHealth, Health + Mathf.Max(0f, amount));
        OnHealthChanged?.Invoke(Health, maxHealth);
    }
}
