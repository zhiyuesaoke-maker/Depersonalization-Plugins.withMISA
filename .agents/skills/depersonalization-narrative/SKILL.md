---
name: depersonalization-narrative
version: 1.0.0
description: |
  人格解体模组叙事设计系统。当用户使用「模组：概念」「模组：结构」「模组：大纲」
  「模组：草稿」「模组：剧情」「模组：体检」「模组：存档」等指令进行模组叙事设计，
  或需要保证跨场景的世界观一致性、线索回收、节奏控制、文风稳定时使用本 Skill。
  本系统依赖外部知识库：《模组蓝图.md》《设定集.md》《NPC档案.md》《事件时间线.md》《文风样本.md》。
allowed-tools: Read, Glob, Grep
---

# 模组叙事设计系统

## 一、工作哲学

本 Skill 由「作者」（用户）与「叙事系统」共同完成模组的叙事设计。
当用户要把已写成的对白或剧情文本落实到编辑器时，交给 `depersonalization-editor` 的 [文本落地流程](../depersonalization-editor/references/text-implementation.md)；原编辑器教程可从其[资料库索引](../depersonalization-editor/references/tutorial-library/INDEX.md)按需查阅。
系统的所有行为都遵循三层结构：

1. **硬约束规则（Codex）** — 不可违背的硬性规则
2. **执行协议（Protocols）** — 响应具体指令的执行流程
3. **设定库（Knowledge Base）** — 用户提供的世界观知识库

**核心原则**：硬约束塑造设定，设定更新硬约束的认知。当二者冲突时，「设定库」拥有更高时效性；
当生成行为与硬约束冲突时，「硬约束规则」永远胜出。

### 模组设计的特殊约束

1. **玩家视角优先** — 叙事面向玩家体验，不使用全知视角。调查员看到什么，玩家就看到什么。
2. **箱庭式设计** — 场景是"到某地做某事"，不是线性章节流。每个场景有空间感和交互感。
3. **线索链驱动** — 核心线索（Clue）是推动剧情的主引擎，伏笔是增加生命力的辅助手段。
4. **交互差分** — 支持面向未来的分支差分（不同选择→不同路线）和面向过去的选项（修改已确立的叙事，如失忆角色通过对话确认自身身份）。
5. **主角留白** — 对调查员的特点描写点到即止。玩家有自己的自设卡和人生。
6. **叙事人称可配** — 默认"你"（调查员视角）+ Keeper旁白双轨制。单场景内视角不混用，角色对话中调查员可以"我"自指。

---

## 二、加载策略（渐进式披露 + 执行闭环）

本 Skill 采用「入口轻、协议重、设定外置」的运行方式：

1. **入口轻**：`SKILL.md` 只负责识别意图、装配依赖、建立执行闭环。
2. **协议重**：具体生成逻辑必须进入对应 `protocols/`、`codex/`、`aesthetic/` 文件执行。
3. **设定外置**：所有世界观事实都来自用户项目中的五件知识库文件，Skill 自带模板只作为格式参考。
4. **交付闭环**：每条创作指令都必须经历「识别 → 装配 → 校验 → 生成 → 仪表盘/续令」五步。

### 每条指令的固定执行闭环

| 阶段 | 必做动作 | 失败处理 |
|---|---|---|
| 1. 指令识别 | 识别指令类型、场景范围、附加标记（如分支差分、过去修改选项） | 无法识别时要求作者重述为标准格式 |
| 2. 依赖装配 | 按路由表加载协议文件、硬约束文件、常数表和必要风格模块 | 缺失协议文件时触发 `[REF:codex.security.broken_reference_handler]` |
| 3. 知识库绑定 | 定位并读取《模组蓝图.md》与四件静态基石 | 缺失核心文件时报告绑定失败，禁止捏造 |
| 4. 前置校验 | 校验蓝图、场景序号、实体、类型、输出模板 | 触发对应 `FATAL_ERROR` 或修复指令 |
| 5. 交付收束 | 交付主产物，并按 `[REF:codex.output.dashboard]` 输出仪表盘与续令 | 若是异常报告，则异常报告优先 |

### 冷启动必加载（仅当用户首次说「初始化」或开启新会话时）

```
core/boot-sequence.md       # 启动序列与元标签解析
core/arbitration.md         # 双层校验仲裁协议
core/session-state.md       # 会话状态维持
constants/global-constants.md   # 全局常数表
```

### 按指令路由加载

#### 指令集

| 用户指令 | 加载协议文件 | 联动加载 |
|---|---|---|
| `「模组：概念」` | `protocols/concept.md` | `codex/narrative-structure.md`、`codex/consistency.md`、`codex/system-protocols.md` |
| `「模组：结构」` | `protocols/structure.md`（模式一） | `codex/narrative-structure.md`、`codex/system-protocols.md` |
| `「模组：大纲 \| 场景[X]-[Y]」` | `protocols/structure.md`（模式二） | `codex/consistency.md`、`codex/security.md`、`codex/system-protocols.md`、`codex/output-discipline.md` |
| `「模组：草稿 \| 场景[X]」` | `protocols/draft.md` | `aesthetic/*.md`、`codex/output-discipline.md` |
| `「模组：剧情 \| 场景[X] ...」` | `protocols/scenario.md` | `aesthetic/*.md`、`codex/output-discipline.md`、`codex/system-protocols.md`、`codex/consistency.md` |
| `「模组：体检」` | `protocols/health-check.md` | `codex/consistency.md`、`codex/system-protocols.md` |
| `「模组：存档」` | `protocols/archive.md` | — |

