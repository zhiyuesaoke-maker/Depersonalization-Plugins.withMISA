# misa工作区/米莎插件/BetterTooltip_reborn 的 Learning 归档

此文件由 `scripts/sync-learnings.ps1` 从项目原始日志生成。通过 `CATALOG.tsv` 搜索后，只读取命中条目附近的行段。

## [ERR-20260806-001] apply_patch

**Logged**: 2026-08-06T00:00:00+08:00
**Priority**: medium
**Status**: resolved
**Area**: config

### Summary
PowerShell 默认解码把 UTF-8 中文显示为乱码，导致补丁上下文不匹配。

### Error
apply_patch verification failed: Failed to find expected lines.

### Context
- 中文源码由终端错误解码后被用作匹配上下文。

### Suggested Fix
读取中文文件时显式指定 UTF8，并尽量围绕稳定的英文标识符建立补丁上下文。

### Metadata
- Reproducible: yes
- Related Files: BetterTooltipData.cs
- Recurrence-Count: 2
- Last-Seen: 2026-08-08

### Resolution
- **Resolved**: 2026-08-08T22:00:00+08:00
- **Notes**: 带管道符与中文双引号的 `rg` 模式被 PowerShell 错误拆词；改为三个无管道的单词模式扫描后完成验证。

---

> 来源：`misa工作区/米莎插件/BetterTooltip_reborn/.learnings/ERRORS.md:61`；目录键：`misa工作区/米莎插件/BetterTooltip_reborn::ERR-20260806-001@f6e7a010`

---

## [ERR-20260806-002] dotnet-build

**Logged**: 2026-08-06T00:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: backend

### Summary
公开 Unity 组件后，公开方法暴露了内部解析类型。

### Error
CS0051: 参数类型 BetterTooltipParsedText 的可访问性低于 BetterTooltipTextEffect.Configure。

### Suggested Fix
组件类型保持 public 以供 Unity 挂载，仅程序集内调用的 Configure 方法改为 internal。

### Metadata
- Reproducible: yes
- Related Files: BetterTooltipTextEffect.cs

---

> 来源：`misa工作区/米莎插件/BetterTooltip_reborn/.learnings/ERRORS.md:235`；目录键：`misa工作区/米莎插件/BetterTooltip_reborn::ERR-20260806-002@3e40cf84`

---

## [ERR-20260806-003] static-scan

**Logged**: 2026-08-06T00:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: tests

### Summary
PowerShell 与 rg 的嵌套引号使一次 ShowIf 扫描正则失真。

### Suggested Fix
改用 PowerShell 的 .NET Regex 读取源码并比对条件方法。

### Metadata
- Reproducible: yes
- Related Files: BetterTooltipData.cs

---

> 来源：`misa工作区/米莎插件/BetterTooltip_reborn/.learnings/ERRORS.md:216`；目录键：`misa工作区/米莎插件/BetterTooltip_reborn::ERR-20260806-003@82a8560e`

---

## [ERR-20260806-004] dotnet-build-sandbox

**Logged**: 2026-08-06T00:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: infra

### Summary
把 dotnet build 嵌在 PowerShell 复合命令里时，没有命中已批准的直接构建规则。

### Error
MSB4184: Access to Microsoft SDKs path is denied.

### Suggested Fix
将 dotnet build 作为独立命令执行。

### Metadata
- Reproducible: yes
- Related Files: BetterTooltip.csproj

---

> 来源：`misa工作区/米莎插件/BetterTooltip_reborn/.learnings/ERRORS.md:194`；目录键：`misa工作区/米莎插件/BetterTooltip_reborn::ERR-20260806-004@51f86adf`

---

## [ERR-20260806-005] dotnet-build-sandbox

**Logged**: 2026-08-06T00:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: infra

### Summary
再次把构建嵌入 PowerShell 复合诊断命令，未命中直接构建权限规则。

### Error
MSB4184: Access to Microsoft SDKs path is denied.

### Suggested Fix
静态扫描与 dotnet build 必须分成两个工具调用。

### Metadata
- Reproducible: yes
- Related Files: BetterTooltip.csproj
- See Also: ERR-20260806-004
- Recurrence-Count: 2
- Last-Seen: 2026-08-08

### Resolution
- **Resolved**: 2026-08-08T21:55:00+08:00
- **Notes**: 复合命令中的旧 DLL 未被覆盖；随后将 `dotnet build` 独立执行并成功生成 1.5.0。

