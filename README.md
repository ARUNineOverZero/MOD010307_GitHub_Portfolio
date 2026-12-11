# MOD010307 Mobile Game Programming

## Microgame Programming Portfolio

**Student ID:** 2413896  
**Module:** MOD010307 Mobile Game Programming  
**Engine / Version:** Unity 6.3 LTS (6000.3.17f1)  
**Programming Language:** C#  
**Final Release / Tag:** [v0.6.1](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/releases/tag/v0.6.1)    
**Final Commit:** [d1909c5c7f8527623cf820c335691d6c53181596](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/commit/d1909c5c7f8527623cf820c335691d6c53181596)

---

## About this repository

This repository contains my assessment work for MOD010307 Mobile Game Programming.

The project consists of four short mobile microgames developed within a shared framework. Each microgame focuses on a different area of game programming.

This repository also contains evidence of:

- programming knowledge and application;
- use of game-engine features;
- student-authored programming;
- testing and debugging;
- iterative development using Git and GitHub;
- performance profiling and optimisation;
- responsible use of generative AI where permitted.

The repository history, branches and pull requests form part of the assessment evidence.

---

## Core Programming Concepts – Mapping Table

| Concept | Script | Evidence (line-range permalink) |
|---|---|---|
| Variables & data types | `Waiter.cs` | https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/f1a21d7271666b0f34170513ca577b31a75446c8/MobileGameProject/Assets/Scripts/KitchenWaiter/Waiter.cs#L15-L21|
| Methods & parameters | `Table.cs` | https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/f1a21d7271666b0f34170513ca577b31a75446c8/MobileGameProject/Assets/Scripts/KitchenWaiter/Table.cs#L33-L52 https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/f1a21d7271666b0f34170513ca577b31a75446c8/MobileGameProject/Assets/Scripts/KitchenWaiter/Table.cs#L27-L31 |
| Conditions (selection) | `Block.cs` | https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/f1a21d7271666b0f34170513ca577b31a75446c8/MobileGameProject/Assets/Scripts/Pinball/Block.cs#L75-L81 |
| Classes & encapsulation | `PinballController.cs` | https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/f1a21d7271666b0f34170513ca577b31a75446c8/MobileGameProject/Assets/Scripts/Pinball/PinballController.cs#L6-L12 |
| Arrays & collections | `Grid.cs` | https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/f1a21d7271666b0f34170513ca577b31a75446c8/MobileGameProject/Assets/Scripts/ConnectAcross/Grid.cs#L33-L45 |
| Loops (iteration) | `GridView .cs` | https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/f1a21d7271666b0f34170513ca577b31a75446c8/MobileGameProject/Assets/Scripts/ConnectAcross/GridView.cs#L103-L118 |
| Vectors & maths | `Waiter.cs` | https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/f1a21d7271666b0f34170513ca577b31a75446c8/MobileGameProject/Assets/Scripts/KitchenWaiter/Waiter.cs#L36-L62 |
| Delta time | `Waiter.cs` | https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/f1a21d7271666b0f34170513ca577b31a75446c8/MobileGameProject/Assets/Scripts/KitchenWaiter/Waiter.cs#L58 |
| Physics, triggers & events | `Block.cs` | https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/f1a21d7271666b0f34170513ca577b31a75446c8/MobileGameProject/Assets/Scripts/Pinball/Block.cs#L21 https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/f1a21d7271666b0f34170513ca577b31a75446c8/MobileGameProject/Assets/Scripts/Pinball/BallReturn.cs#L10-L17 https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/f1a21d7271666b0f34170513ca577b31a75446c8/MobileGameProject/Assets/Scripts/Pinball/Block.cs#L73-L82 |
| Inheritance & overrides | `LightBlock.cs` |  https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/f1a21d7271666b0f34170513ca577b31a75446c8/MobileGameProject/Assets/Scripts/Pinball/LightBlock.cs#L7 https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/f1a21d7271666b0f34170513ca577b31a75446c8/MobileGameProject/Assets/Scripts/Pinball/LightBlock.cs#L36-L53 |
| Object lifecycle | `Ball.cs` | https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/f1a21d7271666b0f34170513ca577b31a75446c8/MobileGameProject/Assets/Scripts/Pinball/Ball.cs#L18-L39 |
| Input system | `PlayerInputHandler.cs` | https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/f1a21d7271666b0f34170513ca577b31a75446c8/MobileGameProject/Assets/Scripts/Pinball/PlayerInputHandler.cs#L71-L126 |
| State machines | `VehicleState.cs` and `Vehicle.cs` |  https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/f1a21d7271666b0f34170513ca577b31a75446c8/MobileGameProject/Assets/Scripts/DragRacer/VehicleState.cs#L5-L100 https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/f1a21d7271666b0f34170513ca577b31a75446c8/MobileGameProject/Assets/Scripts/DragRacer/Vehicle.cs#L82-L92|
| Algorithms | `GridView.cs` | [See microgame README for the flood-fill and line-clear implementations](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/f1a21d7271666b0f34170513ca577b31a75446c8/MobileGameProject/Assets/Scripts/ConnectAcross/GridView.cs#L361-L371) |

---

# Microgames

## 1. Movement and Control

**Game title:** Kitchen Waiter  
**Location:** [Microgame documentation](./Documentation/Microgames/01-Movement-Control/README.md)

**Main technical focus:**  
Player movement, navigation or aiming using input, vectors, delta time and game state.

- Mobile analogue stick input using touch contact and drag
- 2D physics-based character movement using delta time and fixed delta time updates
- Simple state handling for picking up the tray and table delivery

### Primary student-authored scripts

#### ./MobileGameProject/Assets/Scripts/KitchenWaiter
- [IPickUp](./MobileGameProject/Assets/Scripts/KitchenWaiter/IPickUp.cs)
- [KitchenWaiterGame](./MobileGameProject/Assets/Scripts/KitchenWaiter/KitchenWaiterGame.cs)
- [PlayerInputHandler](./MobileGameProject/Assets/Scripts/KitchenWaiter/PlayerInputHandler.cs)
- [Table](./MobileGameProject/Assets/Scripts/KitchenWaiter/Table.cs)
- [Tray](./MobileGameProject/Assets/Scripts/KitchenWaiter/Tray.cs)
- [Waiter](./MobileGameProject/Assets/Scripts/KitchenWaiter/Waiter.cs)

#### ./MobileGameProject/Assets/Scripts/Input/Virtual
- [AnalogueStick](./MobileGameProject/Assets/Scripts/Input/Virtual/AnalogueStick.cs)

#### ./MobileGameProject/Assets/Scripts/Input
- [APlayerInputHandler](./MobileGameProject/Assets/Scripts/Input/APlayerInputHandler.cs)
- [IVector2Value](./MobileGameProject/Assets/Scripts/Input/IVector2Value.cs)

#### ./MobileGameProject/Assets/Scripts
- [GameManager](./MobileGameProject/Assets/Scripts/GameManager.cs)
- [PlayArea](./MobileGameProject/Assets/Scripts/PlayArea.cs)

### Key pull requests

- [PR #8 – Virtual thumb stick](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/pull/8)
- [PR #9 – Tray and tables](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/pull/9)
- [PR #10 – KW scene setup](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/pull/10)

---

## 2. Physics and Interaction

**Game title:** Pinball Breakout  
**Location:** [Microgame documentation](./Documentation/Microgames/02-Physics-Interaction/README.md)

**Main technical focus:**  
Physics-based gameplay using forces, velocity, gravity, collisions, triggers or related systems.

- Tilted gravity via rotated `Physics.gravity` so the ball rolls downward towards the bat
- Flippers driven by torque on a `HingeJoint` (`AddTorque` with `ForceMode.VelocityChange`) for quick upward hits
- Bat movement with `Rigidbody.MovePosition` following touch/pointer input
- Ball velocity clamping and physics settings (bounce threshold, solver iterations, fixed timestep) to control roll, bounce and stability

### Primary student-authored scripts

#### ./MobileGameProject/Assets/Scripts/Pinball
- [Ball](./MobileGameProject/Assets/Scripts/Pinball/Ball.cs)
- [BallRelease](./MobileGameProject/Assets/Scripts/Pinball/BallRelease.cs)
- [BallReturn](./MobileGameProject/Assets/Scripts/Pinball/BallReturn.cs)
- [Bat](./MobileGameProject/Assets/Scripts/Pinball/Bat.cs)
- [Block](./MobileGameProject/Assets/Scripts/Pinball/Block.cs)
- [Flipper](./MobileGameProject/Assets/Scripts/Pinball/Flipper.cs)
- [LightBlock](./MobileGameProject/Assets/Scripts/Pinball/LightBlock.cs)
- [Lives](./MobileGameProject/Assets/Scripts/Pinball/Lives.cs)
- [PhysicsSettings](./MobileGameProject/Assets/Scripts/Pinball/PhysicsSettings.cs)
- [PinballController](./MobileGameProject/Assets/Scripts/Pinball/PinballController.cs)
- [PinballGame](./MobileGameProject/Assets/Scripts/Pinball/PinballGame.cs)
- [PlayerInputHandler](./MobileGameProject/Assets/Scripts/Pinball/PlayerInputHandler.cs)

#### ./MobileGameProject/Assets/Scripts/Pinball/Helpers
- [ColorBlocks](./MobileGameProject/Assets/Scripts/Pinball/Helpers/ColorBlocks.cs)

#### ./MobileGameProject/Assets/Scripts/Input
- [APlayerInputHandler](./MobileGameProject/Assets/Scripts/Input/APlayerInputHandler.cs)

#### ./MobileGameProject/Assets/Scripts
- [ACameraFitter](./MobileGameProject/Assets/Scripts/ACameraFitter.cs)
- [PerspectiveCameraFitter](./MobileGameProject/Assets/Scripts/PerspectiveCameraFitter.cs)
- [CameraTarget](./MobileGameProject/Assets/Scripts/CameraTarget.cs)

### Key pull requests

- [PR #17 – PB setup](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/pull/17)
- [PR #29 – PB input controls](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/pull/29)
- [PR #34 – Fix ball speed and block colour](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/pull/34)

---

## 3. Timing, State and Logic

**Game title:** Drag Racer  
**Location:** [Microgame documentation](./Documentation/Microgames/03-Timing-State-Logic/README.md)

**Main technical focus:**  
Timing, sequencing, changing game states, rules, success/failure conditions or reaction-based gameplay.

- Vehicle state machine with Enter, Update and Exit transitions driven by clutch thresholds and gear requests
  - Idle State
  - InGear State
  - Shifting State
- Gear shift sequencing that only succeeds when the clutch is engaged enough; otherwise, the shift is rejected
- Engine RPM, torque and speed calculations updated with delta time, based on throttle, clutch and current gear
- Game timer (stopwatch) started on `Begin` and stopped on `EndGame`, with success or failure decided by whether the run places on the leaderboard

### Primary student-authored scripts

#### ./MobileGameProject/Assets/Scripts/DragRacer
- [CameraFollow](./MobileGameProject/Assets/Scripts/DragRacer/CameraFollow.cs)
- [DragRacerGame](./MobileGameProject/Assets/Scripts/DragRacer/DragRacerGame.cs)
- [EngGameTrigger](./MobileGameProject/Assets/Scripts/DragRacer/EngGameTrigger.cs)
- [GearSelector](./MobileGameProject/Assets/Scripts/DragRacer/GearSelector.cs)
- [LeaderboardManager](./MobileGameProject/Assets/Scripts/DragRacer/LeaderboardManager.cs)
- [Pedal](./MobileGameProject/Assets/Scripts/DragRacer/Pedal.cs)
- [PlayerInputHandler](./MobileGameProject/Assets/Scripts/DragRacer/PlayerInputHandler.cs)
- [Vehicle](./MobileGameProject/Assets/Scripts/DragRacer/Vehicle.cs)
- [VehicleState](./MobileGameProject/Assets/Scripts/DragRacer/VehicleState.cs)
- [VehicleWheel](./MobileGameProject/Assets/Scripts/DragRacer/VehicleWheel.cs)

#### ./MobileGameProject/Assets/Scripts/DragRacer/UI
- [Gauge](./MobileGameProject/Assets/Scripts/DragRacer/UI/Gauge.cs)
- [GearShifter](./MobileGameProject/Assets/Scripts/DragRacer/UI/GearShifter.cs)

#### ./MobileGameProject/Assets/Scripts/Input
- [APlayerInputHandler](./MobileGameProject/Assets/Scripts/Input/APlayerInputHandler.cs)

#### ./MobileGameProject/Assets/Scripts
- [InstructionPanels](./MobileGameProject/Assets/Scripts/InstructionPanels.cs)

### Key pull requests

- [PR #18 – DR setup](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/pull/18)
- [PR #26 – DR leaderboard](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/pull/26)
- [PR #31 – Instruction panels](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/pull/31)
- [PR #35 – Dr/unit testing](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/pull/35)

---

## 4. Data, Collections and Algorithms

**Game title:** Connect Across  
**Location:** [Microgame documentation](./Documentation/Microgames/04-Data-Collections-Algorithms/README.md)

**Main technical focus:**  
Arrays, lists or other collections together with searching, sorting or ordered data.

- 2D array grid `BlockColor[,]` for storing block colours, with indexers and row-fullness checks
- Collections of predefined falling-block shapes `FallingBlock[][]` plus random selection and orientation
- Flood-fill search using a recursive depth-first search to collect and clear connected same-colour groups
- Line-clearing algorithm that shifts rows upward and applies group gravity so remaining blocks fall and stack

### Primary student-authored scripts

#### ./MobileGameProject/Assets/Scripts/ConnectAcross
- [AccelerometerTilt](./MobileGameProject/Assets/Scripts/ConnectAcross/AccelerometerTilt.cs)
- [AFallingBlock](./MobileGameProject/Assets/Scripts/ConnectAcross/AFallingBlock.cs)
- [ConnectAcrossGame](./MobileGameProject/Assets/Scripts/ConnectAcross/ConnectAcrossGame.cs)
- [Grid](./MobileGameProject/Assets/Scripts/ConnectAcross/Grid.cs)
- [GridView](./MobileGameProject/Assets/Scripts/ConnectAcross/GridView.cs)
- [PlayerInputHandler](./MobileGameProject/Assets/Scripts/ConnectAcross/PlayerInputHandler.cs)
- [ScreenBackground](./MobileGameProject/Assets/Scripts/ConnectAcross/ScreenBackground.cs)

#### ./MobileGameProject/Assets/Scripts/Input
- [APlayerInputHandler](./MobileGameProject/Assets/Scripts/Input/APlayerInputHandler.cs)

#### ./MobileGameProject/Assets/Scripts
- [InstructionPanels](./MobileGameProject/Assets/Scripts/InstructionPanels.cs)

### Key pull requests

- [PR #27 – ConnectAcross setup](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/pull/27)
- [PR #28 – CA profiling](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/pull/28)
- [PR #30 – CA rotation direction fix](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/pull/30)

---

# Shared Framework

See [Framework documentation](./Documentation/Framework.md).

The framework documentation explains how the microgames are connected and identifies any permitted AI-supported development used to create, review or integrate the framework.

### Primary shared / framework scripts

#### ./MobileGameProject/Assets/Scripts/Framework
- [AMicrogameBehaviour](./MobileGameProject/Assets/Scripts/Framework/AMicrogameBehaviour.cs)
- [CountDownMicrogameSession](./MobileGameProject/Assets/Scripts/Framework/CountDownMicrogameSession.cs)
- [MicrogameSession](./MobileGameProject/Assets/Scripts/Framework/MicrogameSession.cs)
- [SceneNavigator](./MobileGameProject/Assets/Scripts/Framework/SceneNavigator.cs)
- [TargetTapGame](./MobileGameProject/Assets/Scripts/Framework/TargetTapGame.cs)
- [TempSceneLoader](./MobileGameProject/Assets/Scripts/Framework/TempSceneLoader.cs)

### Key framework pull requests

- [PR #5 – Game scene setup](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/pull/5)
- [PR #7 – Framework prefab](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/pull/7)
- [PR #19 – Countdown session](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/pull/19)
- [PR #31 – Instruction panels](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/pull/31)

---

# Editor Extensions

See [Editor Extentsions documentation](./Documentation/EditorExtentsions.md).

Editor-only tools used to accelerate content creation and scene setup. These are not part of the runtime framework but support development of the microgames and shared systems.

### Asset Scatter

#### ./MobileGameProject/Assets/Editor/AssetScatter
- [AssetScatterWindow](./MobileGameProject/Assets/Editor/AssetScatter/AssetScatterWindow.cs)

### Utilities

#### ./MobileGameProject/Assets/Editor/Utilities
- [EditorComponentUtility](./MobileGameProject/Assets/Editor/Utilities/EditorComponentUtility.cs)

### SplineNetwork Editor Tool

#### Runtime support scripts

##### ./MobileGameProject/Assets/Scripts/SplineNetwork
- [Spline](./MobileGameProject/Assets/Scripts/SplineNetwork/Spline.cs)
- [SplineMath](./MobileGameProject/Assets/Scripts/SplineNetwork/SplineMath.cs)
- [SplineNodePrefab](./MobileGameProject/Assets/Scripts/SplineNetwork/SplineNodePrefab.cs)
- [SplineSegmentMeshBuilder](./MobileGameProject/Assets/Scripts/SplineNetwork/SplineSegmentMeshBuilder.cs)

##### ./MobileGameProject/Assets/Scripts/SplineNetwork/MeshUtils
- [CombineMesh](./MobileGameProject/Assets/Scripts/SplineNetwork/MeshUtils/CombineMesh.cs)

#### Editor implementation

##### Core
- [SplineEditor](./MobileGameProject/Assets/Editor/SplineNetwork/SplineEditor.cs)
- [SplineNodePrefabEditor](./MobileGameProject/Assets/Editor/SplineNetwork/SplineNodePrefabEditor.cs)
- [SplineShortcutContext](./MobileGameProject/Assets/Editor/SplineNetwork/SplineShortcutContext.cs)

##### Abstract Modules
- [AActions](./MobileGameProject/Assets/Editor/SplineNetwork/AbstractModules/AActions.cs)
- [ADrawer](./MobileGameProject/Assets/Editor/SplineNetwork/AbstractModules/ADrawer.cs)

##### Mesh Utils
- [CombineMeshEditor](./MobileGameProject/Assets/Editor/SplineNetwork/MeshUtils/CombineMeshEditor.cs)

##### SplineEditor Modules
- [SplineActions](./MobileGameProject/Assets/Editor/SplineNetwork/SplineEditorModules/SplineActions.cs)
- [SplineDrawer](./MobileGameProject/Assets/Editor/SplineNetwork/SplineEditorModules/SplineDrawer.cs)
- [SplineEditorSettings](./MobileGameProject/Assets/Editor/SplineNetwork/SplineEditorModules/SplineEditorSettings.cs)
- [SplineManipulator](./MobileGameProject/Assets/Editor/SplineNetwork/SplineEditorModules/SplineManipulator.cs)
- [SplineMeshDrawer](./MobileGameProject/Assets/Editor/SplineNetwork/SplineEditorModules/SplineMeshDrawer.cs)
- [SplineSelectionInfo](./MobileGameProject/Assets/Editor/SplineNetwork/SplineEditorModules/SplineSelectionInfo.cs)
- [SplineSelector](./MobileGameProject/Assets/Editor/SplineNetwork/SplineEditorModules/SplineSelector.cs)

##### SplineNodePrefab Modules
- [SplineNodePrefabActions](./MobileGameProject/Assets/Editor/SplineNetwork/SplineNodePrefabModules/SplineNodePrefabActions.cs)
- [SplineNodePrefabDrawer](./MobileGameProject/Assets/Editor/SplineNetwork/SplineNodePrefabModules/SplineNodePrefabDrawer.cs)
- [SplineNodePrefabManipulator](./MobileGameProject/Assets/Editor/SplineNetwork/SplineNodePrefabModules/SplineNodePrefabManipulator.cs)
- [SplineNodePrefabSelectionInfo](./MobileGameProject/Assets/Editor/SplineNetwork/SplineNodePrefabModules/SplineNodePrefabSelectionInfo.cs)
- [SplineNodePrefabSelector](./MobileGameProject/Assets/Editor/SplineNetwork/SplineNodePrefabModules/SplineNodePrefabSelector.cs)

### Key editor pull requests

- [PR #11 – PB/spline network](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/pull/11)
- [PR #12 – EditorComponentUtility](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/pull/12)
- [PR #20 – Asset scatter](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/pull/20)

---

# Testing and Debugging

See [Testing documentation](./Documentation/Testing.md).

---

# Performance and Optimisation

See [Performance investigation](./Documentation/Performance.md).

---

# Media

See [Media](Evidence/Media/README.md).

---

# References and Credits

See [References and Credits](./Documentation/References-and-Credits.md).

---

# Learning Outcome Evidence

| Learning Outcome | Main Evidence |
|---|---|
| LO1 – Programming knowledge and syntax | Microgame source code, Microgame READMEs and relevant pull requests |
| LO2 – Game-engine features and mobile framework | Shared framework, mobile input/UI and framework pull requests |
| LO3 – Student-authored mobile game components | Identified source files within the four microgames |
| LO4 – Testing simple game components | Testing documentation, commits, pull requests and supporting evidence |
| LO5 – Performance evaluation and optimisation | Performance investigation and profiler evidence |

---

# Build and Run Instructions

## Emulator

1. Open the Unity project (`MobileGameProject`) in Unity 6.3.
2. Open the **MainMenu** scene (`Assets/Scenes/MainMenu.unity`).
3. In the Game view, set the resolution to **1080 × 1920** (portrait) to match the mobile aspect ratio used during development.
4. Press Play.
5. From the main menu, select any of the four microgames. Each game starts on its Ready panel; press the on-screen button (or the corresponding input) to begin play.
6. On a PC, mouse and keyboard simulate touch:
   - Left mouse button / drag = primary touch and analogue stick movement
   - Right mouse button = secondary touch (used by Pinball flippers and other multi-touch controls)
   - Keyboard number keys 1–4 can be used where the project maps them to specific input actions (OnPointerPressed, OnDragRelease, etc.)

The shared framework handles navigation, so returning to the main menu or replaying a game works the same way in the editor as it does on a device.

## Physical Device

Android builds were generated and tested on a physical device during development (particularly for the Kitchen Waiter movement system and later microgames).

To run on an Android device:

1. Open the Unity project and switch the build target to **Android** (File → Build Settings).
2. Ensure the following scenes are included in the Build Settings scene list (MainMenu first):
   - MainMenu
   - GameOne
   - GameTwo
   - GameThree
   - GameFour
   - Empty
3. Configure Player Settings as required (package name, minimum API level, etc.).
4. Connect the device with USB debugging enabled.
5. Use **Build and Run**, or build an APK and install it manually.

Successful builds were confirmed to launch, navigate between games, and respond to touch input.

If physical-device testing was not possible, briefly state this here.

---

# Submission State

**Final Release / Tag:** [v0.6.1](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/releases/tag/v0.6.1)    
**Final Commit:** [d1909c5c7f8527623cf820c335691d6c53181596](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/commit/d1909c5c7f8527623cf820c335691d6c53181596)

The version identified above is the version submitted for assessment.

Any commits made after this point are not part of the submitted assessment unless otherwise agreed with the Module Leader.

---

# Unlinked Markdown Files (For Review)

The following `.md` files in this repository are not currently linked from any document:

## Evidence, Appendix and Credits
- [Evidence/Performance/README.md](./Evidence/Performance/README.md)
- [Evidence/Testing/README.md](./Evidence/Testing/README.md)
- [Evidence/Testing/ConnectAcross/Notes.md](./Evidence/Testing/ConnectAcross/Notes.md)
- [MobileGameProject/CREDITS.md](./MobileGameProject/CREDITS.md)

## Scratch / Helper Files
- [script-links.md](./script-links.md)
- [Something.md](./Something.md)

## GitHub Templates (Normally Unlinked)
- [.github/pull_request_template.md](./.github/pull_request_template.md)
- [.github/ISSUE_TEMPLATE/bug_report.md](./.github/ISSUE_TEMPLATE/bug_report.md)
- [.github/ISSUE_TEMPLATE/feature_request.md](./.github/ISSUE_TEMPLATE/feature_request.md)
