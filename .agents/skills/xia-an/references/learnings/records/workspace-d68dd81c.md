# <workspace> 的 Learning 归档

此文件由 `scripts/sync-learnings.ps1` 从项目原始日志生成。通过 `CATALOG.tsv` 搜索后，只读取命中条目附近的行段。

## [ERR-20260818-001] git-status-workspace-root

**Logged**: 2026-08-18T00:00:00+08:00
**Priority**: low
**Status**: pending
**Area**: config

### Summary
The desktop workspace advertised a readable `.git` path, but Git did not recognize the workspace root as a repository.

### Error
```
fatal: not a git repository (or any of the parent directories): .git
```

### Context
- Command attempted: `git status --short -- 'misa工作区/米莎插件/AI助手'`
- Working directory: `E:\MISA\Managed`
- The environment context listed `E:\MISA\Managed\.git` as readable.

### Suggested Fix
Inspect whether `.git` is missing, inaccessible, or represented by incomplete workspace metadata before relying on Git status.

### Metadata
- Reproducible: yes
- Related Files: `.git`

---

> 来源：`.learnings/ERRORS.md:763`；目录键：`<workspace>::ERR-20260818-001@5dac5835`

---

## [ERR-20260818-002] recursive-codex-config-search

**Logged**: 2026-08-18T00:00:00+08:00
**Priority**: high
**Status**: resolved
**Area**: config

### Summary
A broad recursive search under the Codex configuration root included authentication material in command output.

### Error
Sensitive configuration content was returned while searching for MCP-related keys.

### Context
- Operation attempted: recursive text search under the entire Codex configuration directory
- The search was intended to locate non-sensitive MCP configuration references.
- No credential value is recorded in this log.

### Suggested Fix
Never recursively search the Codex configuration root. Restrict reads to explicitly named non-sensitive files such as `config.toml`, and exclude authentication, session, history, and state files.

### Metadata
- Reproducible: yes
- Related Files: Codex local configuration

### Resolution
- **Resolved**: 2026-08-18T00:00:00+08:00
- **Notes**: Stopped broad searches and switched to explicit official documentation pages and narrowly scoped files.

---

> 来源：`.learnings/ERRORS.md:945`；目录键：`<workspace>::ERR-20260818-002@22ada5b0`

---

## [ERR-20260818-003] standalone-plugin-build-references

**Logged**: 2026-08-18T15:35:00+08:00
**Priority**: low
**Status**: resolved
**Area**: build

### Summary
The source-only plugin folder initially lacked a project file and explicit references required for standalone compilation.

### Error
Initial builds reported unresolved namespaces/types for task support, Unity JSON serialization, Sirenix, and `VisualEditorView`.

### Context
- Build was intentionally confined to `misa工作区/米莎插件/AI助手`.
- External game assemblies were used only as read-only references.
- The main decompiled assembly was consulted narrowly to identify `Creator.VisualEditorView`.

### Suggested Fix
Keep a local SDK-style project with explicit compile items and game-library references; resolve game types from the main decompiled assembly before searching adjacent Unity sources.

### Metadata
- Reproducible: yes
- Related Files: `misa工作区/米莎插件/AI助手/ArcanicAIAssistant.csproj`

### Resolution
- **Resolved**: 2026-08-18T15:35:00+08:00
- **Notes**: Added the local project and required references/import. Final build completed with zero errors and nine non-blocking warnings.

---

> 来源：`.learnings/ERRORS.md:914`；目录键：`<workspace>::ERR-20260818-003@9ba9f86f`

---

## [ERR-20260818-004] framework-tail-patch-anchor

**Logged**: 2026-08-18T16:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: docs

### Summary
Appending a runtime discovery to the plugin framework failed because the document ended on a truncated code line without the expected closing fence.

### Error
`apply_patch verification failed: Failed to find expected lines`

### Context
- The initial patch assumed a closing Markdown fence after `SaveInterludeCompleteKey`.
- A narrow `rg` check showed that the file actually ended on that incomplete signature.

### Suggested Fix
Inspect the exact tail before patching malformed or truncated documentation, then anchor on the last verified line.

### Metadata
- Reproducible: yes
- Related Files: `.agents/skills/depersonalization-plugin/人格解体源代码框架.md`

### Resolution
- **Resolved**: 2026-08-18T16:00:00+08:00
- **Notes**: Re-anchored the patch on the exact final line, restored the closing fence, and appended the verified ArkStory type notes.

---

> 来源：`.learnings/ERRORS.md:884`；目录键：`<workspace>::ERR-20260818-004@199ff1f4`

---

## [ERR-20260818-005] final-regex-verification

**Logged**: 2026-08-18T16:50:00+08:00
**Priority**: low
**Status**: resolved
**Area**: tests

### Summary
A final source-line verification used an over-escaped alternation regex and failed to parse.

### Error
`rg: regex parse error: unclosed group`

### Context
- The failed command only searched source text after a successful build.
- No source file or binary was changed by the command.

### Suggested Fix
For several literal C# markers in PowerShell, use `rg -F` with repeated `-e` arguments instead of composing one heavily escaped regex.

### Metadata
- Reproducible: yes
- Related Files: `misa工作区/米莎插件/AI助手/ArcanicAIAssistant.cs`

### Resolution
- **Resolved**: 2026-08-18T16:50:00+08:00
- **Notes**: Re-ran verification with fixed-string patterns; all expected safety markers and version strings were found.

---

> 来源：`.learnings/ERRORS.md:854`；目录键：`<workspace>::ERR-20260818-005@27e62660`

---

## [ERR-20260818-006] powershell-rg-wildcard

**Logged**: 2026-08-18T22:30:00+08:00
**Priority**: low
**Status**: resolved
**Area**: tests

### Summary
A PowerShell `rg` command passed a Windows wildcard path directly, producing an invalid-path diagnostic.

### Error
`rg: .\\*.cs: 文件名、目录名或卷标语法不正确。`

### Context
- The explicit source file search still returned the needed results.
- This was read-only and did not affect the game or workspace files.

### Suggested Fix
Pass the directory to `rg` and use `-g '*.cs'`, or list explicit files; do not pass a PowerShell-style wildcard as an rg path argument on Windows.

### Metadata
- Reproducible: yes
- Related Files: `misa工作区/米莎插件/AI助手`

### Resolution
- **Resolved**: 2026-08-18T22:30:00+08:00
- **Notes**: Subsequent searches used explicit paths and completed successfully.

---

> 来源：`.learnings/ERRORS.md:824`；目录键：`<workspace>::ERR-20260818-006@6e0aed71`

---

## [ERR-20260820-001] echo-workspace-relocation-references

**Logged**: 2026-08-20T00:00:00+08:00
**Priority**: medium
**Status**: resolved
**Area**: config

### Summary
ECHO 的首次编译仍使用旧 Steam 工作区绝对路径，导致 Harmony 和 BepInEx 引用全部失效。

### Error
`MSB3245: 未能解析程序集 0Harmony / BepInEx`，随后产生大量缺失类型错误。

### Context
- 用户已把完整 Managed 工作区迁移到 `E:/MISA/Managed`。
- `editorCuteHelperOmega.csproj` 仍硬编码迁移前的 Steam 安装目录。
- 游戏程序集和 BepInEx 核心库在新工作区中的相对层级保持不变。

### Suggested Fix
可迁移的本地插件工程应以 `$(MSBuildProjectDirectory)` 为基准引用 Managed 根目录和 BepInEx 核心目录，避免绑定具体磁盘安装路径。

### Metadata
- Reproducible: yes
- Related Files: `misa工作区/米莎插件/Echo源码/editorCuteHelperOmega.csproj`

### Resolution
- **Resolved**: 2026-08-20T00:00:00+08:00
- **Notes**: 改用相对路径后重新编译成功，0 错误。

---

> 来源：`.learnings/ERRORS.md:976`；目录键：`<workspace>::ERR-20260820-001@d84df84f`

---

## [ERR-20260821-001] powershell-readback-validation

**Logged**: 2026-08-21T19:24:00+08:00
**Priority**: medium
**Status**: resolved
**Area**: tests

### Summary

PowerShell 回读校验在 `foreach` 语句后直接接管道，触发空管道元素解析错误；首次追加日志又误判了文件标题。

### Error

```text
ParserError: An empty pipe element is not allowed.
apply_patch verification failed: Failed to find expected lines: # Error Log
```

### Context

- 尝试汇总多个源码文件的字符数与 U+FFFD 检查。
- `foreach (...) { ... } | Format-Table` 在当前 PowerShell 解析器中失败。
- 写日志前没有先读取现有文件标题，错误假设为 `# Error Log`，实际是 `# Errors`。

### Suggested Fix

先把循环输出收集到数组变量，再格式化；修改已有文档前先读取锚点。

### Metadata

- Reproducible: yes
- Related Files: `misa工作区/米莎插件/多动症V2/*.cs`, `.learnings/ERRORS.md`
- Pattern-Key: powershell.foreach_pipe
- Recurrence-Count: 2
- Last-Seen: 2026-08-22

