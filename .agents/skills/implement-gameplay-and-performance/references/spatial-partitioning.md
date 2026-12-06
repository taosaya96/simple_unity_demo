# 30 空间划分 · Spatial partitioning

[返回 Skill](../SKILL.md)

## 中文应用

- 用途：缩小邻近对象查询的候选集
- 实现：按密度与尺寸选择网格、空间哈希或树；覆盖对象跨越的全部单元并去重。
- 边界：二维和三维邻域不同；超大对象不能漏查，最坏情况仍可能退化。
- 验收：跨单元边界、大物体、空场景和密集堆叠都不漏候选。

## 原站说明与伪代码（本地文字快照）

Performance

Spatial partitioning in game development

only test what is nearby

30only test what is nearby

Checking every pair of objects for collisions costs the square of the object count. The 48 objects here need 1,128 checks a frame, and 1,000 objects would need about 500,000. A spatial grid sorts objects into cells by position and tests each object only against objects in its own and neighbouring cells, which finds the same overlaps here with about 100 checks.

prompt bit

Use a uniform spatial grid for broad-phase collision with cells about twice the size of the largest object, rebuild it every frame, and test each object only against objects in its own cell and the 8 neighbouring cells.

When to use it

Use a grid or tree to narrow neighborhood and collision queries. Cell size should reflect object sizes and the query radius; there is no single best size for every game.

Implementation example

Engine-neutral pseudocode. Adapt the functions and coordinate conventions to your engine.

```text
cell = floor(position / cellSize)
grid[cell].add(object)
for neighborCell in cellsOverlapping(queryBounds):
  for candidate in grid[neighborCell]:
    runExactTest(candidate)
```

Common mistakes

The grid is a broad phase, not the collision test itself. Account for objects spanning multiple cells and deduplicate candidate pairs before the narrow phase.

---
来源：Game Development Cheat Sheet，Nicolas Zullo。抓取日期：2026-11-02。源地址见本地来源清单的 spatial-partitioning 项。本页保存正文与伪代码，不包含原站交互动画，也不保留站外推荐和社交导航。
