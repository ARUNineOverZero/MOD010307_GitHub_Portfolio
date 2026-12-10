# Shared Microgame Framework

## Purpose

The shared microgame framework provides a common life cycle, scene navigation and UI flow so each microgame does not need to implement its own start, end, win, lose or navigation handling. It creates the entry point for each game, allowing development to focus on the microgame itself.

## Framework Features

- Microgame life cycle
  - `Begin`
  - `Win`
  - `Lose`
  - `End`
- Session phases: Ready -> Playing -> Result
- Scene navigation
  - Return to menu
  - Replay
- Optional countdown timer via inheritance
- Common result UI section
- Base class for all microgames

## Architecture

| Component | Responsibility |
|---|---|
| `AMicrogameBehaviour` | Abstract base class. Provides `Begin`, `Win`, `Lose`, and `End`. Microgames inherit from this. |
| `MicrogameSession` | Manages the Ready -> Playing -> Result flow and the shared UI panels. No timer. |
| `CountDownMicrogameSession` | Extends `MicrogameSession` and adds a countdown timer that calls `Finish(false)` when it reaches zero. |
| `SceneNavigator` | Handles loading the main menu and replaying the current scene. |
| `TargetTapGame` | Example microgame used while building the framework. |

## Integration with Microgames

Each microgame has a control class that inherits from `AMicrogameBehaviour`. In `Begin`, the game receives the current `MicrogameSession` and can run base plus extended logic. When the game ends, it calls `Win()` or `Lose()`, which tells the session to show the result panel.

Games that need a timer use a `CountDownMicrogameSession` instead of the base `MicrogameSession`. Games that do not need a timer use the base session.

## AI-Supported Development

No generative AI was used to create the framework. The initial structure was based on the approach covered in class. Later, the timer was removed from the base `MicrogameSession` and moved into `CountDownMicrogameSession` so games could choose whether they needed a countdown.

**Relevant pull requests:**  
- [PR #3 – framework_development](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/pull/3)  
- [PR #19 – Added CountDownMicrogameSession](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/pull/19)

## Evaluation of AI Assistance

Not applicable — no AI assistance was used for the framework.