---

> 来源：`misa工作区/米莎插件/BetterTooltip_reborn/.learnings/ERRORS.md:165`；目录键：`misa工作区/米莎插件/BetterTooltip_reborn::ERR-20260806-005@615f8926`

---

## [ERR-20260807-001] dotnet-build

**Logged**: 2026-08-07T00:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: backend

### Summary
补丁审计显式引用 BattleRole 时遗漏 Game 命名空间。

### Error
CS0246: 未能找到类型或命名空间名 BattleRole。

### Suggested Fix
在 BetterTooltipPlugin.cs 添加 using Game。

### Metadata
- Reproducible: yes
- Related Files: BetterTooltipPlugin.cs

---

> 来源：`misa工作区/米莎插件/BetterTooltip_reborn/.learnings/ERRORS.md:143`；目录键：`misa工作区/米莎插件/BetterTooltip_reborn::ERR-20260807-001@781b8725`

---

## [ERR-20260807-002] artifact-verification

**Logged**: 2026-08-07T15:17:00+08:00
**Priority**: low
**Status**: resolved
**Area**: tests

### Summary
把 PowerShell 属性输出和带双引号的 rg 正则放在同一命令中，触发了字符串终止符解析错误。

### Error
PowerShell ParserError: TerminatorExpectedAtEndOfString.

### Suggested Fix
产物元数据校验与源码正则校验拆分调用；PowerShell 命令内避免嵌套包含转义双引号的 rg 表达式。

### Metadata
- Reproducible: yes
- Related Files: BetterTooltipPlugin.cs, BetterTooltipDiagnostics.cs

---

> 来源：`misa工作区/米莎插件/BetterTooltip_reborn/.learnings/ERRORS.md:121`；目录键：`misa工作区/米莎插件/BetterTooltip_reborn::ERR-20260807-002@77989965`

---

## [ERR-20260807-003] reflection-probe

**Logged**: 2026-08-07T21:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: tests

### Summary
Sirenix.Serialization 的方法反射成功，但直接按预期全名取得 DataFormat 枚举时返回 null。

### Error
PowerShell: 不能对 Null 值表达式调用方法。

### Context
- 读取 SerializationUtility 的公开序列化签名成功。
- 随后的 `$asm.GetType('Sirenix.Serialization.DataFormat').GetEnumNames()` 失败。

### Suggested Fix
先枚举程序集导出类型确认枚举真实命名和所属程序集，再决定是否使用不透明配置负载。

### Resolution
确认 `DataFormat` 位于 `Sirenix.Serialization.Config.dll`，并已使用 Odin Binary Base64 实现外部效果配置的不透明保存与恢复。

### Metadata
- Reproducible: yes
- Related Files: BetterTooltipEffectApi.cs

---

> 来源：`misa工作区/米莎插件/BetterTooltip_reborn/.learnings/ERRORS.md:92`；目录键：`misa工作区/米莎插件/BetterTooltip_reborn::ERR-20260807-003@e71ed361`

---

## [ERR-20260808-001] reflection-replay

**Logged**: 2026-08-08T02:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: tests

### Summary
成品 DLL 的解析器反射回放未能通过首次编写的 AssemblyResolve 闭包加载 Assembly-CSharp。

### Error
`FileNotFoundException: Assembly-CSharp, Version=0.0.0.0`

### Context
- BetterTooltip.dll 与正式构建均正常。
- 测试装载器假定 PowerShell 事件委托可以直接捕获局部依赖目录。

### Suggested Fix
按 csproj HintPath 显式预加载依赖，或用全局解析目录供 AssemblyResolve 委托访问后重跑。

### Metadata
- Reproducible: yes
- Related Files: BetterTooltip.csproj, BetterTooltipTextParser.cs

### Resolution
- **Resolved**: 2026-08-08T02:00:00+08:00
- **Notes**: 使用全局解析目录并按 csproj 依赖显式预加载后，成品 DLL 的 ParseFlow 回放通过。

---

> 来源：`misa工作区/米莎插件/BetterTooltip_reborn/.learnings/ERRORS.md:31`；目录键：`misa工作区/米莎插件/BetterTooltip_reborn::ERR-20260808-001@ddcc6014`

---

## [ERR-20260808-002] reflection-replay-unity-log

**Logged**: 2026-08-08T02:10:00+08:00
**Priority**: low
**Status**: resolved
**Area**: tests

