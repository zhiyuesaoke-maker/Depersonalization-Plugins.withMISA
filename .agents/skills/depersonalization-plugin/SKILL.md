---
name: depersonalization-plugin
description: "为《人格解体》开发、修改或排查 BepInEx + Harmony C# 插件时使用，包括自定义 Buff/物品/探索/检定/战斗技能效果、运行时数据访问、编辑器类型注册、场景渲染与构建验证。不用于仅通过创意工坊编辑器配置数据或只写剧情。"
---

# 人格解体插件开发

## 先确定工作类型

- 只改房间、节点、配置表或素材：切换到 `depersonalization-editor`。
- 需要新 C# 类型、Harmony 补丁、运行时行为或编辑器 C# 扩展：继续本技能。
- 需求明确且局部时直接实现；只有行为语义、存档方式、兼容范围或公开接口存在实质歧义时，才一次性集中确认。

## 证据优先级

1. 当前游戏 DLL 或运行时反射结果。
2. 与当前版本匹配的反编译源码。
3. 本技能中标注为“已验证”的参考资料。
4. 旧插件、旧框架和历史观察，仅作为线索。

不要凭记忆补签名。先用下表选一条任务路径，再按 [source-map.md](references/source-map.md) 的层级逐步取证；证据足够时停止，不整篇载入反编译源码或旧框架。

| 当前任务 | 先读 | 需要时再读 |
|---|---|---|
| 新增 Buff、物品、探索或战斗技能效果 | [效果类型任务卡](references/effect-options.md) | [type-families.md](references/type-families.md)、对应源码 |
| 自定义类型进编辑器、可保存和重载 | [类型注册任务卡](references/custom-type-registration.md) | [editor-extension.md](references/editor-extension.md)、保存调用链 |
| 修补现有方法，尤其是异步方法 | [Harmony 任务卡](references/harmony-async.md) | [harmony-patterns.md](references/harmony-patterns.md)、目标及调用方源码 |
| 效果需要记录或跨读档保留状态 | [记录与存档任务卡](references/record-persistence.md) | [runtime-data.md](references/runtime-data.md)、保存调用链 |
| 场景素材扩展组件或预览 | [场景素材任务卡](references/scene-template-persistence.md) | [harmony-async.md](references/harmony-async.md)、素材保存源码 |
| 其他插件工作 | [source-map.md](references/source-map.md) | 下面命中的专题参考 |

## 实现流程

1. 检查目标插件现有 `.csproj`、入口、命名空间、依赖与目录结构；在原结构内改动。
2. 在主程序集范围内定位目标类型与精确方法签名；需要跨程序集时再扩大搜索。
3. 选择最窄扩展点：原生基类覆写优先，无法覆写时再用 Harmony。
4. 复用项目的日志、配置、生命周期和构建方式。只有独立且很小的插件才默认单文件。
5. 编译并检查警告；对类型注册、补丁命中、资源加载、主线程和存档行为做针对性验证。
6. 修改了游戏接口认知时，运行 `scripts/verify-type-signatures.ps1`；修改了技能结构时，运行 `scripts/validate-skills.ps1`。

## 参考路由

- 源码与检索：[source-map.md](references/source-map.md)
- 核心效果基类：[type-families.md](references/type-families.md)
- Harmony 与异步补丁：[harmony-patterns.md](references/harmony-patterns.md)
- 运行时数据、资源和存档：[runtime-data.md](references/runtime-data.md)
- 编辑器类型注册与窗口扩展：[editor-extension.md](references/editor-extension.md)
- Unity 场景与渲染：[rendering.md](references/rendering.md)
- 构建与验证：[build-and-verify.md](references/build-and-verify.md)
- 高频坑位：[pitfalls-legacy.md](references/pitfalls-legacy.md)

旧路径 [人格解体源代码框架.md](人格解体源代码框架.md) 仅保留兼容索引；历史长文只在当前源码无法定位命名时作为线索，不作为实现依据。
