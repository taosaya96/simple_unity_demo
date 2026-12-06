# 09 时间步长 dt · Delta time

[返回 Skill](../SKILL.md)

## 中文应用

- 用途：以时间而非帧数表达变化
- 实现：速度单位写成单位/秒；自行积分时乘秒数 dt，平滑使用与时间相关的系数。
- 边界：引擎若已积分不可再乘 dt；固定物理与显示帧分离。
- 验收：30/60/120 FPS 下，同样时长的位移和计时接近一致。

## 原站说明与伪代码（本地文字快照）

Game feel

Delta time in game development

move per second, not per frame

09move per second, not per frame

Delta time is how long the previous frame took, in seconds. Multiply every speed by it and the game runs at the same pace at 30 fps and at 240 fps. Here the frame rate dips from 60 to 14 fps, and the racer that moves a fixed amount per frame falls behind.

prompt bit

Make all movement frame-rate independent with delta time: multiply every speed by dt in seconds, add dt to every timer, smooth with 1 - exp(-k * dt) instead of a fixed lerp factor, and clamp dt to about 0.05 s so one long frame cannot teleport anything.

When to use it

Use elapsed seconds for movement speeds, cooldowns, and UI animation. A value in units per second needs one multiplication by elapsed seconds to become a displacement.

Implementation example

Engine-neutral pseudocode. Adapt the functions and coordinate conventions to your engine.

```text
dt = min(frameSeconds, 0.05)
position += velocity * dt
cooldown = max(0, cooldown - dt)
blend = 1 - exp(-smoothing * dt)
```

Common mistakes

Do not multiply by delta time twice. Clamping a long frame discards elapsed time, so fixed-step accumulation is a better fit for simulations that must account for that time.

---
来源：Game Development Cheat Sheet，Nicolas Zullo。抓取日期：2026-11-02。源地址见本地来源清单的 delta-time 项。本页保存正文与伪代码，不包含原站交互动画，也不保留站外推荐和社交导航。