### Summary
PowerShell 反射宿主执行会触发 Unity Debug.LogWarning 的无效 flow 用例时出现 netstandard 版本冲突。

### Error
`TypeLoadException: System.ReadOnlySpan<T> from netstandard, Version=2.1.0.0`

### Context
- 基础 shader 标签真实 DLL 回放已通过。
- 失败只发生在用例故意访问不存在的 flow element、进入 Unity 日志路径时。

### Suggested Fix
离线解析回放使用不触发 Unity 日志的有效富文本；Unity 日志分支留给游戏 Mono 环境验证。

### Metadata
- Reproducible: yes
- Related Files: BetterTooltipTextParser.cs

### Resolution
- **Resolved**: 2026-08-08T02:10:00+08:00
- **Notes**: 改用合法 `<color>` 富文本验证标签剥离与字形范围，不再调用 Unity 日志路径。

---

> 来源：`misa工作区/米莎插件/BetterTooltip_reborn/.learnings/ERRORS.md:1`；目录键：`misa工作区/米莎插件/BetterTooltip_reborn::ERR-20260808-002@bda624b6`

---

## [ERR-20260808-003] git-status

**Logged**: 2026-08-08T16:35:00+08:00
**Priority**: low
**Status**: resolved
**Area**: infra

### Summary
Managed 工作区不是 Git 仓库，不能用 `git status` 验证 BetterTooltip 的改动范围。

### Error
`fatal: not a git repository (or any of the parent directories): .git`

### Context
- 在完成构建后尝试只检查 `misa工作区/米莎插件/BetterTooltip_reborn` 的变更。
- 源码、静态回归检查与 `dotnet build` 均不受影响。

### Suggested Fix
此工作区使用明确路径回读、静态断言、构建结果与文件哈希完成交付验证，不依赖 Git 状态。

### Metadata
- Reproducible: yes
- Related Files: BetterTooltip.csproj

### Resolution
- **Resolved**: 2026-08-08T16:35:00+08:00
- **Notes**: 已改用路径限定的源码回读、三项静态回归检查与 DLL 哈希验证。

---

> 来源：`misa工作区/米莎插件/BetterTooltip_reborn/.learnings/ERRORS.md:256`；目录键：`misa工作区/米莎插件/BetterTooltip_reborn::ERR-20260808-003@42d4f697`

---

## [ERR-20260808-004] apply_patch

**Logged**: 2026-08-08T17:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: frontend

### Summary
为天空采样函数插入重载时，补丁使用了错误的局部变量名作为上下文。

### Error
`apply_patch verification failed: Failed to find expected lines ... return Color.Lerp(... scaled - index)`

### Context
- 实际实现使用 `wrapped - Mathf.Floor(wrapped)`，补丁预期了不存在的 `scaled - index`。
- 失败发生在任何该批修改应用之前，没有形成半完成状态。

### Suggested Fix
涉及已有算法体时先回读精确方法片段，再以英文方法签名和真实返回语句拆分小补丁。

### Metadata
- Reproducible: yes
- Related Files: BetterTooltipBuiltInEffects.cs
- See Also: ERR-20260806-001

### Resolution
- **Resolved**: 2026-08-08T17:00:00+08:00
- **Notes**: 已按真实方法体拆分补丁，天空底片采样接入完成并通过编译。

---

> 来源：`misa工作区/米莎插件/BetterTooltip_reborn/.learnings/ERRORS.md:285`；目录键：`misa工作区/米莎插件/BetterTooltip_reborn::ERR-20260808-004@abe3801d`

---

## [ERR-20260808-005] apply_patch

**Logged**: 2026-08-08T18:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: docs

### Summary
追加图标 API 文档时，补丁连续预设了文档或错误日志中并不存在的上下文文本。

### Error
`apply_patch verification failed: Failed to find expected lines`

### Context
- 现有 API 文档使用中文标题，且 PowerShell 未指定 UTF-8 时把旧文件显示为乱码。
- 首次补丁假定存在英文标题；后续补丁复制了乱码作为锚点，均未写入任何内容。
- 失败不影响代码与构建产物。

### Suggested Fix
读取这类文件时显式使用 UTF-8；无法稳定锚定旧文档结构时，新增独立 UTF-8 文档。

### Metadata
- Reproducible: yes
- Related Files: BetterTooltip.API.md, BetterTooltip.IconAPI.md, .learnings/ERRORS.md
- See Also: ERR-20260808-004

