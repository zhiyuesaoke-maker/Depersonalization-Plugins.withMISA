# 配置表定位与字段检查

资料库提供字段释义，当前编辑器 MCP 提供实际可写字段名、枚举和保存流程。先用下表定位**一份**教程，再通过 [逐文件标题索引](tutorial-library/HEADINGS.tsv) 查具体小节；不要把整份资料库读进上下文。

| 配置任务 | 资料库 |
| --- | --- |
| Buff | [Buff 表](tutorial-library/source/AI/Sheet-配置表/Buff表（待补充）.md)；执行要点见 [buff-patterns.md](buff-patterns.md) |
| 道具、装备、武器 | [道具表](tutorial-library/source/AI/Sheet-配置表/道具表.md) |
| 法术 | [法术表](tutorial-library/source/AI/Sheet-配置表/法术表.md) |
| 角色/NPC | [角色表](tutorial-library/source/AI/Sheet-配置表/角色表.md) |
| 角色或怪物技能 | [角色或怪物技能表](tutorial-library/source/AI/Sheet-配置表/角色或怪物技能表.md) |
| 特质 | [特质表](tutorial-library/source/AI/Sheet-配置表/特质表.md) |
| 职业 | 原资料为空，直接查询当前编辑器字段模式 |
| 神话物品 | [神话物品表](tutorial-library/source/AI/Sheet-配置表/神话物品表.md) |
| 加工 | [加工表](tutorial-library/source/AI/Sheet-配置表/加工表.md) |
| 通用目标与筛选类型 | [角色表中的通用类型说明](tutorial-library/source/AI/Sheet-配置表/角色表.md)（原“部分通用的书籍类型汇总”与此文件重复） |

## 每次配置的检查顺序

1. **身份**：用当前工程集合定位已有项；必要时再查游戏合集避开 ID 冲突。资料库里的“五位数起”及旧模组的 `72xxxx` 都不是全局保留规则。
2. **字段**：未知类型调用一次当前 MCP 的字段模式工具，取得真实字段名、列表元素类型和枚举；中文 Label 与字段路径分开。
3. **引用**：角色、技能、Buff、物品和资源先查目标是否存在。资源 Key 从当前编辑器选择器或素材查询取得。
4. **修改**：已有配置项优先批量编辑；新建配置项按当前 MCP 的原生新建流程。多态列表插入要指定具体元素类型。
5. **文本**：名称、描述等本地化字段先读实际结构。只改 `InputText` 是回退文本；任务需要多语言时按编辑器当前流程生成并验证。
6. **保存**：区分草稿、提交申请和完成状态。法术的原生持久化目录是 `Config/Game/Magic/<Id>.txt`；不要自行拼写到 Config 根目录。

需要属性或技能 ID 时，查资料库的[总索引](tutorial-library/source/AI/人格解体.md)对应表，并在当前项目里核对实际枚举或配置。
