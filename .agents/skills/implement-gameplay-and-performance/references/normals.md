# 02 表面法线 · Normals

[返回 Skill](../SKILL.md)

## 中文应用

- 用途：描述局部表面的朝向
- 实现：用归一化法线做反射、贴花朝向和坡度判定；坡度用 dot(n,up) 与 cos(最大坡角) 比较。
- 边界：统一坐标空间；非均匀缩放时正确变换法线。
- 验收：旋转或缩放物体后，反弹方向与可站立坡面仍正确。

## 原站说明与伪代码（本地文字快照）

3D & rendering

Normals in game development

which way a surface faces

02which way a surface faces

A normal is a unit vector that points straight out of a surface. Lighting compares it with the direction to the light, so in the demo the faces whose normal lines point at the bulb are bright. Gameplay code uses the same vector to bounce objects off walls and to tell a floor from a steep slope.

prompt bit

Use the surface normal from each collision or raycast hit: reflect the velocity around it for bounces, and count a surface as walkable floor only when the normal's up component is above 0.7, which is about 45 degrees.

When to use it

Use a surface normal to calculate lighting, orient a decal, reflect a projectile, or decide whether a slope counts as ground. Keep the normal and the vectors you compare it with in the same coordinate space.

Implementation example

Engine-neutral pseudocode. Adapt the functions and coordinate conventions to your engine.

```text
normal = normalize(hit.worldNormal)
walkable = dot(normal, worldUp) >= cos(maxSlopeAngle)
bounce = velocity - 2 * dot(velocity, normal) * normal
```

Common mistakes

A position vector is not a normal. Under non-uniform scale, transform normals with the inverse-transpose normal matrix, then normalize them again.

---
来源：Game Development Cheat Sheet，Nicolas Zullo。抓取日期：2026-11-02。源地址见本地来源清单的 normals 项。本页保存正文与伪代码，不包含原站交互动画，也不保留站外推荐和社交导航。
