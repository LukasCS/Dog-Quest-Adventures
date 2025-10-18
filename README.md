# DogQuest: TrewaAndBella

A two-player split-screen 3D adventure game where two dogs (Trewa and Bella) explore a procedurally generated world to find their friend Chico the cat.

## Game Overview

- **Genre**: Split-screen exploration adventure with Vampire Survivors-inspired mechanics
- **Players**: 2 players simultaneous (local split-screen)
- **Protagonists**: 
  - **Trewa**: Speedy, agile border collie (top screen)
  - **Bella**: Sturdy, tanky labrador (bottom screen)
- **Objective**: Find Chico, the large friendly cat hidden in the procedurally generated world

## Features

### Procedural Terrain Generation
- 1000x1000 unit terrain using Unity's Terrain system
- Perlin noise-based height variation creating cliffs, hills, and valleys
- Procedurally scattered rocks and trees
- Random seed generation for unique maps each playthrough

### Split-Screen System
- Horizontal split (Goldeneye 007 style)
- Top viewport: Trewa's camera
- Bottom viewport: Bella's camera
- Independent camera controls following each dog

### Character Controllers
- **Trewa (Border Collie)**:
  - Higher movement speed (8 units/sec)
  - Higher jump height (3 units)
  - Lower health (100 HP)
  
- **Bella (Labrador)**:
  - Moderate movement speed (5 units/sec)
  - Standard jump height (2 units)
  - Higher health (150 HP)

### Controls

**Player 1 (Trewa)**:
- Movement: WASD
- Jump: Space
- Camera: Mouse

**Player 2 (Bella)**:
- Movement: Arrow Keys
- Jump: Right Ctrl
- Camera: Numpad 4/6 (left/right)

### Win Condition
- Both players must reach Chico (the cat) simultaneously
- Trigger zone around Chico detects both players
- Win UI displays when objective is complete

## Project Structure

```
DogQuest_TrewaAndBella/
├── Assets/
│   ├── Scenes/
│   │   └── MainGame.unity
│   ├── Scripts/
│   │   ├── TerrainGenerator.cs
│   │   ├── DogController.cs
│   │   ├── TrewaController.cs
│   │   ├── BellaController.cs
│   │   ├── SplitScreenManager.cs
│   │   ├── ChicoFinder.cs
│   │   └── GameManager.cs
│   ├── Prefabs/
│   │   ├── Trewa.prefab
│   │   ├── Bella.prefab
│   │   └── Chico.prefab
│   ├── Materials/
│   │   ├── TrewaMaterial.mat
│   │   ├── BellaMaterial.mat
│   │   └── ChicoMaterial.mat
│   └── Terrain/
│       └── TerrainData.asset
├── ProjectSettings/
└── Packages/
```

## Setup Instructions

### Prerequisites
- Unity 2021.3 LTS or newer
- Unity Input System package (install via Package Manager)

### Installation Steps

1. **Create New Unity Project**:
   - Open Unity Hub
   - Click "New Project"
   - Select "3D Core" template
   - Name: "DogQuest_TrewaAndBella"
   - Location: Choose your desired folder
   - Click "Create Project"

2. **Install Required Packages**:
   - Open Window > Package Manager
   - Install "Input System" (if prompted, allow Unity to restart)

3. **Import Project Files**:
   - Copy all files from this repository into your Unity project's Assets folder
   - Unity will automatically import and compile scripts

4. **Configure Input System**:
   - Go to Edit > Project Settings > Player
   - Under "Other Settings", set "Active Input Handling" to "Both" or "Input System Package (New)"
   - Allow Unity to restart if prompted

5. **Open Main Scene**:
   - Navigate to Assets/Scenes/
   - Double-click MainGame.unity

6. **Configure Scene** (if not already set up):
   - Create an empty GameObject named "GameManager" and attach GameManager.cs
   - Create an empty GameObject named "SplitScreenManager" and attach SplitScreenManager.cs
   - Create an empty GameObject named "TerrainGenerator" and attach TerrainGenerator.cs
   - The terrain will generate automatically on Play

## Building the Game

### Build Settings
1. Go to File > Build Settings
2. Add MainGame scene to "Scenes in Build"
3. Select your target platform (PC, Mac & Linux Standalone recommended)
4. Click "Build" and choose output folder

### Build Configuration
- **Resolution**: 1920x1080 recommended (split-screen optimized)
- **Quality**: Medium to High (adjust based on target hardware)
- **Fullscreen**: Recommended for best split-screen experience

## How to Play

1. Launch the game
2. Both players start at opposite ends of the terrain
3. Explore the procedurally generated world
4. Look for Chico, the large cat (he's quite big, so keep your eyes open!)
5. Both players must reach Chico together to win
6. Press ESC to restart with a new random map

## Development Notes

### Extending the Game

**Adding Enemies** (Vampire Survivors style):
- Create enemy prefabs with AI scripts
- Implement wave spawning system
- Add auto-attack mechanics for dogs

**Power-ups and Collectibles**:
- Create collectible prefabs
- Implement inventory system
- Add stat boosts and abilities

**More Biomes**:
- Extend TerrainGenerator with biome zones
- Add different tree/rock types per biome
- Implement weather effects

**Multiplayer Enhancements**:
- Add cooperative mechanics (shared health, revive system)
- Implement distance tether (players can't go too far apart)
- Add shared objective markers

### Performance Optimization
- Terrain detail distance: Adjust in TerrainGenerator for performance
- Camera far clip plane: Reduce if frame rate drops
- Tree/rock density: Configurable in TerrainGenerator inspector

## Credits

- **Game Design**: Inspired by Vampire Survivors and classic split-screen adventures
- **Protagonists**: Trewa (Border Collie) and Bella (Labrador)
- **Special Guest**: Chico (The Cat)

## License

This project is provided as-is for educational and entertainment purposes.

## Future Roadmap

- [ ] Combat system with auto-attacking
- [ ] Enemy waves and spawning
- [ ] Power-up system
- [ ] Multiple biomes
- [ ] Save system for unlockables
- [ ] More characters and pets
- [ ] Online co-op support

---

**Have fun exploring with Trewa and Bella! 🐕🐕🐱**
