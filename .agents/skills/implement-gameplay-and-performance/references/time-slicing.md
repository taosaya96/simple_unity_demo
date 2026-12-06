# 32 跨帧分摊 · Time slicing

[返回 Skill](../SKILL.md)

## 中文应用

- 用途：把允许延迟的计算分散到多帧
- 实现：按时间预算或轮转队列分批更新决策；移动和关键碰撞保持所需频率。
- 边界：需要公平性、优先级与最长等待；任务结果可能已经过时。
- 验收：负载尖峰下降，关键对象及时响应，低优先级任务不饿死。

## 原站说明与伪代码（本地文字快照）

Performance

Time slicing in game development

spread the work across frames

32spread the work across frames

Time slicing spreads expensive work over several frames instead of running all of it every frame. Here 192 agents are split into 8 buckets, and each frame only one bucket, the lit cell under the cost bar, picks a new target, while all of them keep moving every frame. At 60 fps each agent now re-decides 7.5 times a second instead of 60, and the frame drops back under the 16.67 ms budget.

prompt bit

Time-slice expensive AI updates by splitting agents into 4 to 8 buckets by index and running decisions like pathfinding or target selection for one bucket per frame, while movement and animation still update every frame.

When to use it

Use time slicing for decisions that do not need to run every frame, such as distant AI planning. Keep immediate reactions and movement on the cadence their gameplay requires.

Implementation example

Engine-neutral pseudocode. Adapt the functions and coordinate conventions to your engine.

```text
bucket = frameIndex % bucketCount
for agent in agents:
  if agent.id % bucketCount == bucket:
    agent.chooseTarget()
  agent.move(dt)
```

Common mistakes

Measure how much response delay the schedule adds. Give urgent tasks a separate budget, and avoid concentrating all expensive agents in the same bucket.

---
来源：Game Development Cheat Sheet，Nicolas Zullo。抓取日期：2026-11-02。源地址见本地来源清单的 time-slicing 项。本页保存正文与伪代码，不包含原站交互动画，也不保留站外推荐和社交导航。
