# 01 射线检测 · Raycasting

[返回 Skill](../SKILL.md)

## 中文应用

- 用途：指定方向的命中查询
- 实现：定义起点、方向、距离和碰撞层；忽略自身，读取最近命中及其法线。
- 边界：摄像机瞄准与枪口遮挡分别检查；粗弹体考虑形状扫描。
- 验收：贴墙、擦边、自身遮挡、超距都应符合预期。

## 原站说明与伪代码（本地文字快照）

3D & rendering

Raycasting in game development

ask a line what it hits

01ask a line what it hits

A raycast sends an invisible line from a point in a direction and returns the first object it touches. The result holds the hit point, the distance and the surface normal, shown here as the pink dot and the yellow arrow. Games use it for hitscan guns, line of sight, mouse picking and ground checks.

prompt bit

Use a raycast for hit detection: cast from the muzzle along the aim direction with a max distance of 100 units and a layer mask that skips the shooter, take the closest hit, and use its point and surface normal to place the impact effect.

When to use it

Use a raycast for a hitscan weapon, a ground probe, or selecting a unit under the cursor. A ray has no thickness: use a shape cast when the projectile or character needs clearance.

Implementation example

Engine-neutral pseudocode. Adapt the functions and coordinate conventions to your engine.

```text
direction = normalize(target - origin)
hit = world.raycast(origin, direction, maxDistance, collisionMask)
if hit:
  placeImpact(hit.point, hit.normal)
```

Common mistakes

Keep the direction normalized, set a finite distance, and exclude the shooter. A raycast is a query; it does not move a rigid body or automatically apply damage.

---
来源：Game Development Cheat Sheet，Nicolas Zullo。抓取日期：2026-11-02。源地址见本地来源清单的 raycasting 项。本页保存正文与伪代码，不包含原站交互动画，也不保留站外推荐和社交导航。
