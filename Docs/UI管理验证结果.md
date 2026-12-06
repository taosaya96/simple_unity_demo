# UI 管理验证结果

日期：2026-12-06。引擎：Unity 2022.3.62f3。

在隔离批处理工程的真实 Unity 播放模式运行自检，Core/UI 源码与当前项目逐文件 SHA256 一致。没有改动当前场景或玩家存档。

UI_CHECK_PASS：并发打开、缓存复用、分层、无自动遮罩、回调、动画中断、销毁清理与取消检查通过。
UI_ADDRESS_PASS: delayed-load fixture checks passed: close, close all, destroy all, concurrent requests, caller cancellation.

覆盖：同类型并发打开合并、最新数据刷新、关闭缓存、复用与生命周期次数、Normal/Popup 层级、不生成遮罩/Image、打开/关闭动画相互中断、透明度最终状态、缓存销毁后重新创建、外部 Destroy 清理、预取消、关闭全部和销毁全部。

使用延迟三帧的资源加载替身，额外验证：加载中关闭、关闭全部、销毁全部、多个并发资源请求、调用方取消，均不出现过期 UI 延迟弹出。真实 YooAsset 预制体 I/O 未在本轮单独实测。

隔离工程导入 UniTask 时出现 OnParticleUpdateJobScheduled 消息绑定提示，与之前对象池隔离验证相同；本轮 UI 两组测试均完成并输出通过。

## 已验证源码哈希

- UIFadeTransition.cs: 38080BAA7D817222D105FEBC8B0D734CF823A99162C633ACF5CB0D48E047D5AA
- UILayer.cs: 1D9B02C8E18B22137A36DEA02D24ECD545105346A83916E3A793336B490AF65C
- UIManager.cs: 9135742E740147C34BC69FCA833848C519D5241859A97C9DF84ACA4737B9023A
- UIRoot.cs: 5B793F5C9C14C392C840E88978F5E15E4F311697C647C260569B2D115D510F6A
- UITransition.cs: 79DF6C681A207245F949C3B5994462F8BF372BF8C27EC0735C4917F280663774
- UIView.cs: FDEB3B5F03051D5722FEFD351BCE5B63BD61C471A25F93CCD08741D5496A9BF2
