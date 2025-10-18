using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

/// <summary>
/// Enhanced game manager for Vampire Survivors-style survival game.
/// Handles game state, UI, win/lose conditions, and scene management.
/// </summary>
public class GameManager : MonoBehaviour
{
    [Header("Game Settings")]
    public float gameDuration = 300f; // 5 minutes
    public bool enableFog = true;
    public Color fogColor = new Color(0.5f, 0.6f, 0.7f);
    public float fogDensity = 0.005f;
    
    [Header("UI References")]
    public Slider healthBar;
    public Text healthText;
    public Text timerText;
    public Text gameOverText;
    public GameObject gameOverPanel;
    
    [Header("References")]
    public PlayerController player;
    public EnemySpawner enemySpawner;
    public PickupManager pickupManager;
    
    // Game state
    private bool gameWon = false;
    private bool gameLost = false;
    private bool gameStarted = false;
    private float gameTime = 0f;
    private float survivalTime = 0f;
    
    // Singleton
    public static GameManager Instance { get; private set; }
    
    // Events
    public System.Action OnGameStart;
    public System.Action OnGameWin;
    public System.Action OnGameLose;
    
    void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void Start()
    {
        InitializeGame();
    }
    
    void Update()
    {
        if (!gameStarted || gameWon || gameLost) return;
        
        // Update game time
        gameTime += Time.deltaTime;
        survivalTime += Time.deltaTime;
        
        // Update UI
        UpdateUI();
        
        // Check win condition
        CheckWinCondition();
        
        // Handle input
        HandleInput();
    }
    
    /// <summary>
    /// Initializes the game systems.
    /// </summary>
    void InitializeGame()
    {
        Debug.Log("=== Vampire Survivors-Style Survival Game ===");
        Debug.Log("Initializing game...");
        
        // Setup atmosphere
        SetupAtmosphere();
        
        // Find references
        FindReferences();
        
        // Setup UI
        SetupUI();
        
        // Start game
        StartGame();
        
        Debug.Log("Game initialization complete!");
    }
    
