# DogQuest: TrewaAndBella - Architecture Overview

## System Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                        GAME MANAGER                          │
│  - Coordinates all systems                                   │
│  - Handles game state (start, win, restart)                 │
│  - Manages atmosphere (fog, lighting)                       │
│  - Spawns players and Chico                                 │
└────────┬──────────────────────────────────────┬─────────────┘
         │                                      │
         ▼                                      ▼
┌─────────────────────┐              ┌──────────────────────┐
│  TERRAIN GENERATOR  │              │  SPLIT SCREEN MGR    │
│  - Perlin noise     │              │  - Camera setup      │
│  - Height mapping   │              │  - Viewport split    │
│  - Tree/rock spawn  │              │  - Camera following  │
│  - Seed-based RNG   │              │  - Divider rendering │
└─────────────────────┘              └──────────┬───────────┘
                                               │
                                               ▼
                                    ┌──────────────────────┐
                                    │   CAMERA SYSTEM      │
                                    │  - Trewa Camera (Top)│
                                    │  - Bella Camera (Bot)│
                                    └──────────────────────┘
         ┌──────────────────────────────┴──────────────────────────────┐
         │                                                              │
         ▼                                                              ▼
┌─────────────────────┐                                    ┌─────────────────────┐
│   TREWA (Player 1)  │                                    │   BELLA (Player 2)  │
│  - DogController    │                                    │  - DogController    │
│  - TrewaController  │                                    │  - BellaController  │
│  - Fast & Agile     │                                    │  - Tanky & Sturdy   │
│  - WASD + Mouse     │                                    │  - Arrows + Numpad  │
└─────────────────────┘                                    └─────────────────────┘
         │                                                              │
         │                              ▼                               │
         │                    ┌──────────────────┐                     │
         └───────────────────►│  CHICO (NPC)     │◄────────────────────┘
                              │  - ChicoFinder   │
                              │  - Win detection │
                              │  - Idle animation│
                              └──────────────────┘
```

## Class Hierarchy

```
MonoBehaviour
│
├── GameManager
│   ├── Manages: TerrainGenerator, SplitScreenManager
│   ├── Spawns: Trewa, Bella, Chico
│   └── Handles: Game state, atmosphere, restart
│
├── TerrainGenerator
│   ├── Generates: Heightmap, trees, rocks
│   ├── Uses: Perlin noise, random seed
│   └── Provides: Spawn positions
│
├── SplitScreenManager
│   ├── Creates: Two cameras
│   ├── Configures: Viewports (top/bottom)
│   └── Assigns: Cameras to players
│
├── DogController (Base Class)
│   ├── Handles: Movement, jumping, camera
│   ├── Properties: Speed, health, jump height
│   ├── Methods: TakeDamage, Heal, Teleport
│   │
│   ├── TrewaController (Inherits DogController)
│   │   ├── Stats: Fast (8 u/s), High jump (3u), Low HP (100)
│   │   └── Input: WASD, Space, Mouse
│   │
│   └── BellaController (Inherits DogController)
│       ├── Stats: Moderate (5 u/s), Normal jump (2u), High HP (150)
│       └── Input: Arrows, Right Ctrl, Numpad
│
└── ChicoFinder
    ├── Detects: Player proximity
    ├── Checks: Both players in range
    ├── Triggers: Win condition
    └── Animates: Idle behavior
```

## Data Flow

### Game Initialization
```
1. GameManager.Start()
   ├─► SetupAtmosphere() → Configure fog, lighting
   ├─► Find TerrainGenerator
   └─► Invoke SpawnGameEntities() after 0.5s

2. TerrainGenerator.Start()
   ├─► GenerateTerrain()
   │   ├─► SetupTerrain() → Create terrain data
   │   ├─► GenerateHeightmap() → Perlin noise
   │   ├─► SetupTextures() → Apply materials
   │   └─► PlaceDetails() → Add trees/rocks
   └─► Ready for spawn position queries

3. GameManager.SpawnGameEntities()
   ├─► Spawn Trewa at random flat position
   ├─► Spawn Bella at opposite position
   ├─► Spawn Chico at random flat position
   └─► Setup SplitScreenManager

4. SplitScreenManager.Start()
   ├─► Create TrewaCamera (top viewport)
   ├─► Create BellaCamera (bottom viewport)
   ├─► Assign cameras to players
   └─► Disable main camera
```

### Game Loop
```
Every Frame:

1. DogController.Update() [Both Players]
   ├─► HandleMovement()
   │   ├─► Get input (WASD or Arrows)
   │   ├─► Calculate movement direction
   │   ├─► Apply movement via CharacterController
   │   ├─► Handle jumping
   │   └─► Apply gravity
   └─► HandleCamera()
       ├─► Get camera input (Mouse or Numpad)
       ├─► Update camera rotation
       ├─► Calculate camera position
       └─► Apply camera transform

2. ChicoFinder.Update()
   ├─► AnimateIdle() → Bobbing and rotation
   ├─► CheckPlayerProximity()
   │   ├─► Check distance to Trewa
   │   └─► Check distance to Bella
   └─► If both in range → TriggerWin()

3. GameManager.Update()
   ├─► Update game time
   ├─► Check for ESC → RestartGame()
   └─► Check for F1 → Toggle fog
