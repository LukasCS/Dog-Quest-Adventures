using UnityEngine;
using System.Collections;

/// <summary>
/// Spawns enemies at map edges and manages enemy population.
/// Increases spawn rate over time for escalating difficulty.
/// </summary>
public class EnemySpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public GameObject wolfEnemyPrefab;
    public EnemyData wolfEnemyData;
    public int initialEnemyCount = 5;
    public int maxEnemyCount = 50;
    public float spawnInterval = 10f; // Spawn +1 enemy every 10 seconds
    public float spawnRadius = 50f; // Distance from player to spawn
    
    [Header("Map Bounds")]
    public float mapSize = 100f; // Assumes square map centered at origin
    public float spawnOffset = 10f; // Extra distance beyond map bounds
    
    [Header("References")]
    public Transform player;
    
    // Private variables
    private int currentEnemyCount = 0;
    private float lastSpawnTime;
    private int spawnWave = 0;
    
    // Events
    public System.Action<WolfEnemy> OnEnemySpawned;
    public System.Action<WolfEnemy> OnEnemyDied;
    
    void Start()
    {
        // Find player if not assigned
        if (player == null)
        {
            PlayerController playerController = FindObjectOfType<PlayerController>();
            if (playerController != null)
            {
                player = playerController.transform;
            }
        }
        
        // Spawn initial enemies
        StartCoroutine(SpawnInitialEnemies());
        
        // Start spawn coroutine
        StartCoroutine(ContinuousSpawning());
        
        Debug.Log("Enemy Spawner initialized!");
    }
    
    /// <summary>
    /// Spawns initial enemies around the map.
    /// </summary>
    IEnumerator SpawnInitialEnemies()
    {
        for (int i = 0; i < initialEnemyCount; i++)
        {
            SpawnEnemy();
            yield return new WaitForSeconds(0.5f); // Stagger spawns
        }
        
        Debug.Log($"Spawned {initialEnemyCount} initial enemies");
    }
    
    /// <summary>
    /// Continuously spawns enemies based on timer.
    /// </summary>
    IEnumerator ContinuousSpawning()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);
            
            if (currentEnemyCount < maxEnemyCount)
            {
                SpawnEnemy();
                spawnWave++;
                
                Debug.Log($"Spawn wave {spawnWave}: {currentEnemyCount}/{maxEnemyCount} enemies");
            }
        }
    }
    
    /// <summary>
    /// Spawns a single enemy at a random edge position.
    /// </summary>
    void SpawnEnemy()
    {
        if (wolfEnemyPrefab == null || player == null) return;
        
        Vector3 spawnPosition = GetRandomSpawnPosition();
        
        // Spawn enemy
        GameObject enemyObj = Instantiate(wolfEnemyPrefab, spawnPosition, Quaternion.identity);
        WolfEnemy enemy = enemyObj.GetComponent<WolfEnemy>();
        
        if (enemy != null)
        {
            // Set enemy data
            enemy.enemyData = wolfEnemyData;
            enemy.player = player;
            
            // Subscribe to death event
            enemy.OnEnemyDeath += OnEnemyDeath;
            
            currentEnemyCount++;
            
            // Trigger spawn event
            OnEnemySpawned?.Invoke(enemy);
            
            Debug.Log($"Spawned wolf enemy at {spawnPosition}");
        }
    }
    
    /// <summary>
    /// Gets a random spawn position at map edges.
    /// </summary>
    Vector3 GetRandomSpawnPosition()
    {
        Vector3 playerPos = player.position;
        Vector3 spawnPos;
        
        // Choose random edge (0=North, 1=East, 2=South, 3=West)
        int edge = Random.Range(0, 4);
        float halfMapSize = mapSize * 0.5f;
        float spawnDistance = halfMapSize + spawnOffset;
        
        switch (edge)
        {
            case 0: // North
                spawnPos = new Vector3(
                    Random.Range(-halfMapSize, halfMapSize),
                    0f,
                    playerPos.z + spawnDistance
                );
                break;
            case 1: // East
                spawnPos = new Vector3(
                    playerPos.x + spawnDistance,
                    0f,
                    Random.Range(-halfMapSize, halfMapSize)
                );
                break;
            case 2: // South
                spawnPos = new Vector3(
                    Random.Range(-halfMapSize, halfMapSize),
                    0f,
                    playerPos.z - spawnDistance
                );
                break;
            case 3: // West
                spawnPos = new Vector3(
                    playerPos.x - spawnDistance,
                    0f,
                    Random.Range(-halfMapSize, halfMapSize)
                );
                break;
            default:
                spawnPos = Vector3.zero;
                break;
        }
        
        // Ensure spawn position is outside map bounds
        spawnPos.x = Mathf.Clamp(spawnPos.x, -halfMapSize - spawnOffset, halfMapSize + spawnOffset);
        spawnPos.z = Mathf.Clamp(spawnPos.z, -halfMapSize - spawnOffset, halfMapSize + spawnOffset);
        
        return spawnPos;
    }
    
    /// <summary>
    /// Handles enemy death.
    /// </summary>
    void OnEnemyDeath(WolfEnemy enemy)
    {
        if (enemy != null)
        {
            currentEnemyCount--;
            currentEnemyCount = Mathf.Max(0, currentEnemyCount);
            
            // Unsubscribe from events
            enemy.OnEnemyDeath -= OnEnemyDeath;
            
            // Trigger death event
            OnEnemyDied?.Invoke(enemy);
            
            Debug.Log($"Enemy died! Remaining: {currentEnemyCount}");
        }
    }
    
    /// <summary>
    /// Gets current enemy count.
    /// </summary>
    public int GetCurrentEnemyCount()
    {
        return currentEnemyCount;
    }
    
    /// <summary>
    /// Gets current spawn wave.
    /// </summary>
    public int GetSpawnWave()
    {
        return spawnWave;
    }
    
    /// <summary>
    /// Forces spawn of additional enemies (for testing).
    /// </summary>
    [ContextMenu("Spawn Enemy")]
    public void ForceSpawnEnemy()
    {
        if (currentEnemyCount < maxEnemyCount)
        {
            SpawnEnemy();
        }
    }
    
    // Debug visualization
    void OnDrawGizmos()
    {
        // Draw map bounds
        Gizmos.color = Color.blue;
        float halfMapSize = mapSize * 0.5f;
        Vector3 center = Vector3.zero;
        Vector3 size = new Vector3(mapSize, 0.1f, mapSize);
        Gizmos.DrawWireCube(center, size);
        
        // Draw spawn radius
        if (player != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(player.position, spawnRadius);
        }
        
        // Draw spawn offset
        Gizmos.color = Color.yellow;
        Vector3 offsetSize = new Vector3(mapSize + spawnOffset * 2, 0.1f, mapSize + spawnOffset * 2);
        Gizmos.DrawWireCube(center, offsetSize);
    }
}
