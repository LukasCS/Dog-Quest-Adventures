using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Generates a procedural 3D terrain using Perlin noise for height variation.
/// Creates cliffs, hills, valleys, and scatters trees and rocks as detail props.
/// Uses a random seed for unique terrain generation each playthrough.
/// </summary>
public class TerrainGenerator : MonoBehaviour
{
    [Header("Terrain Settings")]
    [Tooltip("Size of the terrain in units (width and length)")]
    public int terrainSize = 1000;
    
    [Tooltip("Resolution of the heightmap (higher = more detail, but slower)")]
    public int heightmapResolution = 513;
    
    [Tooltip("Maximum height of the terrain")]
    public float maxHeight = 20f;
    
    [Tooltip("Use simple flat terrain like SimpleGame")]
    public bool useSimpleTerrain = true;
    
    [Header("Perlin Noise Settings")]
    [Tooltip("Scale of the Perlin noise (lower = larger features)")]
    public float noiseScale = 50f;
    
    [Tooltip("Number of octaves for noise layering")]
    public int octaves = 4;
    
    [Tooltip("Persistence for octave amplitude reduction")]
    [Range(0f, 1f)]
    public float persistence = 0.5f;
    
    [Tooltip("Lacunarity for octave frequency increase")]
    public float lacunarity = 2f;
    
    [Header("Detail Objects")]
    [Tooltip("Number of trees to place on terrain")]
    public int treeCount = 100;
    
    [Tooltip("Number of rocks to place on terrain")]
    public int rockCount = 50;
    
    [Header("Generation")]
    [Tooltip("Random seed for terrain generation (0 = random each time)")]
    public int seed = 0;
    
    [Tooltip("Generate terrain automatically on start")]
    public bool generateOnStart = true;
    
    private Terrain terrain;
    private TerrainData terrainData;
    private System.Random random;

    void Start()
    {
        if (generateOnStart)
        {
            GenerateTerrain();
        }
    }

    /// <summary>
    /// Main terrain generation function. Call this to regenerate terrain.
    /// </summary>
    public void GenerateTerrain()
    {
        // Initialize random seed
        if (seed == 0)
        {
            seed = Random.Range(1, 1000000);
        }
        random = new System.Random(seed);
        
        Debug.Log($"Generating terrain with seed: {seed}");
        
        // Create or get terrain component
        SetupTerrain();
        
        // Generate heightmap using Perlin noise
        GenerateHeightmap();
        
        // Add texture/splat map
        SetupTextures();
        
        // Place trees and rocks
        PlaceDetails();
        
        Debug.Log("Terrain generation complete!");
    }

    /// <summary>
    /// Sets up the terrain component and terrain data.
    /// </summary>
    void SetupTerrain()
    {
        terrain = GetComponent<Terrain>();
        
        if (terrain == null)
        {
            // Create terrain GameObject
            GameObject terrainObj = Terrain.CreateTerrainGameObject(new TerrainData());
            terrain = terrainObj.GetComponent<Terrain>();
            terrainObj.transform.SetParent(transform);
            terrainObj.transform.localPosition = Vector3.zero;
        }
        
        terrainData = terrain.terrainData;
        
        // Set terrain size
        terrainData.heightmapResolution = heightmapResolution;
        terrainData.size = new Vector3(terrainSize, maxHeight, terrainSize);
        
        // Center terrain at origin
        terrain.transform.position = new Vector3(-terrainSize / 2f, 0, -terrainSize / 2f);
    }

    /// <summary>
    /// Generates heightmap using layered Perlin noise for natural-looking terrain.
    /// </summary>
    void GenerateHeightmap()
    {
        float[,] heights = new float[heightmapResolution, heightmapResolution];
        
        if (useSimpleTerrain)
        {
            // Create simple flat terrain like SimpleGame
            for (int x = 0; x < heightmapResolution; x++)
            {
                for (int y = 0; y < heightmapResolution; y++)
                {
                    heights[x, y] = 0.1f; // Slightly raised flat terrain
                }
            }
            Debug.Log("Generated simple flat terrain");
        }
        else
        {
            // Random offset for Perlin noise sampling
            float offsetX = (float)random.NextDouble() * 10000f;
            float offsetY = (float)random.NextDouble() * 10000f;
            
            for (int y = 0; y < heightmapResolution; y++)
            {
                for (int x = 0; x < heightmapResolution; x++)
                {
                    float amplitude = 1f;
                    float frequency = 1f;
                    float noiseHeight = 0f;
                    
                    // Layer multiple octaves of Perlin noise
                    for (int i = 0; i < octaves; i++)
                    {
                        float sampleX = (x / (float)heightmapResolution * terrainSize / noiseScale * frequency) + offsetX;
                        float sampleY = (y / (float)heightmapResolution * terrainSize / noiseScale * frequency) + offsetY;
                        
                        float perlinValue = Mathf.PerlinNoise(sampleX, sampleY) * 2f - 1f; // Range: -1 to 1
                        noiseHeight += perlinValue * amplitude;
                        
                        amplitude *= persistence;
                        frequency *= lacunarity;
                    }
                    
                    // Normalize and apply
                    heights[y, x] = Mathf.Clamp01((noiseHeight + 1f) / 2f);
                }
            }
        }
        
        terrainData.SetHeights(0, 0, heights);
    }

