# 22 A* 寻路 · A* pathfinding

[返回 Skill](../SKILL.md)

## 中文应用

- 用途：结合已走代价与目标估计搜索路径
- 实现：依据移动规则设置边权与启发式；检查可达性、动态障碍及搜索预算。
- 边界：一致启发式或正确重开节点才有相应最优性保证；明确斜向穿角规则。
- 验收：起终点受阻、无路、绕路和动态封路均有明确结果。

## 原站说明与伪代码（本地文字快照）

Systems

A* pathfinding in game development

search that aims at the goal

22search that aims at the goal

A* searches a grid by always expanding the tile with the lowest cost so far plus an estimate of the distance left. The estimate steers the search towards the goal, so in this maze it expands about 40% fewer tiles than a blind search. As long as the estimate never overestimates, the path it returns is still the shortest.

prompt bit

Use A* on the navigation grid with a binary heap for the open set, g as the cost so far, a Manhattan heuristic for 4-way movement or octile for 8-way, ties on f broken towards lower h, and the path rebuilt from parent links when the goal is popped.

When to use it

Use A* when a unit needs a route through a graph of traversable positions. The graph handles where travel is possible; a separate movement controller follows the resulting route.

Implementation example

Engine-neutral pseudocode. Adapt the functions and coordinate conventions to your engine.

```text
open.push(start, priority = 0)
while open is not empty:
  current = open.popLowest()
  if current == goal: return reconstructPath(current)
  for next in neighbors(current):
    relaxEdge(current, next, cost + heuristic(next, goal))
```

Common mistakes

The heuristic must not overestimate remaining cost for the usual shortest-path guarantee. Match it to allowed movement, and prevent diagonal corner cutting if a unit cannot fit through that gap.

---
来源：Game Development Cheat Sheet，Nicolas Zullo。抓取日期：2026-11-02。源地址见本地来源清单的 pathfinding 项。本页保存正文与伪代码，不包含原站交互动画，也不保留站外推荐和社交导航。
