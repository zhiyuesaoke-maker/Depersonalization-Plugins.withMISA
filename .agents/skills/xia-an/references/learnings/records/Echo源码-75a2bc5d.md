# misa工作区/米莎插件/Echo源码 的 Learning 归档

此文件由 `scripts/sync-learnings.ps1` 从项目原始日志生成。通过 `CATALOG.tsv` 搜索后，只读取命中条目附近的行段。

## [ERR-20260811-001] tool-interface

**Logged**: 2026-08-11T00:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: infra

### Summary
首次读取技能时误用了当前会话不存在的 `exec_command` 嵌套工具名。

### Error
```text
TypeError: tools.exec_command is not a function
```

### Context
- 当前工具接口提供的是 `shell_command`。
- 失败发生在任何项目修改之前。

### Suggested Fix
每个新会话以当前工具声明为准，不沿用旧会话中的嵌套工具名称。

### Metadata
- Reproducible: yes
- Related Files: none

### Resolution
- **Resolved**: 2026-08-11T00:00:00+08:00
- **Notes**: 后续命令已改用 `shell_command`。

---

> 来源：`misa工作区/米莎插件/Echo源码/.learnings/ERRORS.md:29`；目录键：`misa工作区/米莎插件/Echo源码::ERR-20260811-001@da4f7901`

---

## [ERR-20260811-002] verification-command

**Logged**: 2026-08-11T20:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: infra

### Summary
在已经位于项目目录时再次拼接项目相对路径，并把构建混入复合 PowerShell 检查命令，造成错误的文件路径和 SDK 沙箱权限失败。

### Error
```text
Get-Item: 路径中重复了 misa工作区\米莎插件\Echo源码
MSB4184: Access to C:\Users\Administrator\AppData\Local\Microsoft SDKs is denied
```

### Context
- 工作目录已经是 Echo源码，却再次把项目相对路径加到文件名之前。
- 已获准的 `dotnet build` 被放进复合 PowerShell 命令，未按独立构建命令执行。

### Suggested Fix
在项目工作目录内只使用项目内相对路径；文件检查与 `dotnet build` 分开调用，构建保持为独立命令。

### Metadata
- Reproducible: yes
- Related Files: editorCuteHelperOmega.csproj

### Resolution
- **Resolved**: 2026-08-11T20:00:00+08:00
- **Notes**: 后续检查拆分，独立重跑构建。

---

> 来源：`misa工作区/米莎插件/Echo源码/.learnings/ERRORS.md:93`；目录键：`misa工作区/米莎插件/Echo源码::ERR-20260811-002@68e920e8`

---

## [ERR-20260812-001] tool-interface

**Logged**: 2026-08-12T00:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: infra

### Summary
会话节点切换后沿用了上一节点的 `shell_command` 嵌套工具名，而当前接口仅提供 `exec_command`。

### Error
```text
TypeError: tools.shell_command is not a function
```

### Context
- 发生在读取技能文件时，未修改项目源码。
- 当前工具声明与前一节点不同。

### Suggested Fix
每个新节点首次调用前重新以当前工具声明为准，不能沿用摘要里的嵌套工具名称。

### Metadata
- Reproducible: yes
- Related Files: none

### Resolution
- **Resolved**: 2026-08-12T00:00:00+08:00
- **Notes**: 改用 `exec_command` 后继续。

---

> 来源：`misa工作区/米莎插件/Echo源码/.learnings/ERRORS.md:61`；目录键：`misa工作区/米莎插件/Echo源码::ERR-20260812-001@ac465950`

---

## [ERR-20261004-001] harmony-verification-runtime

**Logged**: 2026-10-04
**Priority**: low
**Status**: resolved
**Area**: tests

### Summary
游戏所带 Harmony 2.5.5 / MonoMod 在 .NET 10 验证进程中初始化失败，验证程序应与插件同为 net472。

### Error
```text
Could not load MonoMod.Utils, Version=21.8.19.1
补齐依赖后：HarmonyLib.AccessTools..cctor / MethodInvoker.GetHandler NullReferenceException
```

### Resolution
- 改为 net472，引用 Bpinex core 中的 MonoMod.Utils/RuntimeDetour，同版 Harmony 调用测试及 62 项断言通过。
- 真实游戏 DLL 的独立 CLR 安装检查虽完成五个目标安装，退出仍出现 Unity 原生环境异常；不作为运行通过依据。保留可重复的测试桩/IL 验证，游戏内 UI 和耗时回归另做。

