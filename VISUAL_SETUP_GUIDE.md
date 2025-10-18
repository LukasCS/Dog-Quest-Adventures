# 🎨 DogQuest: TrewaAndBella - Visual Setup Guide

## Unity Scene Setup (Step-by-Step with Visual References)

### Step 1: Create Unity Project

```
Unity Hub
├── Click "New Project"
├── Template: "3D Core"
├── Name: "DogQuest_TrewaAndBella"
└── Click "Create Project"
```

---

### Step 2: Project Structure

Your Unity project should look like this:

```
DogQuest_TrewaAndBella/
├── Assets/
│   ├── Scenes/
│   │   └── MainGame.unity          ← Your main scene
│   └── Scripts/                     ← Copy all .cs files here
│       ├── TerrainGenerator.cs
│       ├── DogController.cs
│       ├── TrewaController.cs
│       ├── BellaController.cs
│       ├── SplitScreenManager.cs
│       ├── ChicoFinder.cs
│       └── GameManager.cs
├── Library/                         ← Unity generated
├── Packages/                        ← Unity packages
└── ProjectSettings/                 ← Unity settings
```

---

### Step 3: Scene Hierarchy Setup

Your scene hierarchy should look like this:

```
MainGame Scene
│
├── 🔆 Directional Light              [KEEP - Already exists]
│   └── Transform: (0, 50, 0)
│   └── Rotation: (50, -30, 0)
│
├── 🌍 TerrainGenerator               [CREATE - Empty GameObject]
│   └── + TerrainGenerator.cs
│   └── Terrain will be created automatically as child
│
├── 🎮 GameManager                    [CREATE - Empty GameObject]
│   └── + GameManager.cs
│   └── Reference: TerrainGenerator
│   └── Reference: SplitScreenManager
│
└── 📹 SplitScreenManager             [CREATE - Empty GameObject]
    └── + SplitScreenManager.cs
    └── (Cameras created at runtime)
```

**Note**: Delete the default "Main Camera" if it exists!

---

### Step 4: TerrainGenerator Configuration

**Inspector Settings:**

```
┌─────────────────────────────────────────────┐
│ TerrainGenerator (Script)                   │
├─────────────────────────────────────────────┤
│ Terrain Settings                            │
│   Terrain Size:           1000              │
│   Heightmap Resolution:   513               │
│   Max Height:             100               │
│                                             │
│ Perlin Noise Settings                       │
│   Noise Scale:            50                │
│   Octaves:                4                 │
│   Persistence:            0.5               │
│   Lacunarity:             2                 │
│                                             │
│ Detail Objects                              │
│   Tree Count:             500               │
│   Rock Count:             300               │
│                                             │
│ Generation                                  │
│   Seed:                   0                 │
│   Generate On Start:      ☑                │
└─────────────────────────────────────────────┘
```

---

### Step 5: GameManager Configuration

**Inspector Settings:**

```
┌─────────────────────────────────────────────┐
│ GameManager (Script)                        │
├─────────────────────────────────────────────┤
│ Game Settings                               │
│   Enable Fog:             ☑                │
│   Fog Color:              RGB(128,153,179)  │
│   Fog Density:            0.005             │
│                                             │
│ Player Spawn Settings                       │
│   Spawn At Opposite Ends: ☑                │
│   Min Spawn Distance:     100              │
│                                             │
│ References                                  │
│   Terrain Generator:      [Drag object]    │
│   Trewa Prefab:           None (Optional)   │
│   Bella Prefab:           None (Optional)   │
│   Chico Prefab:           None (Optional)   │
│   Split Screen Manager:   [Drag object]    │
└─────────────────────────────────────────────┘
```

**How to set references:**
1. Click the circle icon next to "Terrain Generator"
2. Select "TerrainGenerator" from the list
3. Repeat for "Split Screen Manager"

---

### Step 6: SplitScreenManager Configuration

**Inspector Settings:**

