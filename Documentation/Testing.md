# Testing and Debugging

This document records representative evidence of testing and debugging across the microgame collection.

Testing should focus on meaningful risks, behaviours and edge cases rather than producing a large generic checklist.

## Testing Practice While Developing

All microgames were tested continuously during development rather than only at the end. After each meaningful change I ran the game and checked the Unity Console for errors or warnings.

When an exception occurred I used the console link to jump to the relevant line. If the error message alone did not explain the problem, I placed breakpoints and stepped through the code (step into, step over, step out) while using watches and the Locals window to inspect variable values at that moment. Conditional breakpoints were used when I needed to stop only under specific conditions

`Debug.Log` was used to output key values during play, and the Inspector was used to watch live values on components when a continuous log would have been too noisy. The same process was applied across all four microgames.

## Testing Overview

| Microgame / System | Test Focus | Technique Used | Result |
| --- | --- | --- | --- |
| ConnectAcross | NullReferenceException in block setup | Rider debugger (breakpoints, Locals, conditional breakpoints) | Fixed constructor field assignment |
| Drag Racer | Crash when shifting without clutch | Playtest report code investigation of gear logic | Fixed gear stick and vehicle sync, Neutral shifts always allowed |
| Pinball Breakout | Ball X velocity clamped too aggressively | Code investigation + playtesting | Split into separate `_maxXVelocity` and `_maxZVelocity` so axes no longer limit each other |


Techniques may include structured playtesting, Unity Console / engine diagnostics, IDE breakpoints, watches, logging, assertions, automated tests, unit tests, device testing and peer testing.

## Debugging Example 1

### Problem

A `NullReferenceException` occurred in `ConnectAcrossGame.SetBlock()` when a `DestructionBlock` was selected.

### Reproduction

Play the ConnectAcross microgame until a DestructionBlock is spawned. The exception appears in the Unity Console on the line that accesses `_activeBlock.Columns` or `Rows`.

### Diagnosis

Attached the Rider 2026.1.4 debugger. Used a conditional breakpoint (`_activeBlock is DestructionBlock`) and stepped into the constructor. Locals showed the `shape` parameter held a value while the private `_shape` field remained null.

### Cause

The constructor was written as `shape = shape;` which assigned the parameter to itself and left the field uninitialised.

### Fix

Changed the assignment to `_shape = shape;`. Also removed an unnecessary override of the indexer that was throwing because it was not implemented.

### Validation

Re-ran the microgame with the debugger attached. Locals confirmed `_shape` was populated and `Columns`/`Rows` returned values. No further NullReferenceException occurred.

### Repository Evidence

**Commit:** [218cf39](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/commit/218cf391e20c4bd882a55a52432667c1a55bf760)  
**IDE:** JetBrains Rider 2026.1.4  
**Supporting evidence:**  
Unity Console showing a `NullReferenceException` in `ConnectAcrossGame.SetBlock()` at line 173.  
![001](./../Evidence/Testing/ConnectAcross/Images/001/001.png)

The `SetBlock` method in the `ConnectAcrossGame` class where the exception occurs.  
![002](./../Evidence/Testing/ConnectAcross/Images/001/002.png)

Attaching the debugger to the Unity Editor.  
![003](./../Evidence/Testing/ConnectAcross/Images/001/003.png)

Enabling Debug Mode so the debugger can attach.  
![004](./../Evidence/Testing/ConnectAcross/Images/001/004.png)

Breakpoint placed on the line that accesses `_activeBlock`.  
![005](./../Evidence/Testing/ConnectAcross/Images/001/005.png)

Debugger hover showing a valid `FallingBlock` with its shape populated.  
![006](./../Evidence/Testing/ConnectAcross/Images/001/006.png)

Stepping through the code to inspect values.  
![007](./../Evidence/Testing/ConnectAcross/Images/001/007.png)

Showing the line passes without error.  
![008](./../Evidence/Testing/ConnectAcross/Images/001/008.png)

Adding the condition `_activeBlock is DestructionBlock` to the breakpoint so it breaks only if true.  
![009](./../Evidence/Testing/ConnectAcross/Images/001/009.png)

Debugger hover on a `DestructionBlock` showing `_shape` is `null`. Accessing `Columns` or `Rows` throws the `NullReferenceException`.  
![010](./../Evidence/Testing/ConnectAcross/Images/001/010.png)

Stepping into the executing code to see where the error originates.  
![011](./../Evidence/Testing/ConnectAcross/Images/001/011.png)

Using locals to investigate the `_shape` field.  
![012](./../Evidence/Testing/ConnectAcross/Images/001/012.png)

Adding a breakpoint to the constructor of `DestructionBlock`.  
![013](./../Evidence/Testing/ConnectAcross/Images/001/013.png)

Looking at locals confirming `shape` has a value but `_shape`  does not, also `Columns` and `Rows` are throwing exceptions.  
![014](./../Evidence/Testing/ConnectAcross/Images/001/014.png)

Fixed the constructor making `shape = shape;` which does nothing to `_shape = shape;` Stoped at breakpoint.  
![015](./../Evidence/Testing/ConnectAcross/Images/001/015.png)

Stepping out to check the objects values after construction.  
![016](./../Evidence/Testing/ConnectAcross/Images/001/016.png)

Outside of the constructor on the line right after.  
![017](./../Evidence/Testing/ConnectAcross/Images/001/017.png)

Peaking at the values inside of the `DestructionBlock` block, which confirms that `_shape` has a value while `Columns` and `Rows` are showing values.  
![018](./../Evidence/Testing/ConnectAcross/Images/001/018.png)