### Metadata
- Reproducible: yes
- Related Files: E:/MISA/Managed/misa工作区/米莎插件/Echo验证/InteractionBoost/InteractionBoost.Tests.csproj

---

> 来源：`misa工作区/米莎插件/Echo源码/.learnings/ERRORS.md:3`；目录键：`misa工作区/米莎插件/Echo源码::ERR-20261004-001@ec021b65`

---

## [LRN-20260808-001] correction

**Logged**: 2026-08-08T01:35:00+08:00
**Priority**: high
**Status**: resolved
**Area**: backend

### Summary
终端补全必须区分编辑器实时配置表与正式游戏运行时资源快照。

### Details
最初把道具、Buff、特质和神话物品统一实现为配置修订轮询与自动缓存重建，导致不必要的复杂度，并可能把重建成本移动到 Tab 或随机帧。项目约定是：编辑器内直接复用 `MODHelper` 的官方编辑器下拉列表；正式游戏只在启动时建立一次当前资源快照，之后由用户显式执行 `load` 刷新。

### Suggested Action
新增补全来源时先判断其生命周期：编辑器来源直接读官方列表；正式游戏来源保持稳定缓存，并把磁盘加载与缓存刷新绑定到显式 `load`，不要添加轮询失效机制。

### Metadata
- Source: user_feedback
- Related Files: ECHO_Terminal.cs
- Tags: terminal, completion, editor, runtime-cache, load
- Pattern-Key: echo.completion.editor-live-runtime-manual-load
- Recurrence-Count: 1
- First-Seen: 2026-08-08
- Last-Seen: 2026-08-08

### Resolution
- **Resolved**: 2026-08-08T01:35:00+08:00
- **Notes**: 已改为编辑器直读官方列表、正式游戏仅启动快照和手动 load 刷新；编译通过。

---

> 来源：`misa工作区/米莎插件/Echo源码/.learnings/LEARNINGS.md:3`；目录键：`misa工作区/米莎插件/Echo源码::LRN-20260808-001@6c80d8e7`

---

## [LRN-20260809-001] correction

**Logged**: 2026-08-09T15:08:00+08:00
**Priority**: high
**Status**: resolved
**Area**: backend

### Summary
正式游戏的手动 `load` 必须先重新登记全局资源来源，不能只调用 `LoadAllFileData()`。

### Details
`BaseFactory.LoadAllFileData()` 只消费当前 `LoadFileDatas` 中已有的路径；进入模组后，该表可能只覆盖当前流程所需的一小部分配置。要重建全游戏补全索引，必须先用 `GetLoadInfoData(EResLoadType.All)` 生成工厂登记信息，再串行调用 `MODHelper.GetAllFactoryConfig(..., EResLoadType.All)` 扫描 BuildIn、CloudStorage 和 UGC，最后调用 `LoadAllFileData()`。重复登记前还应清空旧 `LoadFileDatas`，否则每次 `load` 都会积累重复路径并越来越慢。

### Suggested Action
保持“编辑器读取官方实时列表；正式游戏仅由显式 `load` 建立稳定快照”的边界，并把正式游戏的 `load` 固定为“清旧路径 → 全来源登记 → 加载数据 → 重建索引”。

### Metadata
- Source: user_feedback
- Related Files: ECHO_Terminal.cs
- Tags: terminal, completion, formal-game, resource-registration, load
- See Also: LRN-20260808-001
- Pattern-Key: echo.completion.runtime-load-register-all-sources
- Recurrence-Count: 1
- First-Seen: 2026-08-09
- Last-Seen: 2026-08-09

### Resolution
- **Resolved**: 2026-08-09T15:08:00+08:00
- **Notes**: 正式游戏的显式 `load` 已恢复官方全来源登记链，编译通过。

---

> 来源：`misa工作区/米莎插件/Echo源码/.learnings/LEARNINGS.md:65`；目录键：`misa工作区/米莎插件/Echo源码::LRN-20260809-001@5adcac14`

---

## [LRN-20260811-001] best_practice

**Logged**: 2026-08-11T00:00:00+08:00
**Priority**: high
**Status**: resolved
**Area**: backend

### Summary
重启 Battlehub 资源导入器时必须同时重建 ImportFile 窗口和 ImporterModel，并跨帧等待 Unity 完成销毁。

