# Testing Evidence

## General Testing and Debugging
All microgames were tested continuously during development rather than only at the end. After each meaningful change I ran the game and checked the Unity Console for errors or warnings.

In the case of an exception I used the console link to jump to the relevant line. If the error message alone did not explain the problem, I placed breakpoints and stepped through the code using step into, step over, and step out. While using watches and the locals window to inspect variable values at that moment. Conditional breakpoints were used when I needed to stop only under specific conditions.

`Debug.Log` was used to output values during play, and the Inspector was used to watch live values on components when a continuous log would get overcrowded.

The same process could be carried out in the event of undesired or unexpected behaviour.

## Playtest

**Build Version:** [0.3.9](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/releases/tag/v0.3.9)
**Commit Hash:** [604fb7e](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/commit/604fb7e6300c275b81fab54d899dd8563da974d4)
**Questionaire**
[Tester Questionair](https://forms.cloud.microsoft/Pages/ResponsePage.aspx?id=2sM1X645Mkaawa_C8l0oUsP4mOWARZpAvlhh0_KC5CxUQ1VCUTFIR1ZXVUpPRTNBVVQ4VVNVRUQ3Sy4u)

[Raw response data](./DragRacer/Playtest/Drag%20Racer%20Playtest%20—%20Controls%20Feedback.xlsx)

**Relevant Issues**
- [Crash when shifting without clutch](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/issues/21)
- [Control Feel & Precision](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/issues/22)
- [Pressure controls not immediately obvious](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/issues/23)
- [Pedal identity unclear on first look](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/issues/24)
- [Better starting instructions](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/issues/25)

## Debugging Unity & IDE Usage

### Constructor Field Assignment Bug in DestructionBlock
A `NullReferenceException` occurred in `ConnectAcrossGame.SetBlock()` because the `DestructionBlock` constructor was assigning the shape parameter to itself instead of the private field. The bug was diagnosed and fixed using the debugger.

Images were taken in the IDE detailed below:
**IDE:** JetBrains Rider 2026.1.4  
**Fixed in Commit:** [218cf39](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/commit/218cf391e20c4bd882a55a52432667c1a55bf760)

[218cf39](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/commit/218cf391e20c4bd882a55a52432667c1a55bf760)

Unity Console showing a `NullReferenceException` in `ConnectAcrossGame.SetBlock()` at line 173.
![001](./../Testing/ConnectAcross/Images/001/001.png)

The `SetBlock` method in the `ConnectAcrossGame` class where the exception occurs.
![002](./../Testing/ConnectAcross/Images/001/002.png)

Attaching the debugger to the Unity Editor.
![003](./../Testing/ConnectAcross/Images/001/003.png)

Enabling Debug Mode so the debugger can attach.
![004](./../Testing/ConnectAcross/Images/001/004.png)

Breakpoint placed on the line that accesses `_activeBlock`.
![005](./../Testing/ConnectAcross/Images/001/005.png)

Debugger hover showing a valid `FallingBlock` with its shape populated.
![006](./../Testing/ConnectAcross/Images/001/006.png)

Stepping through the code to inspect values.
![007](./../Testing/ConnectAcross/Images/001/007.png)

Showing the line passes without error
![008](./../Testing/ConnectAcross/Images/001/008.png)

Adding the condition `_activeBlock is DestructionBlock` to the breakpoint so it breaks only if true.
![009](./../Testing/ConnectAcross/Images/001/009.png)

Debugger hover on a `DestructionBlock` showing `_shape` is `null`. Accessing `Columns` or `Rows` throws the `NullReferenceException`.
![010](./../Testing/ConnectAcross/Images/001/010.png)

Stepping into the executing code to see where the error originates.
![011](./../Testing/ConnectAcross/Images/001/011.png)

Using locals to investigate the `_shape` field.
![012](./../Testing/ConnectAcross/Images/001/012.png)

Adding a breakpoint to the constructor of `DestructionBlock`
![013](./../Testing/ConnectAcross/Images/001/013.png)

Looking at locals confirming `shape` has a value but `_shape`  does not, also `Columns` and `Rows` are throwing exceptions.
![014](./../Testing/ConnectAcross/Images/001/014.png)

Fixed the constructor making `shape = shape;` which does nothing to `_shape = shape;` Stoped at breakpoint.
![015](./../Testing/ConnectAcross/Images/001/015.png)

Stepping out to check the objects values after construction.
![016](./../Testing/ConnectAcross/Images/001/016.png)

Outside of the constructor on the line right after.
![017](./../Testing/ConnectAcross/Images/001/017.png)

Peaking at the values inside of the `DestructionBlock` block, which confirms that `_shape` has a value while `Columns` and `Rows` are showing values.
![018](./../Testing/ConnectAcross/Images/001/018.png)

Returned to the conditional break point to check we are getting passed it now.
![019](./../Testing/ConnectAcross/Images/001/019.png)

Confirmed we are executing the rest of the code without exception.
![020](./../Testing/ConnectAcross/Images/001/020.png)

Realised we crashed hitting `public override BlockColor this[int column, int row]` due to not being implamented.
![021](./../Testing/ConnectAcross/Images/001/021.png)

Removed due to the base implamentation was all that was needed for the destruction block.
![022](./../Testing/ConnectAcross/Images/001/022.png)

## Unit Testing

**PR:** #35
**Commit Hashes:** [aaa00d4](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/pull/35/changes/aaa00d4fd0787a1252b253fe1b496b65ea6e8147)