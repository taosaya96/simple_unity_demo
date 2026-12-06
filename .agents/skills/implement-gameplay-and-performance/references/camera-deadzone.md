# 14 镜头死区 · Camera deadzone

[返回 Skill](../SKILL.md)

## 中文应用

- 用途：允许目标在画面范围内自由移动
- 实现：定义屏幕空间死区；目标越界才跟随，再处理地图边界与传送。
- 边界：先确定镜头坐标系；平滑不能造成明显输入延迟感。
- 验收：死区内轻微移动不抖动，越界、反向与传送都可控。

## 原站说明与伪代码（本地文字快照）

Game feel

Camera deadzone in game development

let the player move first

14let the player move first

A camera deadzone is a box in the middle of the screen where the player can move while the camera stays still. When the player pushes past an edge, the camera moves just enough to keep them on that edge, so small steps and turnarounds leave the view steady. Here the camera holds still each time the player turns back and crosses the box.

prompt bit

Give the follow camera a deadzone: keep the camera still while the player is inside a centered box about a quarter of the screen wide, and when they cross an edge, move the camera by exactly how far they went past it.

When to use it

Use a deadzone when small player movements should not constantly move the view. Combine it with world bounds, and optionally a small look-ahead offset in the movement direction.

Implementation example

Engine-neutral pseudocode. Adapt the functions and coordinate conventions to your engine.

```text
offset = player.position - camera.position
excess.x = offset.x - clamp(offset.x, -halfWidth, halfWidth)
excess.y = offset.y - clamp(offset.y, -halfHeight, halfHeight)
camera.position += excess
```

Common mistakes

Clamp the final camera target to level bounds. If smoothing is added, distinguish the target deadzone from the lagging camera position to avoid oscillation near the edges.

---
来源：Game Development Cheat Sheet，Nicolas Zullo。抓取日期：2026-11-02。源地址见本地来源清单的 camera-deadzone 项。本页保存正文与伪代码，不包含原站交互动画，也不保留站外推荐和社交导航。
