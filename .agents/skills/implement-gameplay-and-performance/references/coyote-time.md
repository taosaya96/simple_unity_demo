# 10 土狼时间／离地宽限 · Coyote time

[返回 Skill](../SKILL.md)

## 中文应用

- 用途：刚离开地面时仍允许短暂起跳
- 实现：记录最后可靠落地时刻；起跳资格可保留约 0.08–0.15 秒，成功后立即消费。
- 边界：宽限不能额外赠送二段跳；重生与传送要清理状态。
- 验收：刚离边可跳，超时不可跳，持续按住不重复触发。

## 原站说明与伪代码（本地文字快照）

Game feel

Coyote time in game development

a late jump that still counts

10a late jump that still counts

Coyote time lets the player still jump for a short window, usually 0.1 to 0.15 s, after running off a ledge. Players often press jump a few frames too late, and without the window the game ignores that press and they fall. Both runners here press jump at the same late moment, and only the one with coyote time clears the gap.

prompt bit

Add coyote time to the jump: track the time since the player last stood on the ground, allow a jump while it is under 0.12 s, and use up that window when the jump fires so the window cannot give a second jump.

When to use it

Use a short grace period when a platformer should accept a jump just after the player leaves a ledge. Keep it separate from jump buffering, which remembers an early button press.

Implementation example

Engine-neutral pseudocode. Adapt the functions and coordinate conventions to your engine.

```text
if grounded: grace = 0.12
else: grace = max(0, grace - dt)
if jumpPressed and grace > 0:
  velocity.y = jumpSpeed
  grace = 0
```

Common mistakes

Consume the grace period when a jump fires. Also prevent the takeoff frame from immediately refilling it from stale grounded state, or one press sequence may allow an extra jump.

---
来源：Game Development Cheat Sheet，Nicolas Zullo。抓取日期：2026-11-02。源地址见本地来源清单的 coyote-time 项。本页保存正文与伪代码，不包含原站交互动画，也不保留站外推荐和社交导航。