    /// <summary>
    /// Sets up basic terrain textures/materials.
    /// </summary>
    void SetupTextures()
    {
        // Create a simple terrain layer if none exists
        TerrainLayer[] terrainLayers = terrainData.terrainLayers;
        
        if (terrainLayers.Length == 0)
        {
            TerrainLayer newLayer = new TerrainLayer();
            newLayer.diffuseTexture = null; // Will use default color
            newLayer.tileSize = new Vector2(15, 15);
            
            terrainData.terrainLayers = new TerrainLayer[] { newLayer };
        }
    }

    /// <summary>
    /// Places trees and rocks randomly across the terrain.
    /// </summary>
    void PlaceDetails()
    {
        // Clear existing trees
        terrainData.treeInstances = new TreeInstance[0];
        
        // Create tree prototypes if needed
        if (terrainData.treePrototypes.Length == 0)
        {
            CreateTreePrototypes();
        }
        
        // Place trees
        List<TreeInstance> trees = new List<TreeInstance>();
        
        for (int i = 0; i < treeCount; i++)
        {
            TreeInstance tree = new TreeInstance();
            
            // Random position on terrain (normalized 0-1)
            float x = (float)random.NextDouble();
            float z = (float)random.NextDouble();
            
            // Get height at this position
            float y = terrainData.GetInterpolatedHeight(x, z) / terrainData.size.y;
            
            // Only place trees on relatively flat areas (avoid steep cliffs)
            float steepness = terrainData.GetSteepness(x, z);
            if (steepness < 45f && y > 0.2f) // Not too steep, not in valleys
            {
                tree.position = new Vector3(x, y, z);
                tree.prototypeIndex = random.Next(0, terrainData.treePrototypes.Length);
                tree.widthScale = 0.8f + (float)random.NextDouble() * 0.4f; // 0.8 to 1.2
                tree.heightScale = 0.8f + (float)random.NextDouble() * 0.4f;
                tree.color = Color.white;
                tree.lightmapColor = Color.white;
                
                trees.Add(tree);
            }
        }
        
        terrainData.treeInstances = trees.ToArray();
        
        // Note: Rocks would typically be added as detail prototypes or separate GameObjects
        // For simplicity, we'll add them as additional tree instances with different prototypes
        PlaceRocks();
    }

    /// <summary>
    /// Creates simple tree prototypes using Unity primitives.
    /// In a full project, you'd use actual tree models.
    /// </summary>
    void CreateTreePrototypes()
    {
        List<TreePrototype> treePrototypes = new List<TreePrototype>();
        
        // Create simple tree prefabs (using capsules as placeholder)
        // In production, replace with actual tree models
        GameObject treePrefab1 = CreateSimpleTree(new Color(0.2f, 0.6f, 0.2f), 5f, 1f);
        GameObject treePrefab2 = CreateSimpleTree(new Color(0.15f, 0.5f, 0.15f), 6f, 0.8f);
        GameObject treePrefab3 = CreateSimpleTree(new Color(0.25f, 0.65f, 0.25f), 4f, 1.2f);
        
        TreePrototype proto1 = new TreePrototype { prefab = treePrefab1 };
        TreePrototype proto2 = new TreePrototype { prefab = treePrefab2 };
        TreePrototype proto3 = new TreePrototype { prefab = treePrefab3 };
        
        treePrototypes.Add(proto1);
        treePrototypes.Add(proto2);
        treePrototypes.Add(proto3);
        
        terrainData.treePrototypes = treePrototypes.ToArray();
        terrainData.RefreshPrototypes();
    }

    /// <summary>
    /// Creates a simple tree using Unity primitives (placeholder).
    /// </summary>
    GameObject CreateSimpleTree(Color color, float height, float width)
    {
        GameObject tree = new GameObject("TreePrefab");
        
        // Trunk
        GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        trunk.transform.SetParent(tree.transform);
        trunk.transform.localPosition = new Vector3(0, height * 0.3f, 0);
        trunk.transform.localScale = new Vector3(width * 0.3f, height * 0.3f, width * 0.3f);
        
        Material trunkMat = new Material(Shader.Find("Standard"));
        trunkMat.color = new Color(0.4f, 0.3f, 0.2f);
        trunk.GetComponent<Renderer>().material = trunkMat;
        
        // Foliage
        GameObject foliage = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        foliage.transform.SetParent(tree.transform);
        foliage.transform.localPosition = new Vector3(0, height * 0.7f, 0);
        foliage.transform.localScale = new Vector3(width * 2f, height * 0.5f, width * 2f);
        
        Material foliageMat = new Material(Shader.Find("Standard"));
        foliageMat.color = color;
        foliage.GetComponent<Renderer>().material = foliageMat;
        
        return tree;
    }

