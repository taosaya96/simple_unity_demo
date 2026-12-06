# 27 带种子噪声／程序化生成 · Seeded noise

[返回 Skill](../SKILL.md)

## 中文应用

- 用途：让生成过程在指定规则下可复现
- 实现：固定 PRNG、噪声算法、种子和生成版本；分离随机流，分块生成可用坐标派生种子。
- 边界：种子只重建基础世界；存档还要保存玩家修改、进度和必要状态。
- 验收：同版本同种子结果一致，分块加载顺序变化不改变基础地形。

## 原站说明与伪代码（本地文字快照）

Systems

Seeded noise in game development

same seed, same world

27same seed, same world

Seeded noise builds a world from a seeded random number generator, so the same seed always rebuilds the same world and a save only needs to store that one number. The top strip picks each of its 64 column heights with Math.random, so it is jagged and different on every regenerate. The bottom strip sums 4 octaves of value noise from a seeded generator, so its hills are smooth, the same seed redraws them exactly over the dashed outline, and a new seed gives new hills.

prompt bit

Generate the world from a seeded PRNG such as mulberry32 feeding 2D Perlin or simplex noise with 3 to 5 octaves, each at double the frequency and half the amplitude of the one before, store the seed in the save file, and never call Math.random in world generation.

When to use it

Use a seeded generator for worlds that should rebuild from a small seed. Smooth noise gives nearby coordinates related values, while independent random samples create abrupt changes.

Implementation example

Engine-neutral pseudocode. Adapt the functions and coordinate conventions to your engine.

```text
height = 0
frequency = baseFrequency
amplitude = 1
for octave in range(4):
  height += noise(seed, x * frequency) * amplitude
  frequency *= 2
  amplitude *= 0.5
```

Common mistakes

Keep the algorithm and sampling order stable across saves. A shared sequential random stream can shift the whole world when one extra random call is inserted; coordinate-based sampling avoids that dependency.

---
来源：Game Development Cheat Sheet，Nicolas Zullo。抓取日期：2026-11-02。源地址见本地来源清单的 seeded-noise 项。本页保存正文与伪代码，不包含原站交互动画，也不保留站外推荐和社交导航。
