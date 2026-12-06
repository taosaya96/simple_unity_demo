# 06 公告板朝向 · Billboarding

[返回 Skill](../SKILL.md)

## 中文应用

- 用途：让平面元素随观察方向调整朝向
- 实现：区分始终面向屏幕的血条与仅绕竖轴旋转的树木；使用实际渲染摄像机。
- 边界：多摄像机、父节点缩放与背面可见性需要单独处理。
- 验收：环绕观察时标签可读，竖直元素不向地面倾倒。

## 原站说明与伪代码（本地文字快照）

3D & rendering

Billboarding in game development

always turn to face the camera

06always turn to face the camera

A billboard is a flat quad that is rotated every frame to face the camera. Health bars, damage numbers, name tags and distant trees are billboards, so they read the same from any angle. In the demo, the left health bar is fixed to its character and turns edge on or mirrored, while the right one stays readable.

prompt bit

Make the health bars and name tags billboards: each frame, set each quad's world rotation to the camera's rotation so it faces the screen, and for trees and other upright sprites rotate only around the Y axis so they stay vertical.

When to use it

Use billboards for floating labels, damage numbers, and sprites that should face the camera. Choose between full camera-facing rotation and a constrained upright billboard for trees or characters.

Implementation example

Engine-neutral pseudocode. Adapt the functions and coordinate conventions to your engine.

```text
label.worldRotation = camera.worldRotation
// Upright alternative:
direction = camera.position - tree.position
direction.y = 0
tree.lookAlong(normalize(direction))
```

Common mistakes

Copying a world-space camera rotation into a local-space child transform can produce the wrong orientation. Account for the parent transform and your quad’s forward axis.

---
来源：Game Development Cheat Sheet，Nicolas Zullo。抓取日期：2026-11-02。源地址见本地来源清单的 billboarding 项。本页保存正文与伪代码，不包含原站交互动画，也不保留站外推荐和社交导航。
