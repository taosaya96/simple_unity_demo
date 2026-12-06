# 13 挤压与拉伸 · Squash and stretch

[返回 Skill](../SKILL.md)

## 中文应用

- 用途：通过形变增强速度和撞击感
- 实现：只变形视觉子节点；用接触点作支点，冲击后迅速恢复。
- 边界：不要连带缩放碰撞体；面积守恒与体积守恒是不同约束。
- 验收：落地形变时脚底不穿地，物理碰撞尺寸保持一致。

## 原站说明与伪代码（本地文字快照）

Game feel

Squash and stretch in game development

shape shows speed and impact

13shape shows speed and impact

Squash and stretch scales an object along its direction of motion. It stretches while it moves fast and flattens for a moment when it lands, and the other axis gets the inverse scale so its size looks constant. Both balls here follow the same bounce, and only the right one shows the speed and the impact in its shape.

prompt bit

Add squash and stretch to the sprite: scale it up to about 1.3 along its velocity when it moves fast, squash it to about 0.7 on landing and ease back to 1 within 0.15 s, give the other axis the inverse scale so its area stays constant, and pivot at the feet so it stays on the ground.

When to use it

Use a visual transform to emphasize velocity or landing impact. In 2D, applying an inverse scale to the other axis preserves area; in 3D, volume preservation needs compensation on two axes.

Implementation example

Engine-neutral pseudocode. Adapt the functions and coordinate conventions to your engine.

```text
stretch = 1.3
visual.scaleY = stretch
visual.scaleX = 1 / stretch
// Ease both values back to 1 after the impact.
```

Common mistakes

Keep collision shapes independent unless changing collision is intentional. Place the visual pivot at the contact point so a squash does not appear to slide the character through the floor.

---
来源：Game Development Cheat Sheet，Nicolas Zullo。抓取日期：2026-11-02。源地址见本地来源清单的 squash-and-stretch 项。本页保存正文与伪代码，不包含原站交互动画，也不保留站外推荐和社交导航。