### Resolution
- **Resolved**: 2026-08-08T18:00:00+08:00
- **Notes**: 已新增独立图标 API 文档，并用 UTF-8 回读后的真实上下文完成错误记录。

---

> 来源：`misa工作区/米莎插件/BetterTooltip_reborn/.learnings/ERRORS.md:316`；目录键：`misa工作区/米莎插件/BetterTooltip_reborn::ERR-20260808-005@106b3ab0`

---

## [FEAT-20260808-001] icon-visual-effects

**Logged**: 2026-08-08T19:45:00+08:00
**Priority**: high
**Status**: resolved
**Area**: frontend

### Requested Capability
为道具与 Buff 图标提供发光/描边、颜色流动、运动、悬停粒子、越界空间装饰及自定义图片遮罩或底片。

### User Context
模组作者需要在原版图标资源配置上叠加可检测、可常驻或悬停触发的视觉效果，并复用 BetterTooltip 着色器扩展 API。

### Complexity Estimate
complex

### Suggested Implementation
以 `IconSurface` 能力过滤图标兼容效果；表面效果使用图标副本和可恢复状态，越界效果提升到 Canvas，自定义遮罩通过 Unity UI Mask 承载图标副本。

### Metadata
- Frequency: first_time
- Related Features: BetterTooltipIconReference, BetterTooltipEffectApi

### Resolution
- **Resolved**: 2026-08-08T19:45:00+08:00
- **Notes**: 已加入五组图标内置效果，并接入原有六边环、六芒星、万花筒和星云效果。

---

> 来源：`misa工作区/米莎插件/BetterTooltip_reborn/.learnings/FEATURE_REQUESTS.md:3`；目录键：`misa工作区/米莎插件/BetterTooltip_reborn::FEAT-20260808-001@fb904ed2`

---

## [LRN-20260806-001] correction

**Logged**: 2026-08-06T00:00:00+08:00
**Priority**: high
**Status**: resolved
**Area**: frontend

### Summary
人格解体模组编辑器的 ShowIf 只解析方法或属性，Flags 枚举也不会显示为多选。

### Details
BetterTooltip 首次实测中，字段名形式的 ShowIf 没有隐藏任何配置；修饰键 Flags 枚举被编辑器画成普通单选下拉。Unity 运行时扩展组件还应使用 public 类型，并精确绑定 Tooltip 重载，不能只以编译成功推断实际挂载成功。

### Suggested Action
所有条件显示都使用 public bool 方法；多键配置使用独立布尔字段；运行时 UI 组件公开并为实际重载建立精确补丁与异常日志。

### Metadata
- Source: user_feedback
- Related Files: BetterTooltipData.cs, BetterTooltipPatches.cs, BetterTooltipController.cs
- Tags: odin, editor, harmony, unity-ui

### Resolution
- **Resolved**: 2026-08-06T00:00:00+08:00
- **Notes**: ShowIf 全部改为公开方法；修饰键改为三个复选框；运行时组件公开；Tooltip 重载精确补丁并在异步完成后重新配置。最终构建 0 警告、0 错误。

---

> 来源：`misa工作区/米莎插件/BetterTooltip_reborn/.learnings/LEARNINGS.md:28`；目录键：`misa工作区/米莎插件/BetterTooltip_reborn::LRN-20260806-001@4ff0f60b`

---

## [LRN-20260806-002] correction

**Logged**: 2026-08-06T00:00:00+08:00
**Priority**: high
**Status**: resolved
**Area**: frontend

### Summary
自定义 UI 已出现但被官方面板覆盖时，不能继续按“补丁未执行”诊断。

### Details
BetterTooltip 1.0.1 的黑色扩展背景已经证明控制器执行成功。真正风险是插件在官方 SetItemDescription 尚未完成时过早创建 UI，随后官方异步 Open 继续布局和显隐；第二次配置又与 Unity 延迟 Destroy 叠加，形成两套视觉状态。

### Suggested Action
只在官方异步 Open 完成后配置一次 UI；创建自定义视觉前完成 Canvas 布局；扩展 Localization 类型覆盖 GetValue 作为所有原版文本读取路径的兜底。

### Metadata
- Source: user_feedback
- Related Files: BetterTooltipController.cs, BetterTooltipPatches.cs, BetterTooltipData.cs
- Tags: unity-ui, lifecycle, async, layering
- See Also: LRN-20260806-001