### Resolution

- **Resolved**: 2026-08-21T19:25:00+08:00
- **Notes**: 改用数组收集，并按实际标题重新追加日志。

---

> 来源：`.learnings/ERRORS.md:720`；目录键：`<workspace>::ERR-20260821-001@5a622ad9`

---

## [ERR-20260821-002] repeated-rg-pattern-and-wildcard-errors

**Logged**: 2026-08-21T00:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: config

### Summary
Two review searches repeated known `rg` mistakes: an unclosed grouped regex and a wildcard embedded in a Windows path.

### Error
```
rg: regex parse error: unclosed group
os error 123: invalid Windows wildcard path
```

### Context
- Used a complex escaped alternation to search save calls.
- Passed `MOD_Data_Room*` as a path instead of using a directory plus `-g`.

### Suggested Fix
Use repeated fixed-string `-e` patterns and filter filenames with `-g` rather than embedding wildcards in Windows paths.

### Metadata
- Reproducible: yes
- Related Files: `misa工作区/米莎插件/AI助手/ArcanicAIAssistant.cs`
- See Also: ERR-20260818-005, ERR-20260818-006
- Recurrence-Count: 4
- Last-Seen: 2026-09-04

### Resolution
- **Resolved**: 2026-08-21T00:00:00+08:00
- **Notes**: Subsequent searches used explicit files or directory-scoped glob filters. On 2026-08-22 the same root cause recurred once when `BaseRoomConfig.cs` was guessed under a namespace-shaped `MOD` folder; source lookup was immediately changed to `rg --files` before any further read. On 2026-09-04 a combined alternation for Echo/BrushDraw evidence again produced an unclosed-group error; the search was immediately replaced with fixed-string, one-pattern-per-call lookups.

---
## 2026-09-06 — CUA REPL 参数名误用

- **现象**：调用 `mcp__cua_repl.js` 时传入了 `javascript` / `description`，工具拒绝未知字段。
- **原因**：沿用了旧接口印象；当前接口字段是 `code`、`title`、`timeout_ms`。
- **改进**：每次按当轮工具 schema 组装 CUA 请求，不复用旧字段名。
## 2026-09-06 — CUA 顶层不存在 getTabs

- **现象**：`cua.getTabs()` 报 `is not a function`；`cua.getState()` 正常返回浏览器与标签列表。
- **原因**：标签获取属于 browser 绑定，不是 `cua` 顶层方法。
- **改进**：先用 `cua.getState()` 找 browser id，再 `cua.getBrowser(id)`，随后从 browser 获取标签页。
## 2026-09-06 — 隐藏边缘标签不可按可见角色定位

- **现象**：浏览器自动化按“文件处理器”按钮角色点击时无匹配。
- **原因**：主标签默认悬在窗口上缘之外，自动化可见性筛选不会把它视为可点击目标。
- **改进**：界面验证优先使用产品已有的 `Alt+1/2/3` 工作台快捷键，或先悬浮热区再定位。
## 2026-09-06 — CUA Locator evaluate 未返回原生 Canvas

- **现象**：在 `locator.evaluate` 回调里调用 `canvas.getContext()`，报 `getContext is not a function`。
- **原因**：当前 CUA Playwright 桥接传入的是受限元素代理，不保证暴露 Canvas 原生方法。
- **改进**：用可访问树和尺寸文本验证交互状态；像素级渲染验证改放到应用内测试或标准浏览器测试环境。
## 2026-09-06 — 工作区根目录并非可用 Git 仓库

- **现象**：在 `E:\\MISA\\Managed` 执行 `git status` 返回“not a git repository”。
- **原因**：当前挂载虽然允许读取 `.git` 路径，但该工作区没有可被 Git 识别的仓库元数据。
- **改进**：此项目交付以文件检查和构建结果为准；不要假设工作区根目录一定是 Git 仓库。
## 2026-09-06 — apply_patch 不接受同文件 Delete + Add

- **现象**：单个补丁中先删除再新增同一路径，校验报 multiple operations target。
- **原因**：`apply_patch` 要求一个补丁内每个目标文件只有一种操作。
- **改进**：重写现有文件使用单个 `Update File`，或拆成两次独立补丁。
## 2026-09-06 — CUA evaluate 的 window 代理不可扩展

- **现象**：尝试临时覆写 `window.showDirectoryPicker` 注入扫描夹具，报 object is not extensible。
- **原因**：当前浏览器桥接在 locator evaluate 中提供受限、冻结的全局代理。
- **改进**：不在 CUA 页面上下文 monkeypatch 浏览器 API；解析器验证使用独立单元测试或真实用户选择流程。
## 2026-09-06 — 扫描器夹具相对路径少退一级

- **现象**：Node 读取真实模组样本时落到了 `应用程序和其它/skill`，文件不存在。
- **原因**：从子项目目录到 `misa工作区/skill` 应使用 `../../skill`，误写为 `../skill`。
- **改进**：先按工作目录逐级核对相对路径，重试时使用已确认的两级父目录。
## 2026-09-06 — 大段 CSS 补丁上下文顺序不匹配

- **现象**：一次替换多个不相邻 CSS 区块时，`tree-preview` 上下文未按文件实际顺序命中。
- **原因**：补丁把后出现的编辑器区块放在了先出现的树区块之前，整体校验失败。
- **改进**：CSS 改动拆成局部替换与文件末尾追加，减少对长单行规则上下文的依赖。
## 2026-09-06 — Monaco 0.56 Worker 入口路径变化

- **现象**：Vite 无法解析 `monaco-editor/esm/vs/editor/editor.worker?worker`。
- **原因**：Monaco 0.56 安装包未暴露旧版 `editor.worker` 入口路径。
- **改进**：安装后先枚举包内实际 worker 文件，再按当前版本入口配置本地 worker。
## 2026-09-06 — 浏览器热重载后复用了失效标签句柄

- **现象**：CUA 报 `Tab 1 is not part of browser session`。
- **原因**：长时间构建和依赖优化后，旧的浏览器标签绑定已经失效。
- **改进**：出现 session mismatch 时重新读取浏览器状态并绑定当前 tab，不复用旧句柄。

## 2026-09-13 — 便携 Rust 命令遗漏环境变量后回退到 C 盘

- **现象**：直接调用 E 盘的 `cargo.exe` shim 时，rustup 尝试创建 `C:\\Users\\Administrator\\.rustup` 并因权限被拒绝。
- **原因**：新 shell 没有继承便携安装时的 `RUSTUP_HOME` 与 `CARGO_HOME`；shim 会按默认用户目录寻找工具链。
- **改进**：每次调用便携 Rust 前都显式设置 E 盘的 `RUSTUP_HOME`、`CARGO_HOME`、`TEMP` 与 `TMP`，不修改系统级环境变量。

## 2026-09-13 — 沙箱内 Cargo 无法访问 crates.io

- **现象**：`cargo check` 多次重试后仍无法连接 `index.crates.io:443`，尚未进入源码编译。
- **原因**：当前沙箱网络访问受限，本地 E 盘 Cargo 缓存尚不包含项目全部依赖。
- **改进**：保持所有 Cargo/Rustup/临时目录指向 E 盘，并仅为项目依赖下载与 `cargo check` 请求网络权限。

## 2026-09-13 — minimal Rust 工具链不含 rustfmt

- **现象**：`cargo fmt -- --check` 提示稳定工具链未安装 `cargo-fmt.exe`。
- **原因**：便携 Rust 使用 `--profile minimal` 安装，默认不包含 rustfmt 组件。
- **改进**：在同一 E 盘 Rustup 根目录按需添加 rustfmt，再执行格式检查。

## 2026-09-13 — 在前端项目根运行 cargo fmt

- **现象**：rustfmt 安装后首次执行 `cargo fmt`，提示当前目录及父目录不存在 `Cargo.toml`。
- **原因**：Tauri 的 Rust crate 位于子目录 `src-tauri`，命令误在前端项目根运行。
- **改进**：Rust 命令统一以 `src-tauri` 为工作目录，或显式传入 `--manifest-path src-tauri/Cargo.toml`。

## 2026-09-13 — rust-lld 不能替代缺失的 Windows SDK

- **现象**：首次指定错了 `rust-lld.exe` 层级；改为实际路径后，链接器仍找不到 `kernel32.lib`、`ntdll.lib` 等系统库。
- **原因**：Rust 自带 LLD，但 MSVC 目标仍依赖 Windows SDK import libraries；当前机器只装了 Visual Studio Installer，没有 C++ Build Tools/SDK。
- **改进**：不要把“存在 rust-lld”误判为完整 Windows 构建环境。生成桌面 EXE 前需由用户明确允许安装 Build Tools/Windows SDK，并评估其 C 盘写入行为。

## 2026-09-13 — 运行时 DLL 复制命令误写目标