    /// <summary>
    /// Places rocks as additional detail objects.
    /// </summary>
    void PlaceRocks()
    {
        // Create rock prototypes
        GameObject rockPrefab1 = CreateSimpleRock(new Color(0.5f, 0.5f, 0.5f), 2f);
        GameObject rockPrefab2 = CreateSimpleRock(new Color(0.4f, 0.4f, 0.4f), 1.5f);
        
        // Add to tree prototypes (rocks as "trees" for simplicity)
        List<TreePrototype> currentPrototypes = new List<TreePrototype>(terrainData.treePrototypes);
        currentPrototypes.Add(new TreePrototype { prefab = rockPrefab1 });
        currentPrototypes.Add(new TreePrototype { prefab = rockPrefab2 });
        
        terrainData.treePrototypes = currentPrototypes.ToArray();
        terrainData.RefreshPrototypes();
        
        // Place rocks
        List<TreeInstance> currentTrees = new List<TreeInstance>(terrainData.treeInstances);
        int rockProtoStartIndex = currentPrototypes.Count - 2;
        
        for (int i = 0; i < rockCount; i++)
        {
            TreeInstance rock = new TreeInstance();
            
            float x = (float)random.NextDouble();
            float z = (float)random.NextDouble();
            float y = terrainData.GetInterpolatedHeight(x, z) / terrainData.size.y;
            
            rock.position = new Vector3(x, y, z);
            rock.prototypeIndex = rockProtoStartIndex + random.Next(0, 2);
            rock.widthScale = 0.5f + (float)random.NextDouble() * 1.5f;
            rock.heightScale = 0.5f + (float)random.NextDouble() * 1.5f;
            rock.color = Color.white;
            rock.lightmapColor = Color.white;
            
            currentTrees.Add(rock);
        }
        
        terrainData.treeInstances = currentTrees.ToArray();
    }

    /// <summary>
    /// Creates a simple rock using Unity primitives (placeholder).
    /// </summary>
    GameObject CreateSimpleRock(Color color, float size)
    {
        GameObject rock = GameObject.CreatePrimitive(PrimitiveType.Cube);
        rock.name = "RockPrefab";
        rock.transform.localScale = new Vector3(size, size * 0.7f, size);
        rock.transform.rotation = Quaternion.Euler(
            (float)random.NextDouble() * 30f,
            (float)random.NextDouble() * 360f,
            (float)random.NextDouble() * 30f
        );
        
        Material rockMat = new Material(Shader.Find("Standard"));
        rockMat.color = color;
        rock.GetComponent<Renderer>().material = rockMat;
        
        return rock;
    }

    /// <summary>
    /// Gets a random valid spawn position on the terrain.
    /// </summary>
    public Vector3 GetRandomSpawnPosition()
    {
        if (terrainData == null) return Vector3.zero;
        
        float x = (float)random.NextDouble();
        float z = (float)random.NextDouble();
        float height = terrainData.GetInterpolatedHeight(x, z);
        
        Vector3 worldPos = new Vector3(
            terrain.transform.position.x + x * terrainData.size.x,
            terrain.transform.position.y + height + 2f, // Spawn slightly above ground
            terrain.transform.position.z + z * terrainData.size.z
        );
        
        return worldPos;
    }

    /// <summary>
    /// Gets a random position on relatively flat terrain (good for spawning characters).
    /// </summary>
    public Vector3 GetRandomFlatSpawnPosition(int maxAttempts = 50)
    {
        if (terrainData == null) return Vector3.zero;
        
        for (int attempt = 0; attempt < maxAttempts; attempt++)
        {
            float x = (float)random.NextDouble();
            float z = (float)random.NextDouble();
            float steepness = terrainData.GetSteepness(x, z);
            
            if (steepness < 30f) // Relatively flat
            {
                float height = terrainData.GetInterpolatedHeight(x, z);
                
                Vector3 worldPos = new Vector3(
                    terrain.transform.position.x + x * terrainData.size.x,
                    terrain.transform.position.y + height + 2f,
                    terrain.transform.position.z + z * terrainData.size.z
                );
                
                return worldPos;
            }
        }
        
        // Fallback to any random position
        return GetRandomSpawnPosition();
    }
}
