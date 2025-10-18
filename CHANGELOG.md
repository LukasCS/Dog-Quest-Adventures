# Changelog - DogQuest: TrewaAndBella

All notable changes to this project will be documented in this file.

## [1.0.0] - 2024-10-15

### 🎉 Initial Release

#### ✨ Features Added

**Core Gameplay**
- Two-player local split-screen gameplay (horizontal split)
- Exploration-focused adventure with win condition
- Procedurally generated 1000x1000 unit terrain
- Random seed-based generation for unique maps each playthrough

**Characters**
- **Trewa** (Border Collie): Fast, agile character with high jump
  - Speed: 8 units/sec
  - Jump: 3 units
  - Health: 100 HP
- **Bella** (Labrador): Tanky, sturdy character with high health
  - Speed: 5 units/sec
  - Jump: 2 units
  - Health: 150 HP
- **Chico** (Cat NPC): Large friendly cat to find
  - Idle animation (bobbing and rotating)
  - Detection radius: 5 units

**Terrain System**
- Perlin noise-based height generation
- Multi-octave noise layering for natural terrain
- Automatic tree placement (500 trees)
- Automatic rock placement (300 rocks)
- Cliffs, hills, valleys, and flat areas
- Smart spawn positioning (avoids steep slopes)

**Camera System**
- Horizontal split-screen (Goldeneye 007 style)
- Independent third-person cameras for each player
- Smooth camera following
- Configurable FOV and clip planes
- Optional divider line between viewports

**Controls**
- Player 1: WASD movement, Space jump, Mouse camera
- Player 2: Arrow keys movement, Right Ctrl jump, Numpad camera
- System: ESC to restart, F1 to toggle fog

**Atmosphere**
- Configurable fog system for depth and atmosphere
- Directional lighting with warm color temperature
- Trilight ambient lighting
- Skybox support

**Game Management**
- Automatic player and NPC spawning
- Win condition detection (both players reach Chico)
- Game timer tracking
- Scene restart functionality
- On-screen UI for instructions and win message

#### 📝 Scripts Implemented

1. **TerrainGenerator.cs**
   - Procedural terrain generation
   - Perlin noise heightmap creation
   - Detail object placement (trees, rocks)
   - Spawn position utilities

2. **DogController.cs**
   - Base character controller class
   - Third-person movement and jumping
   - Camera control integration
   - Health system foundation

3. **TrewaController.cs**
   - Trewa-specific implementation
   - Fast movement parameters
   - Player 1 input configuration

4. **BellaController.cs**
   - Bella-specific implementation
   - Tanky character parameters
   - Player 2 input configuration
   - Custom input handling for arrow keys

5. **SplitScreenManager.cs**
   - Dual camera setup
   - Viewport configuration
   - Camera assignment to players
   - Divider line rendering

6. **ChicoFinder.cs**
   - NPC behavior and animation
   - Proximity detection for both players
   - Win condition triggering
   - Celebration animation

7. **GameManager.cs**
   - Central game coordination
   - System initialization
   - Atmosphere setup
   - Entity spawning
   - Game state management
   - UI rendering

#### 📚 Documentation

- **README.md**: Complete project overview and feature list
- **SETUP_GUIDE.md**: Step-by-step Unity project setup
- **BUILD_INSTRUCTIONS.md**: Detailed build and deployment guide
- **QUICK_REFERENCE.md**: Controls, stats, and gameplay tips
- **ARCHITECTURE.md**: System design and technical documentation
- **CHANGELOG.md**: Version history (this file)

#### 🛠️ Technical Details

**Unity Version**
- Target: Unity 2021.3 LTS or newer
- Template: 3D Core

**Packages**
- Unity Input System (optional, legacy input used)
- Standard Unity modules (Terrain, Physics, UI)

**Performance**
- Optimized terrain generation (one-time cost)
- Instanced detail rendering
- Efficient character controllers
- Minimal per-frame overhead

**Code Quality**
- Fully commented scripts
- Modular, extensible design
- Clean separation of concerns
- Inspector-configurable parameters
- No hard-coded values

#### 🎮 Gameplay Features

**Win Condition**
- Both players must reach Chico simultaneously
- 5-unit detection radius around Chico
- Victory message with game time
- Restart option for new map

**Exploration**
- Large open world (1000x1000 units)
- Varied terrain with natural features
- Strategic spawn positioning (players start far apart)
- Hidden Chico location (random each game)

**Cooperative Mechanics**
- Requires both players to complete objective
- Complementary character abilities
- Split-screen encourages communication
- Shared victory condition

#### 🔧 Configuration Options

**Terrain Generator**
- Adjustable size, height, and detail
- Configurable noise parameters
- Variable tree/rock density
- Custom seed support

**Character Controllers**
- Tunable movement speed
- Adjustable jump height
- Configurable camera settings
- Customizable health values

**Split-Screen**
- Toggle divider line
- Adjustable FOV
- Configurable clip planes
- Orientation switching (horizontal/vertical)

**Game Manager**
- Fog enable/disable
- Fog color and density
- Spawn positioning mode
- Prefab override support

---

## Future Roadmap

### [1.1.0] - Planned
- [ ] Combat system (auto-attacking)
- [ ] Enemy waves and spawning
- [ ] XP and leveling system
- [ ] Character abilities

### [1.2.0] - Planned
- [ ] Power-up collectibles
- [ ] Multiple biomes
- [ ] Weather effects
- [ ] Day/night cycle

### [1.3.0] - Planned
- [ ] Save system
- [ ] Unlockable characters
- [ ] Achievement system
- [ ] Leaderboards

### [2.0.0] - Planned
- [ ] Online multiplayer
- [ ] Dedicated server support
- [ ] Matchmaking
- [ ] Cross-platform play

---

## Version History Summary

| Version | Date | Description |
|---------|------|-------------|
| 1.0.0 | 2024-10-15 | Initial release with core gameplay |

---

## Contributing

This is an open-ended project designed for learning and extension. Feel free to:
- Add new features
- Improve existing systems
- Optimize performance
- Enhance visuals
- Fix bugs

## Credits

**Original Concept**: Inspired by Vampire Survivors and classic split-screen games

**Characters**:
- Trewa (Border Collie)
- Bella (Labrador)
- Chico (Cat)

**Development**: Built with Unity 3D

---

**Thank you for playing DogQuest: TrewaAndBella! 🐕🐕🐱**