- **现象**：第一次工具调用存在 JavaScript 语法错误；重试时又把 `libunwind.dll` 复制成工作区中的误命名文件 `misa工作区/应用 Santana`。
- **原因**：手工重输长中文绝对路径时发生截断/串词，且未复用已经验证的项目路径。
- **处理**：先用 `Get-Item -LiteralPath` 精确核对刚创建的 90,624 字节副本，再只删除该文件；随后把 DLL 复制到正确的 `src-tauri/target/release`。
- **改进**：长路径文件操作先声明任务专用变量并回显目标，或直接复用前一步验证过的完整路径；不在工具参数中临时重写路径。

## 2026-09-13 — Compress-Archive 压缩级别拼写错误

- **现象**：便携包首次压缩时把合法值 `Optimal` 误写为 `OptimalOptimal`，因此未生成 ZIP。
- **原因**：命令参数重复输入。
- **改进**：对枚举参数使用工具报错列出的精确值；重试前确认目标 ZIP 不存在，避免覆盖不确定产物。

> 来源：`.learnings/ERRORS.md:1038`；目录键：`<workspace>::ERR-20260821-002@a3e07c47`

---

## [ERR-20260821-003] powershell-nested-quote-in-rg-pattern

**Logged**: 2026-08-21T00:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: config

### Summary
A final fixed-string residual scan embedded an escaped JSON quote pattern inside a PowerShell double-quoted command, causing the argument to split into invalid paths.

### Error
```
rg: invalid filename, directory name, or volume label syntax (os error 123)
```

### Context
- Operation attempted: final residual scan after a successful plugin build.
- Source files and build output were unaffected.

### Suggested Fix
Avoid nested JSON quote patterns in PowerShell command strings; search the plain version token separately or use single-quoted PowerShell literals.

### Metadata
- Reproducible: yes
- Related Files: `misa工作区/米莎插件/AI助手`
- See Also: ERR-20260821-002

### Resolution
- **Resolved**: 2026-08-21T00:00:00+08:00
- **Notes**: Replaced the scan with simple fixed-string searches using separate commands.

---

> 来源：`.learnings/ERRORS.md:791`；目录键：`<workspace>::ERR-20260821-003@1d55375e`

---

## [ERR-20260821-004] git-status-from-nonrepository-root

**Logged**: 2026-08-21T00:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: config

### Summary
Ran `git status` from the Managed workspace root, which is not a Git repository.

### Error
```
fatal: not a git repository (or any of the parent directories): .git
```

### Context
- Operation attempted: determine the AI Assistant plugin's change baseline before review.
- The plugin is a standalone source folder without a repository root at `E:/MISA/Managed`.

### Suggested Fix
Check for a local `.git` directory before selecting a diff-based review; otherwise review the current source tree directly.

### Metadata
- Reproducible: yes
- Related Files: `misa工作区/米莎插件/AI助手`
- Previous ID: ERR-20260821-001 (同文件重号)

### Resolution
- **Resolved**: 2026-08-21T00:00:00+08:00
- **Notes**: Switched to a full static review of the current plugin source.

---

> 来源：`.learnings/ERRORS.md:1006`；目录键：`<workspace>::ERR-20260821-004@32c8562c`

---

## [ERR-20260822-001] arcanic-batch-room-persistence

**Logged**: 2026-08-22T23:10:00+08:00
**Priority**: critical
**Status**: in_progress
**Area**: config

### Summary

连续调用 Arcanic `create_room` 时没有逐间保存，导致 B-04 与 C-01 至 C-10 只有内存对象，没有生成房间配置文件。

### Error
```
创建调用与节点写入均返回 success=true，但磁盘仅存在：
VAD_B_参会住宿点.txt
VAD_B_公共厨房与商业街.txt
VAD_B_朔原公共图书馆.txt
VAD_C_联大外部广场.txt
```

### Context

- 操作模式：连续创建多个文字房间与空节点框架。
- 错误判断：把内存创建成功和后续手动注册误当成磁盘持久化完成。
- 实际行为：下一次 `create_room` 覆盖前一间未保存房间；只有显式保存切换过的房间和最后停留房间生成 `.txt`。

### Suggested Fix

重建缺失的 11 间房。每间创建节点后保存切换到已注册房间，等待异步保存完成，再检查目标 `.txt` 存在后继续。

### Metadata

- Reproducible: yes
- Related Files: `.agents/skills/depersonalization-editor/SKILL.md`
- See Also: LRN-20260822-001

---

> 来源：`.learnings/ERRORS.md:258`；目录键：`<workspace>::ERR-20260822-001@ebcd4fc1`

---

## [ERR-20260822-002] arcanic-switch-room-list-null-reference

**Logged**: 2026-08-22T16:52:00+08:00
**Priority**: medium
**Status**: resolved
**Area**: backend

### Summary

Arcanic MCP 的 `switch_room` 在省略 `roomKey`、尝试列出房间时触发空引用。

### Error

```text
切换房间失败: Object reference not set to an instance of an object.
```

### Context

- 当前编辑器打开文字房间 `VAD_出发的机场`。
- 调用参数为空对象，目标仅为读取房间列表。
- 调用未切换房间，也未写入编辑器数据。

### Suggested Fix

检查 `switch_room` 的列表分支是否错误解引用当前房间的可选根节点；文字房间没有 CameraRoot、LightRoot、PathRoot。修复前使用明确 `roomKey` 切换，并通过工程文件或其他只读接口检查房间是否存在。

### Metadata

- Reproducible: unknown
- Related Files: `misa工作区/米莎插件/AI助手`
- Tags: arcanic, mcp, text-room, switch-room

### Resolution

- **Resolved**: 2026-08-22T00:00:00+08:00
- **Notes**: 房间列表分支现已防护 `moduleCfg.Stages`、stage、room 与 mapData 的空值，并在本地插件工程复编译通过。

---

> 来源：`.learnings/ERRORS.md:639`；目录键：`<workspace>::ERR-20260822-002@14a0b0e6`

---

## [ERR-20260822-003] powershell-get-content-byte-encoding

**Logged**: 2026-08-22T00:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: config

### Summary

当前 PowerShell 的 `Get-Content` 不支持旧式 `-Encoding Byte`，导致读取大型 JSON 文件头失败。

### Error

```text
Cannot process argument transformation on parameter 'Encoding'. 'Byte' is not a supported encoding name.
```

### Context

- 只想读取 116 MB 图索引的前 4 KB，避免整文件进入输出。
- 失败发生在参数绑定阶段，文件未被修改。

### Suggested Fix

跨 PowerShell 版本读取固定字节数时使用 `System.IO.FileStream.Read`；不要依赖 `Get-Content -Encoding Byte`。

### Metadata

- Reproducible: yes
- Related Files: `喵法源代码/反编译源码_仅主程序集/游戏主程序集graph.json`

### Resolution

- **Resolved**: 2026-08-22T00:00:00+08:00
- **Notes**: 改用只读 `FileStream` 读取文件头。

---

> 来源：`.learnings/ERRORS.md:601`；目录键：`<workspace>::ERR-20260822-003@3f5a04ab`

---

## [ERR-20260822-004] guessed-decompiled-source-paths

**Logged**: 2026-08-22T00:00:00+08:00
**Priority**: medium
**Status**: resolved
**Area**: config

### Summary

一次源码检索把推测的具体文件路径与真实源码目录同时传给 `rg`，两个推测路径不存在，产生了无关报错。

### Error

```text
The system cannot find the file/path specified (os error 2/3).
```

### Context

- Operation attempted: locate sheet-data ID members in the decompiled main assembly.
- The directory-level search still returned useful matches; source files were unaffected.

### Suggested Fix

先以 `rg --files` 或目录级 `rg -g '*.cs'` 定位真实文件，再读取具体路径；不要把猜测路径加入同一条搜索命令。

### Metadata

- Reproducible: yes
- Related Files: `喵法源代码/反编译源码_仅主程序集/Assembly-CSharp`
- See Also: ERR-20260822-013

### Resolution

- **Resolved**: 2026-08-22T00:00:00+08:00
- **Notes**: 本轮审查中多次复发（猜测 `ItemData.cs` / `CharacterData.cs`、ModuleEditorInfo 文件名及 `VisualEditorView` 根目录位置）；随后改为只使用目录级 `rg -g '*.cs'` 或先定位真实文件。

---

> 来源：`.learnings/ERRORS.md:562`；目录键：`<workspace>::ERR-20260822-004@dac75848`

---

## [ERR-20260822-005] codex-cli-windowsapps-access-denied

**Logged**: 2026-08-22T00:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: config

### Summary

尝试用本机 `codex mcp --help` 核对客户端能力时，WindowsApps 中的 Codex 可执行文件被当前沙箱拒绝启动。

### Error

```text
Program 'codex.exe' failed to run: access denied.
```

### Context

- Operation attempted: read-only verification of locally installed Codex MCP transport options.
- Plugin sources and runtime state were unaffected.

### Suggested Fix

此类只读协议核对直接使用官方 Codex/MCP 文档作为回退；只有必须验证本机 CLI 行为时再申请启动权限。

