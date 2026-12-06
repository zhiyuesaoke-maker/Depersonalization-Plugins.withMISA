# 场景素材扩展数据与异步预览

适用：插件给场景素材加自定义组件，并需要素材保存、重载和预览恢复。

本地反编译快照（2026-10-01 核对）的两个入口：

- `Assembly-CSharp/RTESceneTemplateConfig.cs`：`Task Save(Camera shotCamera = null, RectTransform cameraTarRect = null)`。
- `Assembly-CSharp/MODHelper.cs`：`Task<GameObject> LoadSceneTemplate(string path, bool isDefaultLoadPath = true)`。

先定位实际素材根对象和序列化对象图，再确定组件及其具体派生类型的 ES3 注册需求。若保存前必须移除临时预览对象，可在保存前处理；保存完成后恢复预览必须处于调用方等待链内，按 [Harmony 任务卡](harmony-async.md) 包装 `Task`。加载完成后的恢复也要等待原 `Task<GameObject>` 并保留返回对象。

历史具体做法见 [pitfalls-legacy.md](pitfalls-legacy.md) 的“场景素材与 ES3”，但组件挂载点、注册 API 与保存流程要按当前源码和目标项目验证。测试保存后重新加载，检查扩展数据与预览节点，避免把临时预览写进素材。
