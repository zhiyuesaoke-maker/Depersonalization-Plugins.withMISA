---
name: depersonalization-editor
description: "操作和扩展《人格解体》创意工坊/模组编辑器时使用：读取当前编辑上下文，编辑配置表、房间、节点、场景素材与文本解析结果，或排查编辑器 MCP 连接和主线程问题。不用于编写 BepInEx/Harmony C# 插件，也不负责剧情创作。"
---

# 人格解体编辑器

通过当前可用的编辑器 MCP 工具协助用户修改模组数据。工具集会随插件版本变化：先查看当前工具列表和编辑上下文，不写死数量。

## 工作流

1. 首次连接本次编辑任务时读取 MCP 的 `get_workflow_prompt`，按任务选择 nodes、sheets、virtual_ui 等专题；确认当前目标，只加载与本次操作有关的参考文档。
2. 先用只读工具确认配置类型、字段结构、节点关系、可分配类型和枚举值。
3. 对目标与意图明确的局部修改直接执行；若行为语义、持久化方式或对外接口存在实质歧义，先一次性列出需要确认的问题。
4. 已知目标的配置工作直接执行。配置表批量修改优先用当前 MCP 的批量路线；连续的前台输入与按钮操作用前台流程。不要直接改写编辑器管理的项目数据文件，除非用户明确要求文件级操作。
5. 区分文本校验、编辑器内修改和原生保存；`pending`、`dispatched` 或按钮已调用都不等于完成。完成后定点回读目标，报告实际结果。

## 安全边界

- MCP 不可用时，说明缺少的连接条件，并给出可执行的手工编辑步骤；不要假装修改成功。
- 删除节点、移除列表项、切换房间后继续写入等动作，先确认精确目标；遵守工具返回的权限或确认状态。
- Unity、Battlehub、TMP、Mesh 等对象只能在 Unity 主线程访问。开发或排查桥接层时先读 [runtime-safety.md](references/runtime-safety.md)。
- 需要新增 C# 类型、Harmony 补丁或编辑器窗口时，切换到 `depersonalization-plugin`。

## 参考路由

- 将现成文本落实到编辑器：[text-implementation.md](references/text-implementation.md)。先确认原生 TextParser 与自定义 ArkStory，再读对应语法。
- 编辑器教程和配置资料库：[tutorial-library/INDEX.md](references/tutorial-library/INDEX.md)。先选具体文件；需要细分主题时在同目录 `HEADINGS.tsv` 搜索标题与行号，再读取整理稿对应段落。外链截图已移除，保留原有文字说明；缺少的界面细节以当前编辑器为准。
- 常规操作顺序与能力边界：[editor-workflows.md](references/editor-workflows.md)
- 配置表字段：[sheet-fields.md](references/sheet-fields.md)
- 房间结构：[room-structure.md](references/room-structure.md)
- 检定条件：[check-conditions.md](references/check-conditions.md)
- Buff 配置：[buff-patterns.md](references/buff-patterns.md)
- 事件标签：[event-tags.md](references/event-tags.md)
- 游戏原生 TextParser 语法：[text-parser-tutorial.md](references/text-parser-tutorial.md)
- 按目标组织的配置技法：[techniques.md](references/techniques.md)
- ArkStory 文本语法：[arkstory-text-syntax.md](references/arkstory-text-syntax.md)；生成后的步骤对象：[arkstory.md](references/arkstory.md)
- 需要从玩法意图设计交互结构时：[authoring-structure.md](references/authoring-structure.md)。目标、节点和效果已明确的配置任务跳过此文件。

只读取任务需要的条目。旧文档中的工具名若与当前工具列表冲突，以当前工具模式和运行时返回为准。
