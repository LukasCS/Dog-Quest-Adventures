# DogQuest: TrewaAndBella - Quick Reference

## 🎮 Controls

### Player 1 - Trewa (Top Screen)
| Action | Control |
|--------|---------|
| Move Forward | W |
| Move Backward | S |
| Move Left | A |
| Move Right | D |
| Jump | Space |
| Camera Rotate | Mouse Movement |

### Player 2 - Bella (Bottom Screen)
| Action | Control |
|--------|---------|
| Move Forward | ↑ (Up Arrow) |
| Move Backward | ↓ (Down Arrow) |
| Move Left | ← (Left Arrow) |
| Move Right | → (Right Arrow) |
| Jump | Right Ctrl |
| Camera Left | Numpad 4 |
| Camera Right | Numpad 6 |
| Camera Up | Numpad 8 |
| Camera Down | Numpad 2 |

### System Controls
| Action | Control |
|--------|---------|
| Restart Game | ESC |
| Toggle Fog | F1 |

## 🐕 Character Stats

### Trewa (Border Collie)
- **Type**: Speedy & Agile
- **Speed**: 8 units/sec
- **Jump Height**: 3 units
- **Health**: 100 HP
- **Role**: Scout, Fast Explorer

### Bella (Labrador)
- **Type**: Tanky & Sturdy
- **Speed**: 5 units/sec
- **Jump Height**: 2 units
- **Health**: 150 HP
- **Role**: Tank, Reliable Explorer

## 🗺️ World Generation

### Terrain Specs
- **Size**: 1000x1000 units
- **Max Height**: 100 units
- **Generation**: Perlin noise-based
- **Features**: Cliffs, hills, valleys, forests
- **Details**: 500 trees, 300 rocks
- **Seed**: Random per playthrough

### Biome Features
- **Flat Areas**: Easy traversal, common spawns
- **Hills**: Moderate slopes, good vantage points
- **Cliffs**: Steep slopes (>45°), challenging terrain
- **Forests**: Dense tree coverage, reduced visibility
- **Rocky Areas**: Scattered boulders, obstacles

## 🐱 Finding Chico

### Objective
Both players must reach Chico simultaneously to win.

### Chico Details
- **Appearance**: Large orange capsule (cat-shaped)
- **Size**: 3x larger than players
- **Location**: Random spawn on flat terrain
- **Detection Radius**: 5 units
- **Behavior**: Idle animation (bobbing, rotating)

### Win Condition
1. Both Trewa AND Bella must be within 5 units of Chico
2. Win message displays on screen
3. Game time is recorded
4. Press ESC to restart with new map

## 🎯 Gameplay Tips

### Exploration Strategy
1. **Split Up Initially**: Cover more ground
2. **Use High Ground**: Better visibility from hills
3. **Call Out Landmarks**: Coordinate via voice
4. **Converge When Found**: Both must reach Chico

### Navigation Tips
- **Trewa**: Use speed to scout quickly
- **Bella**: Take direct routes, don't rush
- **Fog**: Reduces visibility, stay oriented
- **Cliffs**: Look for slopes to climb
- **Forests**: Easy to get lost, use landmarks

### Camera Tips
- **Player 1**: Mouse gives smooth camera control
- **Player 2**: Numpad for discrete rotation
- **High Angle**: Better for spotting Chico
- **Low Angle**: Better for terrain navigation

## 🛠️ Script Reference

### Core Scripts

#### TerrainGenerator.cs
```csharp
// Key Methods:
GenerateTerrain()                    // Regenerate terrain
GetRandomSpawnPosition()             // Get random position
GetRandomFlatSpawnPosition()         // Get flat spawn position

// Key Properties:
terrainSize                          // Terrain dimensions
seed                                 // Random seed
noiseScale                          // Perlin noise scale
```

#### DogController.cs
```csharp
// Key Methods:
SetCamera(Camera cam)                // Assign player camera
TakeDamage(float damage)            // Apply damage
Heal(float amount)                  // Restore health
Teleport(Vector3 position)          // Move instantly

// Key Properties:
moveSpeed                           // Movement speed
jumpHeight                          // Jump power
currentHealth                       // Current HP
```

#### GameManager.cs
```csharp
// Key Methods:
OnChicoFound()                      // Called when win condition met
RestartGame()                       // Reload scene
GetGameTime()                       // Get elapsed time

// Key Properties:
enableFog                           // Fog toggle
spawnAtOppositeEnds                // Spawn positioning
```

#### SplitScreenManager.cs
```csharp
// Key Methods:
ToggleSplitScreen(bool enabled)     // Enable/disable split
SetSplitOrientation(bool horizontal) // Change split direction

// Key Properties:
fieldOfView                         // Camera FOV
showDivider                         // Divider line toggle
```

#### ChicoFinder.cs
```csharp
// Key Methods:
AreBothPlayersInRange()             // Check win condition
IsWinTriggered()                    // Check if won

// Key Properties:
detectionRadius                     // Detection range
requireBothPlayers                  // Win condition mode
```

## 🎨 Customization

### Easy Tweaks

#### Speed Adjustment
```csharp
// In TrewaController.cs or BellaController.cs
moveSpeed = 10f;  // Increase speed
jumpHeight = 5f;  // Higher jumps
```

#### Terrain Modification
```csharp
// In TerrainGenerator inspector
terrainSize = 2000;      // Larger world
treeCount = 1000;        // More trees
maxHeight = 200;         // Taller mountains
```

#### Camera Settings
```csharp
// In SplitScreenManager inspector
fieldOfView = 75;        // Wider view
farClipPlane = 2000;     // See farther
```

#### Difficulty Adjustment
```csharp
// In ChicoFinder inspector
detectionRadius = 10f;   // Easier to find
requireBothPlayers = false; // One player can win
```

## 📊 Performance Settings

### High Performance
- Heightmap Resolution: 257
- Tree Count: 250
- Rock Count: 150
- Fog Density: 0.01

### Balanced (Default)
- Heightmap Resolution: 513
- Tree Count: 500
- Rock Count: 300
- Fog Density: 0.005

### High Quality
- Heightmap Resolution: 1025
- Tree Count: 1000
- Rock Count: 600
- Fog Density: 0.003

## 🐛 Debug Commands

### Console Commands
```csharp
// Add to GameManager.cs Update():

if (Input.GetKeyDown(KeyCode.F2))
{
    // Teleport Trewa to Chico
    trewa.Teleport(chico.transform.position);
}

if (Input.GetKeyDown(KeyCode.F3))
{
    // Reveal Chico position
    Debug.Log("Chico at: " + chico.transform.position);
}
```

## 📝 Common Issues

| Issue | Solution |
|-------|----------|
| Terrain not generating | Check "Generate On Start" is checked |
| Players not spawning | Ensure GameManager has TerrainGenerator reference |
| Camera not following | SplitScreenManager creates cameras automatically |
| Input not working | Player 2 uses direct key detection (always works) |
| Performance issues | Lower terrain resolution and detail counts |
| Can't find Chico | Press F3 (if debug enabled) or explore systematically |

## 🚀 Future Features (Planned)

- ✨ Auto-attacking (Vampire Survivors style)
- 👾 Enemy waves and spawning
- 💎 Collectible power-ups
- 🌍 Multiple biomes
- 📈 XP and leveling system
- 🎵 Background music and SFX
- 🏆 Achievements and unlockables
- 🌐 Online multiplayer

---

**Quick Tip**: Use voice chat for best cooperative experience! 🎤