### Details
`ImportFileViewModel.Start()` 负责从本地化服务设置“导入/取消”并缓存 `IImporterModel`；其 `DialogViewModel.Settings` 默认值则是 `OK/Cancel`。仅销毁 `RuntimeEditor.m_importer` 会让仍存活的 ImportFileViewModel 继续持有失效模型和旧对话框状态。正确顺序是：用 `IWindowManager` 销毁全部 ImportFile 窗口，解绑并销毁旧 ImporterModel，清空 RuntimeEditor 的版本敏感私有引用，等待一帧完成 OnDestroy，再通过 `IOC.Resolve<IImporterModel>()` 强制创建新模型。下一次必须由官方 `CreateOrActivateWindow` 入口创建窗口并自然执行 Start。

### Suggested Action
凡是重建 Battlehub 模型，都先盘点持有该模型的窗口/视图模型；不要单独销毁模型组件，也不要手工调用 Unity 生命周期方法或直接修补 UI 文本。

### Metadata
- Source: conversation
- Related Files: ImportRestarter .cs
- Tags: battlehub, importer, lifecycle, localization, window-manager
- Pattern-Key: echo.battlehub.restart-model-with-owning-window
- Recurrence-Count: 1
- First-Seen: 2026-08-11
- Last-Seen: 2026-08-11

### Resolution
- **Resolved**: 2026-08-11T00:00:00+08:00
- **Notes**: 已按官方窗口生命周期重写 ImportRestarter，并编译通过。

---

> 来源：`misa工作区/米莎插件/Echo源码/.learnings/LEARNINGS.md:34`；目录键：`misa工作区/米莎插件/Echo源码::LRN-20260811-001@b51f0900`

---

## [LRN-20260812-001] correction

**Logged**: 2026-08-12T20:15:00+08:00
**Priority**: medium
**Status**: pending
**Area**: config

### Summary
ECHO 测试包由用户自行重装，不应把“未部署”作为 UI 异常的默认原因，也不要未经再次明确要求覆盖创意工坊插件目录。

### Details
用户明确说明每轮都会重装插件。排查时应优先比较构建与已安装 DLL 哈希，并以实机已经成立的行为作为回退基线；构建完成后只交付项目 bin 产物。

### Suggested Action
后续默认仅运行构建并提供产物路径与哈希；只有用户明确要求部署时才覆盖工作坊插件文件。

### Metadata
- Source: user_feedback
- Related Files: editorCuteHelperOmega.csproj
- Tags: deployment, testing, echo

---

> 来源：`misa工作区/米莎插件/Echo源码/.learnings/LEARNINGS.md:96`；目录键：`misa工作区/米莎插件/Echo源码::LRN-20260812-001@7bfa5181`

---

## [LRN-20260924-001] correction

**Logged**: 2026-09-24T20:05:00+08:00
**Priority**: high
**Status**: pending
**Area**: editor-ui

### Summary
Battlehub 自定义窗口修复必须同时验证原生 Scene 输入链和自定义窗口的注册、创建、重开链。

### Details
房间关系窗口最初使用裸 `RuntimeWindow`，默认被登记成 `Scene`，导致绘制模式从 `IRTE.GetWindow(Scene)` 取到错误窗口。改成 `Custom` 后绘制恢复，但移除模板保活暴露了另一条生命周期问题：窗口描述符可能仍在，而运行时创建的 `ContentPrefab` 已销毁或 `WindowDescriptor.Created` 残留为 1，使 `CreateWindow` 返回 null。正确做法是按 Battlehub 原生模式在 `AwakeOverride` 中先设置 `WindowType = Custom`，由当前 `IWindowManager.ComponentsRoot` 托管模板，并在每次打开前校验描述符、模板、存活窗口和 Created 计数。

### Suggested Action
以后修改编辑器窗口注册时，至少回归：Scene/BrushDraw 输入、菜单首次打开、关闭后重开、恢复布局后打开、重新进入编辑器后打开；禁止用吞掉 `NullReferenceException` 维持半初始化窗口。

### Metadata
- Source: user_feedback
- Related Files: ECHO_RoomGraph.cs
- Tags: battlehub, runtime-window, room-graph, lifecycle, regression
- Pattern-Key: echo.roomgraph.custom-window-lifecycle
- Recurrence-Count: 1
- First-Seen: 2026-09-24
- Last-Seen: 2026-09-24

### Resolution
- **Pending runtime verification**: 2026-09-24T20:05:00+08:00
- **Notes**: 已完成源码自愈、Release 构建与 DLL IL 检查；等待实机确认房间图打开、关闭重开及绘制三条链同时正常。

---

> 来源：`misa工作区/米莎插件/Echo源码/.learnings/LEARNINGS.md:119`；目录键：`misa工作区/米莎插件/Echo源码::LRN-20260924-001@f309d27e`

---