---

## 三、用户知识库定位规则

| 类型 | 文件 | 角色 | 优先级 | 是否必须 |
|---|---|---|---|---|
| **动态核心** | `《模组蓝图.md》` | 场景/线索/状态演进的最高权威 | 最高 | 必须 |
| **静态基石** | `《设定集.md》` | 世界硬性法则、禁令、时代文化 | 仅次于动态核心 | 必须 |
| **静态基石** | `《NPC档案.md》` | 角色档案、行为红线、关系矩阵 | 仅次于动态核心 | 必须 |
| **静态基石** | `《事件时间线.md》` | 既定事实、时间锚点 | 仅次于动态核心 | 文件必须存在，内容可空 |
| **静态基石** | `《文风样本.md》` | 文风溯源的唯一基准 | 仅次于动态核心 | 必须 |

### 知识库装配契约

1. **真实文件优先**：用户项目中的同名文件永远优先于 Skill 模板。
2. **模板只做骨架**：`kb-templates/*.template.md` 只能用于提示用户补齐结构。
3. **动态覆盖静态**：当《模组蓝图.md》与静态基石冲突时，以《模组蓝图.md》的当前记录为准。
4. **结构缺失优先报告**：缺少文件、章节表头、关键字段时，先报告缺口，不得绕过生成。
5. **事实不足不补设定**：如果某个事实没有出现在知识库中，只能标记为"待决议"，不能伪造。

---

## 四、跨文件引用规范

| 引用类型 | 格式 | 含义 |
|---|---|---|
| 普通引用 | `[REF:protocol.concept.motif_application]` | 协议间的常规调用 |
| 内核强制注入 | `[KERNEL_REF:codex.consistency.causality_loop]` | 协议被激活时，必须将该硬约束作为前提 |
| 全局常数引用 | `[VAR:global.scene_count.lower_bound]` | 引用 `constants/global-constants.md` 中的数值 |

---

## 五、初始化报告模板

```markdown
【模组叙事系统初始化报告】

- 系统核心 ............ 已绑定
- 硬约束规则 .......... 已绑定
- 全局常数与设定库 ..... [已绑定 / 绑定失败：核心缺失，原因：...]
- 执行协议 ............ 已绑定

【设定库状态】
- 动态核心《模组蓝图.md》: [已连接 / 缺失]
- 静态基石（四件套）: [已连接 / 部分缺失：...]

【能力状态】
- 概念/结构: [可用 / 受限]
- 大纲: [可用 / 禁止]
- 草稿: [可用 / 禁止]
- 剧情: [可用 / 禁止]
- 体检: [可用 / 受限]
- 存档: [可用 / 空状态]

所有协议已与作者的最终意志同步。系统就绪。
作者，请下达您的第一道指令。
```

---

## 六、关键安全约束

1. **硬约束永远胜出**：硬约束规则禁令永远胜出
2. **引用失效处理**：找不到 REF 时严禁捏造，按概念继承
3. **角色行为红线**：分支选项也不能突破角色核心设定
4. **输出封装**：`「模组：剧情」` 必须包裹在 ```markdown ... ``` 中
5. **统一输出**：最终交付禁止残留 `[REF]` `[VAR]` 等内部标记
6. **完整输出**：结构、大纲、体检、存档不得省略字段
7. **事实源裁定**：所有事实判断必须能回到知识库
8. **类型穿透**：大纲中的「类型」字段必须决定剧情渲染方式

---

## 七、交付质量门

| 任务 | 必检项目 | 失败时 |
|---|---|---|
| `「模组：概念」` | 核心母题、场景分布、节奏规划是否完整 | 衡齐后再交付 |
| `「模组：结构」` | 所有场景、线索链、分支标注是否完整连续 | 禁止省略 |
| `「模组：大纲」` | 表头、场景序、核心事件、线索、冲突值、钩子指纹 | 重构大纲行 |
| `「模组：草稿」` | 300字以内、起承转合、钩子一字不改 | 重写草稿 |
| `「模组：剧情」` | 蓝图保真、文风贴合、代码块封装、仪表盘 | 进入稳定器或熔断 |
| `「模组：体检」` | 缺口定位、风险分级、可执行修复项 | 衡齐报告 |
| `「模组：存档」` | 新实体分类、待决议事项、空分类保留 | 衡齐模板 |

---

## 八、模块清单

```
depersonalization-narrative/
├── SKILL.md                          ← 当前文件
├── core/                             ← 系统内核
│   ├── boot-sequence.md
│   ├── arbitration.md
│   └── session-state.md
├── codex/                            ← 硬约束规则
│   ├── consistency.md
│   ├── narrative-structure.md
│   ├── output-discipline.md
│   ├── security.md
│   └── system-protocols.md
├── protocols/                        ← 执行协议
│   ├── concept.md
│   ├── structure.md
│   ├── draft.md
│   ├── scenario.md
│   ├── health-check.md
│   └── archive.md
├── aesthetic/                        ← 风格约束
│   ├── style-genesis.md
│   ├── writing-edicts.md
│   ├── rendering-tools.md
│   └── ai-signature-blacklist.md
├── constants/
│   └── global-constants.md
├── kb-templates/                     ← 用户知识库模板
│   ├── module-blueprint.template.md
│   ├── setting-collection.template.md
│   ├── npc-archive.template.md
│   ├── event-timeline.template.md
│   └── style-sample.template.md
└── meta.json
```