### Metadata

- Reproducible: unknown
- Related Files: `misa工作区/米莎插件/AI助手/Codex连接说明.md`

### Resolution

- **Resolved**: 2026-08-22T00:00:00+08:00
- **Notes**: Switched to official documentation lookup.

---

> 来源：`.learnings/ERRORS.md:524`；目录键：`<workspace>::ERR-20260822-005@0cd52ba4`

---

## [ERR-20260822-006] apply-patch-delete-add-same-file

**Logged**: 2026-08-22T00:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: config

### Summary

一个 `apply_patch` 同时删除并新增同一路径，被判定为重复目标。

### Error

```text
invalid patch: multiple operations target ...\\SKILL.md
```

### Context

- 重写技能入口文件时把 Delete File 与 Add File 放进了同一个补丁。
- 补丁未应用，原文件保持不变。
- 同日记录构建与正则失败时，又把同一路径拆成两个 `Update File` 段；补丁同样原子拒绝，属于同一限制复发。

### Suggested Fix

重写同一路径时使用 Update File，或把删除与新增拆成两个原子补丁。

### Metadata

- Reproducible: yes
- Pattern-Key: apply_patch.same_path_multiple_operations
- Recurrence-Count: 1
- Last-Seen: 2026-08-22
- Related Files: `misa工作区/skill/xia-an/SKILL.md`

### Resolution

- **Resolved**: 2026-08-22T00:00:00+08:00
- **Notes**: 同一路径每个补丁只保留一个 `Update File` 头，多个修改点使用同一文件段内的多个 hunk。

---

> 来源：`.learnings/ERRORS.md:482`；目录键：`<workspace>::ERR-20260822-006@7d604f22`

---

## [ERR-20260822-007] agents-skill-sync-readonly

**Logged**: 2026-08-22T00:00:00+08:00
**Priority**: medium
**Status**: resolved
**Area**: permissions

### Summary

技能同步脚本通过只读预览，但默认沙箱不允许写入工作区内的 `.agents/skills`。

### Error

```text
Copy-Item: Access to the path '.agents\\skills\\xia-an\\SKILL.md' is denied.
```

### Context

- `misa工作区/skill` 是可写的技能真源。
- `.agents` 在当前权限配置中显式为只读。
- 失败发生在首次覆盖目标文件时，真源未受影响。

### Suggested Fix

先运行同步脚本的默认只读预览，确认精确增删清单；需要应用时再对该限定脚本请求受控提权。

### Metadata

- Reproducible: yes
- Pattern-Key: sandbox.agents_readonly_sync
- Recurrence-Count: 1
- Last-Seen: 2026-08-22
- Related Files: `misa工作区/skill/depersonalization-plugin/scripts/sync-installed-skills.ps1`, `.agents/skills`

### Resolution

- **Resolved**: 2026-08-22T00:00:00+08:00
- **Notes**: 改为预览后请求仅运行同步脚本的提权。

---

> 来源：`.learnings/ERRORS.md:440`；目录键：`<workspace>::ERR-20260822-007@3a40da41`

---

## [ERR-20260822-008] powershell-regex-alternation-parsed-as-pipeline

**Logged**: 2026-08-22T00:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: config

### Summary

在 PowerShell 命令字符串中直接嵌入含 `|` 的复杂 `rg` 正则，外层引号处理后把工具名片段误解析成了管道命令。

### Error

```text
The term 'list_project_files' is not recognized as a name of a cmdlet
```

### Context

- Operation attempted: 批量定位 MCP 工具定义的 schema 片段。
- 仅辅助检索失败；插件源码和审查结果未受影响。
- 同日最终一致性检查再次把双引号包裹的含 `[]` 正则嵌入 PowerShell 命令，触发 `Array index expression is missing or not valid`；属于同一外层引号根因。

### Suggested Fix

PowerShell 中优先使用多个 `rg -e` 固定模式，或把正则保存为单引号字面量后再传递，避免嵌套转义。

### Metadata

- Reproducible: yes
- Related Files: `misa工作区/米莎插件/AI助手/ArcanicAIAssistant.cs`

### Resolution

- **Resolved**: 2026-08-22T00:00:00+08:00
- **Notes**: 后续改用明确的 `rg -F` 固定模式、PowerShell 单引号正则与分段源码读取。

---

> 来源：`.learnings/ERRORS.md:371`；目录键：`<workspace>::ERR-20260822-008@bb0463fb`

---

## [ERR-20260822-009] create-sheet-drawitem-type-narrowing

**Logged**: 2026-08-22T00:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: build

### Summary
The first intermediate AI Assistant build called `GetConfigName()` on `ConfigEditorViewModel.DrawItem` without narrowing its declared `MOD_ES3Data` type.

### Error
`CS1061: MOD_ES3Data does not contain a definition for GetConfigName`

### Context
- Operation attempted: compile the corrected `create_sheet_object` coroutine.
- The coroutine already rejects native creation flows that do not produce sheet data, so its runtime target is a `BaseSheetData`.

### Suggested Fix
Explicitly cast `DrawItem` to `BaseSheetData` before invoking sheet-specific APIs and fail the operation if that cast returns null.

### Metadata
- Reproducible: yes
- Related Files: `misa工作区/米莎插件/AI助手/ArcanicAIAssistant.cs`

### Resolution
- **Resolved**: 2026-08-22T00:00:00+08:00
- **Notes**: Added the explicit `BaseSheetData` cast; the next build is used to verify the fix.

---

> 来源：`.learnings/ERRORS.md:410`；目录键：`<workspace>::ERR-20260822-009@2ed0a1be`

---

## [ERR-20260822-010] long-patch-context-drift

**Logged**: 2026-08-22T00:00:00+08:00
**Priority**: medium
**Status**: resolved
**Area**: config

### Summary

多次多文件或长方法补丁因前文已变化、签名参数名不同或旧条目文本差异而无法匹配锚点。

### Error

```text
apply_patch verification failed: Failed to find expected lines
```

### Context

- `CallMethod` 整段替换引用了已变化的错误文本。
- `LLMAgent.SendMessage` 补丁猜成参数名 `message`，真实参数名为 `userInput`。
- 一次组合更新失败记录时，其中一个旧段落差异使整组补丁被拒绝。
- 失败均为原子拒绝，未产生部分文件修改。

### Suggested Fix

长方法替换前读取真实方法边界；跨文件或跨段落补丁先分别核对每个签名，并拆成独立小补丁。

### Metadata

- Reproducible: yes
- Pattern-Key: apply_patch.context_drift
- Recurrence-Count: 4
- Last-Seen: 2026-08-26

### Resolution

- **Resolved**: 2026-08-22T00:00:00+08:00
- **Notes**: 改为读取精确边界并拆分小补丁后成功应用。

---

> 来源：`.learnings/ERRORS.md:329`；目录键：`<workspace>::ERR-20260822-010@b926e6c7`

---

## [ERR-20260822-011] ai-assistant-physics-module-reference

**Logged**: 2026-08-22T00:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: build

### Summary

节点创建对齐游戏原生流程并加入 `BoxCollider` 后，插件工程缺少 `UnityEngine.PhysicsModule` 的显式引用。

### Error

```text
CS1069: UnityEngine.BoxCollider 已转发到 UnityEngine.PhysicsModule
```

### Context

- 构建严格在 `misa工作区/米莎插件/AI助手` 子目录执行。
- 业务源码其余部分通过编译；两个错误均来自同一缺失程序集引用。

### Suggested Fix

新增 Unity 模块类型时同步检查对应的拆分程序集，并只在插件 `.csproj` 中增加只读 HintPath 引用。

### Resolution

- **Resolved**: 2026-08-22T00:00:00+08:00
- **Notes**: 在插件工程内加入 `UnityEngine.PhysicsModule.dll` 引用，复编译 0 错误。

---

> 来源：`.learnings/ERRORS.md:296`；目录键：`<workspace>::ERR-20260822-011@9646243f`

---

## [ERR-20260822-012] dotnet-sdk-probe-sandbox-denied

**Logged**: 2026-08-22T19:20:00+08:00
**Priority**: low
**Status**: resolved
**Area**: build

### Summary

最终构建在默认沙箱内被拒绝读取用户目录中的 Microsoft SDK 探测路径。

### Error

```text
MSB4184: GetPlatformSDKLocation(Windows, 7.0)
Access to the path 'C:\Users\Administrator\AppData\Local\Microsoft SDKs' is denied.
```

### Context

- `dotnet build` 的工作目录和全部输出仍限定在 `misa工作区/米莎插件/AI助手`。
- 失败发生在 MSBuild 读取本机 SDK 注册信息时，尚未进入插件编译。

### Suggested Fix

确认构建目标仍在获准的插件子目录后，使用已限定为 `dotnet build` 的权限规则重跑；不要通过复制 SDK 或改变输出目录规避沙箱。

### Resolution

