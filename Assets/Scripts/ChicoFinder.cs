using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Manages Chico the cat NPC and the win condition.
/// Detects when both Trewa and Bella are within range of Chico
/// and triggers the win state. Chico has a simple idle animation.
/// </summary>
public class ChicoFinder : MonoBehaviour
{
    [Header("Chico Settings")]
    [Tooltip("Detection radius around Chico")]
    public float detectionRadius = 5f;
    
    [Tooltip("Require both players to be in range simultaneously")]
    public bool requireBothPlayers = true;
    
    [Tooltip("Visual indicator when players are near")]
    public bool showIndicator = true;
    
    [Header("Animation Settings")]
    [Tooltip("Enable simple idle animation")]
    public bool enableIdleAnimation = true;
    
    [Tooltip("Idle animation speed")]
    public float idleAnimationSpeed = 1f;
    
    [Tooltip("Idle animation scale variation")]
    public float idleScaleAmount = 0.1f;
    
    [Tooltip("Idle rotation speed")]
    public float idleRotationSpeed = 20f;
    
    [Header("References")]
    [Tooltip("Reference to Trewa")]
    public DogController trewa;
    
    [Tooltip("Reference to Bella")]
    public DogController bella;
    
    [Tooltip("Reference to GameManager")]
    public GameManager gameManager;
    
    // State tracking
    private bool trewaInRange = false;
    private bool bellaInRange = false;
    private bool winTriggered = false;
    private float idleAnimationTime = 0f;
    private Vector3 originalScale;
    private SphereCollider detectionCollider;
    private List<GameObject> playersInRange = new List<GameObject>();

    void Start()
    {
        // Find references if not assigned
        if (trewa == null)
        {
            trewa = FindObjectOfType<TrewaController>();
        }
        
        if (bella == null)
        {
            bella = FindObjectOfType<BellaController>();
        }
        
        if (gameManager == null)
        {
            gameManager = FindObjectOfType<GameManager>();
        }
        
        // Store original scale for animation
        originalScale = transform.localScale;
        
        // Setup detection collider
        SetupDetectionCollider();
        
        Debug.Log($"Chico spawned at {transform.position}. Find me with both dogs!");
    }

    void Update()
    {
        if (winTriggered) return;
        
        // Update idle animation
        if (enableIdleAnimation)
        {
            AnimateIdle();
        }
        
        // Check distances to players
        CheckPlayerProximity();
        
        // Check win condition
        if (requireBothPlayers)
        {
            if (trewaInRange && bellaInRange)
            {
                TriggerWin();
            }
        }
        else
        {
            if (trewaInRange || bellaInRange)
            {
                TriggerWin();
            }
        }
    }

    /// <summary>
    /// Sets up the trigger collider for detection.
    /// </summary>
    void SetupDetectionCollider()
    {
        detectionCollider = gameObject.GetComponent<SphereCollider>();
        
        if (detectionCollider == null)
        {
            detectionCollider = gameObject.AddComponent<SphereCollider>();
        }
        
        detectionCollider.isTrigger = true;
        detectionCollider.radius = detectionRadius;
    }

    /// <summary>
    /// Checks if players are within detection range.
    /// </summary>
    void CheckPlayerProximity()
    {
        if (trewa != null)
        {
            float distanceToTrewa = Vector3.Distance(transform.position, trewa.GetPosition());
            trewaInRange = distanceToTrewa <= detectionRadius;
        }
        
        if (bella != null)
        {
            float distanceToBella = Vector3.Distance(transform.position, bella.GetPosition());
            bellaInRange = distanceToBella <= detectionRadius;
        }
    }

    /// <summary>
    /// Simple idle animation for Chico.
    /// </summary>
    void AnimateIdle()
    {
        idleAnimationTime += Time.deltaTime * idleAnimationSpeed;
        
        // Gentle bobbing motion
        float scaleOffset = Mathf.Sin(idleAnimationTime * 2f) * idleScaleAmount;
        transform.localScale = originalScale + Vector3.one * scaleOffset;
        
        // Gentle rotation
        transform.Rotate(Vector3.up, idleRotationSpeed * Time.deltaTime);
    }

    /// <summary>
    /// Triggers the win condition.
    /// </summary>
    void TriggerWin()
    {
        if (winTriggered) return;
        
        winTriggered = true;
        Debug.Log("🎉 VICTORY! Both Trewa and Bella found Chico! 🎉");
        
        // Notify game manager
        if (gameManager != null)
        {
            gameManager.OnChicoFound();
        }
        
        // Play celebration animation
        StartCoroutine(CelebrationAnimation());
    }

    /// <summary>
    /// Celebration animation when found.
    /// </summary>
    System.Collections.IEnumerator CelebrationAnimation()
    {
        float celebrationTime = 2f;
        float elapsed = 0f;
        
        while (elapsed < celebrationTime)
        {
            elapsed += Time.deltaTime;
            
            // Spin faster
            transform.Rotate(Vector3.up, 360f * Time.deltaTime);
            
            // Scale up
            float scale = 1f + (elapsed / celebrationTime) * 0.5f;
            transform.localScale = originalScale * scale;
            
            yield return null;
        }
    }

    /// <summary>
    /// Trigger enter detection.
    /// </summary>
    void OnTriggerEnter(Collider other)
    {
        DogController dog = other.GetComponent<DogController>();
        
        if (dog != null && !playersInRange.Contains(other.gameObject))
        {
            playersInRange.Add(other.gameObject);
            Debug.Log($"{other.gameObject.name} is approaching Chico!");
            
            if (dog is TrewaController)
            {
                trewaInRange = true;
            }
            else if (dog is BellaController)
            {
                bellaInRange = true;
            }
        }
    }

    /// <summary>
    /// Trigger exit detection.
    /// </summary>
    void OnTriggerExit(Collider other)
    {
        DogController dog = other.GetComponent<DogController>();
        
        if (dog != null && playersInRange.Contains(other.gameObject))
        {
            playersInRange.Remove(other.gameObject);
            Debug.Log($"{other.gameObject.name} moved away from Chico.");
            
            if (dog is TrewaController)
            {
                trewaInRange = false;
            }
            else if (dog is BellaController)
            {
                bellaInRange = false;
            }
        }
    }

    /// <summary>
    /// Draws detection radius in editor.
    /// </summary>
    void OnDrawGizmos()
    {
        // Draw detection radius
        Gizmos.color = winTriggered ? Color.green : Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
        
        // Draw indicator if players are near
        if (trewaInRange)
        {
            Gizmos.color = Color.cyan;
            if (trewa != null)
            {
                Gizmos.DrawLine(transform.position, trewa.GetPosition());
            }
        }
        
        if (bellaInRange)
        {
            Gizmos.color = Color.magenta;
            if (bella != null)
            {
                Gizmos.DrawLine(transform.position, bella.GetPosition());
            }
        }
        
        // Draw label
        #if UNITY_EDITOR
        UnityEditor.Handles.Label(transform.position + Vector3.up * 5f, "CHICO THE CAT");
        #endif
    }

    /// <summary>
    /// Draws detection radius in scene view.
    /// </summary>
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }

    /// <summary>
    /// Gets whether both players are in range.
    /// </summary>
    public bool AreBothPlayersInRange()
    {
        return trewaInRange && bellaInRange;
    }

    /// <summary>
    /// Gets whether win has been triggered.
    /// </summary>
    public bool IsWinTriggered()
    {
        return winTriggered;
    }
}
