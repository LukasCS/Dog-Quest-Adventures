using UnityEngine;

/// <summary>
/// Controller for Trewa, the speedy and agile border collie.
/// Trewa has higher movement speed and jump height but lower health.
/// Player 1 character (top screen in split-screen).
/// </summary>
public class TrewaController : DogController
{
    protected override void Awake()
    {
        base.Awake();
        
        // Trewa's stats - speedy and agile
        moveSpeed = 8f;
        jumpHeight = 3f;
        maxHealth = 100f;
        currentHealth = maxHealth;
        
        // Player 1 input configuration
        horizontalAxis = "Horizontal"; // A/D or Left/Right arrows
        verticalAxis = "Vertical";     // W/S or Up/Down arrows
        jumpButton = "Jump";           // Space
        cameraHorizontalAxis = "Mouse X";
        cameraVerticalAxis = "Mouse Y";
        
        gameObject.name = "Trewa";
    }

    protected override void Start()
    {
        base.Start();
        Debug.Log("Trewa (Border Collie) initialized - Speed: " + moveSpeed + ", Jump: " + jumpHeight);
    }

    protected override void Die()
    {
        base.Die();
        Debug.Log("Trewa has been defeated! The adventure ends...");
        // Could trigger game over or respawn logic here
    }

    // Optional: Add Trewa-specific abilities here in the future
    // For example: Sprint ability, dash, etc.
}