```

### Win Condition Flow
```
1. Both players enter Chico's detection radius (5 units)
   ↓
2. ChicoFinder detects both players
   ↓
3. ChicoFinder.TriggerWin()
   ├─► Set winTriggered = true
   ├─► Log victory message
   ├─► Call GameManager.OnChicoFound()
   └─► Start celebration animation
   ↓
4. GameManager.OnChicoFound()
   ├─► Set gameWon = true
   ├─► Stop game timer
   └─► Show win UI
   ↓
5. Display win message on screen
   ├─► Show game time
   └─► Prompt to press ESC to restart
```

## Component Dependencies

```
GameManager
  ├─ Requires: TerrainGenerator
  ├─ Requires: SplitScreenManager
  ├─ Optional: Trewa/Bella/Chico prefabs
  └─ Creates: Players and Chico if no prefabs

TerrainGenerator
  ├─ Requires: Terrain component (auto-created)
  └─ Requires: TerrainData (auto-created)

SplitScreenManager
  ├─ Requires: TrewaController in scene
  ├─ Requires: BellaController in scene
  └─ Creates: Two Camera objects

DogController (Base)
  ├─ Requires: CharacterController component
  └─ Requires: Camera (assigned by SplitScreenManager)

TrewaController
  └─ Inherits: DogController

BellaController
  └─ Inherits: DogController

ChicoFinder
  ├─ Requires: SphereCollider (auto-created)
  ├─ Requires: TrewaController in scene
  ├─ Requires: BellaController in scene
  └─ Optional: GameManager reference
```

## Scene Hierarchy

```
MainGame Scene
│
├── Directional Light
│   └── Light component
│
├── TerrainGenerator
│   ├── TerrainGenerator script
│   └── Terrain (child, auto-created)
│       ├── Terrain component
│       ├── TerrainCollider component
│       └── TerrainData asset
│
├── GameManager
│   └── GameManager script
│       ├── Reference: TerrainGenerator
│       └── Reference: SplitScreenManager
│
├── SplitScreenManager
│   └── SplitScreenManager script
│
├── Trewa (spawned at runtime)
│   ├── TrewaController script
│   ├── CharacterController component
│   └── Visual (Capsule mesh)
│
├── Bella (spawned at runtime)
│   ├── BellaController script
│   ├── CharacterController component
│   └── Visual (Capsule mesh)
│
├── Chico (spawned at runtime)
│   ├── ChicoFinder script
│   ├── SphereCollider (trigger)
│   └── Visual (Capsule mesh, scaled)
│
├── TrewaCamera (created at runtime)
│   ├── Camera component
│   └── Viewport: (0, 0.5, 1, 0.5) - Top half
│
└── BellaCamera (created at runtime)
    ├── Camera component
    └── Viewport: (0, 0, 1, 0.5) - Bottom half
```

## Input System

```
Player 1 (Trewa)
├── Movement: Unity Input Manager axes
│   ├── Horizontal: "Horizontal" (A/D, Left/Right)
│   ├── Vertical: "Vertical" (W/S, Up/Down)
│   └── Jump: "Jump" (Space)
└── Camera: Unity Input Manager axes
    ├── Mouse X: "Mouse X"
    └── Mouse Y: "Mouse Y"

Player 2 (Bella)
├── Movement: Direct key detection
│   ├── Left: KeyCode.LeftArrow
│   ├── Right: KeyCode.RightArrow
│   ├── Up: KeyCode.UpArrow
│   ├── Down: KeyCode.DownArrow
│   └── Jump: KeyCode.RightControl
└── Camera: Direct key detection
    ├── Left: KeyCode.Keypad4
    ├── Right: KeyCode.Keypad6
    ├── Up: KeyCode.Keypad8
    └── Down: KeyCode.Keypad2

System Controls
├── Restart: KeyCode.Escape
└── Toggle Fog: KeyCode.F1
```

## Rendering Pipeline

```
1. Unity Render Loop
   ↓
2. Render Trewa's View
   ├─► TrewaCamera renders scene
   ├─► Viewport: Top half (0, 0.5, 1, 0.5)
   ├─► Follows Trewa's position
   └─► Output to top half of screen
   ↓
3. Render Bella's View
   ├─► BellaCamera renders scene
   ├─► Viewport: Bottom half (0, 0, 1, 0.5)
   ├─► Follows Bella's position
   └─► Output to bottom half of screen
   ↓
4. GUI Rendering
   ├─► Draw divider line (if enabled)
   ├─► Draw game time
   ├─► Draw instructions
   └─► Draw win message (if won)
```

## Performance Considerations

### Optimization Points
1. **Terrain Generation**: One-time cost at start
2. **Tree/Rock Rendering**: Uses Unity's terrain detail system (instanced)
3. **Split-Screen**: Two cameras = 2x rendering cost
4. **Character Controllers**: Lightweight physics
5. **No Complex AI**: Chico is static with simple animation

### Bottlenecks
- **Terrain Resolution**: Higher = more vertices
- **Detail Count**: More trees/rocks = more draw calls
- **Camera Far Plane**: Larger = more objects rendered
- **Fog**: Minimal performance impact

### Scalability
- Easily adjustable via inspector settings
- No hard-coded values
- Modular design allows feature addition
- Clean separation of concerns

---

**This architecture is designed for easy extension and modification.**
