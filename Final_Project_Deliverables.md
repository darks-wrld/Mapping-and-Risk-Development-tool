# Project Deliverables: "Ghanaian Troll Game"

**Version:** 1.0
**Date:** 2025-09-29
**Description:** This document contains the complete technical specification, asset plans, code templates, and deployment guidelines for replicating "NOT A Troll Game" with a Ghanaian theme.

---

## Section 1: Gameplay Specification

### 1.1. Core Concept
A 2D side-scrolling "troll" platformer where the primary challenge is not skill, but memorizing and overcoming deceptive level design. The game is re-skinned with a Ghanaian visual and audio theme.

### 1.2. Player Controls & Physics
*   **Character:** A simple stickman figure.
*   **Controls:** On-screen buttons for `left`, `right`, and `jump`.
*   **Movement:** Standard horizontal movement. No acceleration/deceleration (instant start/stop).
*   **Jumping:** A fixed-height jump. Fall speed is constant (no realistic gravity acceleration).
*   **Wall Interaction:** The player can slide down walls and perform a "wall jump" to leap away from them.
*   **Actions:** The only player actions are moving and jumping.

### 1.3. Key "Troll" Mechanics
*   **Deceptive Terrain:** Platforms that disappear instantly on touch, fake exit portals that are traps.
*   **Hidden Traps:** Spikes, saws, or other hazards that are invisible or disguised until the player approaches or triggers them.
*   **Disguised Switches:** Interactive elements (e.g., a brick that can be touched to toggle a door) are part of the scenery and not obvious.
*   **Subverted Physics:** Certain zones may temporarily alter physics (e.g., reverse gravity, change player speed).

### 1.4. Core Game Loop
1.  **Spawn:** The player appears at the level's start point.
2.  **Navigate:** The player attempts to reach the exit portal.
3.  **Failure:** If the player touches a hazard, a "failure" sound effect plays immediately. The level instantly restarts.
4.  **Success:** If the player reaches the real exit portal, a "success" sound effect plays, and the game loads the next level.
5.  **Level Structure:** Each level is contained within a single, non-scrolling screen.

---

## Section 2: Level Data Format

Levels are defined in individual JSON files, allowing for easy creation and modification.

### 2.1. JSON Specification
*   **File Naming:** `level_###.json` (e.g., `level_001.json`).
*   **Root Object:** Contains level metadata and an array of `game_objects`.
*   **`game_objects` Array:** Each object has properties for position, scale, type, and an array of `triggers`.
*   **`triggers` Array:** Defines the interactive logic. An event (e.g., `ON_PLAYER_COLLISION_ENTER`) is linked to an action (e.g., `DISAPPEAR`).

### 2.2. Sample Level File (`level_001_v1.json`)
```json
{
  "version": 1,
  "changelog": "Initial level design.",
  "level_id": 1,
  "level_name": "The First Step",
  "next_level_id": 2,
  "failure_phrase": "Ah, the ground is not your friend!",
  "pseudorandom_seed": 42,
  "game_objects": [
    {
      "id": "player_start_01",
      "type": "PLAYER_START",
      "x": 100,
      "y": 500,
      "rotation": 0,
      "scale": { "x": 1, "y": 1 },
      "triggers": [],
      "properties": {}
    },
    {
      "id": "exit_portal_01",
      "type": "EXIT_PORTAL",
      "x": 980,
      "y": 150,
      "rotation": 0,
      "scale": { "x": 1, "y": 1 },
      "triggers": [],
      "properties": { "is_fake": false }
    },
    {
      "id": "platform_trap_01",
      "type": "PLATFORM_STATIC",
      "x": 540,
      "y": 600,
      "rotation": 0,
      "scale": { "x": 4, "y": 1 },
      "triggers": [
        {
          "event": "ON_PLAYER_COLLISION_ENTER",
          "action": "DISAPPEAR",
          "target_id": "platform_trap_01",
          "delay_ms": 0
        }
      ],
      "properties": {}
    }
  ]
}
```

---

## Section 3: Asset Specification

### 3.1. Art Direction: Ghanaian Theme
*   **Color Palette:** Rich, warm colors. Primary: Gold (`#FFD700`), Terracotta (`#E2725B`), Forest Green (`#228B22`). Accent with bright Kente cloth colors.
*   **Iconography:** Use Adinkra symbols as decorative elements on platforms, backgrounds, and UI.
*   **Character:** A stylized stickman wearing a Kente cloth pattern sash or a simplified "fugu" smock.
*   **Environment:** Backgrounds are stylized representations of Ghanaian locations (e.g., Accra skyline, Kakum canopy). Platforms are textured with wood, stone, or woven patterns.

