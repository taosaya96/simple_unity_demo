# 25 转向行为 · Steering behaviors

[返回 Skill](../SKILL.md)

## 中文应用

- 用途：持续修正速度以接近运动目标
- 实现：组合靠近、到达和分离；限制加速度和速度，自行积分时显式乘 dt。
- 边界：若用真实力，应通过质量求加速度；局部转向不代替全局寻路。
- 验收：到点不持续振荡，群体不挤作一点，帧率变化不改加速。

## 原站说明与伪代码（本地文字快照）

Systems

Steering behaviors in game development

nudge velocity toward a goal

25nudge velocity toward a goal

Steering behaviors move a unit by adding a force each frame that turns its current velocity toward a desired velocity, capped at a max force. Arrive lowers the desired speed inside a slowing radius, here the dashed circle, and separation pushes units apart when they get too close. On the left, eight units run at the target at full speed, overshoot it, flip back every frame and pile onto one point, while the eight on the right slow down and settle around it.

prompt bit

Move units with steering behaviors: each frame compute steering as desired velocity minus current velocity, clamp it to a max force of about 4 times the max speed per second, and add it to the velocity; for arrive, scale the desired speed by distance divided by a slowing radius of about 4 unit widths, and add separation that pushes away from each neighbour closer than about 2 unit widths, harder the closer it is.

When to use it

Use steering for smooth local movement toward a target or away from neighbors. Combine it with pathfinding when obstacles require route planning; steering alone can get trapped.

Implementation example

Engine-neutral pseudocode. Adapt the functions and coordinate conventions to your engine.

```text
desired = normalize(target - position) * desiredSpeed
steering = clampLength(desired - velocity, maxAcceleration)
velocity = clampLength(velocity + steering * dt, maxSpeed)
position += velocity * dt
```

Common mistakes

Limit both acceleration and speed. For arrival, reduce desired speed near the destination rather than repeatedly overshooting it at full speed.

---
来源：Game Development Cheat Sheet，Nicolas Zullo。抓取日期：2026-11-02。源地址见本地来源清单的 steering-behaviors 项。本页保存正文与伪代码，不包含原站交互动画，也不保留站外推荐和社交导航。
