# 20 有限状态机 FSM · Finite state machine

[返回 Skill](../SKILL.md)

## 中文应用

- 用途：用显式状态和转换约束行为
- 实现：列出状态、事件、守卫和副作用；实现进入、更新、退出及非法事件策略。
- 边界：允许并行行为时分层或拆成多个状态机，不硬塞互斥状态。
- 验收：非法转换被拒绝，中断、死亡与复活路径完整。

## 原站说明与伪代码（本地文字快照）

Systems

Finite state machine in game development

one state at a time

20one state at a time

A finite state machine keeps a character in exactly one state and lists which events move it to which state. An event with no matching transition is ignored, like the attack pressed in mid air here. This replaces a pile of booleans like isJumping and isAttacking that can end up true at the same time.

prompt bit

Model the character with a finite state machine: one active state at a time, an explicit transition table keyed by state and event, events with no entry ignored, and enter, update and exit hooks on each state.

When to use it

Use a state machine when behavior has distinct modes and clear transitions. An explicit transition table makes it easier to see whether jumping, attacking, or taking damage is permitted.

Implementation example

Engine-neutral pseudocode. Adapt the functions and coordinate conventions to your engine.

```text
next = transitions[currentState].get(event)
if next exists:
  states[currentState].exit()
  currentState = next
  states[currentState].enter()
```

Common mistakes

Do not hide important transitions in unrelated flags. When movement and weapon states are independent, use separate state machines or a hierarchy instead of enumerating every possible combination.

---
来源：Game Development Cheat Sheet，Nicolas Zullo。抓取日期：2026-11-02。源地址见本地来源清单的 state-machine 项。本页保存正文与伪代码，不包含原站交互动画，也不保留站外推荐和社交导航。
