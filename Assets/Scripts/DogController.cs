using UnityEngine;

/// <summary>
/// Base controller class for dog characters (Trewa and Bella).
/// Handles third-person movement, jumping, camera control, and physics.
/// Inherit from this class to create specific dog variants with different stats.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class DogController : MonoBehaviour
{
    [Header("Movement Settings")]
    [Tooltip("Movement speed in units per second")]
    public float moveSpeed = 6f;
    
    [Tooltip("Rotation speed for turning")]
    public float rotationSpeed = 10f;
    
    [Tooltip("Jump height in units")]
    public float jumpHeight = 2f;
    
    [Tooltip("Gravity multiplier")]
    public float gravity = -20f;
    
    [Header("Character Stats")]
    [Tooltip("Maximum health points")]
    public float maxHealth = 100f;
    
    [Tooltip("Current health points")]
    public float currentHealth = 100f;
    
    [Header("Camera Settings")]
    [Tooltip("Camera follow distance behind character")]
    public float cameraDistance = 8f;
    
    [Tooltip("Camera height above character")]
    public float cameraHeight = 3f;
    
    [Tooltip("Camera rotation speed (for mouse/input)")]
    public float cameraRotationSpeed = 100f;
    
    [Tooltip("Camera vertical angle limits")]
    public Vector2 cameraPitchLimits = new Vector2(-30f, 60f);
    
    [Header("Input Settings")]
    [Tooltip("Use legacy input (WASD, arrows) instead of new Input System")]
    public bool useLegacyInput = true;
    
    [Tooltip("Horizontal input axis name")]
    public string horizontalAxis = "Horizontal";
    
    [Tooltip("Vertical input axis name")]
    public string verticalAxis = "Vertical";
    
    [Tooltip("Jump button name")]
    public string jumpButton = "Jump";
    
    [Tooltip("Camera horizontal axis name")]
    public string cameraHorizontalAxis = "Mouse X";
    
    [Tooltip("Camera vertical axis name")]
    public string cameraVerticalAxis = "Mouse Y";
    
    // Components
    protected CharacterController characterController;
    protected Camera playerCamera;
    
    // Movement state
    protected Vector3 velocity;
    protected bool isGrounded;
    protected float cameraYaw = 0f;
    protected float cameraPitch = 20f;
    
    // Public properties
    public bool IsGrounded => isGrounded;
    public Vector3 Velocity => velocity;

    protected virtual void Awake()
    {
        characterController = GetComponent<CharacterController>();
        currentHealth = maxHealth;
    }

    protected virtual void Start()
    {
        // Camera will be assigned by SplitScreenManager
    }

    protected virtual void Update()
    {
        HandleMovement();
        HandleCamera();
    }

    /// <summary>
    /// Handles character movement and jumping.
    /// </summary>
    protected virtual void HandleMovement()
    {
        // Check if grounded
        isGrounded = characterController.isGrounded;
        
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f; // Small downward force to keep grounded
        }
        
        // Get input
        float horizontal = 0f;
        float vertical = 0f;
        bool jumpPressed = false;
        
        if (useLegacyInput)
        {
            try
            {
                horizontal = Input.GetAxis(horizontalAxis);
                vertical = Input.GetAxis(verticalAxis);
                jumpPressed = Input.GetButtonDown(jumpButton);
            }
            catch (System.Exception)
            {
                // Axis not configured, use default
                horizontal = Input.GetKey(KeyCode.D) ? 1f : Input.GetKey(KeyCode.A) ? -1f : 0f;
                vertical = Input.GetKey(KeyCode.W) ? 1f : Input.GetKey(KeyCode.S) ? -1f : 0f;
                jumpPressed = Input.GetKeyDown(KeyCode.Space);
            }
        }
        
        // Calculate movement direction relative to camera
        Vector3 forward = Vector3.zero;
        Vector3 right = Vector3.zero;
        
        if (playerCamera != null)
        {
            forward = playerCamera.transform.forward;
            right = playerCamera.transform.right;
        }
        else
        {
            forward = transform.forward;
            right = transform.right;
        }
        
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
            
            // Rotate character to face movement direction
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
        
        // Handle jumping
        if (jumpPressed && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
        
        // Apply gravity
        velocity.y += gravity * Time.deltaTime;
        characterController.Move(velocity * Time.deltaTime);
    }

    /// <summary>
    /// Handles camera positioning and rotation.
    /// </summary>
    protected virtual void HandleCamera()
    {
        if (playerCamera == null) return;
        
        // Get camera input
        float cameraH = 0f;
        float cameraV = 0f;
        
        if (useLegacyInput)
        {
            try
            {
                cameraH = Input.GetAxis(cameraHorizontalAxis);
                cameraV = Input.GetAxis(cameraVerticalAxis);
            }
            catch (System.Exception)
            {
                // Axis not configured, skip camera rotation
            }
        }
        
        // Update camera rotation
        cameraYaw += cameraH * cameraRotationSpeed * Time.deltaTime;
        cameraPitch -= cameraV * cameraRotationSpeed * Time.deltaTime;
        cameraPitch = Mathf.Clamp(cameraPitch, cameraPitchLimits.x, cameraPitchLimits.y);
        
        // Calculate camera position
        Quaternion rotation = Quaternion.Euler(cameraPitch, cameraYaw, 0f);
        Vector3 offset = rotation * new Vector3(0f, cameraHeight, -cameraDistance);
        Vector3 targetPosition = transform.position + offset;
        
        // Apply camera transform
        playerCamera.transform.position = targetPosition;
        playerCamera.transform.LookAt(transform.position + Vector3.up * cameraHeight * 0.5f);
    }

    /// <summary>
    /// Assigns the camera for this player.
    /// </summary>
    public void SetCamera(Camera cam)
    {
        playerCamera = cam;
        
        // Initialize camera rotation based on character's initial forward direction
        cameraYaw = transform.eulerAngles.y;
    }

    /// <summary>
    /// Takes damage and updates health.
    /// </summary>
    public virtual void TakeDamage(float damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Max(0f, currentHealth);
        
        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    /// <summary>
    /// Heals the character.
    /// </summary>
    public virtual void Heal(float amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Min(currentHealth, maxHealth);
    }

    /// <summary>
    /// Called when character dies.
    /// </summary>
    protected virtual void Die()
    {
        Debug.Log($"{gameObject.name} has died!");
        // Override in derived classes for specific death behavior
    }

    /// <summary>
    /// Gets the character's position.
    /// </summary>
    public Vector3 GetPosition()
    {
        return transform.position;
    }

    /// <summary>
    /// Teleports the character to a new position.
    /// </summary>
    public void Teleport(Vector3 position)
    {
        characterController.enabled = false;
        transform.position = position;
        characterController.enabled = true;
        velocity = Vector3.zero;
    }

    // Visualization for debugging
    protected virtual void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, 0.5f);
        
        if (playerCamera != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(transform.position, playerCamera.transform.position);
        }
    }
}
