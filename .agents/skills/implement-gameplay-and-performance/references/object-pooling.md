# 19 对象池 · Object pooling

[返回 Skill](../SKILL.md)

## 中文应用

- 用途：复用频繁创建和销毁的实体
- 实现：测量分配后再引入池；约定获取、激活、重置、回收及容量不足策略。
- 边界：重置计时器、速度、事件订阅、目标和命中记录，防重复回收。
- 验收：反复生成回收无旧状态泄漏，池耗尽行为明确。

## 原站说明与伪代码（本地文字快照）

Systems

Object pooling in game development

allocate once, reuse forever

19allocate once, reuse forever

A pool creates a fixed set of objects once and reuses them instead of creating a new one for every bullet. In C# or JavaScript each discarded object becomes garbage, and the garbage collector pauses the game to clean it up. The top lane stalls on those pauses while the pooled lane recycles the same 14 slots.

prompt bit

Use an object pool for bullets and particles: preallocate the peak count up front, take an inactive instance and reset its fields on spawn, mark it inactive on death instead of destroying it, and log a warning if the pool ever runs out.

When to use it

Use a pool for objects with frequent spawn and despawn cycles, such as bullets or effects. Set a capacity policy: reject a spawn, recycle an old effect, or grow outside the time-critical path.

Implementation example

Engine-neutral pseudocode. Adapt the functions and coordinate conventions to your engine.

```text
bullet = pool.acquire()
if bullet:
  bullet.reset(position, velocity, lifetime)
  bullet.active = true
// On expiry:
pool.release(bullet)
```

Common mistakes

Reset every stateful field, including timers, targets, listeners, and visual flags. Pooling reduces allocation churn but does not make updating or drawing active objects free.

---
来源：Game Development Cheat Sheet，Nicolas Zullo。抓取日期：2026-11-02。源地址见本地来源清单的 object-pooling 项。本页保存正文与伪代码，不包含原站交互动画，也不保留站外推荐和社交导航。
