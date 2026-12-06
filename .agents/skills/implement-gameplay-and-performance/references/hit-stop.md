# 17 打击停顿／顿帧 · Hit stop

[返回 Skill](../SKILL.md)

## 中文应用

- 用途：命中时短暂停顿以强调接触
- 实现：按对象或明确的时间域冻结动作；输入、UI和需要保留的粒子继续处理。
- 边界：处理连击叠加与恢复；全局 timeScale 可能影响音频和联网。
- 验收：连续命中后必能恢复，暂停期间输入按规则保留。

## 原站说明与伪代码（本地文字快照）

Game feel

Hit stop in game development

freeze both fighters on impact

17freeze both fighters on impact

Hit stop pauses the attacker and the target for 50 to 100 ms when a hit lands. Without it, the blade crosses the target in 2 or 3 frames and the contact is hard to see. The bottom swing freezes for 120 ms, a bit longer than usual so you can see the gap in its timeline, while the sparks keep moving.

prompt bit

Add hit stop: when a hit lands, pause the animation and movement of the attacker and the target for 50 to 100 ms scaled by the damage, keep reading and buffering input during the pause, and keep UI and particles running at normal speed.

When to use it

Use a brief local freeze at the moment of contact to make an impact legible. Keep input collection active, and choose explicitly whether particles, camera motion, and UI continue during the freeze.

Implementation example

Engine-neutral pseudocode. Adapt the functions and coordinate conventions to your engine.

```text
onHit(damage):
  hitStopRemaining = durationFor(damage)
update(dt):
  readAndBufferInput()
  if hitStopRemaining > 0:
    hitStopRemaining -= dt
  else:
    updateFighters(dt)
```

Common mistakes

A global time scale can freeze menus, networking, or the timer that should end hit stop. Advance the stop timer with an unscaled clock and avoid repeatedly extending it from one persistent overlap.

---
来源：Game Development Cheat Sheet，Nicolas Zullo。抓取日期：2026-11-02。源地址见本地来源清单的 hit-stop 项。本页保存正文与伪代码，不包含原站交互动画，也不保留站外推荐和社交导航。
