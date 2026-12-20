using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public sealed class ThirdPersonMotor : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float walkSpeed = 5.5f;
    [SerializeField] private float sprintSpeed = 8.5f;
    [SerializeField] private float jumpHeight = 1.25f;
    [SerializeField] private float gravity = -22f;
    [SerializeField] private float turnSpeed = 14f;
    [SerializeField] private Transform cameraTransform;

    private CharacterController controller;
    private Vector2 mobileMove;
    private bool sprintHeld;
    private bool jumpQueued;
    private float verticalSpeed;
    public float AnimationMoveAmount { get; private set; }
    public bool IsGrounded => controller != null && controller.isGrounded;
    public float VerticalVelocity => verticalSpeed;
    public bool IsSprinting => sprintHeld;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;
    }

    private void Update()
    {
        Vector2 keyboard = Vector2.zero;
#if ENABLE_LEGACY_INPUT_MANAGER
        keyboard = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
#endif
        Vector2 input = Vector2.ClampMagnitude(keyboard + mobileMove, 1f);
        // Match the generated 1D locomotion blend tree: idle=0, walk=0.45, run=1.0.\n        AnimationMoveAmount = input.magnitude * (sprintHeld ? 1f : 0.45f);

        Vector3 forward = cameraTransform != null ? cameraTransform.forward : Vector3.forward;
        Vector3 right = cameraTransform != null ? cameraTransform.right : Vector3.right;
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        Vector3 moveDirection = Vector3.ClampMagnitude(forward * input.y + right * input.x, 1f);
        if (moveDirection.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
        }

        if (controller.isGrounded && verticalSpeed < 0f)
            verticalSpeed = -2f;

        bool keyboardJump = false;
#if ENABLE_LEGACY_INPUT_MANAGER
        keyboardJump = Input.GetButtonDown("Jump");
#endif
        if (controller.isGrounded && (jumpQueued || keyboardJump))
            verticalSpeed = Mathf.Sqrt(jumpHeight * -2f * gravity);

        verticalSpeed += gravity * Time.deltaTime;
        float speed = sprintHeld ? sprintSpeed : walkSpeed;
        Vector3 velocity = moveDirection * speed + Vector3.up * verticalSpeed;
        controller.Move(velocity * Time.deltaTime);
        jumpQueued = false;
    }

    public void SetMoveInput(Vector2 value) => mobileMove = Vector2.ClampMagnitude(value, 1f);
    public void SetSprintHeld(bool value) => sprintHeld = value;
    public void QueueJump() => jumpQueued = true;
}
