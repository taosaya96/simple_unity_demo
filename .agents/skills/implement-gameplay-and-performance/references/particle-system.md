# 23 粒子系统 · Particle system

[返回 Skill](../SKILL.md)

## 中文应用

- 用途：以少量规则驱动大量短寿命视觉元素
- 实现：配置发射、寿命、速度、尺寸和透明度曲线；按设备设预算并优先复用引擎功能。
- 边界：粒子数量与像素覆盖率都要测；视觉随机数隔离于玩法随机数。
- 验收：效果结束能释放或回收，密集场景仍满足帧预算。

## 原站说明与伪代码（本地文字快照）

Systems

Particle system in game development

one emitter, many short lives

23one emitter, many short lives

A particle system spawns many short-lived sprites from one emitter and a handful of numbers: emission rate, lifetime, direction spread, speed, gravity and drag. Each particle also changes size and opacity over its own life. The sparks, smoke and confetti here are the same code with different numbers.

prompt bit

Build this as a particle system: one emitter with tunable emission rate, lifetime range, direction spread, initial speed range, gravity and drag, size and opacity curves over each particle's life, and particles taken from a fixed preallocated pool.

When to use it

Use one emitter configuration to produce many short-lived effects. Separate emission, simulation, and rendering so each can have its own budget and quality setting.

Implementation example

Engine-neutral pseudocode. Adapt the functions and coordinate conventions to your engine.

```text
spawnBudget += emissionRate * dt
while spawnBudget >= 1:
  spawnFromPool()
  spawnBudget -= 1
for particle in active:
  particle.velocity += gravity * dt
  particle.position += particle.velocity * dt
```

Common mistakes

A fixed number of spawns per rendered frame changes density with frame rate. Also cap live particles and transparent overlap; pooling cannot solve an overdraw bottleneck.

---
来源：Game Development Cheat Sheet，Nicolas Zullo。抓取日期：2026-11-02。源地址见本地来源清单的 particle-system 项。本页保存正文与伪代码，不包含原站交互动画，也不保留站外推荐和社交导航。
