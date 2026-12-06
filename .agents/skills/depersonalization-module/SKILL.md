---
name: depersonalization-module
description: 为《人格解体》剧情模组设计、适配和评审编辑器可实现的玩法机制与数值。当用户需要按目标工程建立局部强度画像，或校准检定、资源、成长、战斗、Boss、Buff、物品和法术时使用；COC 调查结构交给 coc-scenario-design，叙事与文本交给 depersonalization-narrative，编辑配置交给 depersonalization-editor，C# 扩展交给 depersonalization-plugin。
---

# 人格解体模组机制与平衡

## 核心职责

把作者的叙事意图转成与目标模组相容、可由《人格解体》系统承载的玩法规格：

- 建立目标模组的强度画像，而不是套用统一的“普通/Boss”数值表。
- 设计检定、资源循环、战斗遭遇、Boss 阶段、Buff、物品、法术、奖励和成长。
- 评审既有配置的数值、行动经济、极端组合、软锁与实现风险。
- 给编辑器或插件技能提供明确的实现交接，不直接修改工程，也不编写代码。

不负责隐藏真相、调查结构、证据网络、人物命运、正文文风或场景对白。若请求同时包含叙事与机制，先由 `coc-scenario-design` / `depersonalization-narrative` 决定“为什么与发生什么”，再由本技能决定“玩家如何操作、付出什么、数值如何响应”。

## 工作流

### 1. 确定工作模式

- **新模组**：没有现成配置。先确认预期调查员来源、队伍人数、游玩时长、战斗比重与成长幅度，再建立假设画像。
- **目标模组适配**：用户给出工程或参考模组。默认采用“本模组原生”尺度；直接读取已授权路径，不重复索要扫描许可。
- **既有设计评审**：保留作者目标，先指出强度错位与失败模式，再给最小调整方案。

若用户没有指定兼容目标，按以下优先级选择锚点：目标工程自身 > 同系列前作/后作 > 官方系统习惯 > 明确标注的假设。不要把社区极端构筑或官方单个遭遇当作普适标准。

### 2. 建立强度画像

工程存在时，优先运行：

```powershell
./scripts/measure-module-strength.ps1 -Path <工程或 Config 路径> -Format Markdown
```

再结合房间、战斗入口、奖励获得顺序与可访问角色人工复核。扫描只提供“配置事实”，不能独自证明实际难度。

画像至少覆盖生存、输出、行动经济、可靠性、资源、成长与例外机制七维；不能压成单一“战力值”。

具体方法见 `references/strength-profiling.md`。已验证的游戏公式见 `references/verified-system-facts.md`。

### 3. 选择适配策略

明确写出采用哪一种，不要暗中混用：

- **本模组原生**（默认）：相对目标模组当前章节与可获得构筑定标。适合《千年一叹》这类自有成长与高强度敌人的工程。
- **原版兼容**：假定普通大厅调查员与原版资源，限制永久成长和异常机制。
- **跨模组可携带**：同时检查弱构筑不会被软锁、强构筑不能跳过全部机制；必要时使用阶段目标、上限、条件胜利和可选挑战，而非只抬高 HP。

用相对位置表达敌人与奖励：杂兵、标准、精英、Boss、演出级存在。它们是当前章节内的职责，不对应固定 HP。一个 200 HP 敌人在某模组可能是终局 Boss，在另一模组可能只是中段单位。

### 4. 设计机制

先写体验目标，再写数值：说明玩家能读懂的信号、至少两种有效应对、失败压力与恢复路径、被改变的强度维度，以及数值所依据的画像锚点和成长时点。

战斗与 Boss 见 `references/combat-and-encounters.md`；检定、资源与成长见 `references/checks-resources-and-progression.md`；Buff、物品、法术见 `references/effect-design.md`。

### 5. 做压力测试

至少检查低配/信息不足、常态队伍、准备充分、极端构筑或跨模组带入四种状态。

检查一回合秒杀、无法破防、无限回复、永久控制、连锁复活、资源负循环、先手决定一切、关键检定失败后无路可走。精确胜率无法由静态配置证明时，给出假设、范围与待实测项，不伪造结论。

### 6. 交付

根据任务使用 `templates/strength-profile.md`、`templates/encounter-spec.md` 或 `templates/mechanic-spec.md`。

每次输出至少包含：适配锚点、目标阶段、关键假设、具体数值、相对依据、失败保护、极端构筑处理、实现归属和实测清单。

## 防错规则

- 不使用脱离目标工程的固定 HP、伤害或检定区间冒充标准答案。
- 将“作者/测试/debug/占位角色”、不可访问配置、剧情无敌单位和统计离群值单列；未经可达性确认，不纳入玩家或敌人基线。
- 区分配置数量与实际可获得内容，区分标称伤害与真实每回合输出。
- 奖励骰、倍率、连击、范围和额外行动会相乘；不能逐项孤立平衡。
- 关键线索不能因一次失败永久消失。检定可改变代价、时机、暴露度和信息质量。
- 官方模组用于确认系统习惯和实现范式，不是统一数值天花板。详见 `references/official-and-community-baselines.md`。
- 不确定编辑器能否实现时，交给 `depersonalization-editor` 核查；确需新运行时行为时交给 `depersonalization-plugin`，不要假装已有配置项。

## 参考路由

| 需要 | 读取 |
|---|---|
| 分析目标模组、处理离群值、选择兼容策略 | `references/strength-profiling.md` |
| 设计战斗、敌人职责、Boss 阶段 | `references/combat-and-encounters.md` |
| 设计检定、资源、奖励与成长 | `references/checks-resources-and-progression.md` |
| 设计 Buff、物品、法术及组合约束 | `references/effect-design.md` |
| 查已验证公式和源代码位置 | `references/verified-system-facts.md` |
| 使用官方/社区样本作参考 | `references/official-and-community-baselines.md` |
