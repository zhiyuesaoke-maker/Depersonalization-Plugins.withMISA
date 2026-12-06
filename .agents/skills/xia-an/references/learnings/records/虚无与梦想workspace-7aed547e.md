# misa工作区/虚无与梦想workspace 的 Learning 归档

此文件由 `scripts/sync-learnings.ps1` 从项目原始日志生成。通过 `CATALOG.tsv` 搜索后，只读取命中条目附近的行段。

## [ERR-20260809-001] tool-interface-selection

**Logged**: 2026-08-09T20:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: config

### Summary

在当前 Codex 工具集中误用了不存在的 `exec_command`，随后又将可能返回非零状态的目录检查与必要文件读取并行执行，导致整组读取失败。

### Error

```text
TypeError: tools.exec_command is not a function
Script error: Exit code: 1
```

### Context

- 任务：读取《人格解体》模组设计 skill、战斗数值参考与现有装备文档。
- 环境实际提供的是 `shell_command`。
- 第二次调用中，缺失的 `.learnings` 目录检查不应与必要读取绑定成共同成败。

### Suggested Fix

先确认当前工具声明；使用 `shell_command`。并行读取时，仅并行不会因“文件不存在”而返回非零状态的命令，或分别处理可选路径。

### Metadata

- Reproducible: yes
- Related Files: .learnings/ERRORS.md

### Resolution

- **Resolved**: 2026-08-09T20:00:00+08:00
- **Notes**: 已改用 `shell_command` 并独立读取必要参考文件。

---

> 来源：`misa工作区/虚无与梦想workspace/.learnings/ERRORS.md:3`；目录键：`misa工作区/虚无与梦想workspace::ERR-20260809-001@d89e0760`

---

## [ERR-20260809-002] patch-missing-learning-file

**Logged**: 2026-08-09T22:42:00+08:00
**Priority**: low
**Status**: resolved
**Area**: docs

### Summary

一次复合补丁同时修改尚未创建的 `LEARNINGS.md` 与现有战斗文档，导致整组补丁验证失败。

### Context

- 先前只创建了 `.learnings/ERRORS.md`，没有创建 `.learnings/LEARNINGS.md`。
- 复合补丁因此在第一步读取目标文件时停止，战斗文档没有被部分修改。

### Suggested Fix

创建新文件与修改已有文件时分开使用补丁，避免一个可恢复的缺失文件阻断主任务。

### Metadata

- Reproducible: yes
- Related Files: .learnings/LEARNINGS.md, 第一阶段/第一阶段装备与武器.md

### Resolution

- **Resolved**: 2026-08-09T22:42:00+08:00
- **Notes**: 已拆分补丁并成功创建学习记录、更新战斗文档。

---

> 来源：`misa工作区/虚无与梦想workspace/.learnings/ERRORS.md:123`；目录键：`misa工作区/虚无与梦想workspace::ERR-20260809-002@2c5ba937`

---

## [ERR-20260819-001] windows-powershell-utf8-script

**Logged**: 2026-08-19T00:18:00+08:00
**Priority**: medium
**Status**: resolved
**Area**: infra

### Summary

Windows PowerShell 5 将不带 BOM 的 UTF-8 `.ps1` 按本地代码页解析，含中文正则的新闻同步脚本因此出现乱码和语法错误。

### Error

```text
Unexpected token '^###\s+' in expression or statement.
The string is missing the terminator: '.
```

### Context

- `sync-news.ps1` 以 UTF-8 无 BOM 保存，直接读取内容正常。
- 经 `powershell -File` 调用时，中文字符串被错误解码，连带破坏引号与正则表达式。

### Suggested Fix

需要兼容 Windows PowerShell 5 的含中文脚本应保存为 UTF-8 with BOM；生成或机械改写 `.ps1` 后用实际的 `powershell -File` 路径验证一次。

### Metadata

- Reproducible: yes
- Related Files: 第一阶段/第一阶段第一部分/NetHard今日新闻网页/tools/sync-news.ps1

### Resolution

- **Resolved**: 2026-08-19T00:18:00+08:00
- **Notes**: 已将同步与打包脚本统一转换为 UTF-8 with BOM，并成功重新生成 19 条新闻的单文件版。

---

> 来源：`misa工作区/虚无与梦想workspace/.learnings/ERRORS.md:84`；目录键：`misa工作区/虚无与梦想workspace::ERR-20260819-001@fd31315a`

---

## [ERR-20260826-001] codex-read-thread-argument-limits

**Logged**: 2026-08-26T00:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: config

### Summary

首次读取被引用的 Codex 任务时，`turnLimit` 与 `maxOutputCharsPerItem` 超过接口上限。

### Error

```text
turnLimit: Too big: expected number to be <=10
maxOutputCharsPerItem: Too big: expected number to be <=20000
```

### Context

- Operation attempted: read referenced task `019f9428-b132-7a30-a623-33f2a450c556` for narrative handoff.
- Requested `turnLimit: 30` and `maxOutputCharsPerItem: 30000`.
- No task or workspace state was changed by the rejected read.

### Suggested Fix

Keep each `read_thread` request at `turnLimit <= 10` and `maxOutputCharsPerItem <= 20000`; use `nextCursor` pagination and filter returned items locally when the task is long.

### Metadata

- Reproducible: yes
- Related Files: `.learnings/ERRORS.md`
- Tags: codex-app, read-thread, pagination

