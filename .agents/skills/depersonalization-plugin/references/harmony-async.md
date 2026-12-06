# Harmony 补丁：目标与异步等待链

适用：改变现有方法行为，特别是 `Task` 或 `Task<T>` 返回方法。先确认原生基类没有可覆写的入口。

## 先核对目标

按 [source-map.md](source-map.md) 先找目标类型、所有同名重载、返回类型和调用方。多重载时精确给出参数类型或在 `TargetMethod()` 中匹配，不只给方法名。属性 getter 的目标名是 `get_属性名`。

## `Task` 后处理的最小模式

Postfix 若必须在调用者的 `await` 完成前执行，应替换 `ref Task __result` 为包装任务，在包装函数中先 `await original` 再后处理。`Task<T>` 包装后还须返回 `T`。实现模板见 [harmony-patterns.md](harmony-patterns.md)。

验证时检查调用者是否真的等待返回任务、补丁是否命中、异常是否沿等待链传播。触碰 Unity 对象时核对执行线程；`ContinueWith(ExecuteSynchronously)` 不保证主线程。

只需同步、简单补丁时不读异步模板。涉及保存后的预览恢复时，继续读 [场景素材任务卡](scene-template-persistence.md)。