Returned to the conditional break point to check we are getting passed it now.  
![019](./../Evidence/Testing/ConnectAcross/Images/001/019.png)

Confirmed we are executing the rest of the code without exception.  
![020](./../Evidence/Testing/ConnectAcross/Images/001/020.png)

Realised we crashed hitting `public override BlockColor this[int column, int row]` due to not being implamented.  
![021](./../Evidence/Testing/ConnectAcross/Images/001/021.png)

Removed due to the base implamentation was all that was needed for the destruction block.  
![022](./../Evidence/Testing/ConnectAcross/Images/001/022.png)

## Debugging Example 2

### Problem

The game crashed or entered an invalid state when the player shifted gears without the clutch held above the required threshold.

### Reproduction

1. Start a Drag Racer run.
2. Without the clutch above 75%, drag the gear stick to a new gear (or attempt a shift that is rejected).
3. The gear stick and vehicle state become inconsistent, leading to a crash or broken behaviour.

### Diagnosis

Reported during playtesting. Investigation of the shift logic showed that rejected shifts did not correctly reset the gear stick, and shifting to Neutral was incorrectly blocked when the clutch was low. This left the visual gear stick and the vehicle’s actual gear out of sync.

### Cause

`TryShiftGear` rejected any shift (including Neutral) when the clutch was below 75%. The rejection event did not pass enough context for the gear stick to recover, and `ResetToNeutral` did not update the vehicle’s gear state.

### Fix

- Neutral shifts are now always allowed, even with low clutch.
- `OnShiftRejected` was changed to `UnityEvent<Vehicle>` so the gear stick receives the vehicle reference.
- `ResetToNeutral` now takes a `Vehicle` and calls `TryShiftGear(Gear.Neutral)` to keep the stick and vehicle in sync.

### Validation

After the change, attempting to shift without sufficient clutch no longer leaves the gear stick and vehicle out of sync. Neutral can be selected freely, and rejected shifts correctly reset the stick.

### Repository Evidence

**Issue:** [Crash when shifting without clutch](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/issues/21)  
**Commit:** [98d818b](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/commit/98d818bd1d14f37bb72f787ad88662c0441a8230)
**Supporting evidence:** [Raw response data](./DragRacer/Playtest/Drag%20Racer%20Playtest%20%E2%80%94%20Controls%20Feedback.xlsx)

## Debugging Example 3

### Problem

The ball x velocity didn't eat the whole of the max velocity meaning it would slow the ball down and ruin the experience of the game.

### Cause

A single `_maxVelocity` value was too low to be shared if the x velocity got to high it would kill the z axis speed.

### Fix

- Split velocity clamping into `_maxXVelocity` and `_maxZVelocity`, letting them both have speed that fun without effecting each other.

### Validation

Playtested the microgame. Ball speed stayed controllable and blocks appeared with the correct colour from the first frame.

### Repository Evidence

**Pull request:** [#34](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/pull/34)  
**Commit:** [6c3ac80](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/commit/6c3ac80)

### Repository Evidence

**Commit:**  
**Pull request:**  
**Supporting evidence:**  

## Regression Testing

Edit Mode unit tests were added for the Drag Racer leaderboard so ranking and placement logic could be checked automatically after changes.

- Added `MobileGameProject.asmdef` so the main scripts can be referenced by tests.
- Added `EditMode.Tests.asmdef` for the test assembly.
- Changed the core leaderboard helpers on `LeaderboardManager` to `static` so they can be called directly from tests without a scene or component instance:
  Returns whether a time is fast enough to appear on the leaderboard.  
  https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/38366470add72f42c3211de7810e46120b2047f3/MobileGameProject/Assets/Scripts/DragRacer/LeaderboardManager.cs#L100-L109

  Finds the first empty slot, or the slowest entry if the board is full.  
  https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/38366470add72f42c3211de7810e46120b2047f3/MobileGameProject/Assets/Scripts/DragRacer/LeaderboardManager.cs#L133-L151

  Returns the rank a time would receive, or `-1` if it does not place.  
  https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/38366470add72f42c3211de7810e46120b2047f3/MobileGameProject/Assets/Scripts/DragRacer/LeaderboardManager.cs#L229-L252

- Created `LeaderboardTest` using `[TestCase]` so each method runs multiple inputs against the static helpers:  
 Checks times that should and should not place on a full board, the first empty slot with 0, 3 and 9 entries filled, and that the correct rank (or `-1`) is returned.  
 https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/38366470add72f42c3211de7810e46120b2047f3/MobileGameProject/Assets/Tests/EditMode/DragRacer/LeaderboardTest.cs#L19-L62


**Pull request:** [#35](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/pull/35)  
**Commit:** [aaa00d4](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/commit/aaa00d4fd0787a1252b253fe1b496b65ea6e8147)

## Evaluation

Combining continuous developer playtesting, Unity Console checks and targeted IDE debugging tools caught most issues before they reached a playtester. One issue was still found early in the test because of a recent change to how the game worked. I was able to fix it and push another build during the session, so the tester could continue and give feedback on the rest of the game without working around the bug. The unit tests on the leaderboard gave a quick way to check that the functionality still worked after later changes, but I can see how they could have been added earlier and used throughout development.

One limitation of the testing (apart from the playtest) was that most of it was done on PC. This meant I sometimes had to guess whether a control would work before sending it to the device. Each device test required building an APK and installing it directly. Something like Unity Remote would have helped if I had taken the time to set it up.