// PlayerMovement.cs
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float sprintSpeed = 8f;
    [SerializeField] private float rotationSpeed = 10f;
    [SerializeField] private float jumpForce = 8f;
    [SerializeField] private float gravity = -20f;

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundDistance = 0.4f;
    [SerializeField] private LayerMask groundMask;

    private CharacterController controller;
    private ThirdPersonCamera cam;
    private Vector3 velocity;
    private bool isGrounded;
    private float currentSpeed;

    // Input
    private float horizontal;
    private float vertical;
    private bool jumpPressed;
    private bool sprintPressed;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        cam = FindFirstObjectByType<ThirdPersonCamera>();
    }

    private void Update()
    {
        GatherInput();
        CheckGround();
        HandleMovement();
        HandleRotation();
        ApplyGravity();
    }

    private void GatherInput()
    {
        horizontal = Input.GetAxisRaw("Horizontal");
        vertical = Input.GetAxisRaw("Vertical");
        jumpPressed = Input.GetButtonDown("Jump");
        sprintPressed = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
    }

    private void CheckGround()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);
        if (isGrounded && velocity.y < 0)
            velocity.y = -2f;
    }

    private void HandleMovement()
    {
        currentSpeed = sprintPressed ? sprintSpeed : moveSpeed;

        Vector3 moveDirection = CalculateMoveDirection();
        controller.Move(moveDirection * currentSpeed * Time.deltaTime);
    }

    private Vector3 CalculateMoveDirection()
    {
        // Get camera forward/right, flattened to XZ plane
        Vector3 camForward = Vector3.Scale(cam.transform.forward, new Vector3(1, 0, 1)).normalized;
        Vector3 camRight = Vector3.Scale(cam.transform.right, new Vector3(1, 0, 1)).normalized;

        return (camForward * vertical + camRight * horizontal).normalized;
    }

    private void HandleRotation()
    {
        Vector3 moveDir = CalculateMoveDirection();

        if (moveDir.magnitude > 0.1f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }

    private void ApplyGravity()
    {
        if (isGrounded && jumpPressed)
            velocity.y = jumpForce;

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(groundCheck.position, groundDistance);
        }
    }
}