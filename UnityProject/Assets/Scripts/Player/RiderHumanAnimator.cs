using UnityEngine;

[DisallowMultipleComponent]
public sealed class RiderHumanAnimator : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private ThirdPersonMotor motor;
    [SerializeField] private float animationDampTime = 0.12f;

    private static readonly int MoveSpeed = Animator.StringToHash("MoveSpeed");
    private static readonly int Grounded = Animator.StringToHash("Grounded");
    private static readonly int VerticalSpeed = Animator.StringToHash("VerticalSpeed");
    private static readonly int Sprint = Animator.StringToHash("Sprint");

    private void Awake()
    {
        if (animator == null) animator = GetComponentInChildren<Animator>();
        if (motor == null) motor = GetComponentInParent<ThirdPersonMotor>();
        if (animator != null) animator.applyRootMotion = false;
    }

    private void Update()
    {
        if (animator == null || motor == null) return;
        animator.SetFloat(MoveSpeed, motor.AnimationMoveAmount, animationDampTime, Time.deltaTime);
        animator.SetBool(Grounded, motor.IsGrounded);
        animator.SetFloat(VerticalSpeed, motor.VerticalVelocity);
        animator.SetBool(Sprint, motor.IsSprinting);
    }
}
