# 场景与渲染

## 相机与坐标

- 不要默认 `Camera.main` 就是游戏实际渲染相机；按场景层级、名称、掩码和调用方确认。
- 程序化对象应复制同类原生对象的 Layer、父节点、局部坐标和生命周期。

## Renderer

- 自建 Line/Particle/Sprite Renderer 要设置与目标场景一致的 `sortingLayerName` 和 `sortingOrder`；历史战斗场景常使用 `Chara`。
- `LineRenderer` 的 `useWorldSpace` 与 `alignment` 必须根据父层级和相机验证，旧插件常用本地空间与 `TransformZ`。
- 材质和 Shader 优先复用游戏资源；临时材质要销毁，避免场景切换后泄漏。

## UI

- 复用现有 Canvas、字体、材质和缩放方式。
- 不要用极端 `sortingOrder` 压过系统界面；先检查同层原生窗口的范围。
- UI 更新与所有 Unity 对象操作必须回到主线程。

## 场景素材与保存

- 运行时预览对象与持久化配置分离。保存前移除临时对象，保存完成后重建。
- 自定义组件、多态数据容器和具体子类要按项目现有 ES3 注册方式登记。
- 场景加载返回异步任务时，若必须在调用者获得结果前完成重建，用包装任务替换 Harmony 的 `__result`；见 [harmony-patterns.md](harmony-patterns.md)。