### 3.2. Asset Naming Convention
`category_type_variant_state.png` (e.g., `player_stickman_ghanaian_jump.png`)

### 3.3. Asset List (Placeholders)
| Category | Type | Variant | State/Frame | Filename (Example) |
| :--- | :--- | :--- | :--- | :--- |
| **Player** | `stickman` | `ghanaian` | `idle`, `run_##`, `jump`, `wall_slide`, `death_burst_##` | `player_stickman_ghanaian_idle.png` |
| **Environment**| `platform` | `kente`, `wood`, `stone` | `default`, `cracked` | `env_platform_kente_default.png` |
| | `background`| `accra`, `kakum` | `day`, `night` | `env_background_accra_day.png` |
| **Traps** | `spikes` | `thorn` | `hidden`, `active` | `trap_spikes_thorn_active.png` |
| | `saw` | `metal` | `rotating_##` | `trap_saw_metal_rotating_01.png` |
| **Items** | `portal` | `adinkra` | `active_##`, `fake` | `item_portal_adinkra_active_01.png` |
| | `switch` | `loose_brick` | `off`, `on` | `item_switch_loose_brick_on.png` |
| **UI** | `button` | `left`, `right`, `jump` | `normal`, `pressed` | `ui_button_jump_normal.png` |
| | `icon` | `ad`, `iap`, `settings` | `default` | `ui_icon_ad_default.png` |
| | `font` | `main` | `regular` | `font_main_regular.ttf` |

---

## Section 4: Audio Specification

### 4.1. Audio Mapping File (`audio_mapping_v1.json`)
This file links game events to the provided audio URLs.
```json
{
  "version": 1,
  "changelog": "Initial mapping of user-provided TikTok URLs.",
  "global_settings": {
    "normalization_target_db": -3.0
  },
  "event_mapping": [
    {
      "event_name": "PLAYER_FAILURE",
      "playback_rule": "RANDOM",
      "audio_files": [
        { "url": "https://www.tiktok.com/music/original-sound-7379424763992623914", "start_offset_ms": 500 },
        { "url": "https://www.tiktok.com/music/original-sound-7453258629269474053", "start_offset_ms": 300 },
        { "url": "https://www.tiktok.com/music/original-sound-7427029368553540358", "start_offset_ms": 250 },
        { "url": "https://www.tiktok.com/music/original-sound-7369517805551536902", "start_offset_ms": 400 },
        { "url": "https://www.tiktok.com/music/original-sound-7356174627180350214", "start_offset_ms": 600 }
      ]
    },
    {
      "event_name": "LEVEL_SUCCESS",
      "playback_rule": "RANDOM",
      "audio_files": [
        { "url": "https://www.tiktok.com/music/CHABO-LP-ATASSA-7520364305641507640", "start_offset_ms": 100 },
        { "url": "https://www.tiktok.com/music/original-sound-7269708557011618565", "start_offset_ms": 200 },
        { "url": "https://www.tiktok.com/music/original-sound-Meme-Template-And-Sound-7496904090869238550", "start_offset_ms": 0 }
      ]
    },
    {
      "event_name": "SPECIAL_ALERT",
      "playback_rule": "SEQUENTIAL",
      "audio_files": [
        { "url": "https://www.tiktok.com/music/original-sound-7236531957113309954", "start_offset_ms": 150 }
      ]
    }
  ]
}
```

### 4.2. Legal Note on Audio
The usage of audio from TikTok is subject to TikTok's terms of service and the copyright of the original sound creators. For commercial release, you must ensure you have the necessary licenses or replace these sounds with royalty-free or custom-made alternatives.

---

## Section 5: Implementation Templates

The following code stubs provide the foundation for the game in both Unity and Godot.

### 5.1. Directory Structure
```
/ (root)
├── unity/
│   ├── Scripts/
│   │   ├── PlayerController.cs
│   │   ├── GameManager.cs
│   │   └── TrapController.cs
│   └── Tests/
│       └── EditMode/
│           └── GameManagerTests.cs
├── godot/
│   ├── scripts/
│   │   ├── PlayerController.gd
│   │   ├── GameManager.gd
│   │   └── TrapController.gd
│   └── tests/
│       └── test_level_parser.gd
├── levels/
│   └── level_001_v1.json
└── design/
    └── audio_mapping_v1.json
```

