# 16 加速与减速 · Acceleration and friction

[返回 Skill](../SKILL.md)

## 中文应用

- 用途：控制速度建立、刹停及反向过程
- 实现：将目标速度与当前速度分离；用加速度×dt 接近目标，分别配置地面和空中响应。
- 边界：不要把游戏手感减速与物理材质摩擦系数混为一谈。
- 验收：起步、松手和反向耗时符合设计，不同帧率下相近。

## 原站说明与伪代码（本地文字快照）

Game feel

Acceleration and friction in game development

speed builds up and bleeds off

16speed builds up and bleeds off

Acceleration and friction move the velocity toward the input speed by a set amount per second, instead of setting it in one frame. The bottom character reaches full speed in 0.2 s, stops 0.1 s after release, and brakes twice as hard when the input flips direction. The top character copies the input directly, so its speed trace is a square wave and it starts, stops and turns around in a single frame.

prompt bit

Give horizontal movement acceleration and friction: each frame move the velocity toward input times max speed with an acceleration that reaches max speed in 0.1 to 0.2 s, decelerate to a stop in about 0.1 s when no direction is held, use twice that deceleration when the input points against the current velocity, and halve both rates while airborne.

When to use it

Use acceleration to make movement build speed and deceleration to control how quickly the player stops. Different ground, air, and reversal rates can create distinct movement feel.

Implementation example

Engine-neutral pseudocode. Adapt the functions and coordinate conventions to your engine.

```text
target = inputAxis * maxSpeed
rate = acceleration if inputAxis != 0 else deceleration
if target * velocity.x < 0: rate = reversalRate
velocity.x = moveTowards(velocity.x, target, rate * dt)
```

Common mistakes

A controller’s deceleration setting is not necessarily physical friction. Use consistent units and test reversals, airborne steering, and slopes at several frame rates.

---
来源：Game Development Cheat Sheet，Nicolas Zullo。抓取日期：2026-11-02。源地址见本地来源清单的 acceleration-and-friction 项。本页保存正文与伪代码，不包含原站交互动画，也不保留站外推荐和社交导航。
