using UnityEngine;

/// <summary>
/// Automatically sets up a simple scene with a dog, terrain, and Chico.
/// Attach this to any GameObject in the scene to auto-setup everything.
/// </summary>
public class SimpleSceneSetup : MonoBehaviour
{
    [Header("Auto Setup")]
    public bool autoSetupOnStart = true;
    
    [Header("Character Settings")]
    public Vector3 characterSpawnPosition = new Vector3(0, 1, 0);
    public Color characterColor = new Color(0.8f, 0.5f, 0.2f);
    
    [Header("Character Selection")]
    [Tooltip("Use Wolf prefab instead of creating a simple capsule")]
    public GameObject wolfPrefab;
    [Tooltip("Use Wolf as the main character")]
    public bool useWolf = false;
    
    [Header("Terrain Settings")]
    public Vector3 terrainPosition = Vector3.zero;
    public Vector3 terrainScale = new Vector3(10f, 1f, 10f);
    public Color terrainColor = new Color(0.3f, 0.7f, 0.3f);
    
    [Header("Chico Settings")]
    public Vector3 chicoSpawnPosition = new Vector3(20, 1, 20);
    public Color chicoColor = new Color(1f, 0.6f, 0.2f);
    
    void Start()
    {
        if (autoSetupOnStart)
        {
            SetupScene();
        }
    }
    
    /// <summary>
    /// Sets up the entire scene automatically.
    /// </summary>
    [ContextMenu("Setup Scene")]
    public void SetupScene()
    {
        Debug.Log("Setting up simple scene...");
        
        // Create character (dog or wolf)
        CreateCharacter();
        
        // Create terrain
        CreateTerrain();
        
        // Create Chico
        CreateChico();
        
        // Create game manager
        CreateGameManager();
        
        // Create enemy spawner
        CreateEnemySpawner();
        
        // Create pickup manager
        CreatePickupManager();
        
        // Setup lighting
        SetupLighting();
        
        Debug.Log("Scene setup complete! Press Play to start the game!");
    }
    
    /// <summary>
    /// Creates the character (dog or wolf).
    /// </summary>
    void CreateCharacter()
    {
        GameObject character;
        
        if (useWolf && wolfPrefab != null)
        {
            // Use wolf prefab
            character = Instantiate(wolfPrefab, characterSpawnPosition, Quaternion.identity);
            character.name = "Wolf";
            
            // Add CharacterController if not present
            CharacterController cc = character.GetComponent<CharacterController>();
            if (cc == null)
            {
                cc = character.AddComponent<CharacterController>();
                cc.radius = 0.5f;
                cc.height = 2f;
                cc.center = new Vector3(0f, 1f, 0f);
            }
            
            // Add PlayerController for survival system
            PlayerController playerController = character.GetComponent<PlayerController>();
            if (playerController == null)
            {
                playerController = character.AddComponent<PlayerController>();
            }
            
            // Set up projectile prefab
            GameObject projectilePrefab = CreateSimpleProjectilePrefab();
            playerController.projectilePrefab = projectilePrefab;
            
            // Create projectile spawn point
            GameObject spawnPoint = new GameObject("ProjectileSpawnPoint");
            spawnPoint.transform.SetParent(character.transform);
            spawnPoint.transform.localPosition = new Vector3(0, 1, 0.5f);
            playerController.projectileSpawnPoint = spawnPoint.transform;
            
            // Add tag for player
            character.tag = "Player";
            
            Debug.Log("Wolf created from prefab");
        }
        else
        {
            // Create simple dog GameObject
            character = new GameObject("Dog");
            character.transform.position = characterSpawnPosition;
            
            // Add visual (capsule)
            GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            visual.transform.SetParent(character.transform);
            visual.transform.localPosition = Vector3.up * 1f;
            visual.transform.localScale = new Vector3(0.8f, 1f, 0.8f);
            
            // Remove collider from visual
            Destroy(visual.GetComponent<Collider>());
            
            // Add material
            Material mat = new Material(Shader.Find("Standard"));
            mat.color = characterColor;
            visual.GetComponent<Renderer>().material = mat;
            
            // Add CharacterController
            CharacterController cc = character.AddComponent<CharacterController>();
            cc.radius = 0.5f;
            cc.height = 2f;
            cc.center = new Vector3(0f, 1f, 0f);
            
            // Add SimpleDogController
            character.AddComponent<SimpleDogController>();
            
            Debug.Log("Dog created");
        }
    }
    
    /// <summary>
    /// Creates the terrain.
    /// </summary>
    void CreateTerrain()
    {
        GameObject terrain = GameObject.CreatePrimitive(PrimitiveType.Plane);
        terrain.name = "Terrain";
        terrain.transform.position = terrainPosition;
        terrain.transform.localScale = terrainScale;
        
        // Add material
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = terrainColor;
        terrain.GetComponent<Renderer>().material = mat;
        
        Debug.Log("Terrain created");
    }
    
    /// <summary>
    /// Creates Chico the cat.
    /// </summary>
    void CreateChico()
    {
        GameObject chico = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        chico.name = "Chico";
        chico.transform.position = chicoSpawnPosition;
        chico.transform.localScale = new Vector3(2f, 1.5f, 3f);
        chico.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
        
        // Add material
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = chicoColor;
        chico.GetComponent<Renderer>().material = mat;
        
        // Add trigger collider
        SphereCollider trigger = chico.AddComponent<SphereCollider>();
        trigger.isTrigger = true;
        trigger.radius = 3f;
        
        // Add SimpleChicoFinder
        chico.AddComponent<SimpleChicoFinder>();
        
        Debug.Log("Chico created");
    }
    
