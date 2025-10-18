using UnityEngine;

/// <summary>
/// Simple Chico finder that detects when the dog gets close.
/// </summary>
public class SimpleChicoFinder : MonoBehaviour
{
    [Header("Settings")]
    public float detectionRadius = 3f;
    public bool enableIdleAnimation = true;
    public float idleAnimationSpeed = 1f;
    public float idleScaleAmount = 0.1f;
    public float idleRotationSpeed = 20f;
    
    [Header("References")]
    public GameManager gameManager;
    
    // State
    private bool found = false;
    private float idleAnimationTime = 0f;
    private Vector3 originalScale;
    
    void Start()
    {
        // Store original scale
        originalScale = transform.localScale;
        
        // Find game manager if not assigned
        if (gameManager == null)
        {
            gameManager = FindObjectOfType<GameManager>();
        }
        
        Debug.Log("Chico is hiding somewhere on the terrain!");
    }
    
    void Update()
    {
        if (found) return;
        
        // Idle animation
        if (enableIdleAnimation)
        {
            AnimateIdle();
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
    /// Called when the dog enters the trigger.
    /// </summary>
    void OnTriggerEnter(Collider other)
    {
        if (found) return;
        
        // Check if it's the dog
        if (other.GetComponent<SimpleDogController>() != null)
        {
            found = true;
            Debug.Log("🎉 Chico found you! You win! 🎉");
            
            // Notify game manager
            if (gameManager != null)
            {
                gameManager.OnChicoFound();
            }
            
            // Celebration animation
            StartCoroutine(CelebrationAnimation());
        }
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
    /// Draws detection radius in editor.
    /// </summary>
    void OnDrawGizmos()
    {
        Gizmos.color = found ? Color.green : Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
        
        // Draw label
        #if UNITY_EDITOR
        UnityEditor.Handles.Label(transform.position + Vector3.up * 5f, "CHICO THE CAT");
        #endif
    }
}