- **Resolved**: 2026-08-22T19:20:00+08:00
- **Notes**: 同一构建命令获准读取 SDK 后成功，0 错误；输出只写入插件子目录的 `bin/obj`。

---

> 来源：`.learnings/ERRORS.md:187`；目录键：`<workspace>::ERR-20260822-012@c3358d99`

---

## [ERR-20260822-013] rg-windows-path-wildcard-recurrence

**Logged**: 2026-08-22T00:00:00+08:00
**Priority**: medium
**Status**: resolved
**Area**: config

### Summary

又一次把 `*.md` 直接放进 Windows 路径参数交给 `rg`，触发无效路径错误；这是已经记录过的重复失误。

### Error

```text
rg: misa工作区/skill/xia-an/references/*.md: IO error for operation on ...
文件名、目录名或卷标语法不正确。 (os error 123)
```

### Context

- 操作目标是列出技能参考文档的 Markdown 标题。
- 搜索为只读，未改动技能或源码。

### Suggested Fix

Windows 下始终把目录作为搜索路径，并用 `-g '*.md'` 过滤文件；不要把通配符嵌进路径参数。

### Metadata

- Reproducible: yes
- Related Files: `misa工作区/skill/xia-an/references`
- See Also: ERR-20260818-006, ERR-20260821-002
- Previous ID: ERR-20260822-001 (同文件重号)

### Resolution

- **Resolved**: 2026-08-22T00:00:00+08:00
- **Notes**: 后续命令改用目录参数配合 `-g`。本轮先后把 `*.cs` 与 `README*` 直接作为 Windows 路径传给 `rg`，确认同一根因仍会复发。

---

> 来源：`.learnings/ERRORS.md:679`；目录键：`<workspace>::ERR-20260822-013@4341a84c`

---

## [ERR-20260823-001] target-role-show-type-enum

**Logged**: 2026-08-23T00:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: config

### Summary

向 `GamePlayEvent.TargetData.ShowType` 写入猜测值 `Hero` 失败；主人公身份由 `IsHero` 控制，显示目标枚举仍应使用 `Npc`。

### Error

`Requested value 'Hero' was not found.`

### Context

- Operation attempted: 为主人公台词插入 `MisaArkDialogStep`。
- `TargetData+EShowType` 的合法值只有 `None`、`Node`、`Npc`。
- 旧的可用主人公台词配置为 `IsHero=true` 且 `ShowType=Npc`。

### Suggested Fix

不要从角色身份猜测 `ShowType`；先读取现有可用步骤或查询完整嵌套枚举 `GamePlayEvent.TargetData+EShowType`。

### Metadata

- Reproducible: yes
- Related Files: `VAD_去高原的飞机/DesignRoot/Common/德尔霓特对话`

### Resolution

- **Resolved**: 2026-08-23T00:00:00+08:00
- **Notes**: 改为 `IsHero=true, ShowType=Npc` 后 16 行对话全部成功写入。

---

> 来源：`.learnings/ERRORS.md:221`；目录键：`<workspace>::ERR-20260823-001@ac60b29e`

---

## [ERR-20260826-001] powershell-python-inline-quoting

**Logged**: 2026-08-26T00:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: config

### Summary

PowerShell 中嵌套多行 Python `-c` 与 f-string，引号在传参时被截断并触发语法错误。

### Error

```text
SyntaxError: '(' was never closed
```

### Context

- 只读提取中文 PDF 的页数与书签。
- Python 代码同时包含 PowerShell 单引号边界、f-string 和 `getattr` 的字符串参数。

### Suggested Fix

复杂 PDF 检查使用短小的临时脚本或不含嵌套字符串字面量的表达式；路径作为独立 argv 传入。

### Metadata

- Reproducible: yes
- Pattern-Key: powershell.python_inline_nested_quotes
- Recurrence-Count: 1
- First-Seen: 2026-08-26
- Last-Seen: 2026-08-26
- Related Files: `misa工作区/skill/克苏鲁的呼唤第七版守秘人规则书 Version1907.pdf`

### Resolution

- **Resolved**: 2026-08-26T00:00:00+08:00
- **Notes**: 改用受控临时脚本或简化参数传递。

---

> 来源：`.learnings/ERRORS.md:3`；目录键：`<workspace>::ERR-20260826-001@5e252000`

---

## [ERR-20260828-001] depersonalization-module-refactor-tooling

**Logged**: 2026-08-28T22:26:06+08:00
**Priority**: low
**Status**: resolved
**Area**: config

### Summary
技能重构时遇到三类可复用工具陷阱：同一补丁不能删除后重建同名文件、PowerShell 会把源码中的弯引号当作语法引号、内置技能校验器运行时缺少 PyYAML。

### Error
```
apply_patch verification failed: multiple operations target ...\SKILL.md
Cannot find an overload for "Replace" and the argument count: "1".
ModuleNotFoundError: No module named 'yaml'
```

### Context
- 操作目标：重建 `depersonalization-module`，解析社区模组中的无效 JSON 弯引号转义，并运行 `skill-creator/scripts/quick_validate.py`。
- `apply_patch` 在校验阶段拒绝同一文件的 Delete + Add；未产生部分写入。
- PowerShell 源码中直接写弯引号字面量使方法参数被错误解析。
- 工作区自带 Python 可执行，但未捆绑校验器依赖的 PyYAML。

### Suggested Fix
- 删除与重建同名文件时拆成两个原子补丁，或使用单一 Update 操作。
- 处理弯引号时使用 ASCII 正则和 Unicode 码位，例如 `\\(?=[\u2018\u2019\u201C\u201D])`，不要在 PowerShell 方法参数中直接使用弯引号字面量。
- 调用官方校验器前先检查解释器与依赖；缺包且无需联网安装时，按校验器源码执行等价的 frontmatter、命名、长度和 TODO 检查，并明确记录限制。

### Metadata
- Reproducible: yes
- Related Files: `misa工作区/skill/depersonalization-module/SKILL.md`, `misa工作区/skill/depersonalization-module/scripts/measure-module-strength.ps1`
- See Also: ERR-20260821-004

### Resolution
- **Resolved**: 2026-08-28T22:26:06+08:00
- **Notes**: 拆分补丁、改用 Unicode 正则后样本扫描通过；官方校验项已按脚本源码等价检查。另确认 Managed 根目录不是 Git 仓库，后续不再以根目录 git status 作为验收条件。

---

> 来源：`.learnings/ERRORS.md:148`；目录键：`<workspace>::ERR-20260828-001@d971e342`

---

## [ERR-20260926-001] module-strength-virtual-path

**Logged**: 2026-09-26T18:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: config

### Summary

强度扫描脚本不能直接使用编辑器 MCP 返回的虚拟工程相对路径。

### Error

`Cannot find path 'Project_Depersonal\\Assets\\Resources\\Config' because it does not exist.`

### Context

- Operation attempted: 扫描当前模组的配置强度。
- 编辑器项目实际映射到 `misa工作区/模组/3694877578/Project_Depersonal`，而非工作区根目录下的 `Project_Depersonal`。

### Suggested Fix

运行文件系统扫描前，先用 `rg --files` 或目录枚举定位真实 `Project_Depersonal` 根目录；不要把 MCP 工程内相对路径直接交给本地脚本。

### Metadata

- Reproducible: yes
- Related Files: `.agents/skills/depersonalization-module/scripts/measure-module-strength.ps1`

### Resolution

- **Resolved**: 2026-09-26T18:05:00+08:00
- **Notes**: 定位真实路径后扫描成功；随后发现该本地目录属于另一模组，因此当前工程改以 MCP 返回的现有法术为直接模板。

---

> 来源：`.learnings/ERRORS.md:112`；目录键：`<workspace>::ERR-20260926-001@7a38c50b`

---

## [ERR-20260926-002] repeated-magic-sheet-create-and-save

**Logged**: 2026-09-26T18:10:00+08:00
**Priority**: high
**Status**: pending
**Area**: config

### Summary

法术表通过 MCP 首次 `create_sheet_object` 后，后续原生 `CreateNew` 稳定空引用；切表保存虽刷新运行时工厂，却未生成对应配置文件。

### Error

`创建配置对象失败: Object reference not set to an instance of an object`

### Context

- 当前表：Magic，目标 ID `74032003`–`74032007`。
- 首次创建 `74032003` 可在内存编辑；再次创建 `74032004` 失败。
- 切到 Item 再切回 Magic 后仍复现。
- 通过修改 ID 尝试另存会让运行时工厂把原项视为改名，不能形成两个独立对象。
- `open_sheet` 日志显示保存完成，但 `Project_Depersonal/Assets/Resources/Config/Game/Magic` 仍只有 `74032001.txt`、`74032002.txt`。

### Suggested Fix

修复 `CreateSheetObjectCoroutine` 对 `VE_MagicTable.CreateNew()` 的重复调用状态，并在保存完成事件中验证目标文件实际存在；工具不应只以工厂刷新作为持久化成功依据。

### Metadata

- Reproducible: yes
- Related Files: `misa工作区/米莎插件/AI助手/ArcanicAIAssistant.cs`
- See Also: ERR-20260926-001

