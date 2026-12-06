# 公共 UI 管理

代码：Assets/Game/Scripts/Core/UI。命名空间：GameDemo。沿用默认程序集，没有新增 asmdef。

## 预制体

UI 预制体根节点使用 RectTransform，并挂载一个 UIView 子类。一个具体界面脚本类型对应一个缓存实例，不能用同一种脚本同时打开两份不同预制体。确有需要时使用不同界面类型。

遮罩、背景、背景点击关闭、点击阻挡全部在预制体内实现，UIManager 不创建 Image、遮罩或全屏点击阻挡节点。Popup 只决定层级，不会自动阻止点击底层界面。

“新建 UI”工具现在默认在预制体中生成 MASK（Image + UIInputBlocker）与 Content，并挂载从 Arrow3DEarnCash 迁入的 PrefabBinder。MASK 消费 UI 点击、按下/抬起、拖拽和滚动，不默认点击关闭。若玩法代码直接读取 Input 或做物理射线，应在玩法输入侧判断 EventSystem，UI 事件消费不会取消这些独立输入。自定义旧预制体仍由作者自行配置遮罩。

在 UIView 的 Layer 字段选择 Normal、Popup 或 Top。同层重复打开会移到前面，三个层级始终按该顺序排列。预制体的锚点、尺寸、缩放保留；不要给子 Canvas 设置与层级冲突的 overrideSorting。

## 使用

```csharp
using GameDemo;

// 默认使用脚本类名作为 YooAsset 地址，例如 SettingsUI。
var view = await UIManager.Instance.OpenAsync<SettingsUI>();

// 指定地址，或直接传入已加载的预制体。
await UIManager.Instance.OpenAsync<SettingsUI>("SettingsPrefab", data);
await UIManager.Instance.OpenAsync<SettingsUI>(prefab, data);

await UIManager.Instance.CloseAsync<SettingsUI>(); // 关闭后缓存实例。
var cached = UIManager.Instance.Get<SettingsUI>(); // 也能取得已关闭的缓存实例。
UIManager.Instance.DestroyUI<SettingsUI>();        // 真正销毁并移出缓存。
await UIManager.Instance.CloseAllAsync();
UIManager.Instance.DestroyAll();
```

SettingsUI 是业务自行定义的 UIView 子类。默认 API 通过 AssetManager 加载，不改变资源采集规则；预制体应放在已采集的 Assets/Game/Res 内。同步的缓存打开也使用 OpenAsync，以便统一等待动画。

## 界面生命周期

```csharp
public sealed class SettingsUI : UIView
{
    protected override void OnCreate() { /* 绑定只需执行一次的按钮事件 */ }
    protected override void OnOpen(object data) { /* 本次打开的数据与刷新 */ }
    protected override void OnRefresh(object data) { /* 已打开或重复打开时更新数据 */ }
    protected override void OnClose() { /* 解除本次打开产生的监听、取消业务任务 */ }
}
```

OnCreate 在第一次激活后、OnOpen 之前执行一次，Awake 已执行。每个完整显示周期执行一次 OnOpen 和 OnClose。重复打开只调用 OnRefresh；关闭动画中再次打开也调用 OnRefresh，不结束原显示周期。不要在这些回调中递归等待自身的打开/关闭任务。

关闭完成后对象停用。需要主动销毁时调用 DestroyUI/DestroyAll。外部直接 Destroy 会移除缓存并调用尚未执行的 OnClose；若子类覆盖 OnDestroy，必须调用 base.OnDestroy。

界面不放入通用 PoolManager，由 UIManager 自己缓存，避免两个系统同时管理生命周期。

## 根节点与输入

首次打开自动创建 UIRoot：Screen Space Overlay Canvas、CanvasScaler、GraphicRaycaster，以及 Normal/Popup/Top 三个空层级，没有背景图。默认参考分辨率为 1920×1080，宽高匹配值 0.5。

