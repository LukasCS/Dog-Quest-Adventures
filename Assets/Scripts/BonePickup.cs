using UnityEngine;

/// <summary>
/// Bone pickup that can be collected by player.
/// Moves towards player when close and triggers collection.
/// </summary>
[RequireComponent(typeof(Collider))]
public class BonePickup : MonoBehaviour
{
    [Header("Pickup Settings")]
    public int boneAmount = 1;
    public float collectionRange = 2f;
    public float moveSpeed = 5f;
    public float lifetime = 10f; // Auto-destroy after time
    
    [Header("Visual")]
    public float rotationSpeed = 90f;
    public float bobHeight = 0.5f;
    public float bobSpeed = 2f;
    
    // Private variables
    private Transform player;
    private Vector3 startPosition;
    private float spawnTime;
    private bool isCollected = false;
    private Rigidbody rb;
    
    // Events
    public System.Action<BonePickup, int> OnBoneCollected;
    
    void Start()
    {
        // Find player
        PlayerController playerController = FindObjectOfType<PlayerController>();
        if (playerController != null)
        {
            player = playerController.transform;
        }
        
        // Setup components
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
        }
        rb.isKinematic = true;
        
        // Setup collider
        Collider col = GetComponent<Collider>();
        if (col != null)
        {
            col.isTrigger = true;
        }
        
        // Store start position for bobbing
        startPosition = transform.position;
        spawnTime = Time.time;
        
        // Start collection check coroutine
        StartCoroutine(CollectionCheck());
        
        Debug.Log($"Bone pickup spawned with {boneAmount} bones");
    }
    
    void Update()
    {
        if (isCollected || player == null) return;
        
        // Rotate bone
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
        
        // Bob up and down
        float bobOffset = Mathf.Sin((Time.time - spawnTime) * bobSpeed) * bobHeight;
        transform.position = startPosition + Vector3.up * bobOffset;
        
        // Check lifetime
        if (Time.time - spawnTime >= lifetime)
        {
            DestroyPickup();
        }
    }
    
    /// <summary>
    /// Sets the amount of bones this pickup contains.
    /// </summary>
    public void SetBoneAmount(int amount)
    {
        boneAmount = amount;
    }
    
    /// <summary>
    /// Coroutine that checks for player proximity and moves towards player.
    /// </summary>
    System.Collections.IEnumerator CollectionCheck()
    {
        while (!isCollected && player != null)
        {
            float distanceToPlayer = Vector3.Distance(transform.position, player.position);
            
            if (distanceToPlayer <= collectionRange)
            {
                // Move towards player
                Vector3 direction = (player.position - transform.position).normalized;
                transform.position += direction * moveSpeed * Time.deltaTime;
                
                // Check if close enough to collect
                if (distanceToPlayer <= 0.5f)
                {
                    CollectBone();
                    yield break;
                }
            }
            
            yield return null;
        }
    }
    
    void OnTriggerEnter(Collider other)
    {
        if (isCollected) return;
        
        // Check if it's the player
        if (other.GetComponent<PlayerController>() != null)
        {
            CollectBone();
        }
    }
    
    /// <summary>
    /// Collects the bone and triggers events.
    /// </summary>
    void CollectBone()
    {
        if (isCollected) return;
        
        isCollected = true;
        
        // Trigger collection event
        OnBoneCollected?.Invoke(this, boneAmount);
        
        // Notify pickup manager
        PickupManager pickupManager = FindObjectOfType<PickupManager>();
        if (pickupManager != null)
        {
            pickupManager.CollectBone(boneAmount);
        }
        
        Debug.Log($"Collected {boneAmount} bone(s)!");
        
        // Play collection effect
        PlayCollectionEffect();
        
        // Destroy pickup
        DestroyPickup();
    }
    
    /// <summary>
    /// Plays collection visual/audio effect.
    /// </summary>
    void PlayCollectionEffect()
    {
        // Simple scale up effect
        StartCoroutine(CollectionEffect());
    }
    
    System.Collections.IEnumerator CollectionEffect()
    {
        Vector3 originalScale = transform.localScale;
        float effectTime = 0.2f;
        float elapsed = 0f;
        
        while (elapsed < effectTime)
        {
            elapsed += Time.deltaTime;
            float progress = elapsed / effectTime;
            
            // Scale up then down
            float scaleMultiplier = 1f + Mathf.Sin(progress * Mathf.PI) * 0.5f;
            transform.localScale = originalScale * scaleMultiplier;
            
            yield return null;
        }
    }
    
    /// <summary>
    /// Destroys the pickup.
    /// </summary>
    void DestroyPickup()
    {
        Destroy(gameObject);
    }
    
    // Debug visualization
    void OnDrawGizmos()
    {
        Gizmos.color = Color.white;
        Gizmos.DrawWireSphere(transform.position, collectionRange);
        
        if (player != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(transform.position, player.position);
        }
    }
}
