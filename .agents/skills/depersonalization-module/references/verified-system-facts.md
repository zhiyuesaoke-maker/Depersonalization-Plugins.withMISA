# 已验证的系统事实

以下事实来自当前工作区的反编译主程序集。版本变化后应重新核对，不从名称猜测行为。

## 角色派生值

来源：`喵法源代码/反编译源码_仅主程序集/Assembly-CSharp/MOD/CharacterData.cs`、`BattleConfig.cs`。

- `HP = HP_Extra + ceil(CON × 0.2)`；运行时基础最大 HP 至少为 1。
- `MP = MP_Extra + ceil(INT × 0.2)`；运行时基础最大 MP 至少为 0。
- `SV = WillPower`。
- `Dodge = floor(DEX / 2) + Dodge_Extra`。
- `Speed = DEX + Speed_Extra`。
- 默认徒手伤害：STR < 30 时为 `0`；否则为 `1Dceil(STR/20)`；非空 `DB_Extra` 会覆盖它。

静态分析角色 HP 时必须计算派生值，不能只看 `HP_Extra`。

## 骰点边界

来源：`喵法源代码/反编译源码_仅主程序集/Assembly-CSharp/BattleDiceHelper.cs`。

- 大成功：`max(1, floor(skill / 10) + addBorder)`。
- 困难成功：`min(skill, floor(skill / 2) + addBorder)`。
- 大失败起点：`min(100, floor(skill / 10) + 90 + addBorder)`。
- 技能成功边界仍为技能值。
- 游戏存在大成功、困难成功、成功、失败、大失败；不要套写成 CoC 规则书中的另一套层级。
- 角色类型为 Human、Investigator、Partner 或英雄时，战斗检定值达到 100 会被限制为 99。

奖励骰、惩罚骰、重掷、固定结果、伪随机和边界加值会改变最终概率。

## 队伍数量

来源：`喵法源代码/反编译源码_仅主程序集/Assembly-CSharp/Game/BattleFightContent.cs`。

- 常规战斗单侧角色上限常量 `MAX_ONE_SIDE_ROLE_COUNT = 4`。

该常量不等于每场都应 4v4；召唤、额外行动或脚本仍可能改变有效行动经济。

## 配置目录

常见工程配置根为 `Assets/Resources/Config`，其中：

- `Game/Charator`：角色；
- `Game/BattleSkill`：调查员/通用战斗技能；
- `Game/MonsterBattleSkill`：怪物技能；
- `Game/Buff`、`Item`、`Magic`、`Trait`：效果与成长；
- `GameModules/<模块>/Room`：房间；
- `GameModules/<模块>/ModuleForm.txt`：模组入口配置。

部分社区工程的 JSON 文本包含 `\“`、`\”` 等无效转义。分析工具可在内存中移除这些反斜杠后尝试解析，但不得回写或“修复”用户源文件。

## 角色类型

在当前配置中常见 `CharacterType`：

| 值 | 含义 |
|---:|---|
| 0 | Human |
| 1 | Monster |
| 2 | MythicalCreature |
| 3 | GreatOldOnes |
| 4 | Investigator |
| 5 | Partner |

分类只能说明配置类型，不能代替剧情可达性或敌我关系判断。

