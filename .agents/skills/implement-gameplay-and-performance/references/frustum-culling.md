# 04 视锥剔除 · Frustum culling

[返回 Skill](../SKILL.md)

## 中文应用

- 用途：避免提交视野外的渲染对象
- 实现：使用引擎剔除；自定义渲染时，以包围体测试视锥，保守保留可能可见对象。
- 边界：渲染可见性与伤害、AI、联网等游戏逻辑分开。
- 验收：画外敌人仍正常行动，转动镜头时模型不突然缺失。

## 原站说明与伪代码（本地文字快照）

3D & rendering

Frustum culling in game development

skip what the camera cannot see

04skip what the camera cannot see

The frustum is the part of the world a camera can see, shaped like a pyramid with its tip cut off. Frustum culling tests each object's bounding volume against it and skips the objects outside, so the GPU spends no time on them. In the demo the camera turns, and only the boxes inside the cyan wedge are drawn solid.

prompt bit

Add frustum culling: each frame, build a frustum from the camera's projection and view matrices, test each object's bounding sphere against it, and skip both the draw and the animation update for objects fully outside.

When to use it

Use frustum culling to skip render work outside the camera view. It is different from occlusion culling, which also tries to skip objects hidden behind other objects.

Implementation example

Engine-neutral pseudocode. Adapt the functions and coordinate conventions to your engine.

```text
frustum = extractPlanes(projection * view)
for object in scene:
  if frustum.intersects(object.worldBounds):
    draw(object)
```

Common mistakes

An object origin can be outside the screen while part of its mesh is visible. Test conservative bounds, and update those bounds when animations or procedural geometry change.

---
来源：Game Development Cheat Sheet，Nicolas Zullo。抓取日期：2026-11-02。源地址见本地来源清单的 frustum-culling 项。本页保存正文与伪代码，不包含原站交互动画，也不保留站外推荐和社交导航。
