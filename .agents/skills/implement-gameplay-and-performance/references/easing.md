# 11 缓动 · Easing

[返回 Skill](../SKILL.md)

## 中文应用

- 用途：用曲线控制动画进度
- 实现：按 elapsed/duration 求归一化进度，选择符合动作的曲线并精确落到终点。
- 边界：适合表现层动画；不要任意覆写物理体位置。
- 验收：不同帧率下时长一致，终点无残差，取消或重播无跳变。

## 原站说明与伪代码（本地文字快照）

Game feel

Easing in game development

bend linear motion into curves

11bend linear motion into curves

An easing function maps linear progress from 0 to 1 onto a curve, so motion can slow down into its end point or overshoot and settle instead of moving at one constant speed. The plot on the left draws each curve, and each square on the right follows its curve over the same 1.5 seconds. Use it for any move with a known start, end and duration, such as a menu sliding in or a camera pan.

prompt bit

Replace linear tweens with easing: compute t = elapsed / duration clamped between 0 and 1, set position = lerp(start, end, easeOutCubic(t)), use about 0.3 s for UI moves, and switch to easeOutBack when the motion should overshoot slightly before settling.

When to use it

Use easing for a motion with a known start, target, and duration. Use a velocity-based controller instead when the target keeps moving or the object must react physically.

Implementation example

Engine-neutral pseudocode. Adapt the functions and coordinate conventions to your engine.

```text
t = clamp(elapsed / duration, 0, 1)
eased = 1 - pow(1 - t, 3)
position = start + (target - start) * eased
```

Common mistakes

Do not repeatedly replace the start value with the current position while using elapsed progress. That changes the curve. Some easing functions intentionally overshoot, so avoid them for bounded values.

---
来源：Game Development Cheat Sheet，Nicolas Zullo。抓取日期：2026-11-02。源地址见本地来源清单的 easing 项。本页保存正文与伪代码，不包含原站交互动画，也不保留站外推荐和社交导航。