---

> 来源：`.learnings/ERRORS.md:77`；目录键：`<workspace>::ERR-20260926-002@19c2a0a6`

---

## [ERR-20260927-001] git-diff-from-workspace-root

**Logged**: 2026-09-27T13:27:42+08:00
**Priority**: low
**Status**: resolved
**Area**: infra

### Summary
`E:\MISA\Managed` 不是 Git 仓库，不能从工作区根目录直接运行 `git diff`。

### Error
```
warning: Not a git repository. Use --no-index to compare two paths outside a working tree
```

### Context
- 尝试查看 `misa工作区/米莎插件/Echo源码/ECHO_Terminal.cs` 的修改差异。
- 源码修改与项目编译均成功，失败只影响差异展示。

### Suggested Fix
先定位实际仓库根目录；若该源码目录未受 Git 管理，则改用精确行段检查，不再从 `E:\MISA\Managed` 调用 `git diff`。

### Metadata
- Reproducible: yes
- Related Files: misa工作区/米莎插件/Echo源码/ECHO_Terminal.cs

### Resolution
- **Resolved**: 2026-09-27T13:27:42+08:00
- **Notes**: 已改用源码行段和编译结果核验。

---

> 来源：`.learnings/ERRORS.md:1172`；目录键：`<workspace>::ERR-20260927-001@81a6a6ee`

---

## [ERR-20261006-001] apply-patch-context-mismatch

**Logged**: 2026-10-06T14:00:52+08:00
**Priority**: low
**Status**: resolved
**Area**: docs

### Summary
A patch to disable an unverified UU launcher failed because its expected README context did not match the actual file.

### Error
```text
apply_patch verification failed: Failed to find expected lines in 使用说明.txt
```

### Context
- The patch included an assumed sentence that was not present verbatim in the README.
- The patch was atomic; neither file was changed by the failed attempt.

### Suggested Fix
Read the exact target contents and apply smaller patches against verified lines.

### Metadata
- Reproducible: yes
- Related Files: misa工作区/应用程序和其它/移动UU远程桌面/Start-UU.cmd, misa工作区/应用程序和其它/移动UU远程桌面/使用说明.txt

### Resolution
- **Resolved**: 2026-10-06T14:00:52+08:00
- **Notes**: Re-read both files and will target exact contents in the replacement patch.

---

> 来源：`.learnings/ERRORS.md:45`；目录键：`<workspace>::ERR-20261006-001@80e130a3`

---

## [FEAT-20260818-001] codex-streamable-http-transport

**Logged**: 2026-08-18T00:00:00+08:00
**Priority**: high
**Status**: resolved
**Area**: backend

### Requested Capability
Add a Codex-compatible MCP connection method to the Arcanic AI Assistant plugin while retaining its existing legacy SSE transport.

### User Context
Codex supports STDIO and Streamable HTTP MCP servers, but the plugin currently advertises only the deprecated HTTP+SSE transport.

### Complexity Estimate
medium

### Suggested Implementation
Add a stateless `/mcp` Streamable HTTP endpoint that reuses the existing JSON-RPC dispatcher, negotiates a current MCP protocol version, returns JSON responses directly for requests, and returns empty HTTP 202 responses for notifications. Preserve `/sse` and `/message` for existing clients.

### Metadata
- Frequency: first_time
- Related Features: MCPServer, legacy SSE transport

### Resolution
- **Resolved**: 2026-08-18T15:35:00+08:00
- **Notes**: Added stateless `POST /mcp`, protocol-version negotiation, JSON-RPC single/batch handling, empty HTTP 202 notification responses, Codex configuration documentation, and retained `/sse` plus `/message` compatibility. The project builds successfully with zero errors.

---

> 来源：`.learnings/FEATURE_REQUESTS.md:38`；目录键：`<workspace>::FEAT-20260818-001@fbcd4117`

---

## [FEAT-20260818-002] empty-key-node-addressing

**Logged**: 2026-08-18T22:15:00+08:00
**Priority**: high
**Status**: resolved
**Area**: backend

### Requested Capability
Allow MCP node tools to target legacy room NPCs whose serialized `Key` is empty but whose GameObject name is unique.

### User Context
The current room contains three NPC nodes with empty keys. The user requested adding a distinct “亲一口” interaction tag to each NPC, but key-only lookup could not safely distinguish them.

### Complexity Estimate
simple

### Suggested Implementation
Keep exact `Key` matching as the first lookup path, then fall back to exact ordinal GameObject-name matching. Never use partial-name matching for mutations.

### Metadata
- Frequency: first_time
- Related Features: `FindNodeByKey`, node mutation tools

### Resolution
- **Resolved**: 2026-08-18T22:15:00+08:00
- **Notes**: Implemented exact GameObject-name fallback in Arcanic AI 0.10.2 and compiled successfully with zero errors. Runtime reload is required before applying the requested NPC mutations.

---

> 来源：`.learnings/FEATURE_REQUESTS.md:67`；目录键：`<workspace>::FEAT-20260818-002@495ca307`

---

## [FEAT-20260821-001] selectable-multi-action-timing

**Logged**: 2026-08-21T00:00:00+08:00
**Priority**: medium
**Status**: resolved
**Area**: backend

### Requested Capability

回合多动 Buff 可在“选择阶段预选全部行动”和“每次轮到该角色行动时再选择”之间切换，并可选择是否为额外行动仅补触发所选法术/战斗技艺的回合开始技能效果。

### User Context

预选模式遵守游戏先选择、再统一结算的框架；行动时选择模式拥有更强的临场反应性。额外补触发必须避开 Buff、特质、职业和装备类回合开始触发器。

### Complexity Estimate

complex

### Suggested Implementation

把选择时机和技能回合开始开关纳入运行期与模组持久化修饰器；预选模式继续使用行动队列，行动时模式在原行动结束后逐次进入选择界面。额外行动执行前仅调用 `BattleActiveBehaviorData.TriggeOptionEffect(EBattleSkillTrigger.RoundStart, null)`。

### Metadata

- Frequency: first_time
- Related Features: EX:回合多动

### Resolution

- **Resolved**: 2026-08-21T00:00:00+08:00
- **Notes**: 多动症V2 1.1.0 已加入两种选择时机、仅技能类 RoundStart 开关、旧持久化记录兼容和重复技能行动快照隔离。

---

> 来源：`.learnings/FEATURE_REQUESTS.md:3`；目录键：`<workspace>::FEAT-20260821-001@cc52ee9a`

---

## [LRN-20260813-001] correction

**Logged**: 2026-08-13T00:00:00+08:00
**Priority**: high
**Status**: pending
**Area**: backend

### Summary

不要只凭密集战斗截图把效果判定为范围轰击；画面可能由大量有施法单位和目标的单条弹道叠加而成。

### Details

参考图中的大范围光线发散实际来自二十台耀光对同一个点同时开火。单个效果体应建模为一条从单位到目标的弹道，多单位齐射由调用层重复播放，不应在单个 VFX 预设里内置多落点天火调度。

### Suggested Action

设计复刻预设前先区分“单实例视觉结构”和“战斗录像中的多实例叠加”；范围、数量和目标选择应保留在正确的调用层。

### Metadata

- Source: user_feedback
- Related Files: misa工作区/米莎插件/酷炫代码特效vol2/日冕特效体实现方案-待确认.md
- Tags: vfx, scope, projectile, reference-analysis

---

> 来源：`.learnings/LEARNINGS.md:216`；目录键：`<workspace>::LRN-20260813-001@1a1ef55e`

---

## [LRN-20260813-002] correction

**Logged**: 2026-08-13T00:00:00+08:00
**Priority**: high
**Status**: resolved
**Area**: frontend

### Summary

不要仅凭演出结束后的相邻帧，把角色常态滤镜归入一次性召唤特效。

### Details

终焉秩序维系者召唤演出的主体是约 0.55 秒的黑白高反差径向采样；随后出现的 RGB 分离是角色自身的常态滤镜，只代表演出已经结束，不属于召唤冲击的收尾阶段。

### Suggested Action

分析多帧 VFX 参考时，先区分一次性事件、角色常驻状态和录像中其他并行效果；以触发源码、生命周期和用户说明共同划定效果边界。

### Metadata

- Source: user_feedback
- Related Files: misa工作区/米莎插件/酷炫代码特效vol2/MisaVfxFullscreen.cs
- Tags: vfx, reference-analysis, lifecycle, fantasy-ending

### Resolution

- **Resolved**: 2026-08-13T00:00:00+08:00
- **Notes**: 已从终焉秩序冲击预设移除色差，并按梦终原 Shader 的 0.55 秒生命周期重构。

---

> 来源：`.learnings/LEARNINGS.md:336`；目录键：`<workspace>::LRN-20260813-002@75caf9a2`

---

## [LRN-20260818-003] best_practice

**Logged**: 2026-08-18T16:00:00+08:00
**Priority**: medium
**Status**: promoted
**Area**: backend

