# 编辑器执行工作流

本文件给出 MCP 操作分流。具体字段含义先查[官方教程资料库索引](tutorial-library/INDEX.md)，需要效果组合时再查 [51 条配置技法](techniques.md)。教程和技法里的旧工具调用是示例；实际参数、异步状态与保存方式取当前 MCP `get_workflow_prompt` 和工具模式。

## 选操作路线

| 当前任务 | 起点 | 修改路线 | 验证 |
| --- | --- | --- | --- |
| 房间、节点、Tag、场景素材 | 当前房间概览 → 精确节点详情 | 当前节点工具；多步前台动作合并为 `run_editor_flow` | 回读节点/对象；整房间原生保存 |
| 工程里已有的配置表项 | `list_sheet_items(scope=project)` → 字段模式 | 优先 `apply_sheet_batch`；需要整项替换才考虑完整文档路线 | 提交草稿、确认保存完成、回读项目项 |
| 新配置表项 | 查询工程与游戏合集的 ID → 当前新建模式 | 编辑器原生新建，再填写字段 | 确认创建完成、原生保存、回读项目项 |
| 可见自定义文本框与按钮 | 选择目标 → `list_editor_controls` | 输入与按钮合并为 `run_editor_flow` | 等待按钮回调、回读生成结果及保存 |
| 原生 TextParser | 定位合法文本字段 | 可用 `parse_text` 检查语法，再写入目标字段 | 分别核对解析结果、字段值和保存 |

## 保存和状态

- `success` 表示本次工具调用成功；`pending`、`dispatched`、`invoked` 不能代替保存完成。根据返回的审批/操作编号查询最终状态，避免重发同一修改。
- `apply_sheet_batch(commit=false)` 是草稿；提交并确认原生保存后才视为落盘。房间改动通过当前房间的原生保存路径处理。
- 列表位置从 0 起算。删除或插入会改变后续索引，Inspector 重建也会让旧 UI 路径失效；下一步若依赖这些路径，重新读取。
- `update_node_field` 的 `typeName` 会重建整个字段对象；局部字段更新不要传。它不修改节点顶层 Key。
- 法术的原生持久化目录是 `Config/Game/Magic/<Id>.txt`。使用编辑器原生工具保存配置表，按当前 MCP 路线确认目标。

## 查资料

- 节点与 Branch：[room-structure.md](room-structure.md)，资料库[房间节点配置](tutorial-library/source/AI/Data-基础数据/房间配置/房间节点配置.md)
- 标签与条件：[event-tags.md](event-tags.md)、[check-conditions.md](check-conditions.md)
- Buff 和其它表：[buff-patterns.md](buff-patterns.md)、[sheet-fields.md](sheet-fields.md)
- 现成文本落地：[text-implementation.md](text-implementation.md)
