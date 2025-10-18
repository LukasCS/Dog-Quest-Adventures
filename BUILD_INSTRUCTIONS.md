# Build Instructions - DogQuest: TrewaAndBella

## Prerequisites

- Unity 2021.3 LTS or newer (recommended: 2021.3.0f1)
- Windows, macOS, or Linux
- Minimum 4GB RAM (8GB recommended)
- Graphics card with DirectX 11 or OpenGL 4.5 support

## Step-by-Step Build Process

### 1. Create Unity Project

```
1. Open Unity Hub
2. Click "New Project"
3. Select "3D Core" template
4. Project Name: "DogQuest_TrewaAndBella"
5. Location: Choose your preferred directory
6. Click "Create Project"
```

### 2. Import Scripts

Copy all scripts from `windsurf-project/Assets/Scripts/` to your Unity project's `Assets/Scripts/` folder:

- ✅ TerrainGenerator.cs
- ✅ DogController.cs
- ✅ TrewaController.cs
- ✅ BellaController.cs
- ✅ SplitScreenManager.cs
- ✅ ChicoFinder.cs
- ✅ GameManager.cs

Unity will automatically compile them.

### 3. Scene Setup

#### Create GameObjects:

1. **Delete** the default Main Camera
2. **Keep** the Directional Light
3. **Create** empty GameObject named "TerrainGenerator"
   - Add Component: TerrainGenerator script
4. **Create** empty GameObject named "GameManager"
   - Add Component: GameManager script
5. **Create** empty GameObject named "SplitScreenManager"
   - Add Component: SplitScreenManager script

#### Configure TerrainGenerator:
```
Terrain Size: 1000
Heightmap Resolution: 513
Max Height: 100
Noise Scale: 50
Octaves: 4
Persistence: 0.5
Lacunarity: 2
Tree Count: 500
Rock Count: 300
Seed: 0
Generate On Start: ✓
```

#### Configure GameManager:
```
Enable Fog: ✓
Fog Color: (0.5, 0.6, 0.7)
Fog Density: 0.005
Spawn At Opposite Ends: ✓
Terrain Generator: [Drag TerrainGenerator GameObject]
Split Screen Manager: [Drag SplitScreenManager GameObject]
```

#### Configure SplitScreenManager:
```
Field Of View: 60
Far Clip Plane: 1000
Show Divider: ✓
Divider Color: Black
Divider Thickness: 2
```

### 4. Test in Editor

1. Save scene as "MainGame" in `Assets/Scenes/`
2. Press Play
3. Wait for terrain generation (3-5 seconds)
4. Test both player controls:
   - Player 1: WASD + Mouse + Space
   - Player 2: Arrows + Numpad 4/6 + Right Ctrl

### 5. Build Settings

#### Configure Build:
```
1. File > Build Settings
2. Click "Add Open Scenes" (adds MainGame)
3. Platform: PC, Mac & Linux Standalone
4. Architecture: x86_64
5. Target Platform: Windows / macOS / Linux
```

#### Player Settings:
```
1. Edit > Project Settings > Player
2. Company Name: Your Name
3. Product Name: DogQuest TrewaAndBella
4. Default Icon: (optional)
5. Resolution:
   - Default Screen Width: 1920
   - Default Screen Height: 1080
   - Fullscreen Mode: Fullscreen Window
6. Other Settings:
   - Color Space: Linear (recommended)
   - Auto Graphics API: ✓
```

#### Quality Settings:
```
1. Edit > Project Settings > Quality
2. Set default quality level: Medium or High
3. Adjust based on target hardware
```

### 6. Build the Game

```
1. File > Build Settings
2. Click "Build" (or "Build and Run")
3. Choose output folder (e.g., "Builds/Windows")
4. Wait for build to complete
```

Build output:
- **Windows**: `DogQuest_TrewaAndBella.exe` + Data folder
- **macOS**: `DogQuest_TrewaAndBella.app`
- **Linux**: `DogQuest_TrewaAndBella.x86_64` + Data folder

### 7. Test the Build

1. Navigate to build folder
2. Run the executable
3. Test gameplay:
   - Terrain generates automatically
   - Both players spawn
   - Controls work correctly
   - Finding Chico triggers win condition
   - ESC restarts with new map

## Build Optimization

### For Better Performance:

1. **Reduce Terrain Complexity**:
   - Lower heightmap resolution (257 instead of 513)
   - Reduce tree/rock count (250/150 instead of 500/300)

2. **Optimize Graphics**:
   - Use lower quality settings
   - Reduce shadow distance
   - Lower texture quality

3. **Code Optimization**:
   - Already optimized for performance
   - No additional changes needed

### For Smaller Build Size:

1. **Strip Engine Code**:
   - Edit > Project Settings > Player
   - Other Settings > Strip Engine Code: ✓

2. **Compression**:
   - Build Settings > Compression Method: LZ4 or LZMA

3. **Remove Unused Assets**:
   - Delete unused scenes
   - Remove unused packages

## Distribution

### Windows:
```
Distribute folder containing:
- DogQuest_TrewaAndBella.exe
- DogQuest_TrewaAndBella_Data/
- UnityCrashHandler64.exe
- UnityPlayer.dll
```

### macOS:
```
Distribute:
- DogQuest_TrewaAndBella.app (single bundle)
```

### Linux:
```
Distribute folder containing:
- DogQuest_TrewaAndBella.x86_64
- DogQuest_TrewaAndBella_Data/
- UnityPlayer.so
```

## Troubleshooting Build Issues

### Build Fails with Script Errors:
- Check Console for compilation errors
- Ensure all 7 scripts are present
- Verify script names match exactly

### Build Runs but Crashes:
- Check terrain generation settings
- Verify all GameObjects are properly configured
- Look for null reference errors in logs

### Performance Issues:
- Lower terrain resolution
- Reduce detail object counts
- Decrease quality settings
- Lower resolution

### Input Not Working:
- Player 1 should always work (uses default axes)
- Player 2 uses direct key detection (always works)
- No additional input configuration needed

## Advanced: Creating Installer

### Windows (Inno Setup):
```
1. Download Inno Setup
2. Create installer script
3. Include all build files
4. Add desktop shortcut
5. Compile installer
```

### macOS (DMG):
```
1. Create DMG with Disk Utility
2. Add .app bundle
3. Add Applications folder shortcut
4. Set background image
```

### Linux (AppImage):
```
1. Use AppImage tools
2. Bundle executable and dependencies
3. Make executable
4. Distribute single file
```

## Publishing Checklist

- ✅ Game builds without errors
- ✅ All features work in build
- ✅ Performance is acceptable
- ✅ Controls are responsive
- ✅ Win condition triggers correctly
- ✅ Restart functionality works
- ✅ No console errors in build
- ✅ Tested on target platform
- ✅ README included
- ✅ Controls documented

## Next Steps After Building

1. **Playtest** with others
2. **Gather feedback** on controls and gameplay
3. **Iterate** on design
4. **Add features** (combat, power-ups, etc.)
5. **Polish** visuals and audio
6. **Publish** to itch.io, Steam, etc.

---

**Good luck with your build! 🎮**