```
┌─────────────────────────────────────────────┐
│ SplitScreenManager (Script)                 │
├─────────────────────────────────────────────┤
│ Player References                           │
│   Trewa:                  None (Auto-found) │
│   Bella:                  None (Auto-found) │
│                                             │
│ Camera Settings                             │
│   Field Of View:          60                │
│   Far Clip Plane:         1000              │
│   Show Divider:           ☑                │
│   Divider Color:          Black             │
│   Divider Thickness:      2                 │
└─────────────────────────────────────────────┘
```

---

### Step 7: Runtime Hierarchy (After Pressing Play)

When you press Play, the scene will automatically create:

```
MainGame Scene (Playing)
│
├── 🔆 Directional Light
│
├── 🌍 TerrainGenerator
│   └── 🏔️ Terrain                    [Auto-created]
│       └── TerrainData
│       └── Trees & Rocks
│
├── 🎮 GameManager
│
├── 📹 SplitScreenManager
│
├── 🐕 Trewa                           [Spawned at runtime]
│   ├── TrewaController.cs
│   ├── CharacterController
│   └── Visual (Capsule)
│
├── 🐕 Bella                           [Spawned at runtime]
│   ├── BellaController.cs
│   ├── CharacterController
│   └── Visual (Capsule)
│
├── 🐱 Chico                           [Spawned at runtime]
│   ├── ChicoFinder.cs
│   ├── SphereCollider (Trigger)
│   └── Visual (Large Capsule)
│
├── 📷 TrewaCamera                     [Created at runtime]
│   └── Camera (Top viewport)
│
└── 📷 BellaCamera                     [Created at runtime]
    └── Camera (Bottom viewport)
```

---

## Visual Reference: Split-Screen Layout

```
┌─────────────────────────────────────────────┐
│                                             │
│         TREWA'S VIEW (Player 1)             │
│         Top Half of Screen                  │
│         Camera follows Trewa                │
│                                             │
├─────────────────────────────────────────────┤ ← Divider Line
│                                             │
│         BELLA'S VIEW (Player 2)             │
│         Bottom Half of Screen               │
│         Camera follows Bella                │
│                                             │
└─────────────────────────────────────────────┘
```

---

## Visual Reference: Terrain Generation

```
Before Generation:                After Generation:
┌─────────────┐                  ┌─────────────┐
│             │                  │   🌲    🌲   │
│   Empty     │    ───────►      │ 🌲  ⛰️  🌲  │
│   Scene     │                  │   🌲    🪨   │
│             │                  │ 🪨  🌲  🌲  │
└─────────────┘                  └─────────────┘
                                 1000x1000 units
                                 Random each time
```

---

## Visual Reference: Character Spawning

```
Terrain Map (Top View):

     N
     ↑
W ←─┼─→ E
     ↓
     S

┌─────────────────────────────────┐
│                                 │
│  🐕 Trewa                       │
│  (Fast, Agile)                  │
│  Spawns: Random flat area       │
│                                 │
│           🐱 Chico              │
│           (Hidden)              │
│           Random location       │
│                                 │
│                   🐕 Bella      │
│                   (Tanky)       │
│                   Opposite end  │
│                                 │
└─────────────────────────────────┘
```

---

## Visual Reference: Win Condition

```
Before Win:                      Win Condition Met:

    🐕 Trewa                         🐕 Trewa
      ↓                                ↓
      ↓                              ╔═══╗
      ↓                              ║🐱 ║ ← Both within 5 units
    🐱 Chico                         ╚═══╝
                                       ↑
    🐕 Bella                         🐕 Bella
      ↑
      ↑                              ┌─────────────────┐
      ↑                              │  🎉 VICTORY! 🎉 │
                                     │  Time: 45.2s    │
                                     │  Press ESC      │
                                     └─────────────────┘
```

---

## Inspector Color Reference

