# 26 高速穿透 · Tunneling

[返回 Skill](../SKILL.md)

## 中文应用

- 用途：离散碰撞漏掉两次采样之间的接触
- 实现：依据物体尺寸与速度选择 CCD、射线、形状扫描或子步；取最早有效接触。
- 边界：有半径物体不能总当作点射线；薄墙和高速相对运动需单测。
- 验收：最高设计速度下，薄墙、斜面和运动目标不被漏检。

## 原站说明与伪代码（本地文字快照）

Systems

Tunneling in game development

fast objects skip through walls

26fast objects skip through walls

Tunneling happens when an object moves so far in one frame that it is in front of a wall before the step and behind it after, so a per frame overlap test never sees them touch. Here the bullet moves about 40 px per frame against a 6 px wall, and each dot marks one frame, slowed down. The top lane tests overlap only at the dots and lets the bullet through, while the bottom lane tests the whole segment between two dots and stops it at the wall.

prompt bit

For fast objects like bullets, test the swept path from last frame's position to the new one with a raycast or shape cast, or sub-step the physics so each step moves less than half the object's size, and turn on continuous collision detection for fast rigidbodies.

When to use it

Use swept collision detection for objects that can travel farther than a thin obstacle in one tick. A ray represents a point projectile; a sphere or capsule sweep represents an object with volume.

Implementation example

Engine-neutral pseudocode. Adapt the functions and coordinate conventions to your engine.

```text
next = position + velocity * dt
hit = sweepShape(shape, position, next)
if hit:
  position = hit.safePosition
  resolveImpact(hit)
else: position = next
```

Common mistakes

Increasing render FPS does not fix a physics system that still samples at a low rate. Choose continuous collision detection or substeps according to the object’s speed, size, and collision needs.

---
来源：Game Development Cheat Sheet，Nicolas Zullo。抓取日期：2026-11-02。源地址见本地来源清单的 tunneling 项。本页保存正文与伪代码，不包含原站交互动画，也不保留站外推荐和社交导航。
