# 新增效果类：先选继承树

适用：新增 Buff、物品、探索或战斗技能的 C# 效果。此卡只给选型和入口；字段、触发阶段或返回值有疑问时再按 [source-map.md](source-map.md) 展开局部源码。

| 场景 | 基类与入口 | 首个源码文件 |
|---|---|---|
| Buff 行为 | `MOD.BaseBuffOption`；`OnEnable/OnDisable/OnAction/OnRemove` 返回 `Task` | `MOD/BaseBuffOption.cs` |
| Buff 条件 | `MOD.BaseBuffCheck.IsReach(BuffData, params object[])` | `MOD/BaseBuffCheck.cs` |
| 物品/武器效果 | `MOD.ItemBaseOption.Run(MOD_Dynamic_Item, BattleRole, BattleRole, MOD_Dynamic_Item = null)` | `MOD/ItemBaseOption.cs` |
| 探索事件 | `GamePlayEvent.BaseOption.Run(MOD_Entity_BaseUnit)` | `GamePlayEvent/BaseOption.cs` |
| 战斗技能效果 | `BattleSkillEvent.BattleSkillBaseOption.Run(BattleActiveBehaviorData, ParamTransmitionData)` | `BattleSkillEvent/BattleSkillBaseOption.cs` |

路径均相对 [source-map.md](source-map.md) 的 `Assembly-CSharp/`。这些入口在本地反编译快照于 2026-10-01 定向核对；实际游戏 DLL 优先。

## 最小调用链

- Buff：效果子类进入配置后，由 `BuffData.AddBuff`、`TriggerBuff`、`RemoveBuff` 驱动生命周期。具体回调时机看 `BuffData.cs` 中目标方法，不把 `OnAction` 当作所有触发的统一入口。
- 战斗技能：`MOD/BattleSkillTableData.cs` 的 `EffectList` 持有 `BattleSkillEffectData`；后者有 `Trigger`、`EffectChecks` 和 `EffectOption`。执行入口可从 `BattleActiveBehaviorData.TriggeOptionEffect` 追踪。
- 物品和探索：先查目标配置字段如何持有该基类，再看一个同类原生子类；不要从 Buff 的生命周期推断其调用方式。

继承树确定后，若希望自定义子类在创意工坊编辑器里可选，再读 [类型注册任务卡](custom-type-registration.md)。更多基类和字段注意事项见 [type-families.md](type-families.md)。
