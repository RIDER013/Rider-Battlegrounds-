using UnityEngine;

public sealed class TouchInputBridge : MonoBehaviour
{
    [SerializeField] private ThirdPersonMotor motor;
    [SerializeField] private ThirdPersonCameraFollow cameraFollow;
    [SerializeField] private RiderSkillController skills;

    private void Awake()
    {
        if (motor == null) motor = GetComponent<ThirdPersonMotor>();
        if (skills == null) skills = GetComponent<RiderSkillController>();
        if (cameraFollow == null && Camera.main != null)
            cameraFollow = Camera.main.GetComponent<ThirdPersonCameraFollow>();
    }

    public void SetMove(Vector2 normalizedDirection)
    {
        if (motor != null) motor.SetMoveInput(Vector2.ClampMagnitude(normalizedDirection, 1f));
    }

    public void StopMove()
    {
        if (motor != null) motor.SetMoveInput(Vector2.zero);
    }

    public void SetLook(Vector2 dragDelta)
    {
        if (cameraFollow != null) cameraFollow.AddLookInput(dragDelta);
    }

    public void SetSprint(bool held)
    {
        if (motor != null) motor.SetSprintHeld(held);
    }

    public void Jump()
    {
        if (motor != null) motor.QueueJump();
    }

    public void Shield() { if (skills != null) skills.UseShield(); }
    public void Dash() { if (skills != null) skills.UseDash(); }
    public void EMP() { if (skills != null) skills.UseEMP(); }
    public void EnergyBlast() { if (skills != null) skills.UseEnergyBlast(); }
}