### Resolution
- **Resolved**: 2026-08-06T00:00:00+08:00
- **Notes**: 删除 SetItemDescription 早期 UI 配置；只在异步 Open 完成后接管；Canvas 布局稳定后创建视觉；两种扩展描述覆盖 GetValue；1.0.2 构建通过。

---

> 来源：`misa工作区/米莎插件/BetterTooltip_reborn/.learnings/LEARNINGS.md:170`；目录键：`misa工作区/米莎插件/BetterTooltip_reborn::LRN-20260806-002@77ae96b5`

---

## [LRN-20260806-003] correction

**Logged**: 2026-08-06T00:00:00+08:00
**Priority**: high
**Status**: resolved
**Area**: tests

### Summary
Unity UI 的静态调用链不能替代运行时文本与矩形观测。

### Details
BetterTooltip 连续两次依据源码时序修改后仍复现。截图能证明自定义背景执行，却不能区分正则/配置状态、目标 Text 绑定、Sprite 透明留白和实际世界矩形。

1.0.3 已确认加载但未出现任何 Unity Debug 诊断行；因此改用 BepInEx ManualLogSource，并在启动时审计 Harmony 所有者，在原版基类路径增加标记探针。

用户通过修改扩展背景颜色确认大圆角遮罩确实属于 BetterTooltip；背景方向现已收窄为自定义图形使用了完整 Image_ItemTip Rect，而官方金框只覆盖其 Sprite 可见区或内部布局区。

### Suggested Action
修复前输出带唯一标签的文本阶段日志与 UI 几何日志；拿到一次真实悬停数据后只修改被证实的边界，并删除全部临时日志。

### Metadata
- Source: user_feedback
- Related Files: BetterTooltipDiagnostics.cs, BetterTooltipController.cs, BetterTooltipData.cs
- Tags: unity-ui, instrumentation, tooltip
- See Also: LRN-20260806-002

### Resolution
- **Resolved**: 2026-08-07T19:30:00+08:00
- **Notes**: 运行日志证实弯引号正规化与 FixedItem 装饰容器错误；两项均修复，并完成诊断日志清理。

---

> 来源：`misa工作区/米莎插件/BetterTooltip_reborn/.learnings/LEARNINGS.md:138`；目录键：`misa工作区/米莎插件/BetterTooltip_reborn::LRN-20260806-003@7dcaffd6`

---

## [LRN-20260807-004] correction

**Logged**: 2026-08-07T00:00:00+08:00
**Priority**: high
**Status**: resolved
**Area**: tests

### Summary
BepInEx 运行诊断应先用一条与插件加载提示完全相同的 Info 通道做连通性校验。

### Details
BetterTooltip 1.0.4 已确认加载，但用户侧没有看到 ManualLogSource.LogWarning 诊断。仅增加更多探针不能解决日志通道本身不可见的问题。诊断版本必须在 Awake 中无条件输出唯一 Info 标记，再让补丁审计和悬停链路复用同一 ManualLogSource.LogInfo 通道。

### Suggested Action
使用 `[BetterTooltipTrace]` 作为唯一前缀；首先确认 Awake 连通行，其次检查 PATCH 审计，最后再依据悬停时的 PROBE、TEXT、LAYER 行定位行为问题。修复完成后删除高频临时日志。

### Metadata
- Source: user_feedback
- Related Files: BetterTooltipPlugin.cs, BetterTooltipDiagnostics.cs
- Tags: bepinex, diagnostics, logging, harmony

### Resolution
- **Resolved**: 2026-08-07T19:30:00+08:00
- **Notes**: Info 通道成功取得完整运行链路；定位完成后已从 1.0.9 移除所有 BetterTooltipTrace 临时探针。

---

> 来源：`misa工作区/米莎插件/BetterTooltip_reborn/.learnings/LEARNINGS.md:111`；目录键：`misa工作区/米莎插件/BetterTooltip_reborn::LRN-20260807-004@b5b8403f`

---

## [LRN-20260807-005] knowledge_gap

**Logged**: 2026-08-07T15:30:00+08:00
**Priority**: high
**Status**: resolved
**Area**: frontend

### Summary
游戏的 LocalizationKeyData.GetValue 会把 Tooltip 标记中的英文直引号正规化为中文弯引号。

### Details
编辑器输入 `{$tooltip:1="text"$}`，运行时 GetValue 的输入仍是直引号，但输出及控制器收到的 composed 文本已经是 `{$tooltip:1=“text”$}`。仅匹配直引号的正则因此不会消费标记。