### Summary

MCP 编辑器处理嵌套多态列表时，应逐层插入具体类型，不能只依赖父对象数据里的 `__type`。

### Details

在 `GameTag.Config.Opts` 中直接嵌入 `MisaArkStoryPerformanceOption` 时，运行时结果退化成了空 `BaseOption`。先创建外层 `GameTag`，再向 `Config.Opts` 插入完整类型 `Misa.ArkStory.MisaArkStoryPerformanceOption`，最后向 `Steps` 插入 `Misa.ArkStory.MisaArkDialogStep`，可以稳定保留实际类型和旁白内容。

### Suggested Action

每次写入多态嵌套列表后都用 `get_node_detail` 验证实际运行时类型；发现基类退化时立即按层级重建。

### Metadata

- Source: error
- Related Files: `.agents/skills/depersonalization-plugin/人格解体源代码框架.md`
- Tags: mcp, polymorphism, editor, arkstory
- Promoted: `.agents/skills/depersonalization-plugin/人格解体源代码框架.md`

---

> 来源：`.learnings/LEARNINGS.md:308`；目录键：`<workspace>::LRN-20260818-003@80544abe`

---

## [LRN-20260818-004] correction

**Logged**: 2026-08-18T16:20:00+08:00
**Priority**: critical
**Status**: resolved
**Area**: backend

### Summary

Arcanic AI 的 MCP 请求运行在线程池线程；任何 Unity/Battlehub 对象访问都必须切回 Unity 主线程，不能把 MCP 返回成功当作运行时安全验证。

### Details

`ListenForRequests` 使用 `ThreadPool.QueueUserWorkItem` 调用 `HandleRequest`，而 `select_node` 直接设置 `editor.Selection.activeGameObject`。Inspector 随后在工作线程创建 `TextMeshProUGUI`/`Mesh`，Player.log 报 `Graphics device is null` 并原生崩溃。请求 id=31、`MCPTools.SelectNode` 和 `ThreadPoolWorkQueue.Dispatch` 位于同一崩溃堆栈。此前对节点写入成功的判断遗漏了线程亲和性风险。

### Suggested Action

为所有 MCP 工具调用增加统一的 Unity 主线程调度器，并禁止 handler 从监听线程直接读取或修改 `GameObject`、`Component`、Transform、RTE Selection、Inspector 或其他 Unity API；回归测试必须验证执行线程，而不只验证 JSON 结果。

### Metadata

- Source: user_feedback
- Related Files: `misa工作区/米莎插件/AI助手/ArcanicAIAssistant.cs`
- Tags: unity, main-thread, mcp, native-crash, battlehub
- See Also: LRN-20260818-003

### Resolution

- **Resolved**: 2026-08-18T16:45:00+08:00
- **Notes**: Arcanic AI 0.10.1 adds a Unity-main-thread tool queue, a hard thread guard, timeout/stop cancellation, and non-blocking room/sheet confirmation. Static regression checks passed and the project builds with zero errors.

---

> 来源：`.learnings/LEARNINGS.md:275`；目录键：`<workspace>::LRN-20260818-004@1ee50a7e`

---

## [LRN-20260818-005] correction

**Logged**: 2026-08-18T22:30:00+08:00
**Priority**: medium
**Status**: resolved
**Area**: backend

### Summary

用户自有的 ArkStory 文本生成器没有接入 AI 助手的 `parse_text` 链路；一次性写少量已知对话时，应按其源码定义手工构造等价对象，不继续假设存在调用链。

### Details

通用 `parse_text` 调用的是游戏 `TextParserHelper.ParseOtherFunc`，无法识别 `MisaArkStoryTextParser` 的“对话 人物 台词/参数”格式。用户确认可手工拼装后，按 `CreateDialog` 的真实源码字段生成 `TouchTriggerConfig → MisaArkStoryPerformanceOption → MisaArkDialogStep`，并逐字段回读验证。

### Suggested Action

先确认解析器是否被 MCP 明确暴露；没有链路且结构已知时，直接复刻生成器产物。不要把格式兼容误当作调用链兼容。

### Metadata

- Source: user_feedback
- Related Files: `misa工作区/米莎插件/ark对话框/MisaArkStoryPerformance.cs`
- Tags: arkstory, parser, mcp, object-construction

### Resolution

- **Resolved**: 2026-08-18T22:30:00+08:00
- **Notes**: Three NPC interaction tags were constructed manually and fully verified in the live editor.

---

> 来源：`.learnings/LEARNINGS.md:243`；目录键：`<workspace>::LRN-20260818-005@b487eae3`

---

## [LRN-20260821-001] correction

**Logged**: 2026-08-21T00:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: docs

### Summary
“使用 GLM 5.1 写插件”指 GLM 5.1 是代码作者，不是插件内置 LLM 的运行模型。

### Details
此前把用户对 GLM 5.1 与 DeepSeek 的比较理解成内置 LLM 工具调用表现；实际意图是让 Codex 回读由 GLM 5.1 编写的插件代码质量。

### Suggested Action
遇到“用某模型写的项目”时，应优先按代码来源理解；只有用户明确提到运行、调用或评分工具链时，才归因到运行时模型表现。

### Metadata
- Source: user_feedback
- Related Files: `misa工作区/米莎插件/AI助手`
- Tags: correction, intent, code-review

### Resolution
- **Resolved**: 2026-08-21T00:00:00+08:00
- **Notes**: 后续实现与报告按代码审查语义处理。

---

> 来源：`.learnings/LEARNINGS.md:367`；目录键：`<workspace>::LRN-20260821-001@1d60976b`

---

## [LRN-20260821-002] correction

**Logged**: 2026-08-21T00:00:00+08:00
**Priority**: high
**Status**: resolved
**Area**: backend

### Summary

战斗行动队列必须分别验证“选择确认入口是否命中”和“运行态行动数据是否完整”；编译通过不能替代这两项运行链验证。

### Details

多行动首版只补丁私有异步确认入口，实际按钮链未可靠命中，导致角色只选择一次便进入结算。排查时又在缺少证据的情况下把吞行动归因于官方复制函数。正确做法是同时覆盖公开按钮入口并记录命中日志；涉及同一技能重复入队时，再按字段语义决定复制行为数据、共享真实角色/武器资源或保留法术吟唱状态。

### Suggested Action

修改战斗阶段机时增加可观察日志，并审计数据对象的所有权：目标和技能选择快照应隔离，角色属性、武器库存和需要跨回合延续的法术状态应保持真实引用或显式同步。

### Metadata

- Source: user_feedback
- Related Files: `misa工作区/米莎插件/多动症V2/ExtraActionPatch.cs`, `misa工作区/米莎插件/多动症V2/MultiActionQueue.cs`
- Tags: harmony, battle, runtime-state, action-queue
- Pattern-Key: battle.runtime_action_ownership

### Resolution

- **Resolved**: 2026-08-21T00:00:00+08:00
- **Notes**: 后续实现改为分离选择模式、显式记录补丁命中，并按技能类别审计重复选择状态。

---

> 来源：`.learnings/LEARNINGS.md:119`；目录键：`<workspace>::LRN-20260821-002@be60c8cc`

---

## [LRN-20260822-001] correction

**Logged**: 2026-08-22T22:43:00+08:00
**Priority**: high
**Status**: resolved
**Area**: config

### Summary

Arcanic MCP 的 `create_room` 只创建未保存的当前房间；批量建房时必须在创建下一间之前显式保存，并检查对应房间文件。

### Details

`create_room` 返回成功只证明房间根对象存在于当前场景。连续创建下一间会覆盖前一间未保存房间；节点写入成功也不能证明磁盘已有 `.txt`。注册列表与磁盘持久化是两件事，应直接检查 `Project_Depersonal/Assets/Resources/Config/GameModules/<Module>/Room/<RoomKey>.txt`。

### Suggested Action

每间房执行固定闭环：`create_room` → 创建节点 → 保存/切换 → 等待异步完成 → 检查对应 `.txt`。文件未出现时停止批量操作，不能继续创建下一间。

### Metadata

- Source: user_feedback
- Related Files: `.agents/skills/depersonalization-editor/SKILL.md`
- Tags: arcanic, mcp, room, persistence, save, editor

### Resolution

- **Resolved**: 2026-08-22T23:10:00+08:00
- **Notes**: 截图与工程文件确认只有逐间保存过的 B-01、B-02、B-03 及最后停留的 C-11 持久化；后续改用逐间保存并验证文件的闭环。

---

> 来源：`.learnings/LEARNINGS.md:184`；目录键：`<workspace>::LRN-20260822-001@9703bb4a`

---

## [LRN-20260823-001] correction

**Logged**: 2026-08-23T00:00:00+08:00
**Priority**: medium
**Status**: resolved
**Area**: config

### Summary

人格解体编辑器中的“对话子节点”应把不同话题拆成多个可触发标签，而不是把所有话题合并进一个标签的一段长演出。

### Details

