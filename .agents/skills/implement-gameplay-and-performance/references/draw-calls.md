# 29 绘制调用与实例化 · Draw calls

[返回 Skill](../SKILL.md)

## 中文应用

- 用途：减少重复的 CPU 渲染提交工作
- 实现：在材质与网格兼容时采用实例化或批处理；统计各个渲染 pass 的真实提交数。
- 边界：不能保证一次实例化就总计一个调用；合并过大也可能损害剔除。
- 验收：调用与CPU成本下降，同时GPU成本、画面和剔除无明显回退。

## 原站说明与伪代码（本地文字快照）

Performance

Draw calls in game development

one call, four hundred crates

29one call, four hundred crates

A draw call is the CPU telling the GPU to draw one mesh, and the CPU spends time preparing each one. Instancing draws many copies of the same mesh and material in a single call, with a list of positions and rotations for the copies. The animation draws the same 400 crates both ways, and the count drops from 400 calls to 1.

prompt bit

Use GPU instancing for repeated objects that share one mesh and one material, so each group renders in a single draw call with a per-instance transform buffer, and merge static meshes that share a material into one mesh.

When to use it

Use instancing for many objects that share geometry and material. Batch compatible objects while preserving the visibility granularity needed to avoid drawing huge offscreen groups.

Implementation example

Engine-neutral pseudocode. Adapt the functions and coordinate conventions to your engine.

```text
for instance in visibleInstances:
  transforms.append(instance.worldMatrix)
instanceBuffer.upload(transforms)
drawInstanced(mesh, material, transforms.length)
```

Common mistakes

Reducing draw calls does not automatically reduce triangles, shader cost, or transparent overdraw. Measure the actual bottleneck and remember that material changes can split a batch.

---
来源：Game Development Cheat Sheet，Nicolas Zullo。抓取日期：2026-11-02。源地址见本地来源清单的 draw-calls 项。本页保存正文与伪代码，不包含原站交互动画，也不保留站外推荐和社交导航。
