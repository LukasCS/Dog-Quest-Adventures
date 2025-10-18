using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Manages bone collection and level-up system.
/// Tracks bone count and triggers level-up when threshold is reached.
/// </summary>
public class PickupManager : MonoBehaviour
{
    [Header("Level Up Settings")]
    public int bonesPerLevel = 10;
    public int currentBoneCount = 0;
    public int currentLevel = 1;
    
    [Header("UI References")]
    public Text boneCountText;
    public Text levelText;
    public GameObject levelUpPanel;
    
    [Header("Level Up UI")]
    public Button fasterAttacksButton;
    public Button strongerShotsButton;
    public Button healthRegenButton;
    
    // Events
    public System.Action<int> OnBoneCollected;
    public System.Action<int> OnLevelUp;
    
    // Singleton
    public static PickupManager Instance { get; private set; }
    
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
        // Setup UI
        SetupUI();
        
        // Setup level up buttons
        SetupLevelUpButtons();
        
        // Update UI
        UpdateUI();
        
        Debug.Log("Pickup Manager initialized!");
    }
    
    /// <summary>
    /// Sets up UI components.
    /// </summary>
    void SetupUI()
    {
        // Create UI if not assigned
        if (boneCountText == null || levelText == null)
        {
            CreateUI();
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
        
        // Create bone count text
        if (boneCountText == null)
        {
            GameObject boneTextObj = new GameObject("BoneCountText");
            boneTextObj.transform.SetParent(canvas.transform);
            boneCountText = boneTextObj.AddComponent<Text>();
            boneCountText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            boneCountText.fontSize = 24;
            boneCountText.color = Color.white;
            boneCountText.text = "Bones: 0";
            
            RectTransform boneRect = boneCountText.GetComponent<RectTransform>();
            boneRect.anchorMin = new Vector2(0, 1);
            boneRect.anchorMax = new Vector2(0, 1);
            boneRect.anchoredPosition = new Vector2(100, -30);
            boneRect.sizeDelta = new Vector2(200, 50);
        }
        
        // Create level text
        if (levelText == null)
        {
            GameObject levelTextObj = new GameObject("LevelText");
            levelTextObj.transform.SetParent(canvas.transform);
            levelText = levelTextObj.AddComponent<Text>();
            levelText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            levelText.fontSize = 24;
            levelText.color = Color.yellow;
            levelText.text = "Level: 1";
            
            RectTransform levelRect = levelText.GetComponent<RectTransform>();
            levelRect.anchorMin = new Vector2(0, 1);
            levelRect.anchorMax = new Vector2(0, 1);
            levelRect.anchoredPosition = new Vector2(100, -80);
            levelRect.sizeDelta = new Vector2(200, 50);
        }
    }
    
    /// <summary>
    /// Sets up level up button events.
    /// </summary>
    void SetupLevelUpButtons()
    {
        if (fasterAttacksButton != null)
        {
            fasterAttacksButton.onClick.AddListener(() => ChooseUpgrade("FasterAttacks"));
        }
        
        if (strongerShotsButton != null)
        {
            strongerShotsButton.onClick.AddListener(() => ChooseUpgrade("StrongerShots"));
        }
        
        if (healthRegenButton != null)
        {
            healthRegenButton.onClick.AddListener(() => ChooseUpgrade("HealthRegen"));
        }
    }
    
    /// <summary>
    /// Collects bones and checks for level up.
    /// </summary>
    public void CollectBone(int amount)
    {
        currentBoneCount += amount;
        
        // Trigger collection event
        OnBoneCollected?.Invoke(currentBoneCount);
        
        // Check for level up
        if (currentBoneCount >= bonesPerLevel)
        {
            LevelUp();
        }
        
        // Update UI
        UpdateUI();
        
        Debug.Log($"Collected {amount} bones! Total: {currentBoneCount}");
    }
    
    /// <summary>
    /// Triggers level up and shows upgrade choices.
    /// </summary>
    void LevelUp()
    {
        currentBoneCount -= bonesPerLevel;
        currentLevel++;
        
        // Trigger level up event
        OnLevelUp?.Invoke(currentLevel);
        
        Debug.Log($"Level Up! New Level: {currentLevel}");
        
        // Show level up UI
        ShowLevelUpUI();
        
        // Update UI
        UpdateUI();
    }
    
    /// <summary>
    /// Shows level up UI with upgrade choices.
    /// </summary>
    void ShowLevelUpUI()
    {
        if (levelUpPanel != null)
        {
            levelUpPanel.SetActive(true);
            Time.timeScale = 0f; // Pause game
        }
        else
        {
            // Create simple level up UI
            CreateLevelUpUI();
        }
    }
    
    /// <summary>
    /// Creates a simple level up UI.
    /// </summary>
    void CreateLevelUpUI()
    {
        // Find canvas
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null) return;
        
        // Create panel
        GameObject panelObj = new GameObject("LevelUpPanel");
        panelObj.transform.SetParent(canvas.transform);
        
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
        titleText.fontSize = 36;
        titleText.color = Color.yellow;
        titleText.text = "LEVEL UP!";
        titleText.alignment = TextAnchor.MiddleCenter;
        
        RectTransform titleRect = titleText.GetComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0.5f, 0.8f);
        titleRect.anchorMax = new Vector2(0.5f, 0.8f);
        titleRect.anchoredPosition = Vector2.zero;
        titleRect.sizeDelta = new Vector2(400, 100);
        
        // Create buttons
        CreateUpgradeButton(panelObj, "Faster Attacks", new Vector2(0.5f, 0.6f), "FasterAttacks");
        CreateUpgradeButton(panelObj, "Stronger Shots", new Vector2(0.5f, 0.4f), "StrongerShots");
        CreateUpgradeButton(panelObj, "Health Regen", new Vector2(0.5f, 0.2f), "HealthRegen");
        
        // Pause game
        Time.timeScale = 0f;
    }
    
    /// <summary>
    /// Creates an upgrade button.
    /// </summary>
    void CreateUpgradeButton(GameObject parent, string text, Vector2 position, string upgradeType)
    {
        GameObject buttonObj = new GameObject($"{text}Button");
        buttonObj.transform.SetParent(parent.transform);
        
        Image buttonImage = buttonObj.AddComponent<Image>();
        buttonImage.color = Color.gray;
        
        Button button = buttonObj.AddComponent<Button>();
        button.onClick.AddListener(() => ChooseUpgrade(upgradeType));
        
        RectTransform buttonRect = buttonObj.GetComponent<RectTransform>();
        buttonRect.anchorMin = position;
        buttonRect.anchorMax = position;
        buttonRect.anchoredPosition = Vector2.zero;
        buttonRect.sizeDelta = new Vector2(300, 60);
        
        // Button text
        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(buttonObj.transform);
        Text buttonText = textObj.AddComponent<Text>();
        buttonText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        buttonText.fontSize = 18;
        buttonText.color = Color.white;
        buttonText.text = text;
        buttonText.alignment = TextAnchor.MiddleCenter;
        
        RectTransform textRect = buttonText.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;
    }
    
    /// <summary>
    /// Handles upgrade choice selection.
    /// </summary>
    void ChooseUpgrade(string upgradeType)
    {
        PlayerController player = FindObjectOfType<PlayerController>();
        if (player == null) return;
        
        switch (upgradeType)
        {
            case "FasterAttacks":
                player.UpgradeAttackSpeed(0.1f);
                break;
            case "StrongerShots":
                player.UpgradeAttackDamage(5);
                break;
            case "HealthRegen":
                player.UpgradeHealthRegen(1f);
                break;
        }
        
        // Hide level up UI
        HideLevelUpUI();
        
        Debug.Log($"Chose upgrade: {upgradeType}");
    }
    
    /// <summary>
    /// Hides level up UI and resumes game.
    /// </summary>
    void HideLevelUpUI()
    {
        if (levelUpPanel != null)
        {
            levelUpPanel.SetActive(false);
        }
        else
        {
            // Find and destroy created UI
            GameObject panel = GameObject.Find("LevelUpPanel");
            if (panel != null)
            {
                Destroy(panel);
            }
        }
        
        Time.timeScale = 1f; // Resume game
    }
    
    /// <summary>
    /// Updates UI display.
    /// </summary>
    void UpdateUI()
    {
        if (boneCountText != null)
        {
            boneCountText.text = $"Bones: {currentBoneCount}";
        }
        
        if (levelText != null)
        {
            levelText.text = $"Level: {currentLevel}";
        }
    }
    
    /// <summary>
    /// Gets current bone count.
    /// </summary>
    public int GetBoneCount()
    {
        return currentBoneCount;
    }
    
    /// <summary>
    /// Gets current level.
    /// </summary>
    public int GetLevel()
    {
        return currentLevel;
    }
}
