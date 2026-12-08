# MOD010307 Mobile Game Programming

## Microgame Programming Portfolio

**Student ID:**  2413896  
**Module:** MOD010307 Mobile Game Programming  
**Engine / Version:** 6.3 LTS (60000.3.17f1)  
**Programming Language:** C#  
**Final Release / Tag:** **REMEMBER TO FILL THIS IN**  
**Final Commit:**  **REMEMBER TO FILL THIS IN**  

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

## Creating the Unity Project

After cloning this repository:

1. Open Unity Hub.
2. Create a new Unity 6 project.
3. Set the project name to `MobileGameProject`.
4. Set the project location to the root folder of this repository.
5. Unity should create the folder:

   `MobileGameProject/`

6. Confirm that the Unity project contains:

   - `MobileGameProject/Assets/`
   - `MobileGameProject/Packages/`
   - `MobileGameProject/ProjectSettings/`

7. Open the project in Unity and confirm that it runs correctly.
8. Commit the newly created Unity project files to the repository.
9. Delete this **Creating the Unity Project** section from the README once setup is complete.

> The Unity project may use a different suitable name if preferred. It should be created directly within the root of this repository rather than inside an additional manually-created project folder.

---

# Microgames

## 1. Movement and Control

**Game title:**  
**Location:** [Microgame documentation](./Documentation/Microgames/01-Movement-Control/README.md)

**Main technical focus:**  
Player movement, navigation or aiming using input, vectors, delta time and game state.

### Primary student-authored scripts

### ./MobileGameProject/Assets/Scripts
- [GameManager](./MobileGameProject/Assets/Scripts/GameManager.cs)
- [PlayArea](./MobileGameProject/Assets/Scripts/PlayArea.cs)

### ./MobileGameProject/Assets/Scripts/Input
- [APlayerInputHandler](./MobileGameProject/Assets/Scripts/Input/APlayerInputHandler.cs)
- [IVector2Value](./MobileGameProject/Assets/Scripts/Input/IVector2Value.cs)

### ./MobileGameProject/Assets/Scripts/Input/Virtual
- [AnalogueStick](./MobileGameProject/Assets/Scripts/Input/Virtual/AnalogueStick.cs)

### ./MobileGameProject/Assets/Scripts/KitchenWaiter
- [IPickUp](./MobileGameProject/Assets/Scripts/KitchenWaiter/IPickUp.cs)
- [KitchenWaiterGame](./MobileGameProject/Assets/Scripts/KitchenWaiter/KitchenWaiterGame.cs)
- [PlayerInputHandler](./MobileGameProject/Assets/Scripts/KitchenWaiter/PlayerInputHandler.cs)
- [Table](./MobileGameProject/Assets/Scripts/KitchenWaiter/Table.cs)
- [Tray](./MobileGameProject/Assets/Scripts/KitchenWaiter/Tray.cs)
- [Waiter](./MobileGameProject/Assets/Scripts/KitchenWaiter/Waiter.cs)

### Key pull requests

---

## 2. Physics and Interaction

**Game title:**  
**Location:** [Microgame documentation](./Documentation/Microgames/02-Physics-Interaction/README.md)

**Main technical focus:**  
Physics-based gameplay using forces, velocity, gravity, collisions, triggers or related systems.

### Primary student-authored scripts

_Add links to the scripts presented as evidence for this microgame._

### Key pull requests

_Add links to pull requests showing the development and refinement of this microgame._

---

## 3. Timing, State and Logic

**Game title:**  
**Location:** [Microgame documentation](./Documentation/Microgames/03-Timing-State-Logic/README.md)

**Main technical focus:**  
Timing, sequencing, changing game states, rules, success/failure conditions or reaction-based gameplay.

### Primary student-authored scripts

_Add links to the scripts presented as evidence for this microgame._

### Key pull requests

_Add links to pull requests showing the development and refinement of this microgame._

---

## 4. Data, Collections and Algorithms

**Game title:**  
**Location:** [Microgame documentation](./Documentation/Microgames/04-Data-Collections-Algorithms/README.md)

**Main technical focus:**  
Arrays, lists or other collections together with searching, sorting or ordered data.

### Primary student-authored scripts

_Add links to the scripts presented as evidence for this microgame._

### Key pull requests

_Add links to pull requests showing the development and refinement of this microgame._

---

# Shared Framework

See [Framework documentation](./Documentation/Framework.md).

The framework documentation should explain how the microgames are connected and identify any permitted AI-supported development used to create, review or integrate the framework.

---

# Testing and Debugging

See [Testing documentation](./Documentation/Testing.md).

Supporting screenshots, logs, recordings or other evidence may be stored in:

`Evidence/Testing/`

---

# Performance and Optimisation

See [Performance investigation](./Documentation/Performance.md).

Supporting profiler captures, measurements and related evidence may be stored in:

`Evidence/Performance/`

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

_Explain how the submitted project can be run using the emulator used during development._

For example:

1. Open the Unity project.
2. 
3. 

## Physical Device

_If physical-device testing was carried out, explain how the project can be built or run on the target device._

For example:

1. 
2. 
3. 

If physical-device testing was not possible, briefly state this here.

---

# Submission State

**Git tag / release:**  
**Commit hash:**  

The version identified above is the version submitted for assessment.

Any commits made after this point are not part of the submitted assessment unless otherwise agreed with the Module Leader.