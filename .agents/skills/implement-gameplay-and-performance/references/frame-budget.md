# 28 帧时间预算 · Frame budget

[返回 Skill](../SKILL.md)

## 中文应用

- 用途：用毫秒衡量目标帧率的成本
- 实现：预算约为 1000/目标FPS 毫秒；分开测 CPU、GPU、尖峰与分位数，定位瓶颈后再改。
- 边界：CPU提交时间不等于GPU耗时；平均FPS会掩盖卡顿。
- 验收：目标设备同场景对比优化前后帧时间和高分位数。

## 原站说明与伪代码（本地文字快照）

Performance

Frame budget in game development

16.67 ms, and where it goes

2816.67 ms, and where it goes

At 60 fps the game has 16.67 milliseconds to finish each frame, and input, game logic, physics and rendering all share that time. A frame that takes longer misses the screen refresh, and the player sees a stutter. Measure how long each system takes and fix the largest one first, like the physics spikes that push frames over the red line here.

prompt bit

Before optimising, time input, update, physics and render every frame with performance.now(), show each one in milliseconds against the 16.67 ms budget for 60 fps, and optimise the largest one first.

When to use it

Use per-system timings to find which work exceeds the target frame duration. Measure representative heavy scenes and slow frames, not only the average FPS in an empty level.

Implementation example

Engine-neutral pseudocode. Adapt the functions and coordinate conventions to your engine.

```text
start = now()
updateSimulation()
simulationMs = now() - start
start = now()
submitRendering()
renderSubmissionMs = now() - start
```

Common mistakes

CPU submission time is not GPU execution time. Use GPU timings when available, inspect high-percentile frame times, and compare the same scene before and after an optimization.

---
来源：Game Development Cheat Sheet，Nicolas Zullo。抓取日期：2026-11-02。源地址见本地来源清单的 frame-budget 项。本页保存正文与伪代码，不包含原站交互动画，也不保留站外推荐和社交导航。
