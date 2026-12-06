# 33 纹理图集 · Texture atlas

[返回 Skill](../SKILL.md)

## 中文应用

- 用途：用UV区域组织多个图像资源
- 实现：选择兼容采样和材质的资源打包；配置边缘扩展、间距及 mipmap 策略。
- 边界：同一图集不保证单调用，排序、材质、裁剪和pass都可能拆批。
- 验收：缩小、放大和旋转时无串色，批处理收益有实测。

## 原站说明与伪代码（本地文字快照）

Performance

Texture atlas in game development

one texture, one draw call

33one texture, one draw call

A texture atlas packs many small images into one large texture, and each sprite keeps the UV rectangle of its own region. The GPU has to start a new batch every time the bound texture changes, so these 24 sprites cost 22 draw calls when each of the 6 sprite types has its own texture. Packed into one atlas, the same 24 sprites in the same order draw in 1 call.

prompt bit

Pack the sprites into one texture atlas, for example 2048 by 2048 with 2 px of padding around each sprite, store each sprite's UV rectangle in a JSON file, and draw every sprite that shares the atlas and shader in a single batch.

When to use it

Use an atlas to let sprites share one texture binding. Each sprite stores a rectangle in UV space, while the material and draw order still determine whether sprites can share a batch.

Implementation example

Engine-neutral pseudocode. Adapt the functions and coordinate conventions to your engine.

```text
uvMin = sprite.pixelMin / atlasSize
uvMax = sprite.pixelMax / atlasSize
uv = mix(uvMin, uvMax, quadUV)
color = sample(atlas, uv)
```

Common mistakes

Texture filtering and mipmaps can sample neighboring sprites. Extrude border pixels and leave enough padding for the mip levels you use; two pixels is not a universal guarantee.

---
来源：Game Development Cheat Sheet，Nicolas Zullo。抓取日期：2026-11-02。源地址见本地来源清单的 texture-atlas 项。本页保存正文与伪代码，不包含原站交互动画，也不保留站外推荐和社交导航。
