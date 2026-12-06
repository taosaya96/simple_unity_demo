# 24 固定时间步 · Fixed timestep

[返回 Skill](../SKILL.md)

## 中文应用

- 用途：用稳定步长推进物理模拟
- 实现：优先使用引擎物理循环；自建循环用累加器、最大追赶步数与渲染插值。
- 边界：明确积压时间的处理；固定步长本身不保证跨平台确定性。
- 验收：显示帧率变化和短卡顿时，物理结果与响应仍可接受。

## 原站说明与伪代码（本地文字快照）

Systems

Fixed timestep in game development

physics on a steady clock

24physics on a steady clock

A fixed timestep advances physics in constant slices, here 1/60 of a second, whatever the frame rate. Each frame adds its duration to an accumulator and runs as many slices as fit, carrying the rest to the next frame. The top spring steps by the raw frame time instead, so a short burst of 92 ms frames makes it gain energy and explode.

prompt bit

Run physics on a fixed 60 Hz timestep: add each frame's delta time to an accumulator capped at 0.25 s, step the simulation by 1/60 s while the accumulator holds at least that much, and draw objects interpolated between the last two physics states using the leftover fraction.

When to use it

Use a fixed timestep for repeatable physics updates and stable integration. Render interpolation smooths motion between ticks without changing the simulation’s tick rate.

Implementation example

Engine-neutral pseudocode. Adapt the functions and coordinate conventions to your engine.

```text
accumulator += min(frameSeconds, 0.25)
while accumulator >= step:
  previous = current
  current = simulate(current, step)
  accumulator -= step
render(lerp(previous, current, accumulator / step))
```

Common mistakes

If simulation takes longer than the time it advances, the backlog can grow without bound. Set a catch-up budget and an explicit policy for overload. A fixed timestep alone does not guarantee cross-machine determinism.

---
来源：Game Development Cheat Sheet，Nicolas Zullo。抓取日期：2026-11-02。源地址见本地来源清单的 fixed-timestep 项。本页保存正文与伪代码，不包含原站交互动画，也不保留站外推荐和社交导航。
