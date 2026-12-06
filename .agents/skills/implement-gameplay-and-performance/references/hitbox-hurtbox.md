# 21 攻击判定框与受击框 · Hitbox and hurtbox

[返回 Skill](../SKILL.md)

## 中文应用

- 用途：分别描述施加和接收伤害的区域
- 实现：攻击活跃期启用判定；用攻击实例 ID 与目标 ID 去重，并记录命中规则。
- 边界：去重应按一次攻击或命中段；不要只用角色永久 ID。
- 验收：同一次挥击不多扣血，多段攻击和多个受击框按规则结算。

## 原站说明与伪代码（本地文字快照）

Systems

Hitbox and hurtbox in game development

what hits, what gets hit

21what hits, what gets hit

A hitbox is the area of an attack that deals damage, and it exists only during the attack's active frames. A hurtbox is the area of a character that can take damage. A hit lands only when the two overlap, so the defender's duck here makes every second swing miss.

prompt bit

Separate hitboxes from hurtboxes: enable each hitbox only during the attack's active frames, test it against the target's hurtboxes instead of sprite bounds, and register at most one hit per target per swing.

When to use it

Use separate attack and damage-receiving volumes when animation timing matters. A single attack instance should record which targets it already hit, independently from the defender’s invulnerability timer.

Implementation example

Engine-neutral pseudocode. Adapt the functions and coordinate conventions to your engine.

```text
if attack.isActive:
  for target in overlaps(attack.hitbox):
    if target not in attack.hitTargets:
      applyHit(target)
      attack.hitTargets.add(target)
```

Common mistakes

Reset the hit-target set for a new swing, not every frame. Sprite bounds often include empty space and usually make poor combat collision shapes.

---
来源：Game Development Cheat Sheet，Nicolas Zullo。抓取日期：2026-11-02。源地址见本地来源清单的 hitbox-hurtbox 项。本页保存正文与伪代码，不包含原站交互动画，也不保留站外推荐和社交导航。