    /// <summary>
    /// Creates the game manager.
    /// </summary>
    void CreateGameManager()
    {
        GameObject gameManager = new GameObject("GameManager");
        gameManager.AddComponent<GameManager>();
        
        Debug.Log("Game manager created");
    }
    
    /// <summary>
    /// Sets up basic lighting.
    /// </summary>
    void SetupLighting()
    {
        // Create directional light
        GameObject lightObj = new GameObject("Directional Light");
        Light light = lightObj.AddComponent<Light>();
        light.type = LightType.Directional;
        light.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        light.color = new Color(1f, 0.95f, 0.8f);
        light.intensity = 1f;
        
        // Set ambient lighting
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.6f, 0.7f, 0.8f);
        RenderSettings.ambientEquatorColor = new Color(0.4f, 0.4f, 0.4f);
        RenderSettings.ambientGroundColor = new Color(0.2f, 0.2f, 0.2f);
        
        Debug.Log("Lighting setup complete");
    }
    
    /// <summary>
    /// Creates the enemy spawner for the survival system.
    /// </summary>
    void CreateEnemySpawner()
    {
        GameObject spawnerObj = new GameObject("EnemySpawner");
        EnemySpawner spawner = spawnerObj.AddComponent<EnemySpawner>();
        
        // Create prefabs at runtime
        GameObject enemyPrefab = CreateSimpleEnemyPrefab();
        EnemyData enemyData = CreateDefaultEnemyData();
        GameObject bonePrefab = CreateSimpleBonePrefab();
        
        // Configure spawner settings
        spawner.wolfEnemyPrefab = enemyPrefab;
        spawner.wolfEnemyData = enemyData;
        spawner.initialEnemyCount = 3;
        spawner.maxEnemyCount = 20;
        spawner.spawnInterval = 8f;
        spawner.mapSize = 50f;
        spawner.spawnRadius = 25f;
        
        // Configure enemy prefab with bone pickup
        WolfEnemy enemyScript = enemyPrefab.GetComponent<WolfEnemy>();
        if (enemyScript != null)
        {
            enemyScript.bonePrefab = bonePrefab;
        }
        
        Debug.Log("Enemy Spawner created");
    }
    
    /// <summary>
    /// Creates a simple enemy prefab if none exists.
    /// </summary>
    GameObject CreateSimpleEnemyPrefab()
    {
        GameObject enemy = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        enemy.name = "SimpleEnemy";
        enemy.tag = "Enemy";
        
        // Add CharacterController
        CharacterController cc = enemy.AddComponent<CharacterController>();
        cc.radius = 0.5f;
        cc.height = 2f;
        cc.center = new Vector3(0, 1, 0);
        
        // Add WolfEnemy script
        WolfEnemy wolfEnemy = enemy.AddComponent<WolfEnemy>();
        
        // Set material color
        Renderer renderer = enemy.GetComponent<Renderer>();
        if (renderer != null)
        {
            Material mat = new Material(Shader.Find("Standard"));
            mat.color = Color.red;
            renderer.material = mat;
        }
        
        return enemy;
    }
    
    /// <summary>
    /// Creates default enemy data if none exists.
    /// </summary>
    EnemyData CreateDefaultEnemyData()
    {
        EnemyData data = ScriptableObject.CreateInstance<EnemyData>();
        data.enemyName = "Wolf Enemy";
        data.maxHealth = 20f;
        data.moveSpeed = 2f;
        data.damage = 10;
        data.boneDropChance = 100;
        data.boneDropAmount = 1;
        return data;
    }
    
    /// <summary>
    /// Creates a simple projectile prefab if none exists.
    /// </summary>
    GameObject CreateSimpleProjectilePrefab()
    {
        GameObject projectile = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        projectile.name = "SimpleProjectile";
        projectile.transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
        
        // Add Rigidbody
        Rigidbody rb = projectile.AddComponent<Rigidbody>();
        rb.useGravity = false;
        rb.isKinematic = false;
        
        // Add Projectile script
        projectile.AddComponent<Projectile>();
        
        // Set material color
        Renderer renderer = projectile.GetComponent<Renderer>();
        if (renderer != null)
        {
            Material mat = new Material(Shader.Find("Standard"));
            mat.color = Color.yellow;
            renderer.material = mat;
        }
        
        return projectile;
    }
    
    /// <summary>
    /// Creates a simple bone pickup prefab if none exists.
    /// </summary>
    GameObject CreateSimpleBonePrefab()
    {
        GameObject bone = GameObject.CreatePrimitive(PrimitiveType.Cube);
        bone.name = "SimpleBone";
        bone.transform.localScale = new Vector3(0.3f, 0.1f, 0.1f);
        
        // Add Rigidbody
        Rigidbody rb = bone.AddComponent<Rigidbody>();
        rb.useGravity = false;
        rb.isKinematic = true;
        
        // Add BonePickup script
        bone.AddComponent<BonePickup>();
        
        // Set material color
        Renderer renderer = bone.GetComponent<Renderer>();
        if (renderer != null)
        {
            Material mat = new Material(Shader.Find("Standard"));
            mat.color = Color.white;
            renderer.material = mat;
        }
        
        return bone;
    }
    
    /// <summary>
    /// Creates the pickup manager for bone collection.
    /// </summary>
    void CreatePickupManager()
    {
        GameObject pickupObj = new GameObject("PickupManager");
        PickupManager pickupManager = pickupObj.AddComponent<PickupManager>();
        
        // Configure pickup settings
        pickupManager.bonesPerLevel = 10;
        
        Debug.Log("Pickup Manager created");
    }
}

