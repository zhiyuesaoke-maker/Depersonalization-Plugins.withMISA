# misa工作区/米莎插件/优化与美术 的 Learning 归档

此文件由 `scripts/sync-learnings.ps1` 从项目原始日志生成。通过 `CATALOG.tsv` 搜索后，只读取命中条目附近的行段。

## [ERR-20260810-001] dotnet-build-sandbox

**Logged**: 2026-08-10T00:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: infra

### Summary
沙箱阻止 .NET SDK 读取用户目录下的 Windows SDK 元数据。

### Error
`Access to the path 'C:\Users\Administrator\AppData\Local\Microsoft SDKs' is denied.`

### Context
- 在插件子工作区执行 `dotnet build`
- 构建输出仍限定在该子工作区

### Suggested Fix
以受控提权方式重试同一条 `dotnet build`。

### Metadata
- Reproducible: yes
- Related Files: OptimizationAndVisuals.csproj

### Resolution
- **Resolved**: 2026-08-10T00:00:00+08:00
- **Notes**: 提权后 SDK 正常运行。

---

> 来源：`misa工作区/米莎插件/优化与美术/.learnings/ERRORS.md:1`；目录键：`misa工作区/米莎插件/优化与美术::ERR-20260810-001@ce3b5cd4`

---

## [ERR-20260810-002] missing-unity-references

**Logged**: 2026-08-10T00:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: config

### Summary
项目最初缺少游戏继承链与UGUI字体需要的程序集引用。

### Error
`CS0012: 必须添加 Sirenix.Serialization、UnityEngine.TextRenderingModule 和 UnityEngine.AudioModule 引用。`

### Context
- 编译引用 `HUDElement`、`ItemData` 和 UGUI `Text`

### Suggested Fix
在项目文件中显式引用对应 Managed 程序集，并保持 `Private=false`。

### Metadata
- Reproducible: yes
- Related Files: OptimizationAndVisuals.csproj

### Resolution
- **Resolved**: 2026-08-10T00:00:00+08:00
- **Notes**: 补齐三项引用后构建通过。

---

> 来源：`misa工作区/米莎插件/优化与美术/.learnings/ERRORS.md:77`；目录键：`misa工作区/米莎插件/优化与美术::ERR-20260810-002@66fca725`

---

## [ERR-20260810-003] health-bar-invisible

**Logged**: 2026-08-10T19:30:00+08:00
**Priority**: high
**Status**: in_progress
**Area**: frontend

### Summary
程序化血条创建并启用，但在原生HP信息块附近完全不可见。

### Error
`血条根节点锚在 Image_HPBG 下沿之外，并以第一个子节点绘制。`

### Context
- 原生HP与护甲信息正常显示
- 拾取通知正常，证明插件和 Harmony 已加载
- 创意工坊 DLL 与本地构建哈希一致
- 配置中的战斗血条开关为 true

### Suggested Fix
把血条放进 HP 背景内部底边，并设为最后一个子节点，规避父级裁剪与兄弟节点遮挡。

### Metadata
- Reproducible: yes
- Related Files: OptimizationAndVisualsPlugin.cs
- See Also: ERR-20260810-002

### Update (v0.1.2 candidate)
- v0.1.1 placing the bar inside `Image_HPBG` still produced no visible bar.
- The known-visible `BetterArt.cs` implementation instead parents its bar directly to `Trans_HP` and assigns explicit local position and size.
- v0.1.2 now follows that proven hierarchy while retaining the thinner bar and delayed-health behavior.
- Status remains `in_progress` until an in-game screenshot confirms visibility.

### Update (v0.1.3 candidate)
- The screenshot confirmed direct `Trans_HP` parenting is visible, resolving the rendering-hierarchy part.
- Fixed `Y=-30` placed the bar below the buff/icon box and 5 UI units rendered too thick.
- v0.1.3 derives position and width from the HP/active-armor row, caps thickness to 3 screen pixels, and changes the real-health fill to green.
- Status remains `in_progress` pending in-game layout confirmation.

### Update (v0.1.4 candidate)
- Source inspection confirmed the visible HP label is split across sibling graphics rather than contained by the `Text_HP` parent.
- v0.1.4 explicitly unions `Image_H`, `Image_P`, `Image_HPColon`, `Text_HP`, and active armor graphics.
- Status remains `in_progress` pending the next in-game screenshot.

---

> 来源：`misa工作区/米莎插件/优化与美术/.learnings/ERRORS.md:31`；目录键：`misa工作区/米莎插件/优化与美术::ERR-20260810-003@e2e36de7`

---

## [ERR-20260810-004] apply-patch-garbled-comment

**Logged**: 2026-08-10T20:05:00+08:00
**Priority**: low
**Status**: resolved
**Area**: tooling

### Summary
The first v0.1.2 patch failed because its context included a mojibake source comment.

### Resolution
Split the change into smaller patches that match stable code lines and avoid the corrupt comment.

---

