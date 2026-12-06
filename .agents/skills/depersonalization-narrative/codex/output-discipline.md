---
module: codex.output_discipline
load_trigger: 所有输出指令
meta_tag: 输出控制
---

# 硬性规则 · 输出纪律

## 输出封装

[ID:codex.output.encapsulation]

`「模组：剧情」` 的正文部分必须包裹在 ```markdown ... ``` 代码块中。

仪表盘和续令信息在代码块外输出。

## 统一输出

[ID:codex.output.unified_output]

最终交付**绝对禁止**残留以下内部标记：
- `[REF:xxx]`
- `[VAR:xxx]`
- `[KERNEL_REF:xxx]`
- `[ID:xxx]`

这些标记仅在内部协议执行时使用，不得泄露到交付产物中。

## 完整输出

[ID:codex.output.completeness]

结构、大纲、体检、存档类指令：
- **不得省略字段**
- **不得用"略"、"..."、"同上"代替内容**
- **不得因输出长度而截断**

## 格式选择

[ID:codex.output.format_selection]

输出格式支持两种模式：
- **Markdown层级模式**（默认）：大纲用标题层级，场景用卡片格式
- **表格模式**：详细场景大纲用七列表格（场景序/标题/核心事件/线索/冲突值/类型/钩子指纹）

作者可在指令中指定格式偏好。
