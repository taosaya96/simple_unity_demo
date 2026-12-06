# 34 分块流式加载 · Chunk streaming

[返回 Skill](../SKILL.md)

## 中文应用

- 用途：按空间需求管理大世界资源
- 实现：定义加载、就绪、激活、卸载状态；预取并限制并发，设置不同加载与卸载边界。
- 边界：后台线程做许可的IO/计算，场景/GPU提交遵循引擎线程要求；卸载前保存修改。
- 验收：快速穿越与边界往返不漏地形、不丢存档，内存趋于稳定。

## 原站说明与伪代码（本地文字快照）

Performance

Chunk streaming in game development

load only what is near the player

34load only what is near the player

Chunk streaming splits a large world into fixed-size chunks and keeps only the chunks near the player in memory, here 8 to 14 of the 98, the same count a world of 10,000 chunks would need. Chunks load inside the solid circle and unload only outside the larger dashed one, so the player pacing on a chunk border causes no reloads. With a single radius, the same pacing drops and reloads chunks 8 times in 2 seconds.

prompt bit

Stream the world in fixed-size chunks of 32 by 32 tiles, keep every chunk within 2 chunks of the player loaded, load new chunks asynchronously off the main thread, unload a chunk only once it is more than 3 chunks away so a player standing on a border does not cause reloads, and reuse chunk objects from a pool.

When to use it

Use chunks to keep a large world’s active memory and simulation local to the player. Build chunk data asynchronously, then activate rendering and physics on the appropriate thread.

Implementation example

Engine-neutral pseudocode. Adapt the functions and coordinate conventions to your engine.

```text
for chunk in chunksWithin(player, loadRadius):
  requestLoad(chunk)
for chunk in loadedChunks:
  if distance(player, chunk) > unloadRadius:
    requestUnload(chunk)
// Keep unloadRadius greater than loadRadius.
```

Common mistakes

Do not unload a chunk with pending saves or references from active neighbors. Budget activation work too: loading on a background thread can still cause a frame spike when many objects are created at once.

---
来源：Game Development Cheat Sheet，Nicolas Zullo。抓取日期：2026-11-02。源地址见本地来源清单的 chunk-streaming 项。本页保存正文与伪代码，不包含原站交互动画，也不保留站外推荐和社交导航。
