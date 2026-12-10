# Performance Investigation and Optimisation

## Target
**Microgame or framework component investigated:** ConnectAcross  
**Target platform / emulator / device:** Unity Editor
**Engine profiling or measurement tool used:** Unity Profiler

## Initial Observation
Profiling markers were added to track method execution time and frame details in ConnectAcross. The goal was to identify where time was being spent during gameplay and whether any methods were causing noticeable frame-time spikes.

## Baseline Measurement

| Measure | Before |
|---|---:|
| Frame time | 25.69|
| CPU | 25.69|
| GPU | --|
| Memory | |
| Allocations | |
| Draw calls | |
| Other | |

![001](./../Evidence//Performance/ConnectAcross/001.png)

## Analysis
Explain what the profiler or measurement suggested.

Where relevant, relate the problem to code structure, repeated work, data handling, allocations, rendering, physics, searching or sorting, algorithmic efficiency or Big O notation.

## Change Implemented
Explain what you changed and why.

**Relevant commit / pull request:**
- 

## Results

| Measure | Before | After | Difference |
|---|---:|---:|---:|
| | | | |
| | | | |

![002](./../Evidence//Performance/ConnectAcross/002.png)


## Evaluation
Was the optimisation worthwhile?

Consider actual performance improvement, responsiveness, memory use, battery-sensitive work, maintainability, code readability, development time and limitations of the measurements.

## Further Work
- 