### Resolution

- **Resolved**: 2026-08-26T00:00:00+08:00
- **Notes**: Re-read the task with supported limits, paginated through all nine pages, and filtered for stage-boundary evidence.

---

> 来源：`misa工作区/虚无与梦想workspace/.learnings/ERRORS.md:43`；目录键：`misa工作区/虚无与梦想workspace::ERR-20260826-001@3be57d98`

---

## [LRN-20260809-001] correction-bottom-layer-innovation

**Logged**: 2026-08-09T22:40:00+08:00
**Priority**: high
**Status**: pending
**Area**: docs

### Summary

“底层创新”在《虚无与梦想》的装备设计中不是基础生存装具，而是改变异常规则成立条件的思路型脑洞。

### Details

用户以“林氏柱”为例：装置通过释放现实来抵消现实扭曲效果。目标是寻找类似的规则层创新，即具体装置、物理过程、社会程序或信息结构能够对异常的成立方式产生反作用，而不是单纯提供更好的护甲、扫描或生存能力。

### Suggested Action

后续装备设计应区分“基础装具母题”和“底层规则创新”。优先提出异常的输入、解释、反馈、传播、观测和因果条件如何被改写或抵消，并为每个脑洞指定可操作的代价、失效方式和第一阶段适用范围。

### Metadata

- Source: user_feedback
- Related Files: 第一阶段/第一阶段装备与武器.md
- Tags: bottom-layer-innovation, reality-manipulation, equipment-design

---

> 来源：`misa工作区/虚无与梦想workspace/.learnings/LEARNINGS.md:3`；目录键：`misa工作区/虚无与梦想workspace::LRN-20260809-001@6c164e73`

---

## [LRN-20260819-001] correction-city-and-time-naming

**Logged**: 2026-08-19T00:18:00+08:00
**Priority**: high
**Status**: pending
**Area**: docs

### Summary

《虚无与梦想》第一阶段的新兴中央城市定名为“朔原”，中国首都仍为北京，公共界面统一使用“北京时间”。

### Details

“澄州”与既有名称撞名，已废弃；“西京时”会误导首都与全国时间基准发生变化，也已废弃。文本允许按既有设定保留“西京（朔原）”这一地理别称，但城市专名使用“朔原”。

### Suggested Action

后续新闻、地图、机构文本和网页界面不得再写“澄州”或“西京时”；时间栏使用“北京时间”。

### Metadata

- Source: user_feedback
- Related Files: 第一阶段/第一阶段第一部分/机上新闻.md, 第一阶段/第一阶段第一部分/NetHard今日新闻.html
- Tags: naming, city, timezone, continuity

---

> 来源：`misa工作区/虚无与梦想workspace/.learnings/LEARNINGS.md:30`；目录键：`misa工作区/虚无与梦想workspace::LRN-20260819-001@bca0844b`

---

## [LRN-20260827-001] correction-stage-vs-part

**Logged**: 2026-08-27T00:00:00+08:00
**Priority**: high
**Status**: pending
**Area**: docs

### Summary

《虚无与梦想》的“第三阶段”指 AD2995 年之后的独立模组阶段，不是“第一阶段第三部分”。

### Details

项目同时使用“阶段”和“部分”两套层级：第一阶段是完整的西经联模组，内部包含第一至第五部分；第三阶段属于跨时代战役后续，时间位于 AD2995 年之后。不能因为旧对话曾口语化混用，就把作者的新阶段请求自动映射到第三部分。

### Suggested Action

后续遇到“第 N 阶段”时优先按独立模组/时代层级理解；只有作者明确说“第 N 部分”或给出第一阶段内部文件路径时，才进入西经联模组的内部部分。

### Metadata

- Source: user_feedback
- Related Files: `创作记忆.md`, `世界观/总览.md`, `世界观/发展.md`
- Tags: stage-boundary, chronology, continuity

---

> 来源：`misa工作区/虚无与梦想workspace/.learnings/LEARNINGS.md:57`；目录键：`misa工作区/虚无与梦想workspace::LRN-20260827-001@a2b1a166`

---

## [LRN-20260829-001] correction-coc-horror-kernel

**Logged**: 2026-08-29T00:00:00+08:00
**Priority**: high
**Status**: pending
**Area**: docs

### Summary

第三阶段的核心不能停留在人格身份、制度悖论和未来社会伦理；它必须先成立为《克苏鲁的呼唤》调查恐怖。

### Details

“不存在日期中的居民”具备科幻伦理冲突，但缺少清晰的人类越界、可验证却不可穷尽的非人规律、持续行动的神话威胁，以及调查员理解越深便越被卷入的认知代价。仅加入怪物或战斗不会修复这一问题。

### Suggested Action

后续第三阶段概念先建立三层同时为真的真相：可信的社会表象、具体的人类越界、破坏时间/身份/因果解释的神话规律；再设计竞争假说、主动威胁时钟和能够改变高潮条件的调查杠杆。

### Metadata

- Source: user_feedback
- Related Files: `世界观/总览.md`, `世界观/发展.md`, `世界观/技术与神秘学.md`
- Tags: coc, cosmic-horror, scenario-kernel, third-stage

---

> 来源：`misa工作区/虚无与梦想workspace/.learnings/LEARNINGS.md:84`；目录键：`misa工作区/虚无与梦想workspace::LRN-20260829-001@40cbf15f`

---