需要竖屏、相机 Canvas 或已有 UI 根节点时，在场景中准备 UIRoot，配置 CanvasScaler 与层级后，在首次打开之前调用 UIManager.Instance.SetRoot(sceneRoot)。更换根节点前先 DestroyAll。自定义场景根节点随场景销毁，自动根节点随管理器跨场景存在。

自动根节点仅在场景没有 EventSystem 时创建一个旧输入系统的 EventSystem/StandaloneInputModule，与当前工程配置一致。使用自定义根节点时自行准备 EventSystem。以后切换 Input System 时，应改用对应输入模块，并确保跨场景始终只有一个 EventSystem。

## Content 窗口动画预置

直接选中 UI 预制体或场景对象，在它的 UIView 子类脚本组件内展开“窗口动画（仅 Content）”，即可选择预置，并编辑时长、起始缩放或滑动距离。首次选择会自动补齐 UIWindowTransition，重复修改不会添加多个组件。选择“无动画”保留参数但关闭动画。已有自定义 UITransition 不会被自动覆盖；播放模式中会提示退出播放后再修改。

预制体根节点添加 UIWindowTransition，选择无动画、淡入淡出、缩放弹出、淡入＋缩放、下/上/左/右四方向滑入。可设置动画时长、隐藏缩放比例和滑动距离。

所有预置只修改 UIView.Content 的位置、缩放、透明度和输入状态。UIView 根节点、遮罩和其他兄弟节点不参与动画。Content 留空时自动查找直接子节点 Content，也可手动指定该 UIView 内的其他内容容器，不能指定根节点或外部对象。缺少 Content 时提示并跳过动画，不会回退到根节点。

遮罩应作为 Content 的兄弟节点，由预制体自己制作；Content 的所有子节点会跟随动画。框架不会自动生成遮罩。UIManager 在关闭完成后停用整个界面，这是逻辑关闭，不是根节点动画。

新建 UI 工具提供 Content 窗口动画下拉选项，自动生成并绑定 Content；选择预置后，在根节点添加过渡组件、在 Content 添加 CanvasGroup。无动画默认不添加过渡组件。旧 UIFadeTransition 类保持兼容，但现在也只作用于 Content。

动画使用未缩放时间，暂停游戏仍可运行。打开/关闭中断时从当前状态反向继续；最终恢复 Content 预制体原有的位置、非均匀缩放及透明度。组件停用时不重置内容状态；运行中不要更换 Content、布局基准或预置。

其他自定义动画仍可继承 UITransition，必须响应 CancellationToken，并遵守只修改 Content 的约定，不能在旧动画取消后的 finally 中覆盖新动画状态。

## 并发、取消与资源所有权

- 同类型重复打开复用一个实例，正在打开时共享过渡任务，最新请求通过 OnRefresh 提供数据。
- 打开和关闭互相中断时，旧任务以 OperationCanceledException 结束；调用方应按正常中断处理。
- cancellationToken 在资源加载期间取消，不会创建界面。进入共享显示过渡后，仅取消该调用方的等待，不会自动关闭其他调用方仍需要的界面；需要关闭时调用 CloseAsync。
- CloseAsync<T>/DestroyUI<T> 能使该类型尚未加载完成的旧打开请求失效，防止关闭后延迟弹出。CloseAllAsync/DestroyAll 对所有此前的请求生效。
- UIManager 只销毁实例，不释放 AssetManager 的共享资源句柄。释放源资源前，先 DestroyAll、取消业务请求，等待实例销毁，再释放资源。
- 所有 API 在 Unity 主线程使用。

## 自检

测试组件以及依赖它们的 UI、窗口动画自检脚本已随 Assets/Tests 清理移除，原播放模式自检菜单不再提供。

已在 Unity 2022.3.62f3 隔离播放模式通过核心自检和延迟加载模拟检查，范围与源码哈希见《UI管理验证结果.md》。真实 YooAsset I/O 尚未单独实测。

