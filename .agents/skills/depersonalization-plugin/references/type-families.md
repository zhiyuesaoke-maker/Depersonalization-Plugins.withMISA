# 核心效果类型

以下签名已从当前反编译源码核对。编码前可运行 `../scripts/verify-type-signatures.ps1` 检查本地版本是否仍匹配。

| 用途 | 基类 | 关键入口 |
|---|---|---|
| Buff 行为 | `MOD.BaseBuffOption` | `OnEnable(BuffData, BattleRole, object[] = null)`、`OnDisable(BuffData, BattleRole)`、`OnAction(...)`、`OnRemove(...)` |
| Buff 条件 | `MOD.BaseBuffCheck` | `bool IsReach(BuffData, params object[])` |
| 物品/武器效果 | `MOD.ItemBaseOption` | `Task Run(MOD_Dynamic_Item, BattleRole, BattleRole, MOD_Dynamic_Item = null)` |
| 探索事件 | `GamePlayEvent.BaseOption` | `Task Run(MOD_Entity_BaseUnit)` |
| 探索分支条件 | `BaseBranchCheck` | `bool IsReach(MOD_Entity_BaseUnit)` |
| 战斗技能效果 | `BattleSkillEvent.BattleSkillBaseOption` | `Task Run(BattleActiveBehaviorData, ParamTransmitionData)`、`OnClear(...)` |
| 幕间事件 | `InterludeEvent.InterludeBaseOption` | `Task Run(InterludeControl, HeroRoleData = null)` |
| 职业效果 | `MOD.CareerBaseOption` | `Task Run(BattleRole, params object[])` |

## 重要纠正

当前版本的 `BaseBuffOption` 与 `BaseBuffCheck` 是具体 `public class`，不是抽象类；其入口是虚方法或普通方法。旧文档里“必须实现 abstract 方法”的说法不可信。

## 选型

- 行为天然属于一种配置效果时，继承相应基类，让编辑器序列化配置字段。
- 只想改变现有方法前后逻辑、拦截返回值或兼容其他插件时，使用 Harmony。
- `InterludeBaseOption` 与 `GamePlayEvent.BaseOption` 是不同继承树，不能因为都有 `Run` 就互相替代。
- 自定义子类位于插件程序集，若要在创意工坊编辑器中可选，还必须执行类型注册；见 [editor-extension.md](editor-extension.md)。

## 字段设计

- 可编辑字段使用游戏编辑器已经识别的可序列化类型与特性。
- 多态字段或列表要验证具体类型能保存和恢复，不只验证 Inspector 能显示。
- 运行时缓存、Unity 临时对象和回调不应作为持久化字段；按项目惯例标记为非序列化。
