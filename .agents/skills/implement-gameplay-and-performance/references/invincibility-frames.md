# 18 无敌时间 i-frames · Invincibility frames

[返回 Skill](../SKILL.md)

## 中文应用

- 用途：在明确时间窗内过滤特定伤害
- 实现：以状态和截止时间控制伤害资格；区分攻击类型，并给低频、可替换的视觉提示。
- 边界：不要借关闭全部碰撞实现；谨慎处理闪烁与死亡状态。
- 验收：持续接触与多来源攻击不会绕过窗口，结束后正常受伤。

## 原站说明与伪代码（本地文字快照）

Game feel

Invincibility frames in game development

brief safety after each hit

18brief safety after each hit

Invincibility frames, or i-frames, are a window of 0.5 to 1 s after a hit during which the character ignores further damage. Without them, a bolt that overlaps the character for 9 frames deals damage on all 9, and three bolts empty the top health bar. The bottom character takes one hit, gets knocked back, and blinks for 1 s while the next bolt passes through without dealing damage.

prompt bit

Add invincibility frames: after the player takes damage, ignore all further damage for 0.5 to 1 s, blink the sprite on and off at about 10 Hz during that window, and apply a knockback impulse that pushes the player away from the damage source.

When to use it

Use a damage cooldown after a hit or during selected dodge frames. The visual feedback should communicate protection, while the damage system enforces it independently of sprite visibility.

Implementation example

Engine-neutral pseudocode. Adapt the functions and coordinate conventions to your engine.

```text
if incomingHit and invulnerability <= 0:
  health -= damage
  invulnerability = 0.75
invulnerability = max(0, invulnerability - dt)
visual.visible = invulnerability <= 0 or blinkPhase(time)
```

Common mistakes

Blinking alone does not prevent damage. Decide which damage types ignore invulnerability, and distinguish a per-target cooldown from preventing repeated hits by a single attack.

---
来源：Game Development Cheat Sheet，Nicolas Zullo。抓取日期：2026-11-02。源地址见本地来源清单的 invincibility-frames 项。本页保存正文与伪代码，不包含原站交互动画，也不保留站外推荐和社交导航。
