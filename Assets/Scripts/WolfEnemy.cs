using UnityEngine;
using System.Collections;

/// <summary>
/// Wolf enemy AI that moves towards player and deals damage on contact.
/// Drops bones on death and follows simple pathfinding.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class WolfEnemy : MonoBehaviour, IDamageable
{
    [Header("Enemy Settings")]
    public EnemyData enemyData;
    public GameObject bonePrefab;
    
    [Header("References")]
    public Transform player;
    
    // Components
    private CharacterController characterController;
    private Renderer enemyRenderer;
    private float currentHealth;
    private bool isDead = false;
    private float lastDamageTime;
    
    // Movement
    private Vector3 velocity;
    private bool isGrounded;
    
    // Events
    public System.Action<WolfEnemy> OnEnemyDeath;
    
    void Start()
    {
        // Get components
        characterController = GetComponent<CharacterController>();
        enemyRenderer = GetComponent<Renderer>();
        
        // Initialize stats
        if (enemyData != null)
        {
            currentHealth = enemyData.maxHealth;
            ApplyEnemyData();
        }
        else
        {
            currentHealth = 20f; // Default fallback
        }
        
        // Find player if not assigned
        if (player == null)
        {
            PlayerController playerController = FindObjectOfType<PlayerController>();
            if (playerController != null)
            {
                player = playerController.transform;
            }
        }
        
        Debug.Log($"Wolf Enemy spawned with {currentHealth} HP");
    }
    
    void Update()
    {
        if (isDead || player == null) return;
        
        HandleMovement();
        HandlePlayerDamage();
    }
    
    /// <summary>
    /// Handles enemy movement towards player.
    /// </summary>
    void HandleMovement()
    {
        // Check if grounded
        isGrounded = characterController.isGrounded;
        
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }
        
        // Calculate direction to player
        Vector3 directionToPlayer = (player.position - transform.position).normalized;
        directionToPlayer.y = 0f; // Keep movement on horizontal plane
        
        // Move towards player
        if (directionToPlayer.magnitude > 0.1f)
        {
            float moveSpeed = enemyData != null ? enemyData.moveSpeed : 2f;
            characterController.Move(directionToPlayer * moveSpeed * Time.deltaTime);
            
            // Rotate to face movement direction
            Quaternion targetRotation = Quaternion.LookRotation(directionToPlayer);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 10f * Time.deltaTime);
        }
        
        // Apply gravity
        velocity.y += Physics.gravity.y * Time.deltaTime;
        characterController.Move(velocity * Time.deltaTime);
    }
    
    /// <summary>
    /// Handles damage to player when in contact.
    /// </summary>
    void HandlePlayerDamage()
    {
        if (player == null) return;
        
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);
        float attackRange = enemyData != null ? enemyData.attackRange : 1.5f;
        
        if (distanceToPlayer <= attackRange)
        {
            // Deal damage over time
            if (Time.time - lastDamageTime >= 1f) // 1 second intervals
            {
                PlayerController playerController = player.GetComponent<PlayerController>();
                if (playerController != null)
                {
                    float damage = enemyData != null ? enemyData.damagePerSecond : 10f;
                    playerController.TakeDamage(damage);
                    lastDamageTime = Time.time;
                    
                    Debug.Log($"Wolf dealt {damage} damage to player!");
                }
            }
        }
    }
    
    /// <summary>
    /// Applies enemy data settings to visual and stats.
    /// </summary>
    void ApplyEnemyData()
    {
        if (enemyData == null) return;
        
        // Apply scale
        transform.localScale = Vector3.one * enemyData.scale;
        
        // Apply color
        if (enemyRenderer != null)
        {
            Material mat = new Material(Shader.Find("Standard"));
            mat.color = enemyData.enemyColor;
            enemyRenderer.material = mat;
        }
    }
    
    /// <summary>
    /// IDamageable interface implementation.
    /// </summary>
    public void TakeDamage(float damage)
    {
        if (isDead) return;
        
        currentHealth -= damage;
        currentHealth = Mathf.Max(0f, currentHealth);
        
        // Visual feedback for taking damage
        StartCoroutine(DamageFlash());
        
        Debug.Log($"Wolf took {damage} damage! HP: {currentHealth}");
        
        if (currentHealth <= 0f)
        {
            Die();
        }
    }
    
    /// <summary>
    /// Handles enemy death.
    /// </summary>
    void Die()
    {
        if (isDead) return;
        
        isDead = true;
        Debug.Log("Wolf enemy died!");
        
        // Drop bone
        DropBone();
        
        // Trigger death event
        OnEnemyDeath?.Invoke(this);
        
        // Start death animation
        StartCoroutine(DeathAnimation());
    }
    
    /// <summary>
    /// Drops a bone pickup when enemy dies.
    /// </summary>
    void DropBone()
    {
        if (bonePrefab == null) return;
        
        // Check drop chance
        int dropChance = enemyData != null ? enemyData.boneDropChance : 100;
        if (Random.Range(0, 100) >= dropChance) return;
        
        // Spawn bone
        Vector3 dropPosition = transform.position + Vector3.up * 0.5f;
        GameObject bone = Instantiate(bonePrefab, dropPosition, Quaternion.identity);
        
        // Add pickup behavior
        BonePickup bonePickup = bone.GetComponent<BonePickup>();
        if (bonePickup == null)
        {
            bonePickup = bone.AddComponent<BonePickup>();
        }
        
        int dropAmount = enemyData != null ? enemyData.boneDropAmount : 1;
        bonePickup.SetBoneAmount(dropAmount);
        
        Debug.Log($"Wolf dropped {dropAmount} bone(s)!");
    }
    
    /// <summary>
    /// Visual feedback when taking damage.
    /// </summary>
    IEnumerator DamageFlash()
    {
        if (enemyRenderer == null) yield break;
        
        Color originalColor = enemyRenderer.material.color;
        enemyRenderer.material.color = Color.red;
        
        yield return new WaitForSeconds(0.1f);
        
        enemyRenderer.material.color = originalColor;
    }
    
    /// <summary>
    /// Death animation and cleanup.
    /// </summary>
    IEnumerator DeathAnimation()
    {
        // Simple death animation - scale down and fade
        float deathTime = 1f;
        float elapsed = 0f;
        Vector3 originalScale = transform.localScale;
        
        while (elapsed < deathTime)
        {
            elapsed += Time.deltaTime;
            float progress = elapsed / deathTime;
            
            // Scale down
            transform.localScale = Vector3.Lerp(originalScale, Vector3.zero, progress);
            
            // Fade out
            if (enemyRenderer != null)
            {
                Color color = enemyRenderer.material.color;
                color.a = Mathf.Lerp(1f, 0f, progress);
                enemyRenderer.material.color = color;
            }
            
            yield return null;
        }
        
        // Destroy enemy
        Destroy(gameObject);
    }
    
    /// <summary>
    /// Checks if enemy is dead.
    /// </summary>
    public bool IsDead()
    {
        return isDead;
    }
    
    /// <summary>
    /// Gets current health.
    /// </summary>
    public float GetCurrentHealth()
    {
        return currentHealth;
    }
    
    /// <summary>
    /// Gets max health.
    /// </summary>
    public float GetMaxHealth()
    {
        return enemyData != null ? enemyData.maxHealth : 20f;
    }
    
    // Debug visualization
    void OnDrawGizmos()
    {
        if (isDead) return;
        
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, 0.5f);
        
        if (player != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(transform.position, player.position);
        }
        
        // Draw attack range
        float attackRange = enemyData != null ? enemyData.attackRange : 1.5f;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
