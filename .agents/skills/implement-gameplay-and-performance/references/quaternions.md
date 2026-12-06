# 07 四元数旋转 · Quaternions

[返回 Skill](../SKILL.md)

## 中文应用

- 用途：组合和插值空间朝向
- 实现：使用引擎四元数 API；最短弧插值，恒角速度用旋转步进或角度计算。
- 边界：四元数乘法有顺序；反复固定系数 slerp 不代表恒角速度。
- 验收：跨越角度边界与接近半周旋转时无突跳。

## 原站说明与伪代码（本地文字快照）

3D & rendering

Quaternions in game development

rotations that take the short way

07rotations that take the short way

Euler angles store a rotation as three turns around the X, Y and Z axes, and blending those three numbers one by one sends the object on a detour. A quaternion stores the same rotation as four numbers, and slerp blends two of them along the shortest arc at a steady speed. Both ships turn between the same two orientations, and the nose trails show a 371° tumble on the left against a clean 143° arc on the right.

prompt bit

Store rotations as quaternions, combine them by multiplication, interpolate with slerp and negate one of the two when their dot product is below 0 so it takes the short way, and convert to Euler angles only for display or editor input.

When to use it

Use quaternions for camera turns, skeletal animation, and blending 3D orientations. They represent orientation, while angular velocity describes how quickly that orientation changes.

Implementation example

Engine-neutral pseudocode. Adapt the functions and coordinate conventions to your engine.

```text
a = normalize(startRotation)
b = normalize(targetRotation)
if dot(a, b) < 0: b = -b
rotation = slerp(a, b, clamp(elapsed / duration, 0, 1))
```

Common mistakes

Quaternion multiplication is order-dependent. Normalize after accumulated numerical drift, and do not interpret the four components as four independent angles.

---
来源：Game Development Cheat Sheet，Nicolas Zullo。抓取日期：2026-11-02。源地址见本地来源清单的 quaternions 项。本页保存正文与伪代码，不包含原站交互动画，也不保留站外推荐和社交导航。
