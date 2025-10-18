# DogQuest: TrewaAndBella - Setup Guide

## Quick Start

This project contains all the necessary scripts and structure for a Unity 3D split-screen adventure game. Follow these steps to get it running:

### Step 1: Create Unity Project

1. Open **Unity Hub**
2. Click **"New Project"**
3. Select **"3D Core"** template
4. Name it: **"DogQuest_TrewaAndBella"**
5. Choose a location (NOT this folder - Unity will create its own structure)
6. Click **"Create Project"**

### Step 2: Copy Scripts to Unity Project

After Unity creates the project:

1. Navigate to this folder: `windsurf-project/Assets/Scripts/`
2. Copy all `.cs` files to your Unity project's `Assets/Scripts/` folder
3. Unity will automatically compile the scripts

**Scripts to copy:**
- `TerrainGenerator.cs`
- `DogController.cs`
- `TrewaController.cs`
- `BellaController.cs`
- `SplitScreenManager.cs`
- `ChicoFinder.cs`
- `GameManager.cs`

### Step 3: Setup the Main Scene

1. In Unity, open the default scene (or create a new one named "MainGame")
2. Delete the default Main Camera (we'll create split-screen cameras)
3. Create the following empty GameObjects:
   - **TerrainGenerator** (Add `TerrainGenerator.cs` component)
   - **GameManager** (Add `GameManager.cs` component)
   - **SplitScreenManager** (Add `SplitScreenManager.cs` component)
4. Keep the **Directional Light** (or create one if missing)

### Step 4: Configure Components

#### TerrainGenerator Settings:
- Terrain Size: 1000
- Heightmap Resolution: 513
- Max Height: 100
- Noise Scale: 50
- Octaves: 4
- Persistence: 0.5
- Lacunarity: 2
- Tree Count: 500
- Rock Count: 300
- Seed: 0 (0 = random each time)
- Generate On Start: ✓ (checked)

#### GameManager Settings:
- Enable Fog: ✓
- Fog Color: Light blue-gray (R:0.5, G:0.6, B:0.7)
- Fog Density: 0.005
- Spawn At Opposite Ends: ✓
- Terrain Generator: Drag the TerrainGenerator GameObject here
- Split Screen Manager: Drag the SplitScreenManager GameObject here
- Leave prefab fields empty (GameManager will create default characters)

#### SplitScreenManager Settings:
- Field Of View: 60
- Far Clip Plane: 1000
- Show Divider: ✓
- Divider Color: Black
- Divider Thickness: 2
- Leave Trewa/Bella fields empty (will be assigned at runtime)

### Step 5: Save and Play!

1. Save the scene: `File > Save As` → Name it "MainGame"
2. Press **Play** button
3. Wait a few seconds for terrain generation
4. Both players will spawn automatically

## Controls

### Player 1 (Trewa - Top Screen)
- **Movement**: W/A/S/D
- **Jump**: Space
- **Camera**: Mouse movement

### Player 2 (Bella - Bottom Screen)
- **Movement**: Arrow Keys
- **Jump**: Right Ctrl
- **Camera**: Numpad 4 (left) / Numpad 6 (right)
- **Camera Vertical**: Numpad 8 (up) / Numpad 2 (down)

### General
- **Restart**: ESC (generates new random map)
- **Toggle Fog**: F1

## Objective

Find **Chico the cat** together! Both Trewa and Bella must reach Chico simultaneously to win.

## Troubleshooting

### Scripts won't compile
- Make sure all 7 scripts are in `Assets/Scripts/` folder
- Check Unity Console for errors
- Verify Unity version is 2021.3 or newer

### No terrain appears
- Check TerrainGenerator has "Generate On Start" checked
- Look in Console for terrain generation messages
- Try manually calling `GenerateTerrain()` from Inspector

### Players don't spawn
- Ensure GameManager has reference to TerrainGenerator
- Check Console for spawn messages
- Terrain must generate before players spawn

### Camera issues
- SplitScreenManager creates cameras automatically
- Don't add cameras manually
- Disable/delete any existing Main Camera

### Input not working
- Player 1 uses standard Unity input axes (should work by default)
- Player 2 uses direct key detection (should always work)
- If mouse camera doesn't work, check mouse sensitivity in Unity Input settings

## Building the Game

### Build Settings
1. `File > Build Settings`
2. Click "Add Open Scenes" to add MainGame scene
3. Select platform: **PC, Mac & Linux Standalone**
4. Click **Build** and choose output folder

### Recommended Build Settings
- **Resolution**: 1920x1080
- **Quality**: Medium or High
- **Fullscreen**: Yes (for best split-screen experience)

## Next Steps - Extending the Game

### Add Combat (Vampire Survivors Style)
1. Create enemy prefabs with simple AI
2. Add auto-attack to dog controllers
3. Implement wave spawning system
4. Add XP and leveling

### Add More Features
- Power-ups and collectibles
- Multiple biomes
- More characters
- Save system
- Online multiplayer

### Improve Visuals
- Import 3D models for dogs and cat
- Add particle effects
- Better terrain textures
- Skybox

## Project Structure

```
Unity Project/
├── Assets/
│   ├── Scenes/
│   │   └── MainGame.unity
│   └── Scripts/
│       ├── TerrainGenerator.cs      (Procedural terrain generation)
│       ├── DogController.cs         (Base character controller)
│       ├── TrewaController.cs       (Trewa-specific controller)
│       ├── BellaController.cs       (Bella-specific controller)
│       ├── SplitScreenManager.cs    (Split-screen camera system)
│       ├── ChicoFinder.cs          (Win condition detector)
│       └── GameManager.cs           (Main game coordinator)
```

## Tips

- **Performance**: If frame rate is low, reduce terrain resolution or tree/rock count
- **Exploration**: The map is 1000x1000 units - plenty of space to explore!
- **Chico**: He's a large orange capsule - hard to miss once you're close
- **Cooperation**: Players must work together to find Chico efficiently

---

**Have fun exploring with Trewa and Bella! 🐕🐕🐱**
