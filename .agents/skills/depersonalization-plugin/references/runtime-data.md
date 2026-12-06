# 运行时数据、资源与存档

## 工厂与配置

- `BaseFactory<T>.Find(id)` 的历史验证顺序为 RTE → UGC → CloudStorage → BuildIn → 磁盘；若当前行为关键，仍需查本版本实现。
- 不要把编辑器子集当作完整运行时数据：常见可用入口是 `res.ItemFactory.All`，法术数据则应核对 `res.MagicSkillData` 的真实返回类型。
- 配方等数据可能懒加载。读取前查找原生面板的加载调用，而不是靠空列表判断“没有数据”。

## 资源引用

资源引用常通过回调或异步接口解析，运行时缓存字段可能因非序列化而为空：

```csharp
textureReference.GetResLoad(sprite => image.sprite = sprite);
audioReference.GetResLoad(clip => { /* use clip */ });
prefabReference.GetResLoad(isCopy: false, gameObject => { /* use object */ });
```

具体成员名以当前类型定义为准。不要从旧示例推断所有资源引用都有同一 API。

## VariableData

- `int.MaxValue` / `int.MinValue` 可能承担正负无穷哨兵语义。
- `_fixedValue` 非零时可能遮盖 `_finalValue`；修改前读取 getter 实现。
- 某些存档路径只序列化非零值，零值回读可能回到字段默认值。

## 记录与存档

- 写入全局记录后，按游戏调用链触发记录变更通知；历史实现使用 `await BattleHelper.MapContent.OnRecordChange()`。
- `SaveCurRoleGameRecord` 依赖大厅世界上下文，战斗中可能没有有效目标。
- 新增持久化数据时同时验证：新档、读档、缺字段旧档、模组卸载后的容错。

这些条目是高风险导航，不替代对当前源码和实际存档的验证。
