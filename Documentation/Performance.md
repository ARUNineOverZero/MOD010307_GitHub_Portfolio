# Performance Investigation and Optimisation

## Target
**Microgame or framework component investigated:** ConnectAcross  
**Target platform / emulator / device:** Unity Editor
**Engine profiling or measurement tool used:** Unity Profiler

## Initial Observation

Talk about the spikes in the profiling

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

## GC Spike Measurement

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
Adding the markers and looking at the data behind the spike 

## Change Implemented
Explain what you changed and why.

**Pull Request:** [PR #28 – CA profiling](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/pull/28)

## Results

| Measure | Before | After | Difference |
|---|---:|---:|---:|
| CPU | 5.81ms | 3.15ms | 2.66ms |
| Allocations | 15.6kb| 2.8kb| 12.8kb |

![003](./../Evidence//Performance/ConnectAcross/003.png)
**Commit Hash:** [94347d1](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/commit/94347d1efe7a97bcc27c97739251374f61d680ce)

![004](./../Evidence//Performance/ConnectAcross/004.png)
**Commit Hash:** [a904ca0](https://github.com/ARUNineOverZero/MOD010307_GitHub_Portfolio/commit/a904ca07b4006a8524af6890025278a1407c2957)


## Evaluation
Was the optimisation worthwhile?

Consider actual performance improvement, responsiveness, memory use, battery-sensitive work, maintainability, code readability, development time and limitations of the measurements.

## Further Work
- 
