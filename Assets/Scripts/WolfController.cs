using UnityEngine;

/// <summary>
/// Controller for the Wolf, the fierce and powerful protagonist.
/// The wolf has balanced stats with high health and moderate speed.
/// Player 1 character (top screen in split-screen).
/// </summary>
public class WolfController : DogController
{
    protected override void Awake()
    {
        base.Awake();
        
        // Wolf's stats - balanced and powerful
        moveSpeed = 7f;        // Slightly slower than Trewa but faster than Bella
        jumpHeight = 2.5f;     // Good jumping ability
        maxHealth = 120f;      // High health - wolves are tough
        currentHealth = maxHealth;
        
        // Player 1 input configuration
        horizontalAxis = "Horizontal"; // A/D or Left/Right arrows
        verticalAxis = "Vertical";     // W/S or Up/Down arrows
        jumpButton = "Jump";           // Space
        cameraHorizontalAxis = "Mouse X";
        cameraVerticalAxis = "Mouse Y";
        
        gameObject.name = "Wolf";
    }

    protected override void Start()
    {
        base.Start();
        Debug.Log("Wolf initialized - Speed: " + moveSpeed + ", Jump: " + jumpHeight + ", Health: " + maxHealth);
    }

    protected override void Die()
    {
        base.Die();
        Debug.Log("The mighty wolf has fallen! The adventure ends...");
        // Could trigger game over or respawn logic here
    }

    // Optional: Add wolf-specific abilities here in the future
    // For example: Howl ability, pack hunting, etc.
}
