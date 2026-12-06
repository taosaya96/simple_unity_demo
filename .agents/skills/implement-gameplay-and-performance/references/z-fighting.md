# 08 深度冲突 · Z-fighting

[返回 Skill](../SKILL.md)

## 中文应用

- 用途：接近共面的表面争夺深度结果
- 实现：检查近远裁剪面、深度精度与共面贴花；按渲染管线使用深度偏移。
- 边界：偏移符号依 API 和 reversed-Z 而变，不能照搬数值。
- 验收：近看、远看、斜视与移动镜头时无明显闪烁。

## 原站说明与伪代码（本地文字快照）

3D & rendering

Z-fighting in game development

two surfaces fighting for pixels

08two surfaces fighting for pixels

Z-fighting is the flicker you get when two surfaces sit at the same depth, so rounding in the depth buffer picks the visible one pixel by pixel. The depth buffer spends most of its precision close to the near plane, so a near plane at 0.01 instead of 0.1 leaves distant surfaces with ten times less room. On the left the yellow decal lies exactly on the ground and breaks into flickering stripes, while on the right polygon offset pulls it toward the camera and it stays solid.

prompt bit

Set the camera near plane as far out as the game allows, about 0.1, and the far plane as close as the view distance allows, never put two visible surfaces in the same plane, and lift decals about 1 cm along the surface normal or draw them with polygon offset, factor -1 and units -4.

When to use it

Use polygon offset or a small geometric separation for decals drawn on an existing surface. Tighten the camera’s near and far planes to improve depth precision where possible.

Implementation example

Engine-neutral pseudocode. Adapt the functions and coordinate conventions to your engine.

```text
camera.near = 0.1
camera.far = requiredViewDistance
decal.position = hit.point + hit.normal * smallOffset
// Alternatively configure the material’s depth/polygon offset.
```

Common mistakes

Pushing the near plane extremely close to zero can waste depth precision. Large offsets make decals float; tune offsets for the renderer and check from grazing angles.

---
来源：Game Development Cheat Sheet，Nicolas Zullo。抓取日期：2026-11-02。源地址见本地来源清单的 z-fighting 项。本页保存正文与伪代码，不包含原站交互动画，也不保留站外推荐和社交导航。
