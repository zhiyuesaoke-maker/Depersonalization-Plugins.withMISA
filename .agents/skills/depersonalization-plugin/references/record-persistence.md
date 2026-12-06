# Buff 与技能效果的记录和持久化

适用：效果跨触发保存状态，或写入游戏记录后需要让后续系统看到变化。

## 从对象归属开始

本地反编译快照 `Assembly-CSharp/BuffData.cs` 有 `List<MapRecordValue> BuffRecords`（2026-10-01 核对）。先确认状态究竟应属于 Buff 实例、角色、世界记录还是插件自己的数据；不同归属的保存时机与卸载行为不同。

若使用游戏记录系统，先在 `Assembly-CSharp` 定向定位 `RecordHelper` 扩展方法的定义和调用方，核对参数及通知链。旧框架中的 `SaveRecord` 示例只作名称线索，不能直接复制。读 [runtime-data.md](runtime-data.md) 了解 `VariableData`、资源和存档的高风险点。

## 必须验证的边界

- 新档、读档、缺字段旧档，以及效果或插件卸载后的行为。
- 更改记录后，依赖记录的 UI 或事件是否收到通知。
- 序列化具体子类与列表时，恢复的是原类型和值，而非仅有空对象。

问题定位顺序：先找持有字段，再找写入方法，最后找保存和加载调用方；按 [source-map.md](source-map.md) 每次只展开命中的局部源码。
