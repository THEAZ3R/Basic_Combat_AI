// ThirdPersonCamera.cs
using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0, 2f, -4f);

    [Header("Orbit Settings")]
    [SerializeField] private float mouseSensitivity = 3f;
    [SerializeField] private float minPitch = -30f;
    [SerializeField] private float maxPitch = 60f;
    [SerializeField] private float rotationSmoothTime = 0.1f;

    [Header("Zoom")]
    [SerializeField] private float zoomSpeed = 4f;
    [SerializeField] private float minZoom = 2f;
    [SerializeField] private float maxZoom = 10f;
    [SerializeField] private float currentZoom = 4f;

    [Header("Collision")]
    [SerializeField] private bool handleCollision = true;
    [SerializeField] private float collisionRadius = 0.3f;
    [SerializeField] private LayerMask collisionMask;

    private float yaw;
    private float pitch;
    private Vector3 currentRotation;
    private Vector3 rotationSmoothVelocity;

    private void Awake()
    {
        if (target == null)
            target = FindFirstObjectByType<PlayerMovement>()?.transform;

        // Lock and hide cursor
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // Initialize angles from current rotation
        yaw = transform.eulerAngles.y;
        pitch = transform.eulerAngles.x;
    }

    private void LateUpdate()
    {
        if (target == null) return;

        HandleInput();
        CalculateRotation();
        PositionCamera();
    }

    private void HandleInput()
    {
        // Mouse look
        yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
        pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        // Zoom with scroll wheel
        currentZoom -= Input.GetAxis("Mouse ScrollWheel") * zoomSpeed;
        currentZoom = Mathf.Clamp(currentZoom, minZoom, maxZoom);
    }

    private void CalculateRotation()
    {
        Vector3 targetRotation = new Vector3(pitch, yaw, 0);
        currentRotation = Vector3.SmoothDamp(currentRotation, targetRotation,
            ref rotationSmoothVelocity, rotationSmoothTime);
    }

    private void PositionCamera()
    {
        // Calculate desired position based on orbit rotation
        Quaternion rotation = Quaternion.Euler(currentRotation.x, currentRotation.y, 0);
        Vector3 desiredPosition = target.position + rotation * (offset.normalized * currentZoom);

        // Handle collision if enabled
        if (handleCollision)
            desiredPosition = HandleCameraCollision(target.position, desiredPosition);

        transform.position = desiredPosition;
        transform.LookAt(target.position + Vector3.up * offset.y * 0.5f);
    }

    private Vector3 HandleCameraCollision(Vector3 from, Vector3 to)
    {
        Vector3 direction = to - from;
        float distance = direction.magnitude;

        if (Physics.SphereCast(from, collisionRadius, direction.normalized, out RaycastHit hit,
            distance, collisionMask))
        {
            return from + direction.normalized * (hit.distance - 0.1f);
        }

        return to;
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }

    private void OnDisable()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, collisionRadius);
    }
}