用户需要的是可反复选择的对话话题列表。正确结构是每个话题各自使用一个 `TouchTrigger` 标签，并在各自的 `Opts` 中放置独立 ArkStory 对话。重构时先在旧标签之后新增、逐项核验，再删除旧合并标签，可避免中途失败导致内容丢失。

### Suggested Action

遇到“某子节点就是对话、插入多个标签代表不同话题”时，默认采用“一话题一标签一效果容器”；写入后核对按钮名、步骤数和每行 `IsCloseHead`，再清理旧结构。

### Metadata

- Source: user_feedback
- Related Files: `VAD_去高原的飞机/DesignRoot/Common/德尔霓特对话`
- Tags: depersonalization, mcp, dialogue, tags, arkstory

### Resolution

- **Resolved**: 2026-08-23T00:00:00+08:00
- **Notes**: 已重构为 4 个独立话题标签，每个 4 行对话，全部隐藏头像。

---

> 来源：`.learnings/LEARNINGS.md:152`；目录键：`<workspace>::LRN-20260823-001@824eac8a`

---

## [LRN-20260827-001] correction

**Logged**: 2026-08-27T00:00:00+08:00
**Priority**: medium
**Status**: resolved
**Area**: docs

### Summary
CoC 模组技能的核心应是 CoC 特化的调查与恐怖叙事设计；规则书与《人格解体》机制只作为支撑和落地约束，不能把技能误建成规则转换器。

### Details
此前的方案把重心放在 CoC 7e 与《人格解体》的规则适配上。用户澄清：主要目标是“如何写一个好的 CoC 模组”；既有 narrative 技能提供通用叙事执行、文风与一致性能力，但不能代替 CoC 特有的调查结构、线索与启示设计、隐藏真相、威胁推进、宇宙恐怖递进和守秘人可用性。

### Suggested Action
建立独立的 `coc-scenario-design` 技能，由它负责真相底稿、调查拓扑、线索冗余与失败前进、威胁时间线、NPC 动机、恐怖升级和结局后果空间；把场景成文与跨场景一致性交给 `depersonalization-narrative`，把数值和游戏可行性交给 `depersonalization-module`，编辑器与代码分别交给对应技能。

### Metadata
- Source: user_feedback
- Related Files: .agents/skills/depersonalization-narrative/SKILL.md, .agents/skills/depersonalization-module/SKILL.md, misa工作区/skill/克苏鲁的呼唤第七版守秘人规则书 Version1907.pdf
- Tags: skill-scope, coc, narrative, depersonalization
- Pattern-Key: skill_scope.domain_core_vs_adapter
- Recurrence-Count: 1
- First-Seen: 2026-08-27
- Last-Seen: 2026-08-27

### Resolution
- **Resolved**: 2026-08-27
- **Notes**: 在创建文件前重新划分了新技能与既有叙事、机制、编辑器、插件技能的职责。

> 来源：`.learnings/LEARNINGS.md:3`；目录键：`<workspace>::LRN-20260827-001@3ea45cdc`

---

## [LRN-20260827-002] tool_failure

**Logged**: 2026-08-27T00:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: tooling

### Summary
本机终端没有系统 Python，工作区自带 Python 也未包含 PyYAML，因此 `skill-creator/scripts/quick_validate.py` 不能直接运行。

### Details
`py -3` 返回 `No installed Python found`；改用 Codex 工作区 Python 后，验证脚本因 `ModuleNotFoundError: yaml` 退出。问题来自验证器的运行依赖，不是新 Skill 内容。

### Suggested Action
执行 Python 工具前先加载工作区依赖；若专用验证器仍缺可选模块，避免临时联网安装，改用 PowerShell 对同一约束做等价检查，并保留失败记录。

### Metadata
- Source: tool_error
- Related Files: C:/Users/Administrator/.codex/skills/.system/skill-creator/scripts/quick_validate.py
- Tags: python, pyyaml, skill-validation
- Pattern-Key: tooling.skill_validator_missing_pyyaml
- Recurrence-Count: 1
- First-Seen: 2026-08-27
- Last-Seen: 2026-08-27

### Resolution
- **Resolved**: 2026-08-27
- **Notes**: 改用本地等价校验，不为一次验证修改全局 Python 环境。

> 来源：`.learnings/LEARNINGS.md:32`；目录键：`<workspace>::LRN-20260827-002@31cfa96e`

---

## [LRN-20260827-003] tool_failure

**Logged**: 2026-08-27T00:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: tooling

### Summary
`apply_patch` 不接受在同一补丁中对同一路径先 `Delete File` 再 `Add File`。

### Details
重写 `coc-scenario-design/SKILL.md` 时，补丁校验返回 `multiple operations target ... SKILL.md`，原文件未发生变化。

### Suggested Action
完整重写现有文件时使用单个 `Update File` 大块替换；只有路径变化时才分别删除和新增。

### Metadata
- Source: tool_error
- Related Files: misa工作区/skill/coc-scenario-design/SKILL.md
- Tags: apply-patch, file-rewrite
- Pattern-Key: tooling.apply_patch_same_path_delete_add
- Recurrence-Count: 1
- First-Seen: 2026-08-27
- Last-Seen: 2026-08-27

### Resolution
- **Resolved**: 2026-08-27
- **Notes**: 改用原位更新，避免中间态删除。

> 来源：`.learnings/LEARNINGS.md:61`；目录键：`<workspace>::LRN-20260827-003@1fece8d2`

---

## [LRN-20260828-001] tool_failure

**Logged**: 2026-08-28T00:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: tooling

### Summary
PowerShell 函数使用 `Write-Output` 输出日志时，调用方会同时收到日志字符串和返回值，不能直接累加为错误计数。

### Details
新阶段验证器的 `Test-Artifact` 同时输出多行日志与整数，`$totalErrors += Test-Artifact ...` 因右侧为 `Object[]` 报错。

### Suggested Action
需要返回标量的 PowerShell 函数用 `Write-Host` 显示过程日志，或返回结构化对象并由调用方渲染；不要混用流水线日志与标量返回值。

### Metadata
- Source: tool_error
- Related Files: misa工作区/skill/coc-scenario-design/scripts/validate-package.ps1
- Tags: powershell, function-output, validation
- Pattern-Key: powershell.pipeline_output_mixed_with_return
- Recurrence-Count: 1
- First-Seen: 2026-08-28
- Last-Seen: 2026-08-28

### Resolution
- **Resolved**: 2026-08-28
- **Notes**: 过程日志改用 `Write-Host`，函数流水线只返回错误计数。

> 来源：`.learnings/LEARNINGS.md:90`；目录键：`<workspace>::LRN-20260828-001@2a5bfa16`

---

## [LRN-20260913-001] correction

**Logged**: 2026-09-13T00:00:00+08:00
**Priority**: high
**Status**: pending
**Area**: frontend

### Summary

修复 Battlehub 自定义窗口污染 Scene 注册时，不能只验证绘制功能；必须同时回归自定义窗口自身的注册、创建和激活链。

### Details

将 ECHO 房间关系窗口改成固定返回 `RuntimeWindowType.Custom` 并移除兜底 Finalizer 后，用户确认绘制模式恢复，但房间关系窗口无法再打开。先前的产物级检查只证明窗口不再伪装成 Scene，没有覆盖 `IWindowManager.RegisterWindow → CreateWindow → ActivateWindow → View.Start` 的完整链路，因此“修复完成”的结论不充分。

### Suggested Action

所有 RTEditor 自定义窗口修复都应至少验证两条差分路径：原生 Scene 功能不受污染，以及自定义窗口可以注册、实例化、激活并执行视图初始化。若无法运行 Unity UI，应在交付时明确保留人工运行时验证项。

### Metadata

- Source: user_feedback
- Related Files: `misa工作区/米莎插件/Echo源码/ECHO_RoomGraph.cs`
- Tags: battlehub, runtime-window, regression, roomgraph, editor

---

> 来源：`.learnings/LEARNINGS.md:393`；目录键：`<workspace>::LRN-20260913-001@fa24a2d2`

---

## [LRN-20261002-001] correction

**Logged**: 2026-10-02T00:00:00+08:00
**Priority**: medium
**Status**: resolved
**Area**: backend

### Summary

ECHO 的 switch 调试命令只应修改当前模组记录的阶段 Key。

### Details

首次实现调用 GameWorldInstance.SetStage，它同时加载该阶段的房间；用户指出这超出了命令预期。已改为先验证目标阶段属于当前模组，再只更新 ModuleRecordData.StageKey，保留当前房间和已加载房间。

### Suggested Action

新增调试命令时先区分“修改存档状态”与“执行完整游戏切换流程”，尤其是会重建房间的原生方法。

### Metadata

- Source: user_feedback
- Related Files: misa工作区/米莎插件/Echo源码/ECHO_Terminal.cs
- Tags: terminal, stage, room-loading, scope

---

> 来源：`.learnings/LEARNINGS.md:419`；目录键：`<workspace>::LRN-20261002-001@340015e9`

---