### Suggested Action
自定义嵌入式语法解析器必须同时接受成对的 `"..."` 与 `“...”`，并用两类样例做回归检查。

### Metadata
- Source: user_feedback
- Related Files: BetterTooltipTextParser.cs
- Tags: localization, regex, smart-quotes, tooltip
- See Also: LRN-20260806-003

### Resolution
- **Resolved**: 2026-08-07T15:30:00+08:00
- **Notes**: RevealRegex 已支持两种成对引号；本地 .NET Regex 样例均成功解析 index=1、hint=按下shift。

---

> 来源：`misa工作区/米莎插件/BetterTooltip_reborn/.learnings/LEARNINGS.md:83`；目录键：`misa工作区/米莎插件/BetterTooltip_reborn::LRN-20260807-005@4c49b0d0`

---

## [LRN-20260807-006] correction

**Logged**: 2026-08-07T16:15:00+08:00
**Priority**: high
**Status**: resolved
**Area**: frontend

### Summary
FixedItem Tooltip 的布局外框与可装饰内容框不是同一个 RectTransform。

### Details
`Trans_ScrollItemDetail` 与 `Viewport` 均为 178×285，是外层滚动/遮罩区域；实际金框内容位于 `Trans_ScrollItemDetailInfoRoot`，尺寸为 174×184.62。把自定义背景铺满外层会形成明显大于原版金框的色块，并错误隐藏外层官方 Image。

### Suggested Action
FixedItem 的背景、边框、圆角使用 `Trans_ScrollItemDetailInfoRoot`；最大宽度、最小高度等布局设置继续使用 `Trans_ScrollItemDetail`，不要用一个通用容器同时承担两种职责。

### Metadata
- Source: user_feedback
- Related Files: BetterTooltipController.cs, BetterTooltipDiagnostics.cs
- Tags: unity-ui, rect-transform, scroll-rect, tooltip
- See Also: LRN-20260806-002, LRN-20260806-003

### Resolution
- **Resolved**: 2026-08-07T16:15:00+08:00
- **Notes**: 新增独立 GetDecorationContainer；FixedItem 装饰切换到 InfoRoot，布局容器保持不变。

---

> 来源：`misa工作区/米莎插件/BetterTooltip_reborn/.learnings/LEARNINGS.md:55`；目录键：`misa工作区/米莎插件/BetterTooltip_reborn::LRN-20260807-006@21154a7c`

---

## [LRN-20260808-001] correction

**Logged**: 2026-08-08T02:00:00+08:00
**Priority**: high
**Status**: resolved
**Area**: frontend

### Summary
旋转天空盒几何必须把几何旋转与色场采样坐标分离，六芒星应保持两个三角形的结构语义。

### Details
把顶点色直接绑定到旋转边段会让颜色和星点像贴纸一样随几何旋转，不具备天空盒观感。正确近似是在 Tooltip/屏幕固定坐标中采样色场，让旋转几何穿过静止色场；六芒星不能用十二角实体星替代，应由两个带状三角形组成，内部天空与外端描边使用独立色场，星点仅出现在带状天空中。

### Suggested Action
程序化天空材质统一使用固定空间采样函数；旋转只改变几何位置，不改变采样坐标。结构性符号按用户参考图保持拓扑而非仅保持轮廓相似。

### Metadata
- Source: user_feedback
- Related Files: BetterTooltipBuiltInEffects.cs
- Tags: unity-ui, skybox, procedural-mesh, correction

### Resolution
- **Resolved**: 2026-08-08T02:00:00+08:00
- **Notes**: 六边环改为固定空间天空色场；六芒星恢复双三角带状网格并拆分内外天空。

---

> 来源：`misa工作区/米莎插件/BetterTooltip_reborn/.learnings/LEARNINGS.md:1`；目录键：`misa工作区/米莎插件/BetterTooltip_reborn::LRN-20260808-001@7b1592fe`

---

## [LRN-20260808-002] correction

**Logged**: 2026-08-08T16:30:00+08:00
**Priority**: high
**Status**: resolved
**Area**: frontend

### Summary
Unity UI 中，以父节点 pivot 为原点计算出的局部坐标必须配合同一 pivot 锚点；闭合粗线多边形必须使用共享角点的带状网格。

