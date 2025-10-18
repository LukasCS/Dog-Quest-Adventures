using UnityEngine;

/// <summary>
/// Simple wolf controller for basic 3D movement and camera control.
/// Uses WASD for movement, mouse for camera, and Space to jump.
/// Wolf has balanced stats - good speed and health.
/// </summary>
public class SimpleWolfController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 7f;        // Slightly slower than dog but still fast
    public float jumpHeight = 2.5f;     // Good jumping ability
    public float rotationSpeed = 10f;
    
    [Header("Camera Settings")]
    public float cameraDistance = 8f;
    public float cameraHeight = 3f;
    public float cameraRotationSpeed = 100f;
    public float cameraPitchLimits = 60f;
    
    [Header("References")]
    public Camera playerCamera;
    
    // Components
    private CharacterController characterController;
    private Vector3 velocity;
    private bool isGrounded;
    private float cameraYaw = 0f;
    private float cameraPitch = 20f;
    
    void Start()
    {
        // Get components
        characterController = GetComponent<CharacterController>();
        
        // Create camera if none assigned
        if (playerCamera == null)
        {
            CreateCamera();
        }
        
        // Set initial camera position
        UpdateCameraPosition();
        
        Debug.Log("Simple Wolf Controller initialized! Use WASD to move, mouse to look, Space to jump");
    }
    
    void Update()
    {
        HandleMovement();
        HandleCamera();
    }
    
    /// <summary>
    /// Handles wolf movement and jumping.
    /// </summary>
    void HandleMovement()
    {
        // Check if grounded
        isGrounded = characterController.isGrounded;
        
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }
        
        // Get input
        float horizontal = Input.GetAxis("Horizontal"); // A/D
        float vertical = Input.GetAxis("Vertical");     // W/S
        bool jumpPressed = Input.GetButtonDown("Jump"); // Space
        
        // Calculate movement direction relative to camera
        Vector3 forward = playerCamera.transform.forward;
        Vector3 right = playerCamera.transform.right;
        
        // Flatten directions (no vertical component)
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();
        
        // Calculate move direction
        Vector3 moveDirection = (forward * vertical + right * horizontal).normalized;
        
        // Apply movement
        if (moveDirection.magnitude > 0.1f)
        {
            characterController.Move(moveDirection * moveSpeed * Time.deltaTime);
            
            // Rotate wolf to face movement direction
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
        
        // Handle jumping
        if (jumpPressed && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * Physics.gravity.y);
        }
        
        // Apply gravity
        velocity.y += Physics.gravity.y * Time.deltaTime;
        characterController.Move(velocity * Time.deltaTime);
    }
    
    /// <summary>
    /// Handles camera positioning and rotation.
    /// </summary>
    void HandleCamera()
    {
        if (playerCamera == null) return;
        
        // Get camera input
        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");
        
        // Update camera rotation
        cameraYaw += mouseX * cameraRotationSpeed * Time.deltaTime;
        cameraPitch -= mouseY * cameraRotationSpeed * Time.deltaTime;
        cameraPitch = Mathf.Clamp(cameraPitch, -cameraPitchLimits, cameraPitchLimits);
        
        // Update camera position
        UpdateCameraPosition();
    }
    
    /// <summary>
    /// Updates camera position based on current rotation.
    /// </summary>
    void UpdateCameraPosition()
    {
        if (playerCamera == null) return;
        
        // Calculate camera position
        Quaternion rotation = Quaternion.Euler(cameraPitch, cameraYaw, 0f);
        Vector3 offset = rotation * new Vector3(0f, cameraHeight, -cameraDistance);
        Vector3 targetPosition = transform.position + offset;
        
        // Apply camera transform
        playerCamera.transform.position = targetPosition;
        playerCamera.transform.LookAt(transform.position + Vector3.up * cameraHeight * 0.5f);
    }
    
    /// <summary>
    /// Creates a camera for the player.
    /// </summary>
    void CreateCamera()
    {
        GameObject cameraObj = new GameObject("PlayerCamera");
        playerCamera = cameraObj.AddComponent<Camera>();
        playerCamera.fieldOfView = 60f;
        playerCamera.farClipPlane = 1000f;
        
        // Disable any existing main camera
        Camera mainCam = Camera.main;
        if (mainCam != null && mainCam != playerCamera)
        {
            mainCam.enabled = false;
        }
        
        Debug.Log("Created player camera for wolf");
    }
    
    /// <summary>
    /// Gets the wolf's position.
    /// </summary>
    public Vector3 GetPosition()
    {
        return transform.position;
    }
    
    // Debug visualization
    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, 0.5f);
        
        if (playerCamera != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(transform.position, playerCamera.transform.position);
        }
    }
}