### Fog Color (Light Blue-Gray)
```
RGB Values:
  Red:   128 (0.5)
  Green: 153 (0.6)
  Blue:  179 (0.7)

Hex: #8099B3
```

### Divider Color (Black)
```
RGB Values:
  Red:   0
  Green: 0
  Blue:  0

Hex: #000000
```

---

## Component Icons Reference

```
🔆 = Light
🌍 = Terrain/World
🎮 = Game Manager
📹 = Camera System
🐕 = Dog Character
🐱 = Cat NPC
📷 = Camera
🌲 = Tree
🪨 = Rock
⛰️ = Mountain/Hill
```

---

## Checklist: Scene Setup

### Before Pressing Play
- [ ] ✅ Directional Light exists
- [ ] ✅ TerrainGenerator GameObject created
- [ ] ✅ TerrainGenerator script attached
- [ ] ✅ TerrainGenerator settings configured
- [ ] ✅ GameManager GameObject created
- [ ] ✅ GameManager script attached
- [ ] ✅ GameManager references set
- [ ] ✅ SplitScreenManager GameObject created
- [ ] ✅ SplitScreenManager script attached
- [ ] ✅ Main Camera deleted (if exists)
- [ ] ✅ Scene saved

### After Pressing Play (Verify)
- [ ] ✅ Terrain generates (wait 3-5 seconds)
- [ ] ✅ Trees and rocks appear
- [ ] ✅ Trewa spawns (orange/brown capsule)
- [ ] ✅ Bella spawns (tan capsule)
- [ ] ✅ Chico spawns (large orange capsule)
- [ ] ✅ Screen splits horizontally
- [ ] ✅ Top camera follows Trewa
- [ ] ✅ Bottom camera follows Bella
- [ ] ✅ No errors in Console

---

## Common Visual Issues

### Issue: Black Screen
**Cause**: No cameras in scene
**Solution**: Ensure SplitScreenManager creates cameras at runtime

### Issue: Single View (Not Split)
**Cause**: Main Camera still active
**Solution**: Delete Main Camera from scene

### Issue: Flat Terrain
**Cause**: Terrain not generated
**Solution**: Check "Generate On Start" is checked

### Issue: No Trees/Rocks
**Cause**: Tree/Rock count set to 0
**Solution**: Set Tree Count to 500, Rock Count to 300

### Issue: Players Spawn in Air
**Cause**: Terrain not ready when spawning
**Solution**: GameManager waits 0.5s (should work automatically)

---

## Unity Editor Layout Recommendation

```
┌────────────────────────────────────────────────────────────┐
│  File  Edit  Assets  GameObject  Component  Window  Help   │
├──────────────┬─────────────────────────────────┬───────────┤
│              │                                 │           │
│  Hierarchy   │        Scene View               │ Inspector │
│              │                                 │           │
│  - MainGame  │     [3D View of Scene]          │ Transform │
│    - Light   │                                 │ Position  │
│    - Terrain │                                 │ Rotation  │
│    - Manager │                                 │ Scale     │
│              │                                 │           │
├──────────────┴─────────────────────────────────┤ Components│
│                                                │           │
│  Project                                       │ Settings  │
│  Assets/                                       │           │
│    - Scenes/                                   │           │
│    - Scripts/                                  │           │
│                                                │           │
├────────────────────────────────────────────────┴───────────┤
│  Console                                                   │
│  [Log messages appear here]                                │
└────────────────────────────────────────────────────────────┘
```

---

## Quick Visual Test

After setup, press Play and verify:

```
✅ Top Screen:    Trewa's view (orange dog)
✅ Bottom Screen: Bella's view (tan dog)
✅ Black Line:    Divider between views
✅ Terrain:       Hills, trees, rocks visible
✅ Fog:           Atmospheric haze in distance
✅ Controls:      WASD moves Trewa
✅ Controls:      Arrows move Bella
```

---

**🎨 Visual setup complete! Press Play to start exploring! 🐕🐕🐱**
