using UnityEngine;

/// <summary>
/// Controller for Bella, the sturdy and tanky labrador.
/// Bella has moderate speed but higher health and resistance.
/// Player 2 character (bottom screen in split-screen).
/// </summary>
public class BellaController : DogController
{
    protected override void Awake()
    {
        base.Awake();
        
        // Bella's stats - tanky and sturdy
        moveSpeed = 5f;
        jumpHeight = 2f;
        maxHealth = 150f;
        currentHealth = maxHealth;
        
        // Player 2 input configuration (arrow keys + numpad)
        // Using direct key input instead of axes for better compatibility
        horizontalAxis = ""; // Will use direct key input
        verticalAxis = "";   // Will use direct key input
        jumpButton = "";     // Will use direct key input
        
        // Camera control via numpad (will use direct key input)
        cameraHorizontalAxis = ""; // Will use direct key input
        cameraVerticalAxis = "";   // Will use direct key input
        
        gameObject.name = "Bella";
    }

    protected override void Start()
    {
        base.Start();
        Debug.Log("Bella (Labrador) initialized - Speed: " + moveSpeed + ", Jump: " + jumpHeight + ", Health: " + maxHealth);
    }

    protected override void Update()
    {
        // Override to use custom input for Player 2
        HandlePlayer2Input();
        HandleCamera();
    }

    /// <summary>
    /// Custom input handling for Player 2 using arrow keys and numpad.
    /// </summary>
    void HandlePlayer2Input()
    {
        // Check if grounded
        isGrounded = characterController.isGrounded;
        
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }
        
        // Player 2 uses arrow keys for movement
        float horizontal = 0f;
        float vertical = 0f;
        bool jumpPressed = false;
        
        // Arrow keys for movement
        if (Input.GetKey(KeyCode.LeftArrow)) horizontal = -1f;
        if (Input.GetKey(KeyCode.RightArrow)) horizontal = 1f;
        if (Input.GetKey(KeyCode.UpArrow)) vertical = 1f;
        if (Input.GetKey(KeyCode.DownArrow)) vertical = -1f;
        
        // Right Ctrl for jump
        if (Input.GetKeyDown(KeyCode.RightControl)) jumpPressed = true;
        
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
        
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();
        
        Vector3 moveDirection = (forward * vertical + right * horizontal).normalized;
        
        // Apply movement
        if (moveDirection.magnitude > 0.1f)
        {
            characterController.Move(moveDirection * moveSpeed * Time.deltaTime);
            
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

    protected override void HandleCamera()
    {
        if (playerCamera == null) return;
        
        // Player 2 camera control via numpad 4/6 for horizontal rotation
        float cameraH = 0f;
        
        if (Input.GetKey(KeyCode.Keypad4)) cameraH = -1f;
        if (Input.GetKey(KeyCode.Keypad6)) cameraH = 1f;
        
        // Optional: Numpad 8/2 for vertical
        float cameraV = 0f;
        if (Input.GetKey(KeyCode.Keypad8)) cameraV = 1f;
        if (Input.GetKey(KeyCode.Keypad2)) cameraV = -1f;
        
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

    protected override void Die()
    {
        base.Die();
        Debug.Log("Bella has been defeated! The adventure ends...");
        // Could trigger game over or respawn logic here
    }

    // Optional: Add Bella-specific abilities here in the future
    // For example: Shield ability, area taunt, etc.
}
