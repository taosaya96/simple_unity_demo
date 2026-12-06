# 31 重复绘制／像素覆盖成本 · Overdraw

[返回 Skill](../SKILL.md)

## 中文应用

- 用途：同一屏幕区域被反复处理的代价
- 实现：使用GPU工具定位透明层叠与填充瓶颈，减少无效面积或采用低分辨率效果缓冲。
- 边界：透明效果顺序与深度语义不能随意改变；不是只看粒子个数。
- 验收：相似视觉质量下GPU时间改善，边缘和合成没有明显瑕疵。

## 原站说明与伪代码（本地文字快照）

Performance

Overdraw in game development

the same pixel, shaded again

31the same pixel, shaded again

Overdraw is the number of times the GPU shades the same pixel in one frame. Transparent sprites cannot hide what is behind them, so every layer of a smoke stack is shaded, and large sprites close to the camera cost the most. The overdraw view counts the layers on each pixel, from blue for one layer to white for eight or more.

prompt bit

Reduce overdraw from transparent particles: cap how many can overlap, keep each sprite small on screen, trim sprite quads tightly around their visible pixels, and render heavy effects like smoke to a half-resolution buffer.

When to use it

Use an overdraw view to diagnose scenes with many transparent sprites, smoke layers, or UI surfaces. Large overlapping quads can be costly even when their textures look mostly empty.

Implementation example

Engine-neutral pseudocode. Adapt the functions and coordinate conventions to your engine.

```text
for effect in visibleEffects:
  effect.maxParticles = qualityBudget
  effect.spriteBounds = tightBounds
renderHeavySmokeToHalfResolutionTarget()
compositeSmoke()
```

Common mistakes

An alpha value of zero does not necessarily make fragment processing free. Tight geometry, fewer overlapping layers, and lower-resolution effects can matter more than reducing draw-call count.

---
来源：Game Development Cheat Sheet，Nicolas Zullo。抓取日期：2026-11-02。源地址见本地来源清单的 overdraw 项。本页保存正文与伪代码，不包含原站交互动画，也不保留站外推荐和社交导航。