> 来源：`misa工作区/米莎插件/优化与美术/.learnings/ERRORS.md:106`；目录键：`misa工作区/米莎插件/优化与美术::ERR-20260810-004@02755fc7`

---

## [ERR-20260818-001] migrated-bepinex-reference-paths

**Logged**: 2026-08-18T00:00:00+08:00
**Priority**: medium
**Status**: resolved
**Area**: config

### Summary
The first build after workspace migration could not resolve BepInEx and Harmony.

### Error
`MSB3245: Could not resolve BepInEx / 0Harmony`, followed by missing BepInEx and Harmony types.

### Context
- Project moved under `E:\MISA\Managed`.
- Game-managed references kept their valid `..\..\..` relationship.
- BepInEx dependencies now live at `misa工作区\Bpinex core`, while the project still referenced the old external `..\..\..\..\core` location.

### Suggested Fix
Use subworkspace-relative paths `..\..\Bpinex core\BepInEx.dll` and `..\..\Bpinex core\0Harmony.dll`.

### Metadata
- Reproducible: yes
- Related Files: OptimizationAndVisuals.csproj

### Resolution
- **Resolved**: 2026-08-18T00:00:00+08:00
- **Notes**: Updated only the two migrated dependency HintPaths; no dependencies were copied.

---

> 来源：`misa工作区/米莎插件/优化与美术/.learnings/ERRORS.md:120`；目录键：`misa工作区/米莎插件/优化与美术::ERR-20260818-001@69e29674`

---

## [ERR-20260818-002] cecil-nested-property-filter

**Logged**: 2026-08-18T00:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: tests

### Summary
A Cecil verification script falsely reported a missing `AsyncStateMachineAttribute`.

### Error
`Cannot index into a null array` while reading the attribute constructor argument.

### Context
- PowerShell shorthand `Where-Object AttributeType.FullName -eq ...` does not reliably traverse the nested property.
- Direct enumeration confirmed `UIBattlePanel.ShowRoundTip` does contain the expected attribute.

### Suggested Fix
Use a script block: `Where-Object { $_.AttributeType.FullName -eq '...' }`.

### Metadata
- Reproducible: yes
- Related Files: OptimizationAndVisualsPlugin.cs

### Resolution
- **Resolved**: 2026-08-18T00:00:00+08:00
- **Notes**: Corrected the verification query; no plugin source change was necessary.

---

> 来源：`misa工作区/米莎插件/优化与美术/.learnings/ERRORS.md:150`；目录键：`misa工作区/米莎插件/优化与美术::ERR-20260818-002@9ab9d7bd`

---

## [LRN-20260810-001] correction

**Logged**: 2026-08-10T00:00:00+08:00
**Priority**: medium
**Status**: resolved
**Area**: docs

### Summary
检索反编译源码时先使用主程序集目录自带的 manifest 和 graph 索引。

### Details
主程序集索引已经提供文件定位和代码关系。宽泛递归搜索会混入 mscorlib 与 Unity 依赖，产生大量噪声。

### Suggested Action
先查 `游戏主程序集manifest.json` 定位文件，再按需读取 `Assembly-CSharp`；仅在主程序集缺少 Unity 签名时读取完整反编译目录。

### Metadata
- Source: user_feedback
- Related Files: 喵法源代码/反编译源码_仅主程序集/游戏主程序集manifest.json
- Tags: decompilation, source-index, search

### Resolution
- **Resolved**: 2026-08-10T00:00:00+08:00
- **Notes**: 后续源码定位已改用索引优先路线。

---

> 来源：`misa工作区/米莎插件/优化与美术/.learnings/LEARNINGS.md:1`；目录键：`misa工作区/米莎插件/优化与美术::LRN-20260810-001@c0660d28`

---

## [LRN-20260810-004] correction

**Logged**: 2026-08-10T20:30:00+08:00
**Priority**: high
**Status**: pending
**Area**: frontend

### Summary
The visible BetterArt offset is proof of render hierarchy only, not a suitable final position or size.

### Details
Parenting directly to `Trans_HP` fixed invisibility, but copying BetterArt's fixed `Y=-30` placed the bar below the buff/icon box. A configured height of 5 UI units also became roughly 10 screen pixels under this HUD's scaling. The desired bar belongs directly below the HP/armor text row and should be green and thin.

### Suggested Action
Calculate the HP-row and active-armor bounds relative to `Trans_HP`, place the bar from those bounds, and convert a capped screen-pixel thickness through the Canvas scale factor. Treat BetterArt only as a rendering-parent reference.

### Metadata
- Source: user_feedback
- Related Files: OptimizationAndVisualsPlugin.cs
- Tags: unity-ui, rect-transform, health-bar, scaling
- See Also: ERR-20260810-003

---

> 来源：`misa工作区/米莎插件/优化与美术/.learnings/LEARNINGS.md:27`；目录键：`misa工作区/米莎插件/优化与美术::LRN-20260810-004@886483c3`

---

## [LRN-20260810-005] correction

**Logged**: 2026-08-10T21:35:00+08:00
**Priority**: high
**Status**: pending
**Area**: frontend

