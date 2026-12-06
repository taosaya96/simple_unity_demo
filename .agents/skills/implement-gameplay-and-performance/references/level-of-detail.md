# 03 细节层级 LOD · Level of detail

[返回 Skill](../SKILL.md)

## 中文应用

- 用途：按屏幕重要程度切换几何复杂度
- 实现：优先用引擎内置 LOD；按屏幕占比或距离分级，并增加切换迟滞或渐变。
- 边界：阈值依镜头和设备调节；保持剪影与材质一致。
- 验收：阈值附近往返不反复跳级，远景 GPU 成本下降。

## 原站说明与伪代码（本地文字快照）

3D & rendering

Level of detail in game development

cheap mesh when it is far

03cheap mesh when it is far

Level of detail, or LOD, swaps a model for a simpler version as it gets farther from the camera. A far object covers only a few pixels, so the extra triangles of the full mesh would not show and only cost GPU time. The rock in the demo drops from 1280 to 80 to 20 triangles as it crosses each distance line.

prompt bit

Add LOD to the props: build three versions at about 100%, 30% and 10% of the triangles, switch between them at set camera distances, and add a 10% hysteresis band so a mesh standing near a threshold does not flicker between levels.

When to use it

Use LOD when a detailed mesh becomes small on screen. The best thresholds depend on projected size, camera field of view, and the silhouettes you need to preserve.

Implementation example

Engine-neutral pseudocode. Adapt the functions and coordinate conventions to your engine.

```text
if distance > farThreshold + margin: level = LOW
else if distance < farThreshold - margin: level = MEDIUM
setVisibleMesh(level)
```

Common mistakes

A hidden high-detail mesh should not keep running expensive animation or CPU updates. Check shadows and transitions too: a cheap mesh with a very different silhouette can pop visibly.

---
来源：Game Development Cheat Sheet，Nicolas Zullo。抓取日期：2026-11-02。源地址见本地来源清单的 level-of-detail 项。本页保存正文与伪代码，不包含原站交互动画，也不保留站外推荐和社交导航。
