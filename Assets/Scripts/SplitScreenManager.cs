using UnityEngine;

/// <summary>
/// Manages the split-screen camera setup for two players.
/// Creates horizontal split (Goldeneye 007 style) with top viewport for Trewa
/// and bottom viewport for Bella. Each camera independently follows its assigned dog.
/// </summary>
public class SplitScreenManager : MonoBehaviour
{
    [Header("Player References")]
    [Tooltip("Reference to Trewa (Player 1)")]
    public DogController trewa;
    
    [Tooltip("Reference to Bella (Player 2)")]
    public DogController bella;
    
    [Header("Camera Settings")]
    [Tooltip("Field of view for both cameras")]
    public float fieldOfView = 60f;
    
    [Tooltip("Far clip plane for both cameras")]
    public float farClipPlane = 1000f;
    
    [Tooltip("Enable split-screen divider line")]
    public bool showDivider = true;
    
    [Tooltip("Color of the divider line")]
    public Color dividerColor = Color.black;
    
    [Tooltip("Thickness of divider line in pixels")]
    public float dividerThickness = 2f;
    
    // Camera objects
    private Camera trewaCamera;
    private Camera bellaCamera;
    private GameObject trewaCameraObj;
    private GameObject bellaCameraObj;

    void Start()
    {
        // Ensure we're using the correct display
        SetupDisplay();
        
        // Wait for players to be spawned before setting up cameras
        StartCoroutine(WaitForPlayersAndSetup());
    }

    /// <summary>
    /// Waits for players to be spawned, then sets up split-screen.
    /// </summary>
    System.Collections.IEnumerator WaitForPlayersAndSetup()
    {
        Debug.Log("SplitScreenManager: Waiting for players to be spawned...");
        
        // Wait up to 10 seconds for players to be spawned
        float timeout = 10f;
        float elapsed = 0f;
        
        while (elapsed < timeout)
        {
            // Check if players exist
            if (trewa == null)
            {
                trewa = FindObjectOfType<TrewaController>();
            }
            
            if (bella == null)
            {
                bella = FindObjectOfType<BellaController>();
            }
            
            // If both players found, break
            if (trewa != null && bella != null)
            {
                Debug.Log("SplitScreenManager: Players found! Setting up cameras...");
                break;
            }
            
            elapsed += 0.1f;
            yield return new WaitForSeconds(0.1f);
        }
        
        if (trewa == null || bella == null)
        {
            Debug.LogError("SplitScreenManager: Timeout waiting for players! Trewa: " + (trewa != null) + ", Bella: " + (bella != null));
        }
        else
        {
            SetupSplitScreen();
        }
    }

    /// <summary>
    /// Sets up display configuration to avoid display errors.
    /// </summary>
    void SetupDisplay()
    {
        // Check available displays
        int displayCount = Display.displays.Length;
        Debug.Log($"Available displays: {displayCount}");
        
        // Ensure we're using display 0 (main display)
        if (displayCount > 0)
        {
            Display.displays[0].Activate();
            Debug.Log("Using main display (Display 0)");
        }
        else
        {
            Debug.LogWarning("No displays detected! This may cause issues.");
        }
    }

    /// <summary>
    /// Sets up the split-screen camera system.
    /// </summary>
    void SetupSplitScreen()
    {
        // Find player references if not assigned
        if (trewa == null)
        {
            trewa = FindObjectOfType<TrewaController>();
        }
        
        if (bella == null)
        {
            bella = FindObjectOfType<BellaController>();
        }
        
        if (trewa == null || bella == null)
        {
            Debug.LogError("SplitScreenManager: Could not find Trewa or Bella! Make sure both are in the scene.");
            
            // Create a fallback single camera to prevent "no cameras rendering" error
            CreateFallbackCamera();
            return;
        }
        
        // Create Trewa's camera (top half)
        trewaCameraObj = new GameObject("TrewaCamera");
        trewaCamera = trewaCameraObj.AddComponent<Camera>();
        trewaCamera.fieldOfView = fieldOfView;
        trewaCamera.farClipPlane = farClipPlane;
        trewaCamera.targetDisplay = 0; // Use main display
        trewaCamera.depth = 0;
        
        // Set viewport to top half of screen
        trewaCamera.rect = new Rect(0f, 0.5f, 1f, 0.5f);
        
        // Assign camera to Trewa
        trewa.SetCamera(trewaCamera);
        
        // Create Bella's camera (bottom half)
        bellaCameraObj = new GameObject("BellaCamera");
        bellaCamera = bellaCameraObj.AddComponent<Camera>();
        bellaCamera.fieldOfView = fieldOfView;
        bellaCamera.farClipPlane = farClipPlane;
        bellaCamera.targetDisplay = 0; // Use main display
        bellaCamera.depth = 1;
        
        // Set viewport to bottom half of screen
        bellaCamera.rect = new Rect(0f, 0f, 1f, 0.5f);
        
        // Assign camera to Bella
        bella.SetCamera(bellaCamera);
        
        // Disable any existing main camera
        Camera mainCam = Camera.main;
        if (mainCam != null && mainCam != trewaCamera && mainCam != bellaCamera)
        {
            mainCam.enabled = false;
        }
        
        Debug.Log("Split-screen setup complete! Trewa (top), Bella (bottom)");
        
        // Add a small delay to ensure cameras are properly initialized
        StartCoroutine(VerifyCameraSetup());
    }

