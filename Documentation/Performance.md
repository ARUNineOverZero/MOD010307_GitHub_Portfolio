# Performance Investigation and Optimisation

## Target

**Microgame or framework component investigated:** Connect Across  
**Target platform / emulator / device:** Unity Editor  
**Engine profiling or measurement tool used:** Unity Profiler

## Initial Observation

During a stress test of Connect Across using a much larger grid size, I noticed a significant frame drop when destroying blocks. After this, I set the grid height to 35 rows, which gave a good size on mobile and on the device itself. From there, I took a baseline reading of the game and looked for frames where performance changed when destroying a group of blocks.

## Baseline Measurement

| Measure | Before |
| --- | ---: |
| Frame time | 3.44 ms |
| CPU | 3.44 ms |
| GPU | -- |
| Memory | 3.68 GB |
| Allocations | 0 B |
| Draw calls | 668 |

![001](../Evidence/Performance/ConnectAcross/001.png)

## Block Destruction Measurement

| Measure | Before |
| --- | ---: |
| Frame time | 3.21 ms |
| CPU | 3.21 ms |
| GPU | -- |
| Memory | 3.68 GB |
| Allocations | 25.0 KB |
| Draw calls | 564 |

![002](../Evidence/Performance/ConnectAcross/002.png)

## Analysis

The spike frames showed allocations inside `DestroyBlocksBelow` and the related gravity methods. Temporary lists were being created every time a group of blocks was destroyed. These allocations were the main source of the visible frame-time increase.

`ProfilerMarker`s were added to `GridView` so the destruction path could be located quickly in the profiler. A `Debug.Log` that printed `Time.frameCount` was also added inside `DestroyBlocksBelow` so the exact frame of the spike could be matched to the profiler timeline.

https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/90c9efe0d8c0defd2810c8322301211bc041ec08/MobileGameProject/Assets/Scripts/ConnectAcross/GridView.cs#L52

`destroyBlocksBelowMarker` wraps the `DestroyBlocksBelow()` method (the `Debug.Log` is only for developer reference).  
https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/90c9efe0d8c0defd2810c8322301211bc041ec08/MobileGameProject/Assets/Scripts/ConnectAcross/GridView.cs#L317-L359

![003](../Evidence/Performance/ConnectAcross/003.png)  
**Commit:** [94347d1](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/commit/94347d1efe7a97bcc27c97739251374f61d680ce)

## Change Implemented

Added buffers to `GridView` so the lists used during block destruction and gravity application no longer allocate every time a group is cleared. The buffers are reused instead of creating new lists.

Declaration of `_destroyBuffer` and `_groupBuffer` as fields so they are not collected when the method ends.  
https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/a904ca07b4006a8524af6890025278a1407c2957/MobileGameProject/Assets/Scripts/ConnectAcross/GridView.cs#L41-L42

Reusing `_destroyBuffer` inside `DestroyBlocksBelow()`.  
https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/a904ca07b4006a8524af6890025278a1407c2957/MobileGameProject/Assets/Scripts/ConnectAcross/GridView.cs#L317-L359

Reusing `_groupBuffer` inside the gravity method so connected blocks can be moved without allocating a new list.  
https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/blob/a904ca07b4006a8524af6890025278a1407c2957/MobileGameProject/Assets/Scripts/ConnectAcross/GridView.cs#L373-L405

**Commit Hash:** [a904ca0](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/commit/a904ca07b4006a8524af6890025278a1407c2957)  
**Pull Request:** [PR #28 – CA profiling](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/pull/28)

## Results

| Measure | Before | After | Difference |
| --- | ---: | ---: | ---: |
| CPU | 5.81 ms | 3.15 ms | 2.66 ms |
| Allocations | 15.6 KB | 2.8 KB | 12.8 KB |

![003](../Evidence/Performance/ConnectAcross/003.png)  
**Commit Hash:** [94347d1](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/commit/94347d1efe7a97bcc27c97739251374f61d680ce)

![004](../Evidence/Performance/ConnectAcross/004.png)

## Evaluation

Reusing the buffers removed most of the allocations that occurred when blocks were destroyed. The measured CPU time on those frames dropped and the short spikes became less noticeable, although the time still varies with the size of the group being destroyed and the amount of gravity work that follows.

The change was worthwhile, but not essential at the grid size used for the phone. On the target device, the spikes could have been ignored. If the game moved to PC or a tablet, or allowed the player to set a larger grid size, the buffers would help keep frame time consistent at a small memory cost and with less garbage collection.

## Further Work

- Repeat the before/after capture on a physical Android device.
- Investigate the cost of `RefreshCellColor`, as it loops over every block each frame and sets the colour even if it has not changed. This works for 35 vertical blocks, but at a larger scale it has an impact on performance.