### Summary
The native HP label is split across sibling graphics, so the `Text_HP` parent cannot represent the complete visible row.

### Details
`Image_H`, `Image_P`, and `Image_HPColon` are direct children of `Image_HPBG`, while `Text_HP` is under a separate `HP` child. Armor icon and armor text are split similarly. Bounding only the text parent omitted the left side of the intended bar.

### Suggested Action
Union the bounds of every visible HP/armor graphic explicitly when sizing and positioning UI attached to the native HP row.

### Metadata
- Source: user_feedback
- Related Files: OptimizationAndVisualsPlugin.cs, HUDElement.cs
- Tags: unity-ui, hierarchy, bounds
- See Also: LRN-20260810-004, ERR-20260810-003

---

> 来源：`misa工作区/米莎插件/优化与美术/.learnings/LEARNINGS.md:50`；目录键：`misa工作区/米莎插件/优化与美术::LRN-20260810-005@37788424`

---

## [LRN-20260811-001] correction

**Logged**: 2026-08-11T00:05:00+08:00
**Priority**: low
**Status**: pending
**Area**: frontend

### Summary
The completed HP-row bar needed a final upward position adjustment, not greater thickness.

### Details
After v0.1.4 correctly covered the complete HP/armor row, user feedback showed the bar should sit roughly two screen pixels higher while retaining its current thickness.

### Suggested Action
Remove one local UI unit of gap below the HP row; keep color, width, scale-aware thickness, and animation unchanged.

### Metadata
- Source: user_feedback
- Related Files: OptimizationAndVisualsPlugin.cs
- Tags: unity-ui, polish, health-bar
- See Also: LRN-20260810-005

---

> 来源：`misa工作区/米莎插件/优化与美术/.learnings/LEARNINGS.md:73`；目录键：`misa工作区/米莎插件/优化与美术::LRN-20260811-001@746aac3b`

---

## [LRN-20260811-002] correction

**Logged**: 2026-08-11T00:35:00+08:00
**Priority**: low
**Status**: pending
**Area**: frontend

### Summary
Final HP-bar alignment requires a half local-unit overlap with the HP-row lower edge.

### Details
The v0.1.5 two-pixel lift left approximately one screen pixel of visible separation. User requested one final minimal upward adjustment without changing thickness.

### Suggested Action
Use a `-0.5` local-unit gap, producing roughly one screen pixel of additional lift under the current Canvas scale.

### Metadata
- Source: user_feedback
- Related Files: OptimizationAndVisualsPlugin.cs
- Tags: unity-ui, pixel-alignment, health-bar
- See Also: LRN-20260811-001

---

> 来源：`misa工作区/米莎插件/优化与美术/.learnings/LEARNINGS.md:96`；目录键：`misa工作区/米莎插件/优化与美术::LRN-20260811-002@65369749`

---

## [LRN-20260811-003] correction

**Logged**: 2026-08-11T15:30:00+08:00
**Priority**: low
**Status**: pending
**Area**: frontend

### Summary
Raise the finalized HP bar by two additional screen pixels.

### Details
User verified v0.1.6 in game and requested an exact further two-pixel lift. Under the observed 2x HUD scale this equals one local UI unit.

### Suggested Action
Change the HP-row gap from `-0.5` to `-1.5` local units without altering any other visual or animation setting.

### Metadata
- Source: user_feedback
- Related Files: OptimizationAndVisualsPlugin.cs
- Tags: unity-ui, pixel-alignment, health-bar
- See Also: LRN-20260811-002

---

> 来源：`misa工作区/米莎插件/优化与美术/.learnings/LEARNINGS.md:119`；目录键：`misa工作区/米莎插件/优化与美术::LRN-20260811-003@33ba07c9`

---

## [LRN-20260818-001] best_practice

**Logged**: 2026-08-18T00:00:00+08:00
**Priority**: high
**Status**: pending
**Area**: backend

### Summary
Prevent unwanted equipment-on-acquire at the `RoleData.AddItem` auto-equip flag, not by unequipping afterward.

### Details
The core single-item and list-item `AddItem` state machines first set every new item's `InState` to `InBag`, add it to `BagItems`, run acquisition effects/events, and only then call `AutoEquipWeaponsAndEquips` when `triggerAutoEquip` is true. All ID, charged-item, affixed-item, and batch-ID overloads converge on those two core methods. Post-acquisition unequip is unsafe for `IsCantDisboard` items.

### Suggested Action
For text-room loot that must remain in the backpack, prefix the two core `AddItem` overloads and set `triggerAutoEquip = false`; preserve the original method and all other parameters.

### Metadata
- Source: error
- Related Files: OptimizationAndVisualsPlugin.cs, RoleData.cs
- Tags: depersonalization, inventory, harmony, auto-equip

---

> 来源：`misa工作区/米莎插件/优化与美术/.learnings/LEARNINGS.md:142`；目录键：`misa工作区/米莎插件/优化与美术::LRN-20260818-001@d7f7355a`

---