### 5.2. Unity (C#) Scripts
*   **`PlayerController.cs`**: Manages player input, movement, jumping, and wall sliding.
*   **`GameManager.cs`**: Manages game state, level loading from JSON, and win/loss conditions.
*   **`TrapController.cs`**: Generic component for handling trap logic based on trigger data.

### 5.3. Godot (GDScript) Scripts
*   **`PlayerController.gd`**: Manages player physics, input, and wall interactions using `CharacterBody2D`.
*   **`GameManager.gd`**: Autoload singleton for managing global state, level loading, and scene transitions.
*   **`TrapController.gd`**: `Area2D`-based node for detecting player interaction and executing trigger logic.

*(The full code for these files was provided in the previous step.)*

---

## Section 6: Quality Assurance & Testing

### 6.1. QA Plan
A mix of automated unit tests for core logic and manual, scripted playtesting for gameplay verification.

### 6.2. Sample Manual Test Cases
| Test ID | Category | Test Description | Expected Result |
| :--- | :--- | :--- | :--- |
| **TC-PHYS-01** | Physics | Verify Wall Jump | Player jumps away from the wall. |
| **TC-TRAP-01** | Trap | Verify Instant Disappearing Platform | Platform disappears on contact. |
| **TC-AUDIO-02**| Audio | Verify Failure Sound on Death | Failure sound plays instantly. |
| **TC-UI-01** | UI | Verify On-Screen Controls | Buttons move and jump the player correctly. |

### 6.3. Automated Test Snippets
*   **Unity (NUnit):** `GameManagerTests.cs` verifies that the level JSON parser correctly interprets data.
*   **Godot (GdUnit4):** `test_level_parser.gd` performs the same validation for the Godot implementation.

### 6.4. Playtesting Script
Testers are provided a script with level-specific actions to perform and a checklist to fill out, covering audio sync, control responsiveness, visual glitches, and the effectiveness of the "troll" mechanics.

---

## Section 7: Build, Deployment, and Submission

### 7.1. Build & Export Settings
*   **Resolution:** 1080x1920 (Portrait), UI scales with anchors.
*   **Physics Timestep:** 50Hz (0.02s fixed delta).
*   **Performance Budget:** 60 FPS, <100 draw calls, <150MB RAM.
*   **Android:** IL2CPP/ARM64 (Unity), ASTC compression, Proguard/R8 enabled.
*   **WebGL:** Brotli compression, exceptions disabled for performance.

### 7.2. Build Scripts (Command Line)
*   **Unity:** `/path/to/Unity -quit -batchmode -projectPath /path/to/project -executeMethod BuildScript.BuildAndroid`
*   **Godot:** `/path/to/godot --headless --export-release "Android" /path/to/build/output.apk`

### 7.3. App Store Submission Checklist
1.  [ ] **Finalize App ID & Version:** Set the final package name (e.g., `com.yourcompany.ghanatroll`) and version code.
2.  [ ] **Generate Production Keystore:** Create and back up the Android signing key.
3.  [ ] **Integrate Ad SDKs:** Add Unity Ads / AdMob SDKs and configure ad unit IDs.
4.  [ ] **Integrate IAP SDK:** Add Google Play Billing library for in-app purchases.
5.  [ ] **Create Store Graphics:** Prepare the required icons, feature graphics, and screenshots for Google Play.
6.  [ ] **Write Store Listing:** Draft the title, description, and privacy policy.
7.  [ ] **Confirm Audio Licenses:** Verify that all audio assets are licensed for commercial use.
8.  [ ] **Run Final QA Pass:** Complete a full run-through of the playtesting script on a release build.
9.  [ ] **Build Signed APK/AAB:** Generate the final, signed Android App Bundle.
10. [ ] **Upload to Google Play Console:** Create a new release and upload the AAB.

---

## Section 8: Legal Disclaimer

**Copyright and Intellectual Property:** This project is a replication of the gameplay mechanics of "NOT A Troll Game." The original game's source code, visual assets, and audio assets are the intellectual property of its respective creators. **Do not use any copyrighted assets from the original game.** All visual and audio assets for this project must be original creations, placeholders, or properly licensed. The user-provided TikTok audio links are subject to the platform's terms of service and copyright of the sound's creator; you are responsible for securing the necessary rights for their use in a commercial product. This plan proceeds under the assumption that gameplay mechanics themselves are not subject to copyright, but their expression is.