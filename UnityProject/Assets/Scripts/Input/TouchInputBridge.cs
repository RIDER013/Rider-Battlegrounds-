using UnityEngine;

[DisallowMultipleComponent]
public sealed class TouchInputBridge : MonoBehaviour
{
    [SerializeField] private ThirdPersonMotor motor;

    private void Awake()
    {
        if (motor == null) motor = GetComponent<ThirdPersonMotor>();
    }

    public void SetMove(Vector2 normalizedDirection)
    {
        if (motor != null) motor.SetMoveInput(Vector2.ClampMagnitude(normalizedDirection, 1f));
    }

    public void StopMove()
    {
        if (motor != null) motor.SetMoveInput(Vector2.zero);
    }

    public void SetSprint(bool held)
    {
        if (motor != null) motor.SetSprintHeld(held);
    }

    public void Jump()
    {
        if (motor != null) motor.QueueJump();
    }
}