### Details
特效根节点通过 `parent.InverseTransformPoint` 得到的坐标位于父节点 pivot 坐标系。若根节点锚点固定为 `(0, 0)`，非左下 pivot 的父节点会让整个特效产生半个父矩形大小的偏移。六边环若把每条边拆成独立的粗线四边形，端帽在角点处不会共享内外顶点，会出现尖刺、裂缝和视觉错位。

### Suggested Action
同步外层 UI 特效时把 `anchorMin/anchorMax` 设为 `parent.pivot`；闭合粗轮廓先构造同心内外多边形，再按相邻共享顶点生成闭合 quad band。越界装饰还应提供“面板下方且不裁切”的独立层级，避免为了越界显示而覆盖文字。

### Metadata
- Source: user_feedback
- Related Files: BetterTooltipEffectRuntime.cs, BetterTooltipBuiltInEffects.cs, BetterTooltipEffectApi.cs
- Tags: unity-ui, rect-transform, procedural-mesh, layering, correction
- See Also: LRN-20260808-001

### Resolution
- **Resolved**: 2026-08-08T16:30:00+08:00
- **Notes**: 根节点改用父 pivot 锚点；六边环改为共享角点的闭合带状网格；新增面板下方不裁切层并设为六边环默认层。

---

> 来源：`misa工作区/米莎插件/BetterTooltip_reborn/.learnings/LEARNINGS.md:197`；目录键：`misa工作区/米莎插件/BetterTooltip_reborn::LRN-20260808-002@0ac0bf89`

---

## [LRN-20260808-003] correction

**Logged**: 2026-08-08T19:45:00+08:00
**Priority**: high
**Status**: resolved
**Area**: frontend

### Summary
Unity UI 图形尺寸越过宿主 Rect 不等于摆脱祖先 Mask；真正的越界层必须迁出受裁切父链。

### Details
图标万花筒虽然可把局部网格放大到图标范围之外，但效果根节点仍是图标父节点的子级，因此继续受到背包或滚动区域 Mask 裁切。六芒星也复用了逐边独立粗线，三角形尖端缺少共享的闭合接缝。

### Suggested Action
越界图标效果提升到当前 Canvas，并通过世界角点持续同步位置与尺寸；闭合三角环和多边形环统一使用共享内外顶点的 band mesh，不能用独立线段拼接。

### Metadata
- Source: user_feedback
- Related Files: BetterTooltipIcons.cs, BetterTooltipBuiltInEffects.cs
- Tags: unity-ui, mask, canvas, procedural-mesh, correction
- See Also: LRN-20260808-002

### Resolution
- **Resolved**: 2026-08-08T19:45:00+08:00
- **Notes**: 图标不裁切层提升到 Canvas；六芒星改为闭合双三角环网格。

---

> 来源：`misa工作区/米莎插件/BetterTooltip_reborn/.learnings/LEARNINGS.md:225`；目录键：`misa工作区/米莎插件/BetterTooltip_reborn::LRN-20260808-003@147ff21e`

---

## [LRN-20260809-001] correction

**Logged**: 2026-08-09T00:10:00+08:00
**Priority**: high
**Status**: resolved
**Area**: frontend

### Summary
把“下方不裁切”效果提升到 Canvas 后，若仍排在整个 UI 分支之前，它会被面板背景完全遮住。

### Details
图标六边环保持了 `IconSurface` 注册且运行时会创建，但 Canvas 根上的 sibling index 使用了图标所属顶层分支的前方位置。结果解决了 Mask 裁切，却把效果放到了整个背包界面下面。Canvas 层无法直接继承嵌套图标的局部前后关系。

### Suggested Action
Canvas 越界效果应放在所属 UI 分支之后；需要表达“效果在图标下方”时，在效果上方创建同步图标副本，并同步 Sprite、颜色、材质、旋转、缩放和位置。

### Metadata
- Source: user_feedback
- Related Files: BetterTooltipIcons.cs
- Tags: unity-ui, canvas, sibling-order, icon-effect, correction
- See Also: LRN-20260808-003

### Resolution
- **Resolved**: 2026-08-09T00:10:00+08:00
- **Notes**: 不裁切效果改到 UI 分支之后；BehindPanelUnclipped 自动创建同步图标覆盖层；坐标同步保留旋转与缩放。

---

> 来源：`misa工作区/米莎插件/BetterTooltip_reborn/.learnings/LEARNINGS.md:253`；目录键：`misa工作区/米莎插件/BetterTooltip_reborn::LRN-20260809-001@7afa1217`

---

