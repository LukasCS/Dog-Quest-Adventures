using UnityEngine;
using UnityEngine.UI;
using System.Collections;

/// <summary>
/// Enhanced player controller with Vampire Survivors-style combat system.
/// Handles movement, auto-attack, HP system, and UI integration.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour, IDamageable
{
    [Header("Movement Settings")]
    public float moveSpeed = 7f;
    public float jumpHeight = 2.5f;
    public float rotationSpeed = 10f;
    
    [Header("Combat Settings")]
    public float attackSpeed = 0.5f;
    public int attackDamage = 10;
    public GameObject projectilePrefab;
    public Transform projectileSpawnPoint;
    
    [Header("Health Settings")]
    public float maxHealth = 100f;
    public float currentHealth;
    public float healthRegenRate = 0f; // Can be upgraded
    
    [Header("UI References")]
    public Slider healthBar;
    public Text healthText;
    
    [Header("Camera Settings")]
    public float cameraDistance = 8f;
    public float cameraHeight = 3f;
    public float cameraRotationSpeed = 100f;
    public float cameraPitchLimits = 60f;
    
    // Components
    private CharacterController characterController;
    private Camera playerCamera;
    private Vector3 velocity;
    private bool isGrounded;
    private float cameraYaw = 0f;
    private float cameraPitch = 20f;
    
    // Combat
    private float lastAttackTime;
    private Transform nearestEnemy;
    private bool isDead = false;
    
    // Events
    public System.Action<float> OnHealthChanged;
    public System.Action OnPlayerDeath;
    
    void Start()
    {
        // Initialize components
        characterController = GetComponent<CharacterController>();
        currentHealth = maxHealth;
        
        // Create camera if none assigned
        if (playerCamera == null)
        {
            CreateCamera();
        }
        
        // Setup UI
        SetupHealthUI();
        
        // Start auto-attack coroutine
        StartCoroutine(AutoAttackCoroutine());
        
        Debug.Log("Player Controller initialized with combat system!");
    }
    
    void Update()
    {
        if (isDead) return;
        
        HandleMovement();
        HandleCamera();
        FindNearestEnemy();
        HandleHealthRegen();
    }
    
    /// <summary>
    /// Handles player movement and jumping.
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
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        bool jumpPressed = Input.GetButtonDown("Jump");
        
        // Calculate movement direction relative to camera
        Vector3 forward = playerCamera.transform.forward;
        Vector3 right = playerCamera.transform.right;
        
        // Flatten directions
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
            
            // Rotate player to face movement direction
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
        
        Quaternion rotation = Quaternion.Euler(cameraPitch, cameraYaw, 0f);
        Vector3 offset = rotation * new Vector3(0f, cameraHeight, -cameraDistance);
        Vector3 targetPosition = transform.position + offset;
        
        playerCamera.transform.position = targetPosition;
        playerCamera.transform.LookAt(transform.position + Vector3.up * cameraHeight * 0.5f);
    }
    
    /// <summary>
    /// Finds the nearest enemy for auto-attack targeting.
    /// </summary>
    void FindNearestEnemy()
    {
        WolfEnemy[] enemies = FindObjectsOfType<WolfEnemy>();
        float nearestDistance = float.MaxValue;
        nearestEnemy = null;
        
        foreach (WolfEnemy enemy in enemies)
        {
            if (enemy == null || enemy.IsDead()) continue;
            
            float distance = Vector3.Distance(transform.position, enemy.transform.position);
            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestEnemy = enemy.transform;
            }
        }
    }
    
    /// <summary>
    /// Auto-attack coroutine that fires projectiles at nearest enemy.
    /// </summary>
    IEnumerator AutoAttackCoroutine()
    {
        while (!isDead)
        {
            if (nearestEnemy != null && projectilePrefab != null)
            {
                FireProjectile();
            }
            
            yield return new WaitForSeconds(attackSpeed);
        }
    }
    
    /// <summary>
    /// Fires a projectile towards the nearest enemy.
    /// </summary>
    void FireProjectile()
    {
        Vector3 spawnPosition = projectileSpawnPoint != null ? 
            projectileSpawnPoint.position : transform.position + Vector3.up;
        
        Vector3 direction = (nearestEnemy.position - spawnPosition).normalized;
        
        GameObject projectile = Instantiate(projectilePrefab, spawnPosition, Quaternion.LookRotation(direction));
        Projectile projectileScript = projectile.GetComponent<Projectile>();
        
        if (projectileScript != null)
        {
            projectileScript.Initialize(direction, attackDamage);
        }
    }
    
    /// <summary>
    /// Handles health regeneration.
    /// </summary>
    void HandleHealthRegen()
    {
        if (healthRegenRate > 0f && currentHealth < maxHealth)
        {
            currentHealth += healthRegenRate * Time.deltaTime;
            currentHealth = Mathf.Min(currentHealth, maxHealth);
            UpdateHealthUI();
        }
    }
    
    /// <summary>
    /// Sets up health UI components.
    /// </summary>
    void SetupHealthUI()
    {
        if (healthBar != null)
        {
            healthBar.maxValue = maxHealth;
            healthBar.value = currentHealth;
        }
        
        UpdateHealthUI();
    }
    
    /// <summary>
    /// Updates health UI display.
    /// </summary>
    void UpdateHealthUI()
    {
        if (healthBar != null)
        {
            healthBar.value = currentHealth;
        }
        
        if (healthText != null)
        {
            healthText.text = $"HP: {currentHealth:F0}/{maxHealth:F0}";
        }
        
        OnHealthChanged?.Invoke(currentHealth / maxHealth);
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
        
        Debug.Log("Created player camera for combat system");
    }
    
    /// <summary>
    /// IDamageable interface implementation.
    /// </summary>
    public void TakeDamage(float damage)
    {
        if (isDead) return;
        
        currentHealth -= damage;
        currentHealth = Mathf.Max(0f, currentHealth);
        
        UpdateHealthUI();
        
        if (currentHealth <= 0f)
        {
            Die();
        }
    }
    
    /// <summary>
    /// Handles player death.
    /// </summary>
    void Die()
    {
        if (isDead) return;
        
        isDead = true;
        Debug.Log("Player died!");
        
        OnPlayerDeath?.Invoke();
        
        // Trigger game over
        GameManager.Instance?.OnPlayerDeath();
    }
    
    /// <summary>
    /// Heals the player.
    /// </summary>
    public void Heal(float amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Min(currentHealth, maxHealth);
        UpdateHealthUI();
    }
    
    /// <summary>
    /// Upgrades attack speed.
    /// </summary>
    public void UpgradeAttackSpeed(float amount)
    {
        attackSpeed = Mathf.Max(0.1f, attackSpeed - amount);
        Debug.Log($"Attack speed upgraded! New speed: {attackSpeed:F2}s");
    }
    
    /// <summary>
    /// Upgrades attack damage.
    /// </summary>
    public void UpgradeAttackDamage(int amount)
    {
        attackDamage += amount;
        Debug.Log($"Attack damage upgraded! New damage: {attackDamage}");
    }
    
    /// <summary>
    /// Upgrades health regeneration.
    /// </summary>
    public void UpgradeHealthRegen(float amount)
    {
        healthRegenRate += amount;
        Debug.Log($"Health regen upgraded! New rate: {healthRegenRate:F2}/s");
    }
    
    /// <summary>
    /// Gets the player's position.
    /// </summary>
    public Vector3 GetPosition()
    {
        return transform.position;
    }
    
    /// <summary>
    /// Checks if player is dead.
    /// </summary>
    public bool IsDead()
    {
        return isDead;
    }
    
    // Debug visualization
    void OnDrawGizmos()
    {
        Gizmos.color = isDead ? Color.red : Color.green;
        Gizmos.DrawWireSphere(transform.position, 0.5f);
        
        if (nearestEnemy != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(transform.position, nearestEnemy.position);
        }
    }
}
