using UnityEngine;

/// <summary>Controls player movement and jumping with a CharacterController.</summary>
/// <remarks>Uses the legacy Input Manager: Horizontal, Vertical and Jump.</remarks>
[RequireComponent(typeof(CharacterController))]
public sealed class CrystalPlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField, Min(0f)] private float moveSpeed = 6f;
    [SerializeField, Min(0f)] private float jumpHeight = 1.6f;
    [SerializeField] private float gravity = -20f;

    private CharacterController characterController;
    private Vector3 verticalVelocity;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
    }

    private void Update()
    {
        MoveHorizontally();
        ApplyGravityAndJump();
    }

    /// <summary>Reads directional input and moves the character on the horizontal plane.</summary>
    private void MoveHorizontally()
    {
        Vector3 input = new Vector3(
            Input.GetAxisRaw("Horizontal"),
            0f,
            Input.GetAxisRaw("Vertical"));

        Vector3 direction = transform.TransformDirection(Vector3.ClampMagnitude(input, 1f));
        characterController.Move(direction * moveSpeed * Time.deltaTime);
    }

    /// <summary>Applies gravity and initiates a jump when the character is grounded.</summary>
    private void ApplyGravityAndJump()
    {
        if (characterController.isGrounded && verticalVelocity.y < 0f)
        {
            // A small downward force helps keep the controller grounded on slopes.
            verticalVelocity.y = -2f;
        }

        if (characterController.isGrounded && Input.GetButtonDown("Jump"))
        {
            verticalVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        verticalVelocity.y += gravity * Time.deltaTime;
        characterController.Move(verticalVelocity * Time.deltaTime);
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        moveSpeed = Mathf.Max(0f, moveSpeed);
        jumpHeight = Mathf.Max(0f, jumpHeight);
        if (gravity >= 0f)
        {
            gravity = -Mathf.Max(0.01f, gravity);
        }
    }
#endif
}
