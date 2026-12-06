# 05 片元着色器 · Fragment shader

[返回 Skill](../SKILL.md)

## 中文应用

- 用途：在光栅化阶段计算表面输出
- 实现：按目标图形后端编写材质；将时间、强度、尺度与配色暴露为参数。
- 边界：片元不严格等于最终屏幕像素；注意透明混合和色彩空间。
- 验收：不同分辨率与缩放下效果正确，GPU 时间可接受。

## 原站说明与伪代码（本地文字快照）

3D & rendering

Fragment shader in game development

a tiny program per pixel

05a tiny program per pixel

A fragment shader is a small program that the GPU runs once for every pixel a surface covers, to decide that pixel's colour. Each run gets its own inputs, such as the UV coordinate and the time, and thousands of runs happen in parallel. The magnifier in the demo shows the pixels as squares, each one the result of a separate run.

prompt bit

Write this effect as a GLSL fragment shader: compute each pixel's colour from its UV and a uTime uniform, and expose speed, scale and colours as uniforms so they can be tuned without touching the shader code.

When to use it

Use a fragment shader for surface patterns, dissolves, tinting, and effects that can be computed independently for each fragment. A fragment is a candidate pixel contribution; depth tests and blending determine the final image.

Implementation example

Engine-neutral pseudocode. Adapt the functions and coordinate conventions to your engine.

```text
vec2 uv = vUv;
float wave = 0.5 + 0.5 * sin(uv.x * uScale + uTime);
vec3 color = mix(uColorA, uColorB, wave);
fragColor = vec4(color, 1.0);
```

Common mistakes

A cheap-looking shader can become expensive when it covers the whole screen or is drawn many times. Check texture samples, transparency, and overdraw before adding more math.

---
来源：Game Development Cheat Sheet，Nicolas Zullo。抓取日期：2026-11-02。源地址见本地来源清单的 fragment-shader 项。本页保存正文与伪代码，不包含原站交互动画，也不保留站外推荐和社交导航。
