# Performance Investigation and Optimisation

## Target
**Microgame or framework component investigated:** ConnectAcross  
**Target platform / emulator / device:** Unity Editor
**Engine profiling or measurement tool used:** Unity Profiler

## Initial Observation

During a stress test of ConnectAcross while using a much higher grid size I noticed there was a significant frame drop when destroying blocks. After this I set the grid size to 35 vertically which allowed for a good size on mobile and on the device itself, because of this I took a baseline reading of the base game and looked for moments where there was a change upon destroying a grouped block.

## Baseline Measurement

| Measure | Before |
|---|---:|
| Frame time | 3.44ms|
| CPU | 3.44ms|
| GPU | --|
| Memory | 3.68gb|
| Allocations | 0b|
| Draw calls | 668|

![001](./../Evidence//Performance/ConnectAcross/001.png)

## Block Destruction Measurement

| Measure | Before |
|---|---:|
| Frame time | 3.21ms|
| CPU | 3.21ms|
| GPU | --|
| Memory | 3.68gb|
| Allocations | 25.0kb|
| Draw calls | 564|

![002](./../Evidence//Performance/ConnectAcross/002.png)

## Analysis
The spike frames showed allocations inside `DestroyBlocksBelow` and the related gravity methods. Temporary lists were being created every time a group of blocks was destroyed. These allocations were the main source of the visible frame-time increase.

`ProfilerMarker`s were added to `GridView` so the destruction path could be located quickly in the profiler. A `Debug.Log` that printed `Time.frameCount` was also added inside `DestroyBlocksBelow` so the exact frame of the spike could be matched to the profiler timeline.

https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/90c9efe0d8c0defd2810c8322301211bc041ec08/MobileGameProject/Assets/Scripts/ConnectAcross/GridView.cs#L52

`destroyBlocksBelowMarker` wraps the `DestroyBlocksBelow()` method (the `Debug.Log` is only for developer reference).  
https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/90c9efe0d8c0defd2810c8322301211bc041ec08/MobileGameProject/Assets/Scripts/ConnectAcross/GridView.cs#L317-L359

![003](./../Evidence/Performance/ConnectAcross/003.png)  
**Commit:** [94347d1](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/commit/94347d1efe7a97bcc27c97739251374f61d680ce)

## Change Implemented
Added buffers to the `GridView` so the lists used during block destruction and gravity application no longer allocate every time a group is cleared. The buffers are reused instead of creating new lists.

Declaration of `_destroyBuffer` and `_groupBuffer` as fields so they are not collected when the method ends.  
https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/a904ca07b4006a8524af6890025278a1407c2957/MobileGameProject/Assets/Scripts/ConnectAcross/GridView.cs#L41-L42

Reusing the `_destroyBuffer` inside `DestroyBlocksBelow()`.  
https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/a904ca07b4006a8524af6890025278a1407c2957/MobileGameProject/Assets/Scripts/ConnectAcross/GridView.cs#L317-L359

Reusing the `_groupBuffer` inside the gravity method so connected blocks can be moved without allocating a new list.  
https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/a904ca07b4006a8524af6890025278a1407c2957/MobileGameProject/Assets/Scripts/ConnectAcross/GridView.cs#L373-L405

**Commit Hash:** [a904ca0](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/commit/a904ca07b4006a8524af6890025278a1407c2957)  
**Pull Request:** [PR #28 – CA profiling](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/pull/28)

## Results

| Measure | Before | After | Difference |
|---|---:|---:|---:|
| CPU | 5.81ms | 3.15ms | 2.66ms |
| Allocations | 15.6kb| 2.8kb| 12.8kb |

![003](./../Evidence//Performance/ConnectAcross/003.png)
**Commit Hash:** [94347d1](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/commit/94347d1efe7a97bcc27c97739251374f61d680ce)

![004](./../Evidence//Performance/ConnectAcross/004.png)


## Evaluation
Reusing the buffers removed most of the allocations that occurred when blocks were destroyed. The measured CPU time on those frames dropped and the short spikes became less noticeable, although the time still varies with the size of the group being destroyed and the amount of gravity work that follows.

The change was worthwhile, but not essential at the grid size used for the phone. On the target device the spikes could have been ignored. If the game moved to PC, a tablet, or allowed the player to set a larger grid size, the buffers would help keep frame time consistent at a small memory cost and with less garbage collection.

## Further Work
- Repeat the before/after capture on a physical Android device.
- Invistigate the cost of `RefreshCellColor`  as it loops over every block each frame and sets the colour even if the colour hasn't changed, this works for the 35 vertical blocks but when increasing the scale it has an impact on performance.