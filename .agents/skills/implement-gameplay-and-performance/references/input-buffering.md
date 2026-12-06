# 15 输入缓冲 · Input buffering

[返回 Skill](../SKILL.md)

## 中文应用

- 用途：保存短暂无法立即执行的操作
- 实现：给按下事件保存截止时间；条件满足时执行一次并消费，窗口可从约 0.08–0.15 秒调起。
- 边界：区分按下沿与长按；暂停、死亡和重生时清理旧输入。
- 验收：落地前预按能起跳，过期输入不触发，一次输入只执行一次。

## 原站说明与伪代码（本地文字快照）

Game feel

Input buffering in game development

an early press that still counts

15an early press that still counts

Input buffering remembers a button press for a short window, usually about 0.1 s, and performs the action on the first frame it becomes possible. Players often press jump a few frames before they land, and without a buffer the game drops that press because the character is still in the air. Both characters here press jump 0.08 s before landing, and only the one with a 0.1 s buffer jumps on the frame it touches down.

prompt bit

Add a jump input buffer: when the player presses jump, set a buffer timer to 0.1 s that counts down every frame, fire the jump on the first frame the player is grounded while that timer is above 0, and reset the timer to 0 when the jump fires so one press gives one jump.

When to use it

Use a short input buffer when an action should happen on the first eligible frame after a press. Jumping just before landing and queuing an attack near recovery are common uses.

Implementation example

Engine-neutral pseudocode. Adapt the functions and coordinate conventions to your engine.

```text
if jumpPressed: buffer = 0.1
else: buffer = max(0, buffer - dt)
if canJump and buffer > 0:
  jump()
  buffer = 0
```

Common mistakes

Consume the input once. A buffer is different from repeatedly reading a held button, and an excessively long window can trigger actions the player no longer expects.

---
来源：Game Development Cheat Sheet，Nicolas Zullo。抓取日期：2026-11-02。源地址见本地来源清单的 input-buffering 项。本页保存正文与伪代码，不包含原站交互动画，也不保留站外推荐和社交导航。
