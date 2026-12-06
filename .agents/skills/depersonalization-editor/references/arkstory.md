# ArkStory 旁白节点

本文件记录生成后步骤对象的结构。文本输入、生成按钮与保存流程见 [text-implementation.md](text-implementation.md)；控制器参数顺序见 [arkstory-text-syntax.md](arkstory-text-syntax.md)。

以下结构来自实际运行时验证，编辑前仍应通过类型描述工具确认当前版本。

## 类型结构

- `Misa.ArkStory.MisaArkStoryPerformanceOption` 继承 `BaseOption`，主要步骤列表为 `List<MisaArkStoryStep> Steps`。
- `Misa.ArkStory.MisaArkDialogStep` 继承 `MisaArkStoryStep`。
- 对话步骤常用字段：`DialogBoxData Dialog`、`Interval`、`StayTime`、`IsAddition`、`NoChangeSlot`。

## 旁白配置

- 文本位于 `Dialog.Localization_DesKey.InputText`。
- 将 `Dialog.IsNarrator` 设为 `true`。
- 创建后回读具体步骤类型和嵌套 `Dialog`，确认没有被序列化为抽象或基础类型。

## 多态列表

向多态步骤列表插入元素时，使用列表插入工具提供的完整 `typeName`。不要只在普通对象载荷里嵌入 `__type`；某些版本会先按基础类型实例化，导致子类字段丢失。