    /// <summary>
    /// Verifies camera setup after a short delay to ensure everything is working.
    /// </summary>
    System.Collections.IEnumerator VerifyCameraSetup()
    {
        yield return new WaitForSeconds(0.1f);
        
        if (trewaCamera != null && bellaCamera != null)
        {
            Debug.Log("Camera setup verified successfully!");
        }
        else
        {
            Debug.LogError("Camera setup verification failed! Some cameras may not be working properly.");
        }
    }

    /// <summary>
    /// Draws the divider line between the two viewports.
    /// </summary>
    void OnGUI()
    {
        if (!showDivider) return;
        
        // Calculate divider position (middle of screen)
        float dividerY = Screen.height / 2f - dividerThickness / 2f;
        
        // Draw divider
        GUI.color = dividerColor;
        GUI.DrawTexture(new Rect(0, dividerY, Screen.width, dividerThickness), Texture2D.whiteTexture);
        GUI.color = Color.white;
    }

    /// <summary>
    /// Gets Trewa's camera.
    /// </summary>
    public Camera GetTrewaCamera()
    {
        return trewaCamera;
    }

    /// <summary>
    /// Gets Bella's camera.
    /// </summary>
    public Camera GetBellaCamera()
    {
        return bellaCamera;
    }

    /// <summary>
    /// Toggles split-screen mode on/off.
    /// </summary>
    public void ToggleSplitScreen(bool enabled)
    {
        if (enabled)
        {
            trewaCamera.rect = new Rect(0f, 0.5f, 1f, 0.5f);
            bellaCamera.rect = new Rect(0f, 0f, 1f, 0.5f);
        }
        else
        {
            // Full screen for both (they'll overlap, but useful for debugging)
            trewaCamera.rect = new Rect(0f, 0f, 1f, 1f);
            bellaCamera.rect = new Rect(0f, 0f, 1f, 1f);
        }
    }

    /// <summary>
    /// Changes split orientation (horizontal vs vertical).
    /// </summary>
    public void SetSplitOrientation(bool horizontal)
    {
        if (trewaCamera == null || bellaCamera == null) return;
        
        if (horizontal)
        {
            // Horizontal split (top/bottom)
            trewaCamera.rect = new Rect(0f, 0.5f, 1f, 0.5f);
            bellaCamera.rect = new Rect(0f, 0f, 1f, 0.5f);
        }
        else
        {
            // Vertical split (left/right)
            trewaCamera.rect = new Rect(0f, 0f, 0.5f, 1f);
            bellaCamera.rect = new Rect(0.5f, 0f, 0.5f, 1f);
        }
    }

    /// <summary>
    /// Forces both cameras to use the main display (Display 0).
    /// Call this if you're getting display errors.
    /// </summary>
    public void ForceMainDisplay()
    {
        if (trewaCamera != null)
        {
            trewaCamera.targetDisplay = 0;
        }
        if (bellaCamera != null)
        {
            bellaCamera.targetDisplay = 0;
        }
        Debug.Log("Forced both cameras to use main display (Display 0)");
    }

    /// <summary>
    /// Manually trigger camera setup (useful for debugging or if auto-setup fails).
    /// </summary>
    [ContextMenu("Setup Cameras Now")]
    public void ManualSetupCameras()
    {
        Debug.Log("SplitScreenManager: Manual camera setup triggered");
        SetupSplitScreen();
    }

    /// <summary>
    /// Creates a fallback single camera to prevent "no cameras rendering" error.
    /// </summary>
    void CreateFallbackCamera()
    {
        Debug.LogWarning("SplitScreenManager: Creating fallback camera to prevent rendering issues");
        
        // Create a simple camera
        GameObject fallbackCameraObj = new GameObject("FallbackCamera");
        Camera fallbackCamera = fallbackCameraObj.AddComponent<Camera>();
        fallbackCamera.fieldOfView = fieldOfView;
        fallbackCamera.farClipPlane = farClipPlane;
        fallbackCamera.targetDisplay = 0;
        fallbackCamera.depth = 0;
        fallbackCamera.rect = new Rect(0f, 0f, 1f, 1f); // Full screen
        
        // Position camera above the origin
        fallbackCameraObj.transform.position = new Vector3(0f, 10f, -10f);
        fallbackCameraObj.transform.LookAt(Vector3.zero);
        
        Debug.Log("Fallback camera created at origin");
    }

    // Debug visualization
    void OnDrawGizmos()
    {
        if (trewa != null && bella != null)
        {
            // Draw line between players
            Gizmos.color = Color.magenta;
            Gizmos.DrawLine(trewa.transform.position, bella.transform.position);
            
            // Draw labels
            #if UNITY_EDITOR
            UnityEditor.Handles.Label(trewa.transform.position + Vector3.up * 3f, "TREWA (P1)");
            UnityEditor.Handles.Label(bella.transform.position + Vector3.up * 3f, "BELLA (P2)");
            #endif
        }
    }
}