    /// <summary>
    /// Sets up atmospheric effects.
    /// </summary>
    void SetupAtmosphere()
    {
        // Enable fog
        RenderSettings.fog = enableFog;
        RenderSettings.fogColor = fogColor;
        RenderSettings.fogDensity = fogDensity;
        RenderSettings.fogMode = FogMode.Exponential;
        
        // Setup lighting
        Light directionalLight = FindObjectOfType<Light>();
        if (directionalLight == null)
        {
            GameObject lightObj = new GameObject("Directional Light");
            directionalLight = lightObj.AddComponent<Light>();
            directionalLight.type = LightType.Directional;
            directionalLight.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        }
        
        directionalLight.color = new Color(1f, 0.95f, 0.8f);
        directionalLight.intensity = 1f;
        
        // Set ambient lighting
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.6f, 0.7f, 0.8f);
        RenderSettings.ambientEquatorColor = new Color(0.4f, 0.4f, 0.4f);
        RenderSettings.ambientGroundColor = new Color(0.2f, 0.2f, 0.2f);
    }
    
    /// <summary>
    /// Finds and assigns references.
    /// </summary>
    void FindReferences()
    {
        // Find player
        if (player == null)
        {
            player = FindObjectOfType<PlayerController>();
        }
        
        // Find enemy spawner
        if (enemySpawner == null)
        {
            enemySpawner = FindObjectOfType<EnemySpawner>();
        }
        
        // Find pickup manager
        if (pickupManager == null)
        {
            pickupManager = FindObjectOfType<PickupManager>();
        }
    }
    
    /// <summary>
    /// Sets up UI components.
    /// </summary>
    void SetupUI()
    {
        // Create UI if not assigned
        if (healthBar == null || timerText == null)
        {
            CreateUI();
        }
        
        // Setup player health UI
        if (player != null)
        {
            player.healthBar = healthBar;
            player.healthText = healthText;
        }
    }
    
    /// <summary>
    /// Creates UI elements if they don't exist.
    /// </summary>
    void CreateUI()
    {
        // Find or create canvas
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObj = new GameObject("Canvas");
            canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<CanvasScaler>();
            canvasObj.AddComponent<GraphicRaycaster>();
        }
        
        // Create health bar
        if (healthBar == null)
        {
            GameObject healthBarObj = new GameObject("HealthBar");
            healthBarObj.transform.SetParent(canvas.transform);
            healthBar = healthBarObj.AddComponent<Slider>();
            healthBar.minValue = 0f;
            healthBar.maxValue = 100f;
            healthBar.value = 100f;
            
            RectTransform healthRect = healthBar.GetComponent<RectTransform>();
            healthRect.anchorMin = new Vector2(0, 1);
            healthRect.anchorMax = new Vector2(0, 1);
            healthRect.anchoredPosition = new Vector2(150, -50);
            healthRect.sizeDelta = new Vector2(200, 20);
            
            // Add background
            Image background = healthBarObj.AddComponent<Image>();
            background.color = Color.red;
            
            // Add fill area
            GameObject fillArea = new GameObject("Fill Area");
            fillArea.transform.SetParent(healthBarObj.transform);
            RectTransform fillAreaRect = fillArea.AddComponent<RectTransform>();
            fillAreaRect.anchorMin = Vector2.zero;
            fillAreaRect.anchorMax = Vector2.one;
            fillAreaRect.offsetMin = Vector2.zero;
            fillAreaRect.offsetMax = Vector2.zero;
            
            // Add fill
            GameObject fill = new GameObject("Fill");
            fill.transform.SetParent(fillArea.transform);
            Image fillImage = fill.AddComponent<Image>();
            fillImage.color = Color.green;
            RectTransform fillRect = fill.GetComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.offsetMin = Vector2.zero;
            fillRect.offsetMax = Vector2.zero;
        }
        
        // Create timer text
        if (timerText == null)
        {
            GameObject timerObj = new GameObject("TimerText");
            timerObj.transform.SetParent(canvas.transform);
            timerText = timerObj.AddComponent<Text>();
            timerText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            timerText.fontSize = 24;
            timerText.color = Color.white;
            timerText.text = "Time: 0:00";
            
            RectTransform timerRect = timerText.GetComponent<RectTransform>();
            timerRect.anchorMin = new Vector2(1, 1);
            timerRect.anchorMax = new Vector2(1, 1);
            timerRect.anchoredPosition = new Vector2(-100, -30);
            timerRect.sizeDelta = new Vector2(200, 50);
        }
    }
    
    /// <summary>
    /// Starts the game.
    /// </summary>
    void StartGame()
    {
        gameStarted = true;
        gameTime = 0f;
        survivalTime = 0f;
        
        OnGameStart?.Invoke();
        Debug.Log("Game started! Survive for 5 minutes!");
    }
    
    /// <summary>
    /// Updates UI elements.
    /// </summary>
    void UpdateUI()
    {
        // Update timer
        if (timerText != null)
        {
            int minutes = Mathf.FloorToInt(gameTime / 60f);
            int seconds = Mathf.FloorToInt(gameTime % 60f);
            timerText.text = $"Time: {minutes}:{seconds:00}";
        }
    }
    
    /// <summary>
    /// Checks win condition.
    /// </summary>
    void CheckWinCondition()
    {
        if (gameTime >= gameDuration)
        {
            WinGame();
        }
    }
    
    /// <summary>
    /// Handles input.
    /// </summary>
    void HandleInput()
    {
        // ESC to restart
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            RestartGame();
        }
        
        // F1 to toggle fog
        if (Input.GetKeyDown(KeyCode.F1))
        {
            enableFog = !enableFog;
            RenderSettings.fog = enableFog;
        }
    }
    
    /// <summary>
    /// Called when Chico is found by both players.
    /// </summary>
    public void OnChicoFound()
    {
        if (gameWon) return;
        
        gameWon = true;
        Debug.Log($"🎉 CHICO FOUND! Time: {gameTime:F2} seconds 🎉");
        
        OnGameWin?.Invoke();
        ShowGameOverUI("CHICO FOUND!", "You found Chico the cat!", Color.green);
    }

    /// <summary>
    /// Handles player death.
    /// </summary>
    public void OnPlayerDeath()
    {
        if (gameLost) return;
        
        gameLost = true;
        LoseGame();
    }
    
    /// <summary>
    /// Triggers game win.
    /// </summary>
    void WinGame()
    {
        if (gameWon) return;
        
        gameWon = true;
        Debug.Log($"🎉 GAME WON! You survived for {survivalTime:F2} seconds! 🎉");
        
        OnGameWin?.Invoke();
        ShowGameOverUI("VICTORY!", "You survived the wolf onslaught!", Color.green);
    }
    
    /// <summary>
    /// Triggers game loss.
    /// </summary>
    void LoseGame()
    {
        if (gameLost) return;
        
        gameLost = true;
        Debug.Log($"💀 GAME OVER! You survived for {survivalTime:F2} seconds! 💀");
        
        OnGameLose?.Invoke();
        ShowGameOverUI("GAME OVER", "The wolves got you!", Color.red);
    }
    
    /// <summary>
    /// Shows game over UI.
    /// </summary>
    void ShowGameOverUI(string title, string message, Color color)
    {
        // Create game over panel
        GameObject panelObj = new GameObject("GameOverPanel");
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas != null)
        {
            panelObj.transform.SetParent(canvas.transform);
        }
        
        Image panelImage = panelObj.AddComponent<Image>();
        panelImage.color = new Color(0, 0, 0, 0.8f);
        
        RectTransform panelRect = panelObj.GetComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;
        
        // Create title
        GameObject titleObj = new GameObject("Title");
        titleObj.transform.SetParent(panelObj.transform);
        Text titleText = titleObj.AddComponent<Text>();
        titleText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        titleText.fontSize = 48;
        titleText.color = color;
        titleText.text = title;
        titleText.alignment = TextAnchor.MiddleCenter;
        
        RectTransform titleRect = titleText.GetComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0.5f, 0.6f);
        titleRect.anchorMax = new Vector2(0.5f, 0.6f);
        titleRect.anchoredPosition = Vector2.zero;
        titleRect.sizeDelta = new Vector2(600, 100);
        
        // Create message
        GameObject messageObj = new GameObject("Message");
        messageObj.transform.SetParent(panelObj.transform);
        Text messageText = messageObj.AddComponent<Text>();
        messageText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        messageText.fontSize = 24;
        messageText.color = Color.white;
        messageText.text = message;
        messageText.alignment = TextAnchor.MiddleCenter;
        
        RectTransform messageRect = messageText.GetComponent<RectTransform>();
        messageRect.anchorMin = new Vector2(0.5f, 0.4f);
        messageRect.anchorMax = new Vector2(0.5f, 0.4f);
        messageRect.anchoredPosition = Vector2.zero;
        messageRect.sizeDelta = new Vector2(600, 50);
        
        // Create restart button
        GameObject buttonObj = new GameObject("RestartButton");
        buttonObj.transform.SetParent(panelObj.transform);
        
        Image buttonImage = buttonObj.AddComponent<Image>();
        buttonImage.color = Color.gray;
        
        Button button = buttonObj.AddComponent<Button>();
        button.onClick.AddListener(RestartGame);
        
        RectTransform buttonRect = buttonObj.GetComponent<RectTransform>();
        buttonRect.anchorMin = new Vector2(0.5f, 0.2f);
        buttonRect.anchorMax = new Vector2(0.5f, 0.2f);
        buttonRect.anchoredPosition = Vector2.zero;
        buttonRect.sizeDelta = new Vector2(200, 50);
        
        // Button text
        GameObject buttonTextObj = new GameObject("Text");
        buttonTextObj.transform.SetParent(buttonObj.transform);
        Text buttonText = buttonTextObj.AddComponent<Text>();
        buttonText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        buttonText.fontSize = 18;
        buttonText.color = Color.white;
        buttonText.text = "Restart (ESC)";
        buttonText.alignment = TextAnchor.MiddleCenter;
        
        RectTransform buttonTextRect = buttonText.GetComponent<RectTransform>();
        buttonTextRect.anchorMin = Vector2.zero;
        buttonTextRect.anchorMax = Vector2.one;
        buttonTextRect.offsetMin = Vector2.zero;
        buttonTextRect.offsetMax = Vector2.zero;
    }
    
    /// <summary>
    /// Restarts the game.
    /// </summary>
    public void RestartGame()
    {
        Debug.Log("Restarting game...");
        Time.timeScale = 1f; // Ensure time scale is normal
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    
    /// <summary>
    /// Gets current game time.
    /// </summary>
    public float GetGameTime()
    {
        return gameTime;
    }
    
    /// <summary>
    /// Gets survival time.
    /// </summary>
    public float GetSurvivalTime()
    {
        return survivalTime;
    }
    
    /// <summary>
    /// Checks if game is won.
    /// </summary>
    public bool IsGameWon()
    {
        return gameWon;
    }
    
    /// <summary>
    /// Checks if game is lost.
    /// </summary>
    public bool IsGameLost()
    {
        return gameLost;
    }
    
    /// <summary>
    /// Checks if game is running.
    /// </summary>
    public bool IsGameRunning()
    {
        return gameStarted && !gameWon && !gameLost;
    }
}