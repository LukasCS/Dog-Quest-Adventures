using UnityEngine;

/// <summary>
/// Projectile that moves towards target and deals damage on hit.
/// Automatically destroys after hitting enemy or after lifetime.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class Projectile : MonoBehaviour
{
    [Header("Projectile Settings")]
    public float speed = 5f;
    public float lifetime = 5f;
    public int damage = 10;
    public LayerMask enemyLayer = -1;
    
    [Header("Visual")]
    public GameObject hitEffect;
    
    // Private variables
    private Vector3 direction;
    private float spawnTime;
    private bool hasHit = false;
    
    void Start()
    {
        spawnTime = Time.time;
        
        // Set up rigidbody
        Rigidbody rb = GetComponent<Rigidbody>();
        rb.isKinematic = false;
        rb.useGravity = false;
        
        // Add collider if none exists
        if (GetComponent<Collider>() == null)
        {
            SphereCollider collider = gameObject.AddComponent<SphereCollider>();
            collider.isTrigger = true;
            collider.radius = 0.2f;
        }
    }
    
    void Update()
    {
        // Check lifetime
        if (Time.time - spawnTime >= lifetime)
        {
            DestroyProjectile();
            return;
        }
        
        // Move projectile
        if (!hasHit)
        {
            transform.Translate(direction * speed * Time.deltaTime, Space.World);
        }
    }
    
    /// <summary>
    /// Initializes the projectile with direction and damage.
    /// </summary>
    public void Initialize(Vector3 dir, int dmg)
    {
        direction = dir.normalized;
        damage = dmg;
        
        // Rotate to face direction
        if (direction != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }
    }
    
    void OnTriggerEnter(Collider other)
    {
        if (hasHit) return;
        
        // Check if it's an enemy
        WolfEnemy enemy = other.GetComponent<WolfEnemy>();
        if (enemy != null && !enemy.IsDead())
        {
            // Hit enemy
            enemy.TakeDamage(damage);
            hasHit = true;
            
            // Create hit effect
            if (hitEffect != null)
            {
                Instantiate(hitEffect, transform.position, Quaternion.identity);
            }
            
            Debug.Log($"Projectile hit enemy for {damage} damage!");
            DestroyProjectile();
        }
        // Don't hit player
        else if (other.GetComponent<PlayerController>() != null)
        {
            // Ignore player collision
            return;
        }
        // Hit environment
        else
        {
            hasHit = true;
            DestroyProjectile();
        }
    }
    
    /// <summary>
    /// Destroys the projectile.
    /// </summary>
    void DestroyProjectile()
    {
        // Create hit effect
        if (hitEffect != null)
        {
            Instantiate(hitEffect, transform.position, Quaternion.identity);
        }
        
        Destroy(gameObject);
    }
    
    // Debug visualization
    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, 0.2f);
        
        if (direction != Vector3.zero)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawRay(transform.position, direction * 2f);
        }
    }
}
