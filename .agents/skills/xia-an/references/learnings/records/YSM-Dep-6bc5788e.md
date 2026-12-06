# misa工作区/米莎插件/YSM-人格解体/YSM-Dep 的 Learning 归档

此文件由 `scripts/sync-learnings.ps1` 从项目原始日志生成。通过 `CATALOG.tsv` 搜索后，只读取命中条目附近的行段。

## [ERR-20260910-001] git-init-on-removable-drive

**Logged**: 2026-09-10T20:00:00+08:00
**Priority**: medium
**Status**: resolved
**Area**: infra

### Summary
Git rejected repository operations after initialization because the removable drive does not record file ownership.

### Error

```text
fatal: detected dubious ownership in repository at 'F:/移动CODEX/workspace/YSM-Dep'
'F:/移动CODEX/workspace/YSM-Dep' is on a file system that does not record ownership
```

### Context

- Initialized a new repository inside the user-approved `YSM-Dep` subproject.
- `git add` and `git commit` were rejected immediately after `git init`.
- The repository is stored on drive `F:`.

### Suggested Fix

Pass the exact repository path as a per-invocation `safe.directory` value with `git -c`, avoiding a persistent global Git configuration change.

### Metadata

- Reproducible: yes
- Related Files: `.git/`
- Recurrence-Count: 2

### Resolution

- **Resolved**: 2026-09-10T20:00:00+08:00
- **Notes**: Use `git -c safe.directory=<exact checkout path> ...` for repository commands on this drive. A linked worktree needs its own exact path, not only the main checkout path.

---

> 来源：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep/.learnings/ERRORS.md:993`；目录键：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep::ERR-20260910-001@a86d2789`

---

## [ERR-20260910-002] git-commit-missing-identity

**Logged**: 2026-09-10T20:02:00+08:00
**Priority**: low
**Status**: resolved
**Area**: infra

### Summary
The first commit could not be created because no Git author identity was configured.

### Error

```text
Author identity unknown
fatal: unable to auto-detect email address
```

### Context

- The repository is new and has no repository-local identity.
- The host has no usable global Git identity.
- The design document remained staged after the failed commit.

### Suggested Fix

Configure a neutral agent identity only inside this repository. Do not invent or modify the user's global Git identity.

### Metadata

- Reproducible: yes
- Related Files: `.git/config`

### Resolution

- **Resolved**: 2026-09-10T20:02:00+08:00
- **Notes**: Configure `Codex <codex@local>` as the repository-local author.

---

> 来源：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep/.learnings/ERRORS.md:1463`；目录键：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep::ERR-20260910-002@5cfa1d96`

---

## [ERR-20260910-003] write-skill-update-check-missing-bash

**Logged**: 2026-09-10T20:05:00+08:00
**Priority**: low
**Status**: resolved
**Area**: infra

### Summary
The optional write-skill update check could not run because Bash is not installed or available on PATH.

### Error

```text
The term 'bash' is not recognized as a name of a cmdlet, function, script file, or executable program.
```

### Context

- The task is running in Windows PowerShell.
- The update check is non-blocking and does not affect the writing workflow.

### Suggested Fix

Skip the non-blocking update check when Bash is unavailable. Do not install a shell solely for this check.

### Metadata

- Reproducible: yes
- Related Files: none

### Resolution

- **Resolved**: 2026-09-10T20:05:00+08:00
- **Notes**: Continued with the installed skill references and no update check.

---

> 来源：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep/.learnings/ERRORS.md:1502`；目录键：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep::ERR-20260910-003@0290e4b1`

---

## [ERR-20260910-004] system-python-unavailable

**Logged**: 2026-09-10T20:07:00+08:00
**Priority**: low
**Status**: resolved
**Area**: infra

### Summary
The Windows Python launcher could not run the punctuation checker because no system Python installation was registered.

### Error

```text
No installed Python found!
```

### Context

- Attempted to run the write-skill punctuation checker with `py -3`.
- Codex provides a bundled Python runtime outside the system launcher.

### Suggested Fix

Load workspace dependency paths and invoke the bundled Python executable directly.

### Metadata

- Reproducible: yes
- Related Files: none

### Resolution

- **Resolved**: 2026-09-10T20:07:00+08:00
- **Notes**: Use the Python executable returned by the workspace dependency loader.

---

> 来源：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep/.learnings/ERRORS.md:1539`；目录键：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep::ERR-20260910-004@42f586dd`

---

## [ERR-20260910-005] verification-trailing-whitespace-scope

**Logged**: 2026-09-10T20:34:00+08:00
**Priority**: low
**Status**: resolved
**Area**: docs

### Summary
The documentation verification script treated intentional Markdown hard-break spaces in the pre-existing specification as a new formatting error.

### Error

```text
Trailing whitespace: docs\superpowers\specs\2026-09-10-ysm-dep-design.md lines 3
```

### Context

- The specification already used two trailing spaces for Markdown hard breaks.
- The current change only updated the approval status and added two plan files.
- A repository-wide trailing-space rule was broader than the change under review.

### Suggested Fix

Check new plan files directly for trailing spaces, and use `git diff --check` for modified pre-existing files.

### Metadata

- Reproducible: yes
- Related Files: `docs/superpowers/specs/2026-09-10-ysm-dep-design.md`, `docs/superpowers/plans/2026-09-10-ysm-dep-roadmap.md`, `docs/superpowers/plans/2026-09-10-ysm-dep-phase-1-formats.md`

### Resolution

- **Resolved**: 2026-09-10T20:34:00+08:00
- **Notes**: Narrowed the whitespace gate to the new files and the current Git diff.

---

> 来源：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep/.learnings/ERRORS.md:1385`；目录键：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep::ERR-20260910-005@70487331`

---

## [ERR-20260910-006] verification-literal-too-strict

**Logged**: 2026-09-10T20:36:00+08:00
**Priority**: low
**Status**: resolved
**Area**: docs

### Summary
The plan coverage check used an exact substring that omitted inline Markdown text present between the semantic keywords.

### Error

```text
Phase1 missing: classic archive V1
```

### Context

- The plan contains `classic .ysm archive V1` and `classic .ysm archive V2`.
- The assertion required the contiguous text `classic archive V1`.
- The first regex correction still assumed the English word `classic`, while the canonical matrix uses the Chinese word `经典`.

### Suggested Fix

Use regex checks that permit inline Markdown and punctuation between required semantic terms.

### Metadata

- Reproducible: yes
- Related Files: `docs/superpowers/plans/2026-09-10-ysm-dep-phase-1-formats.md`
- See Also: ERR-20260910-005
- Recurrence-Count: 2

### Resolution

- **Resolved**: 2026-09-10T20:36:00+08:00
- **Notes**: Replaced brittle exact substrings with semantic regex checks.

---

> 来源：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep/.learnings/ERRORS.md:1423`；目录键：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep::ERR-20260910-006@b3548d05`

---

## [ERR-20260910-007] malformed-tool-orchestration-script

**Logged**: 2026-09-10T20:43:00+08:00
**Priority**: low
**Status**: resolved
**Area**: infra

### Summary
A JavaScript orchestration call failed before invoking the shell because its object literal contained malformed fields.

### Error

```text
SyntaxError: Unexpected token '}'
```

### Context

- The call attempted to read execution skills before implementation.
- No command ran and no repository files were changed by the failed call.

### Suggested Fix

Use a minimal, syntactically valid `Promise.all` wrapper and only documented `exec_command` fields.

### Metadata

- Reproducible: yes
- Related Files: none

### Resolution

- **Resolved**: 2026-09-10T20:43:00+08:00
- **Notes**: Retried with valid JavaScript and read all required skills successfully.

---

> 来源：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep/.learnings/ERRORS.md:1348`；目录键：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep::ERR-20260910-007@47347242`

---

## [ERR-20260910-008] asynchronous-git-commit-observation

**Logged**: 2026-09-10T21:01:00+08:00
**Priority**: low
**Status**: resolved
**Area**: infra

### Summary
A Git add/commit exceeded the displayed wait window; a status check briefly observed the pre-commit state, while the original process completed afterward.

### Error

```text
On branch phase-1-formats
nothing to commit, working tree clean
```

### Context

- The first command continued asynchronously after its output window.
- A retry ran after commit `d63d388` had already completed.
- No files or commits were lost or duplicated.

### Suggested Fix

When a long Git command may yield a session, preserve and inspect the full tool result, including its session identifier, before issuing a retry.

### Metadata

- Reproducible: unknown
- Related Files: `.git/worktrees/phase-1-formats/`

### Resolution

- **Resolved**: 2026-09-10T21:01:00+08:00
- **Notes**: Verified commit `d63d388` exists and the worktree was clean before continuing.

---

> 来源：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep/.learnings/ERRORS.md:1309`；目录键：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep::ERR-20260910-008@ec86c91c`

---

## [ERR-20260910-009] assumed-source-subdirectory

**Logged**: 2026-09-10T21:24:00+08:00
**Priority**: low
**Status**: resolved
**Area**: tooling

### Summary
Two inspection commands assumed source subdirectories that did not match the repository layouts.

### Error

```text
Cannot find path ...\Formats\Manifest\YsmManifestReader.cs
rg: ...\net\plusls\ysm\client\resource\YSMBinaryDeserializer.java: 系统找不到指定的路径。
```

### Context

- The YSM-Dep reader is under `Formats/Json`.
- The OpenYSM deserializer is under `com/elfmcys/yesstevemodel/resource`.

### Suggested Fix

Resolve unfamiliar paths with `rg --files` before opening them.

### Metadata

- Reproducible: yes
- Related Files: none

### Resolution

- **Resolved**: 2026-09-10T21:24:00+08:00
- **Notes**: Located both files with `rg --files` and continued the comparison.

---

> 来源：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep/.learnings/ERRORS.md:1271`；目录键：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep::ERR-20260910-009@d82e3f5c`

---

## [ERR-20260911-001] powershell-inline-if-pipeline-parser

**Logged**: 2026-09-11T19:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: infra

### Summary
An environment-probing PowerShell one-liner failed because an inline `if` expression inside a hashtable was immediately piped after the enclosing `foreach` block.

### Error

```text
ParserError: An empty pipe element is not allowed.
```

### Context

- Attempted to create candidate-path objects and pipe the whole `foreach` expression directly to `Format-Table`.
- The command was read-only and did not modify project files.

### Suggested Fix

Collect the `foreach` results into a named array first, then pipe that array to `Format-Table`; keep computed values in local variables outside the hashtable literal.

### Metadata

- Reproducible: yes
- Related Files: none
- Recurrence-Count: 3

### Resolution

- **Resolved**: 2026-09-11T19:01:00+08:00
- **Notes**: Split the probe into explicit variables and a separate formatting statement.

### Recurrence

- **Last Seen**: 2026-09-12T22:24:00+08:00
- **Notes**: Recurred in read-only JSON and deployed-DLL hash inventories. Enforce assignment of every `foreach` result to a named collection before piping.

---

> 来源：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep/.learnings/ERRORS.md:1072`；目录键：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep::ERR-20260911-001@50364c89`

---

## [ERR-20260911-002] dotnet-restore-sandbox-windows-sdk-probe

**Logged**: 2026-09-11T19:05:00+08:00
**Priority**: medium
**Status**: resolved
**Area**: infra

### Summary
`dotnet restore` could not evaluate the .NET Framework projects because MSBuild's Windows SDK probe was denied access to the user's local Microsoft SDK directory by the filesystem sandbox.

### Error

```text
MSB4184: Access to the path 'C:\Users\Administrator\AppData\Local\Microsoft SDKs' is denied.
```

### Context

- Package, HTTP, and CLI-home paths were redirected into the repository.
- The failing access is a read-only MSBuild platform-SDK discovery probe outside the workspace.

### Suggested Fix

Rerun the same scoped restore command outside the filesystem sandbox while retaining repository-local cache variables.

### Metadata

- Reproducible: yes
- Related Files: `YSM-Dep.sln`

### Resolution

- **Resolved**: 2026-09-11T19:07:00+08:00
- **Notes**: Re-ran the scoped restore outside the filesystem sandbox; all four projects restored successfully while caches remained repository-local.

---

> 来源：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep/.learnings/ERRORS.md:1115`；目录键：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep::ERR-20260911-002@9db7ef3b`

---

## [ERR-20260911-003] first-core-test-compilation

**Logged**: 2026-09-11T19:10:00+08:00
**Priority**: medium
**Status**: resolved
**Area**: tests

### Summary
The first Core test build exposed NUnit 4.6 delegate-overload ambiguity under C# 7.3 and three stale animation-test helper calls.

### Error

```text
CS0121: Assert.Throws<TExpected>(TestDelegate) and Assert.Throws<TExpected>(Action) are ambiguous.
CS1503: RuntimeAnimationValue cannot be converted to Float3.
```

### Context

- `YsmDep.Core` itself compiled successfully.
- The test project targets net8.0 but inherits the repository's C# 7.3 language constraint.
- NUnit 4.6 uses overload-priority metadata understood only by newer language versions, so C# 7.3 requires explicit delegate selection.

### Suggested Fix

Add one C# 7.3-compatible test assertion wrapper accepting `Action`, route synchronous exception tests through it, and add the missing animation-keyframe helper overload.

### Metadata

- Reproducible: yes
- Related Files: `tests/YsmDep.Core.Tests`

### Resolution

- **Resolved**: 2026-09-11T19:45:00+08:00
- **Notes**: Added `AssertCompat.Throws<TException>(Action)`, routed the affected assertions through it, added the missing keyframe helper overload, and verified the complete Core suite passes 129/129 with 0 skipped.

---

> 来源：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep/.learnings/ERRORS.md:1152`；目录键：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep::ERR-20260911-003@60f33217`

---

## [ERR-20260911-004] first-game-layer-compilation

**Logged**: 2026-09-11T19:30:00+08:00
**Priority**: medium
**Status**: resolved
**Area**: backend

### Summary
The first Game-layer build exposed a missing legacy Unity facade reference and a namespace qualification collision.

### Error

```text
CS0012: MonoBehaviour is defined in the unreferenced UnityEngine assembly.
CS0234: YsmDep.Game.BattleRole does not exist.
```

### Context

- The real BepInEx assembly references `UnityEngine.dll` in addition to modular Unity assemblies.
- Inside `namespace YsmDep.Game.Patches`, `Game.BattleRole` resolves relative to `YsmDep.Game` unless prefixed with `global::`.

### Suggested Fix

Reference the real Managed `UnityEngine.dll` facade in the Game project and qualify the game type as `global::Game.BattleRole`.

### Metadata

- Reproducible: yes
- Related Files: `src/YsmDep.Game/YsmDep.Game.csproj`, `src/YsmDep.Game/Patches/RoleModelPatches.cs`

### Resolution

- **Resolved**: 2026-09-11T19:55:00+08:00
- **Notes**: Added the required Unity facade, AnimationModule, and Sirenix.Serialization references, qualified `global::Game.BattleRole`, and verified both the Game project and full solution build with 0 warnings and 0 errors.

---

> 来源：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep/.learnings/ERRORS.md:1191`；目录键：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep::ERR-20260911-004@d526cb15`

---

## [ERR-20260911-005] windows-readonly-probe-assumptions

**Logged**: 2026-09-11T20:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: tooling

### Summary
Three read-only diagnostic probes made avoidable assumptions about PowerShell numeric formatting, an OpenYSM nested class path, and Windows wildcard expansion for `rg`.

### Error

```text
Value was either too large or too small for a UInt64.
Cannot find path ...\Number128.java
rg: docs\verification\phase-*.md: The filename, directory name, or volume label syntax is incorrect.
```

### Context

- A large hexadecimal literal was formatted before conversion to an unsigned 64-bit value.
- `Number128` is nested in the OpenYSM CityHash source rather than stored in a separate Java file.
- PowerShell did not expand the wildcard path passed to `rg` as expected.
- Recurred on 2026-10-02 when `rg` was given `diagnostics/YsmDep.MonoProbe/*.csproj`; passing the directory with `-g '*.csproj'` resolved it.
- All probes were read-only and did not change external files.

### Suggested Fix

Convert bounded numeric values explicitly, locate unfamiliar source files with `rg --files`/symbol search, and pass a directory plus `-g` to `rg` instead of a Windows wildcard path.

### Metadata

- Reproducible: yes
- Related Files: none

### Resolution

- **Resolved**: 2026-09-11T20:02:00+08:00
- **Notes**: Re-ran the probes using explicit UInt64 formatting, symbol search, and a directory-scoped `rg` command.

---

> 来源：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep/.learnings/ERRORS.md:1229`；目录键：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep::ERR-20260911-005@95b0ee05`

---

## [ERR-20260912-001] stale-source-path-assumptions

**Logged**: 2026-09-12T00:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: infra

### Summary
Two read-only inspections failed because they guessed stale source and document paths.

### Error

```text
Cannot find path 'src/YsmDep.Game/Models/YsmPreviewLoader.cs'.
Cannot find path 'docs/source-attribution.md'.
```

### Context

- The preview loader is under `src/YsmDep.Game/UI/`.
- Source attribution is under `docs/formats/`.
- No files were modified by the failed commands.

### Suggested Fix

Use `rg --files` before opening project files whose current directory is not already verified.

### Metadata

- Reproducible: yes
- Related Files: `src/YsmDep.Game/UI/YsmPreviewLoader.cs`, `docs/formats/source-attribution.md`

### Resolution

- **Resolved**: 2026-09-12T00:00:00+08:00
- **Notes**: Located both files with `rg --files` and resumed inspection.

---

> 来源：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep/.learnings/ERRORS.md:1033`；目录键：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep::ERR-20260912-001@1624265a`

---

## [ERR-20260912-002] external-fixture-test-assumptions

**Logged**: 2026-09-12T00:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: tests

### Summary
The first external Modern YSM assertion used a nonexistent DTO property, and one full-test command guessed the Wine Fox fixture one directory too high.

### Error

```text
CS1061: RawEntityResources does not contain BinaryGeometries.
Resolve-Path: YSM-Dep-references/wine_fox does not exist.
```

### Context

- Binary geometry is stored in `RawEntityResources.MainGeometry`/`ArmGeometry`.
- Wine Fox is under the adjacent OpenYSM resource tree.

### Suggested Fix

Inspect DTO members and verify external fixture roots before writing regression assertions or environment variables.

### Metadata

- Reproducible: yes
- Related Files: `tests/YsmDep.Core.Tests/Formats/ExternalModernYsmTests.cs`

### Resolution

- **Resolved**: 2026-09-12T00:00:00+08:00
- **Notes**: Corrected the property and fixture path; the final run executed all 132 tests with zero skips.

---

> 来源：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep/.learnings/ERRORS.md:1576`；目录键：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep::ERR-20260912-002@1bbcb643`

---

## [ERR-20260912-003] windows-wildcard-and-sdk-sandbox

**Logged**: 2026-09-12T00:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: tooling

### Summary
Two read-only/build probes repeated known Windows environment assumptions: passing a wildcard path directly to `rg`, and running a .NET Framework build before allowing MSBuild's local Windows SDK probe.

### Error

```text
The filename, directory name, or volume label syntax is incorrect.
MSB4184: Access to the path 'C:\Users\Administrator\AppData\Local\Microsoft SDKs' is denied.
```

### Suggested Fix
Use `rg --files <directory> | rg <pattern>` for Windows path matching. Run the already-scoped `dotnet build` with the approved build permission when MSBuild must inspect the local SDK directory.

### Resolution
The package metadata was located with `rg --files`, and the identical Release build succeeded outside the filesystem sandbox with 0 warnings and 0 errors.

### Recurrence
One later read-only probe also guessed `HANDOFF.md` at the repository root and the Wine Fox fixture root from the wrong working directory. Both were corrected by resolving paths with `rg --files`; no files outside the project were changed.

---

> 来源：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep/.learnings/ERRORS.md:965`；目录键：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep::ERR-20260912-003@f978310b`

---

## [ERR-20260913-001] unity-mono-probe-setup

**Logged**: 2026-09-13T00:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: tests

### Summary
The first Unity Mono probe attempts lacked restore assets/netstandard facade, used a stale host path, and passed a wildcard to `-LiteralPath`.

### Error

```text
NETSDK1004: project.assets.json not found.
CS0012: add a reference to netstandard, Version=2.0.0.0.
mono_domain_assembly_open returned null.
Cannot find path '...\\net472\\*' because it does not exist.
```

### Suggested Fix
Restore new diagnostic projects before `--no-restore`; reference the .NET Framework netstandard facade; resolve the host path from the current workspace; run the managed target from an ASCII temp path; enumerate files before literal-path copies.

### Metadata

- Reproducible: yes
- Related Files: `diagnostics/YsmDep.MonoProbe`
- See Also: `ERR-20260911-001`, `ERR-20260912-003`

### Resolution

- **Resolved**: 2026-09-13T00:00:00+08:00
- **Notes**: The corrected probe ran under the game's Unity Mono, reproduced the missing System.Buffers chain, then verified the final product bootstrap fixes it.

---

> 来源：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep/.learnings/ERRORS.md:930`；目录键：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep::ERR-20260913-001@77fb5c59`

---

## [ERR-20260913-002] final-check-wrong-working-directory

**Logged**: 2026-09-13T00:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: tooling

### Summary
The first final Git check ran from the workspace root instead of the nested YSM-Dep repository.

### Error

```text
fatal: not a git repository (or any of the parent directories): .git
```

### Suggested Fix
Run repository checks with the explicit YSM-Dep project directory as the working directory.

### Resolution
The same status and diff checks were rerun in the nested repository; `git diff --check` reported no whitespace errors.

---

> 来源：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep/.learnings/ERRORS.md:906`；目录键：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep::ERR-20260913-002@81f2ee74`

---

## [ERR-20260913-003] unity-mono-zip-runtime

**Logged**: 2026-09-13T00:00:00+08:00
**Priority**: high
**Status**: resolved
**Area**: backend

### Summary
The game's Unity Mono could enumerate ZipArchive entries but failed when it first decompressed one, and an initial probe script continued with stale binaries after its build failed.

### Error

```text
System.DllNotFoundException: MonoPosixHelper
CS1061: ZipEntry does not contain FullName.
CS0122: ZipFile.Dispose(bool) is inaccessible.
```

### Context

- `System.IO.Compression.DeflateStream` from game Managed requires a native helper unavailable to the standalone Unity Mono domain.
- The first combined build/probe command did not stop on a nonzero external-process exit and therefore produced an invalid stale ZIP result.
- The first SharpZipLib port used two members from the previous ZipArchive API.

### Suggested Fix
Use the already-packaged managed SharpZipLib implementation, compile against its exact API, and explicitly exit combined scripts immediately after any failed build or probe.

### Metadata

- Reproducible: yes
- Related Files: `src/YsmDep.Core/Packages/ZipModelFileSystem.cs`, `diagnostics/YsmDep.MonoProbe`
- See Also: `ERR-20260912-003`

### Resolution

- **Resolved**: 2026-09-13T00:00:00+08:00
- **Notes**: SharpZipLib replaced ZipArchive in the product path. The bootstrapper also preloads the packaged 1.4.2.13 assembly so Mono cannot bind the plugin to the game's older 1.3.3.11 copy. Ak_Lappland and Mob_Moe ZIPs then loaded successfully under the game's Unity Mono; full Core tests and Release build passed.

---

> 来源：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep/.learnings/ERRORS.md:866`；目录键：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep::ERR-20260913-003@764f1de9`

---

## [ERR-20260913-004] powershell-probe-staging

**Logged**: 2026-09-13T00:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: tooling

### Summary
The first final probe staging command used `-LiteralPath` with a wildcard, and the first multi-model invocation reused PowerShell's read-only `$Host` variable.

### Suggested Fix
Use `-Path` when wildcard expansion is intended, choose task-specific variable names such as `$monoHostPath`, and set `$ErrorActionPreference = 'Stop'` for diagnostic orchestration.

### Resolution

- **Resolved**: 2026-09-13T00:00:00+08:00
- **Notes**: The corrected staging and multi-model commands completed, and all three real model probes passed.

---

> 来源：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep/.learnings/ERRORS.md:846`；目录键：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep::ERR-20260913-004@98c46f6c`

---

## [ERR-20260913-005] unity-mono-runner-path

**Logged**: 2026-09-13T16:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: tests

### Summary
The first real-model rerun assumed Unity shipped a standalone `MonoBleedingEdge\\bin\\mono.exe`; this installation only exposes the embedded runtime DLL and the existing UnityMonoHost helper.

### Error

```text
The term '...\\MonoBleedingEdge\\bin\\mono.exe' is not recognized.
mono_domain_assembly_open returned null.
```

### Context

- The managed probe was also initially passed from a Unicode project path, which the helper's ANSI native boundary cannot open.
- The project already records the required ASCII staging workaround.

### Suggested Fix

Resolve `UnityMonoHost.exe` from the current workspace and stage the probe plus dependencies under an ASCII temporary directory before invocation.

### Metadata

- Reproducible: yes
- Related Files: `diagnostics/YsmDep.MonoProbe`
- See Also: ERR-20260913-001

### Resolution

- **Resolved**: 2026-09-13T16:10:00+08:00
- **Notes**: The ASCII-staged probe loaded real `Ak_Shu.ysm` under the game's embedded Unity Mono and confirmed 23,564 vertices, 96 animations, and the expected default visibility pair (`r=1`, `ysmGlow_gs=0`).

---

> 来源：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep/.learnings/ERRORS.md:656`；目录键：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep::ERR-20260913-005@3c7a8f0d`

---

## [ERR-20260918-001] mono-probe-missing-diagnostics-namespace

**Logged**: 2026-09-18T00:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: tests

### Summary
Adding structured model-load diagnostics to MonoProbe failed to compile because the diagnostics namespace was not imported.

### Error

```text
CS0246: The type or namespace name 'ModelLoadException' could not be found.
```

### Context

- The probe already referenced YsmDep.Core, but `ModelLoadException` lives in `YsmDep.Diagnostics`.
- The failure occurred only in the diagnostic executable, not the plugin runtime.

### Suggested Fix

Import `YsmDep.Diagnostics` whenever MonoProbe reports structured model-load fields.

### Metadata

- Reproducible: yes
- Related Files: `diagnostics/YsmDep.MonoProbe/Program.cs`

### Resolution

- **Resolved**: 2026-09-18T00:00:00+08:00
- **Notes**: Added the missing namespace import before continuing fixture diagnosis.

---

> 来源：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep/.learnings/ERRORS.md:809`；目录键：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep::ERR-20260918-001@62379554`

---

## [ERR-20260918-002] manager-panel-missing-animation-namespace

**Logged**: 2026-09-18T00:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: frontend

### Summary
The first full build after adding animation rebinding failed because the manager panel did not import the runtime animation namespace.

### Error

```text
CS0246: AnimationSemantic could not be found.
```

### Context

- `YsmManagerPanel` gained semantic-binding controls.
- The configuration files already imported `YsmDep.Runtime.Animation`; the UI file did not.

### Suggested Fix

Add the runtime animation namespace whenever UI code directly names `AnimationSemantic`.

### Metadata

- Reproducible: yes
- Related Files: `src/YsmDep.Game/UI/YsmManagerPanel.cs`

### Resolution

- **Resolved**: 2026-09-18T00:00:00+08:00
- **Notes**: Added the missing using directive and rebuilt the full solution.

---

> 来源：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep/.learnings/ERRORS.md:772`；目录键：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep::ERR-20260918-002@bce43d21`

---

## [ERR-20260918-003] settings-clone-patch-and-input-module

**Logged**: 2026-09-18T00:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: frontend

### Summary
The first semantic-binding draft patch returned before copying bindings, and mouse-facing required the split Unity input module reference.

### Error

```text
CS0161/CS0162: invalid or unreachable return paths in YsmSettingsDraft
CS0103: Input does not exist in the current context
```

### Context

- The object-initializer rewrite accidentally changed `Defaults` and left `Clone` returning before its copy loop.
- Unity 2019+ ships `UnityEngine.Input` in `UnityEngine.InputLegacyModule.dll`.

### Suggested Fix

Inspect the complete method after structural patches and add the Unity split-module reference for legacy mouse input.

### Metadata

- Reproducible: yes
- Related Files: `src/YsmDep.Game/Configuration/YsmSettingsDraft.cs`, `src/YsmDep.Game/YsmDep.Game.csproj`
- See Also: ERR-20260918-002

### Resolution

- **Resolved**: 2026-09-18T00:00:00+08:00
- **Notes**: Restored correct return flow and referenced UnityEngine.InputLegacyModule.

---

> 来源：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep/.learnings/ERRORS.md:733`；目录键：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep::ERR-20260918-003@a3468664`

---

## [ERR-20260918-004] nested-parser-random-scope

**Logged**: 2026-09-18T00:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: backend

### Summary
The first MoLang random implementation placed RNG state on the outer evaluator while calls execute inside a nested parser instance.

### Error

```text
CS0120: An object reference is required for AnimationExpressionEvaluator._random.
```

### Context

- `Parser` is a nested class, not an inner instance with an implicit outer reference.
- Random state belongs with the long-lived expression context so every parser shares it.

### Suggested Fix

Keep evaluation state, including RNG, on `AnimationExpressionContext` and expose bounded internal helpers.

### Metadata

- Reproducible: yes
- Related Files: `src/YsmDep.Core/Runtime/Animation/AnimationExpressionEvaluator.cs`
- See Also: ERR-20260918-003

### Resolution

- **Resolved**: 2026-09-18T00:00:00+08:00
- **Notes**: Moved RNG state and methods to AnimationExpressionContext.

---

> 来源：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep/.learnings/ERRORS.md:695`；目录键：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep::ERR-20260918-004@d0873730`

---

## [ERR-20260918-005] mono-probe-staging-cleanup-policy

**Logged**: 2026-09-18T00:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: tests

### Summary
An all-in-one real-model Mono probe command was rejected because it included recursive cleanup of a generated temporary directory.

### Error

```text
CreateProcess rejected: blocked by policy
```

### Context

- The rejected command combined ASCII staging, eight model probe runs, and `Remove-Item -Recurse`.
- The command did not start, so no project, game, or temporary files were changed.

### Suggested Fix

Use a fixed ASCII staging directory without recursive cleanup in the probe command. Keep cleanup separate and optional.

### Metadata

- Reproducible: yes
- Related Files: `diagnostics/YsmDep.MonoProbe`

### Resolution

- **Resolved**: 2026-09-18T00:00:00+08:00
- **Notes**: Switched to a non-destructive ASCII staging command.

---

> 来源：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep/.learnings/ERRORS.md:619`；目录键：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep::ERR-20260918-005@3db08543`

---

## [ERR-20260918-006] handoff-doc-multi-file-patch-context

**Logged**: 2026-09-18T00:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: docs

### Summary
A combined documentation update used a phase-4 release-note line as context for `HANDOFF.md`, so the atomic patch was rejected.

### Error

```text
apply_patch verification failed: expected 0.1.3 release-note line was not found in docs/HANDOFF.md
```

### Context

- The line belonged to `docs/verification/phase-4.md`.
- The rejected patch made no changes.

### Suggested Fix

Patch README, handoff, and verification documents separately using file-specific context.

### Metadata

- Reproducible: yes
- Related Files: `README.md`, `docs/HANDOFF.md`, `docs/verification/phase-4.md`

### Resolution

- **Resolved**: 2026-09-18T00:00:00+08:00
- **Notes**: Split the documentation edits into targeted patches.

---

> 来源：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep/.learnings/ERRORS.md:582`；目录键：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep::ERR-20260918-006@5363ef8c`

---

## [ERR-20260919-001] runtime-math-namespace-shadow

**Logged**: 2026-09-19T00:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: build

### Summary
The new facing solver used `Math.Abs/Min/Max/Floor` inside `YsmDep.Runtime.Animation`, where the sibling `YsmDep.Runtime.Math` namespace shadowed `System.Math`.

### Error

```text
CS0234: YsmDep.Runtime.Math does not contain Abs, Min, Max, or Floor
```

### Context

- The build stopped before producing a new plugin DLL.
- This is a namespace-resolution issue, not a facing-algorithm failure.

### Suggested Fix

Use fully qualified `System.Math` calls inside the `YsmDep.Runtime` namespace tree.

### Metadata

- Reproducible: yes
- Related Files: `src/YsmDep.Core/Runtime/Animation/MinecraftFacingSolver.cs`

### Resolution

- **Resolved**: 2026-09-19T00:00:00+08:00
- **Notes**: Replaced all ambiguous `Math` references with `System.Math`.

---

> 来源：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep/.learnings/ERRORS.md:545`；目录键：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep::ERR-20260919-001@c7bea87e`

---

## [ERR-20260919-002] facing-pointer-local-name-collision

**Logged**: 2026-09-19T00:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: build

### Summary
The MC body-facing branch introduced a `pointerYaw` local that collided with the later head-yaw local in the same method scope.

### Error

```text
CS0136: A local named pointerYaw cannot be declared in this scope
```

### Context

- Core tests passed; the full Game project build caught the collision.
- No deployable DLL was produced by the failed build.

### Suggested Fix

Use distinct names for cursor input and the later sampled head-yaw value.

### Metadata

- Reproducible: yes
- Related Files: `src/YsmDep.Game/Bridge/YsmHeroSession.cs`

### Resolution

- **Resolved**: 2026-09-19T00:00:00+08:00
- **Notes**: Renamed the MC branch local to `cursorYaw`.

---

> 来源：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep/.learnings/ERRORS.md:508`；目录键：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep::ERR-20260919-002@c63fcd17`

---

## [ERR-20260919-003] solution-name-case-and-prefix-mismatch

**Logged**: 2026-09-19T00:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: build

### Summary
The first full-build command guessed `YsmDep.sln`, while the repository solution is named `YSM-Dep.sln`.

### Error

```text
MSBUILD : error MSB1009: Project file does not exist. Switch: YsmDep.sln
```

### Context

- The probe project built successfully in the parallel command.
- The failed command did not create or deploy a release artifact.

### Suggested Fix

List the solution file before invoking a repository-wide build and use its exact filename.

### Metadata

- Reproducible: yes
- Related Files: `YSM-Dep.sln`

### Resolution

- **Resolved**: 2026-09-19T00:00:00+08:00
- **Notes**: Retried with `YSM-Dep.sln`.

---

> 来源：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep/.learnings/ERRORS.md:471`；目录键：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep::ERR-20260919-003@4f5e69e1`

---

## [ERR-20260919-004] full-build-environment-not-restored

**Logged**: 2026-09-19T00:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: build

### Summary
The first full-solution retry did not restore the required Unity and BepInEx reference environment variables in the fresh shell.

### Error

```text
Set YSM_DEP_GAME_MANAGED to the game's Managed directory.
```

### Context

- Each command starts in a fresh PowerShell process, so variables from an earlier build are not retained.
- The game installation remained available under `Depersonalization-Release_Data`.

### Suggested Fix

Set `YSM_DEP_GAME_MANAGED` and `YSM_DEP_BEPINEX_CORE` in the same command that invokes the full build.

### Metadata

- Reproducible: yes
- Related Files: `src/YsmDep.Unity/YsmDep.Unity.csproj`, `src/YsmDep.Game/YsmDep.Game.csproj`

### Resolution

- **Resolved**: 2026-09-19T00:00:00+08:00
- **Notes**: Retried with paths discovered from the active game installation.

---

> 来源：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep/.learnings/ERRORS.md:434`；目录键：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep::ERR-20260919-004@f7b9ebf7`

---

## [ERR-20260919-005] literalpath-wildcard-prevented-probe-staging

**Logged**: 2026-09-19T00:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: tests

### Summary
The first Unity Mono probe staging command combined `Copy-Item -LiteralPath` with a wildcard, so none of the probe files were copied.

### Error

```text
Cannot find path 'diagnostics\YsmDep.MonoProbe\bin\Release\net472\*' because it does not exist.
```

### Context

- The directory exists; `-LiteralPath` intentionally does not expand `*`.
- The subsequent host invocations only printed usage because the staged executable was missing.
- No game files or project files were changed by this failed probe.

### Suggested Fix

Enumerate the source directory and copy each discovered file by literal path.

### Metadata

- Reproducible: yes
- Related Files: `diagnostics/YsmDep.MonoProbe/bin/Release/net472`

### Resolution

- **Resolved**: 2026-09-19T00:00:00+08:00
- **Notes**: Retried by enumerating files before copying.

---

> 来源：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep/.learnings/ERRORS.md:396`；目录键：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep::ERR-20260919-005@b8e46d93`

---

## [ERR-20260919-006] transparent-ui-mask-clipped-manager-content

**Logged**: 2026-09-19T00:00:00+08:00
**Priority**: high
**Status**: resolved
**Area**: ui

### Summary
The 0.1.6 low-height scroll viewport used an almost transparent `Image` as a stencil `Mask`; the game UI shader treated it as an empty mask and clipped the complete three-column manager body.

### Error

```text
The title, status and bottom actions render, while the complete scrollable manager content is invisible.
```

### Context

- Model loading still completed (`预览已就绪`).
- Only children of the newly introduced content viewport disappeared.
- The bug requires the game's UI rendering path and was not visible to compile-time checks.

### Suggested Fix

Use `RectMask2D`, which clips by rectangle and does not depend on an `Image` material or alpha value.

### Metadata

- Reproducible: yes, from the user's 0.1.6 screenshot
- Related Files: `src/YsmDep.Game/UI/YsmManagerPanel.cs`

### Resolution

- **Resolved**: 2026-09-19T00:00:00+08:00
- **Notes**: Replaced `Image + Mask` with `RectMask2D` for the content scroll viewport.

---

> 来源：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep/.learnings/ERRORS.md:358`；目录键：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep::ERR-20260919-006@3d489820`

---

## [ERR-20260919-007] cutout-queue-bypassed-chara-sorting

**Logged**: 2026-09-19T00:00:00+08:00
**Priority**: high
**Status**: resolved
**Area**: rendering

### Summary
The 0.1.7 opaque/cutout YSM layer used render queue 2450, so Unity rendered it outside the game's transparent `Chara` sorting pass and foreground sprites painted over the character regardless of its sorting order.

### Error

```text
The YSM character remains behind a foreground curtain even when the original hero sorting order places the character in front.
```

### Context

- The renderer and parent `SortingGroup` already copied the original hero's sorting layer and order every frame.
- The regression appeared after introducing the cutout depth layer.
- The game composes characters and foreground props with transparent SpriteRenderer ordering.

### Suggested Fix

Keep AlphaTest and ZWrite enabled for stable model-internal depth, but submit the cutout material in queue 3000 so `SortingGroup` and `sortingOrder` participate in the same 2D ordering domain as native sprites.

### Metadata

- Reproducible: yes, from the user's 0.1.7 screenshot
- Related Files: `src/YsmDep.Unity/Runtime/YsmMaterialFactory.cs`, `src/YsmDep.Game/Bridge/YsmHeroSession.cs`

### Resolution

- **Resolved**: 2026-09-19T00:00:00+08:00
- **Notes**: Cutout and translucent layers now share queue 3000; only their blend/depth behavior differs.

---

> 来源：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep/.learnings/ERRORS.md:320`；目录键：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep::ERR-20260919-007@651d2144`

---

## [ERR-20260919-008] duplicate-skinned-mesh-renderer-caused-frame-retry-storm

**Logged**: 2026-09-19T00:00:00+08:00
**Priority**: critical
**Status**: resolved
**Area**: rendering

### Summary
The 0.1.7/0.1.8 translucent layer attempted to add a second `SkinnedMeshRenderer` to the model root. Unity rejects that component combination, and the bridge retried the failed attachment every frame.

### Error

```text
Can't add component 'SkinnedMeshRenderer' ... because such a component is already added to the game object!
```

### Context

- The translucent pass needs a second renderer, but it must live on a separate child GameObject.
- `ReportOnce` only suppressed the plugin error message; Unity logged the failed `AddComponent` call before the catch on every retry.
- Repeated runtime creation also allocated and destroyed textures/materials, causing severe stutter.

### Suggested Fix

Host the translucent renderer on a child object that shares the root mesh/bones. Latch attachment failures per owner until a model/settings reload so a construction exception cannot be retried each frame.

### Metadata

- Reproducible: yes, from the user's 0.1.8 Unity log and runtime behavior
- Related Files: `src/YsmDep.Unity/Runtime/YsmRuntimeFactory.cs`, `src/YsmDep.Game/Bridge/YsmGameBridge.cs`

### Resolution

- **Resolved**: 2026-09-19T00:00:00+08:00
- **Notes**: Added a dedicated translucent child renderer and a per-owner attachment failure latch.

---

> 来源：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep/.learnings/ERRORS.md:282`；目录键：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep::ERR-20260919-008@539c0b12`

---

## [ERR-20260919-009] powershell-exit-used-after-or-operator

**Logged**: 2026-09-19T00:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: verification

### Summary
A cleanup search appended `|| exit 0`; in this host invocation PowerShell treated `exit` as a command and reported it as unknown after `rg` correctly found no debug tags.

### Error

```text
The term 'exit' is not recognized as a name of a cmdlet, function, script file, or executable program.
```

### Context

- The solution build immediately before the cleanup search succeeded with zero warnings and errors.
- No source, artifact, or game file was changed by the failed cleanup command.

### Suggested Fix

Capture the `rg` result and branch with an explicit PowerShell `if` block instead of shell-style `|| exit 0`.

### Metadata

- Reproducible: yes
- Related Files: none

### Resolution

- **Resolved**: 2026-09-19T00:00:00+08:00
- **Notes**: Re-ran the cleanup search using native PowerShell control flow.

---

> 来源：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep/.learnings/ERRORS.md:245`；目录键：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep::ERR-20260919-009@4f675a7e`

---

## [ERR-20260919-010] packaged-readme-was-assumed-to-be-a-sidecar

**Logged**: 2026-09-19T13:48:31+08:00
**Priority**: low
**Status**: resolved
**Area**: verification

### Summary
The release verification command tried to read an install guide beside the ZIP even though the packer places that guide only inside the archive.

### Error

```text
Cannot find path 'artifacts\YSM-Dep-0.1.9-install.txt' because it does not exist.
```

### Context

- `pack-release.ps1` successfully created and hashed `YSM-Dep-0.1.9.zip` before the read failed.
- Archive inspection confirmed `YSM-Dep-0.1.9/README-安装说明.txt` is present.
- No source, package, or game file was damaged by the failed read.

### Suggested Fix

Inspect the ZIP entry list and read the embedded installation guide instead of assuming a sidecar filename.

### Metadata

- Reproducible: yes
- Related Files: `scripts/pack-release.ps1`

### Resolution

- **Resolved**: 2026-09-19T13:48:31+08:00
- **Notes**: Verified the embedded guide and full release entry list through `System.IO.Compression`.

---

> 来源：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep/.learnings/ERRORS.md:207`；目录键：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep::ERR-20260919-010@757cc623`

---

## [ERR-20260919-011] windows-rg-globs-were-passed-as-paths

**Logged**: 2026-09-19T00:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: verification

### Summary
A repository search passed shell-style `*.sln`, `*.props`, and `*.targets` path arguments to ripgrep on Windows, which rejected them as invalid filenames.

### Error

```text
rg: *.sln: 文件名、目录名或卷标语法不正确。 (os error 123)
```

### Context

- The useful documentation and test matches were still returned.
- No files were modified by the failed path arguments.

### Suggested Fix

Search the repository root and use ripgrep `-g` filters instead of passing wildcard paths on Windows.

### Metadata

- Reproducible: yes
- Related Files: none

### Resolution

- **Resolved**: 2026-09-19T00:00:00+08:00
- **Notes**: Subsequent searches use repository roots plus `-g` filters.

---

> 来源：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep/.learnings/ERRORS.md:170`；目录键：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep::ERR-20260919-011@0a5a94bb`

---

## [ERR-20260919-012] solution-name-was-copied-without-hyphen

**Logged**: 2026-09-19T00:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: verification

### Summary
The full-build command used `YsmDep.sln`, but the repository solution is named `YSM-Dep.sln`.

### Error

```text
MSBUILD : error MSB1009: Project file does not exist.
Switch: ...\YsmDep.sln
```

### Resolution

- **Resolved**: 2026-09-19T00:00:00+08:00
- **Notes**: Subsequent full builds use the repository's actual `YSM-Dep.sln` path.

---

> 来源：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep/.learnings/ERRORS.md:146`；目录键：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep::ERR-20260919-012@b9b69a3c`

---

## [ERR-20260919-013] handoff-file-was-searched-at-repository-root

**Logged**: 2026-09-19T00:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: verification

### Summary
The verification search included `HANDOFF.md` at the repository root, while the actual file is `docs/HANDOFF.md`.

### Resolution

- **Resolved**: 2026-09-19T00:00:00+08:00
- **Notes**: Use the documented `docs/HANDOFF.md` path in later verification searches.

---

> 来源：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep/.learnings/ERRORS.md:129`；目录键：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep::ERR-20260919-013@a8256e4e`

---

## [ERR-20260924-001] runtime-math-namespace-shadowed-system-math

**Logged**: 2026-09-24T00:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: backend

### Summary
`Math.Max` in the `YsmDep.Runtime.Animation` namespace resolved against the project's `YsmDep.Runtime.Math` namespace instead of `System.Math`.

### Error

```text
CS0234: The type or namespace name 'Max' does not exist in the namespace 'YsmDep.Runtime.Math'.
```

### Resolution

- **Resolved**: 2026-09-24T00:00:00+08:00
- **Notes**: Use the fully qualified `System.Math` name in runtime namespaces.

---

> 来源：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep/.learnings/ERRORS.md:73`；目录键：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep::ERR-20260924-001@43ffcddf`

---

## [ERR-20260924-002] guessed-solution-filename

**Logged**: 2026-09-24T00:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: infra

### Summary
The first verification command guessed `YsmDep.sln`, while the repository solution is named `YSM-Dep.sln`.

### Error

```text
MSBUILD : error MSB1009: Project file does not exist.
Switch: YsmDep.sln
```

### Context

- The command was run from the correct project root.
- Windows path matching did not rescue the differently punctuated filename.

### Suggested Fix

Resolve solution/project filenames with `rg --files -g '*.sln' -g '*.csproj'` before invoking build commands in an inherited workspace.

### Metadata

- Reproducible: yes
- Related Files: `YSM-Dep.sln`
- Previous ID: ERR-20260924-001 (同文件重号)

### Resolution

- **Resolved**: 2026-09-24T00:00:00+08:00
- **Notes**: Switched verification to the discovered `YSM-Dep.sln`.

---

> 来源：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep/.learnings/ERRORS.md:1614`；目录键：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep::ERR-20260924-002@5e1d6077`

---

## [ERR-20261002-001] Unity texture alpha probe build

**Logged**: 2026-10-02T13:17:24+08:00
**Priority**: medium
**Status**: resolved
**Area**: backend

### Summary
The game's UnityEngine.CoreModule exposes `Texture2D.GetPixel` but not `GetPixel32`; a diagnostic build failed when the latter was assumed.

### Error

```text
CS1061: Texture2D does not contain a definition for GetPixel32.
```

### Context
- Building `YSM-Dep.sln` against the actual Depersonalization Unity 6000 managed assemblies.
- Added a one-time alpha upload probe for YSM textures.

### Suggested Fix
Check the game's actual Unity API before using texture read methods; use `GetPixel` and convert alpha to a byte for this probe.

### Metadata
- Reproducible: yes
- Related Files: `src/YsmDep.Unity/Runtime/YsmTextureFactory.cs`

### Resolution
- **Resolved**: 2026-10-02T13:17:24+08:00
- **Notes**: Replaced the unavailable method with `GetPixel`.

---

> 来源：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep/.learnings/ERRORS.md:96`；目录键：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep::ERR-20261002-001@ffb969fb`

---

## [ERR-20261002-002] atlas-diagnostic-tool-discovery

**Logged**: 2026-10-02T16:00:00+08:00
**Priority**: low
**Status**: resolved
**Area**: tooling

### Summary
Atlas diagnostic discovery assumed a PowerShell wildcard would be expanded by `rg` and that `python` was on PATH.

### Error

```text
rg: diagnostics/YsmDep.MonoProbe/*.csproj: The filename, directory name, or volume label syntax is incorrect.
python: The term 'python' is not recognized...
```

### Context
Both were read-only capability checks. The project already had a .NET Framework MonoProbe that could export the raw atlas with System.Drawing.

### Suggested Fix
Use `rg diagnostics/YsmDep.MonoProbe -g '*.csproj'` for Windows file search; inspect the existing diagnostic project before assuming an external image tool or Python executable is available.

### Metadata
- Reproducible: yes
- Related Files: `diagnostics/YsmDep.MonoProbe/Program.cs`
- See Also: ERR-20260911-005

### Resolution
- **Resolved**: 2026-10-02T16:00:00+08:00
- **Notes**: Re-ran directory-scoped search and extended the existing MonoProbe to export a temporary alpha-composited atlas; removed the temporary image after inspection.

---

> 来源：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep/.learnings/ERRORS.md:39`；目录键：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep::ERR-20261002-002@9a807041`

---

## [ERR-20261002-003] alpha-cutout-fixture-missing-visible-bounds

**Logged**: 2026-10-02T16:25:00+08:00
**Priority**: low
**Status**: resolved
**Area**: tests

### Summary
The first synthetic raw-geometry fixture omitted the required visible-bounds offset, so its test failed in model validation before reaching alpha cutout.

### Suggested Fix
When constructing `RawBinaryGeometry` directly, include `VisibleBoundsHeight` and `VisibleBoundsOffset`; confirm the first failing assertion exercises the intended behavior.

### Resolution
Added the bounds fields, observed the intended red test (12 expected versus 6 triangles), then implemented the compiler and passed the regression.

---

> 来源：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep/.learnings/ERRORS.md:3`；目录键：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep::ERR-20261002-003@c19d2570`

---

## [ERR-20261002-004] release-build-environment-not-restored

**Logged**: 2026-10-02T16:35:00+08:00
**Priority**: low
**Status**: resolved
**Area**: build

### Summary
The first solution build lacked `YSM_DEP_GAME_MANAGED`; the second lacked `YSM_DEP_BEPINEX_CORE`, so full plugin compilation stopped after Core/Unity.

### Suggested Fix
Resolve both installed game directories and pass both environment variables in the same build invocation.

### Resolution
Used the installed game's `Managed` and `core` directories; the Release solution built with zero warnings and zero errors.

---

> 来源：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep/.learnings/ERRORS.md:21`；目录键：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep::ERR-20261002-004@6c052b3a`

---

## [LRN-20260910-001] correction

**Logged**: 2026-09-10T20:05:00+08:00
**Priority**: high
**Status**: pending
**Area**: frontend

### Summary
YSM-Dep must not modify character creation or character selection interfaces.

### Details
The approved design initially included a YSM preview and entry point in character creation or model selection. The user clarified that the plugin is only used after entering the actual game. The in-game model manager may still provide its own isolated preview.

### Suggested Action
Keep all YSM-Dep entry points inside the active game, currently through the game settings interface. Do not patch character creation or character selection UI unless the user explicitly expands the scope later.

### Metadata

- Source: user_feedback
- Related Files: `docs/superpowers/specs/2026-09-10-ysm-dep-design.md`
- Tags: scope, ui, character-creation

---

> 来源：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep/.learnings/LEARNINGS.md:172`；目录键：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep::LRN-20260910-001@aeb8805b`

---

## [LRN-20260913-001] correction

**Logged**: 2026-09-13T00:00:00+08:00
**Priority**: high
**Status**: resolved
**Area**: tests

### Summary
A passing net8 external-model test does not establish that a net472 BepInEx plugin can decompress the same model under the game's Unity Mono assembly-binding order.

### Details
The user confirmed `Ak_Shu.ysm` still failed in game after 0.1.1 was loaded. The same file passed net8 and also passed a clean Unity Mono probe when the plugin dependencies were beside the probe. Re-running under Unity Mono without those private System.* files reproduced the game failure: Managed's older Unsafe loaded first, System.Buffers was unresolved, and ZstdSharp's finalizer emitted another unhandled exception.

### Suggested Action
For runtime dependencies that overlap game Managed assemblies, verify three states: clean dependency set, actual game binding order, and final product bootstrap. Preserve full inner exceptions in user-visible diagnostics.

### Metadata

- Source: user_feedback
- Related Files: `src/YsmDep.Game/Dependencies/YsmDependencyBootstrapper.cs`, `diagnostics/YsmDep.MonoProbe`
- Tags: unity-mono, assembly-binding, zstd, runtime-verification

### Resolution

- **Resolved**: 2026-09-13T00:00:00+08:00
- **Notes**: The final product bootstrap was invoked directly under the game's Unity Mono and loaded Ak_Shu successfully with the game's older assemblies already present.

---

> 来源：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep/.learnings/LEARNINGS.md:143`；目录键：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep::LRN-20260913-001@845b8f14`

---

## [LRN-20260913-002] correction

**Logged**: 2026-09-13T00:00:00+08:00
**Priority**: high
**Status**: resolved
**Area**: backend

### Summary
Use the bundled OpenYSM source as the format authority before inferring behavior from model filenames or archive layout.

### Details
The user reminded us that the project includes OpenYSM source. For texture handling, `YSMClientMapper.toPng` explicitly defines `imageFormat = -1` as raw RGBA and maps the other encoded formats. ZIP compatibility must likewise be traced to the matching source generation instead of assuming every ZIP requires the current `ysm.json` manifest.

### Suggested Action
Cross-reference each container and image-format branch against `YSM-Dep-references/OpenYSM-main`, preserve the observed rules in regression tests, and document any compatibility adapter for older manifestless packs.

### Metadata
- Source: user_feedback
- Related Files: `src/YsmDep.Core/Formats`, `src/YsmDep.Unity/Runtime/YsmTextureFactory.cs`
- Tags: openysm, source-of-truth, texture, zip

### Resolution

- **Resolved**: 2026-09-13T00:00:00+08:00
- **Notes**: Implemented OpenYSM's raw-RGBA texture rule, added a narrowly gated adapter for observed legacy loose packs, and verified Ak_Shu plus both real ZIPs under the game's Unity Mono.

---

> 来源：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep/.learnings/LEARNINGS.md:115`；目录键：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep::LRN-20260913-002@9d2e11dd`

---

## [LRN-20260919-001] correction

**Logged**: 2026-09-19T00:00:00+08:00
**Priority**: high
**Status**: resolved
**Area**: rendering

### Summary
Splitting a texture into opaque and translucent copies is insufficient when the translucent fallback shader expects a white vertex-color stream that a generated skinned mesh does not provide.

### Details
The user confirmed black planes remained after the alpha-layer split. The real Ak_Shu texture contains 821,437 fully transparent black pixels and 106,664 semitransparent colored pixels, so decoding and alpha classification are intact. The runtime mesh omitted vertex colors while `Sprites/Default` was the first translucent shader; sprite-compatible shaders can multiply by a missing/zero COLOR input. The cutout fallback list also included `Unlit/Texture`, which ignores alpha entirely.

### Suggested Action
Populate generated mesh colors with opaque white, set material tint properties explicitly, prefer plain transparent-unlit shaders for skinned translucent passes, and never use an alpha-ignoring shader as a cutout fallback.

### Metadata

- Source: user_feedback
- Related Files: `src/YsmDep.Unity/Runtime/YsmMeshFactory.cs`, `src/YsmDep.Unity/Runtime/YsmMaterialFactory.cs`
- Tags: unity, alpha, skinned-mesh, vertex-color, shader

### Resolution

- **Resolved**: 2026-09-19T00:00:00+08:00
- **Notes**: Implemented the vertex-color invariant for 0.1.10 and retained the real Ak_Shu alpha inventory in the Mono probe. The recommendation to prefer plain transparent-unlit was superseded by LRN-20260924-001 after actual-game UV regression evidence.

---

> 来源：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep/.learnings/LEARNINGS.md:86`；目录键：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep::LRN-20260919-001@0b9086e0`

---

## [LRN-20260919-002] correction

**Logged**: 2026-09-19T00:00:00+08:00
**Priority**: high
**Status**: resolved
**Area**: rendering

### Summary
Character facing yaw must be composed before the model-local view pitch, and the observed Head look axis must not receive an extra sign inversion.

### Details
The user observed that mouse head tracking was horizontally reversed and that pressing left/right could turn a configured downward pitch into an upward pitch. The transform hierarchy was `ViewPitch -> Facing`, which composes the fixed X rotation before the changing Y rotation; side views lose the apparent pitch and the back view reverses it. The direct Head adjustment also multiplied the computed body-to-pointer delta by `-1` despite the resolved YSM Head transform using the same yaw sign.

### Suggested Action
Use `Facing -> ViewPitch -> MotionLean -> ModelBasis`, apply the clamped body-to-pointer delta directly to Head, and keep root/body mirroring out of head-pitch math.

### Metadata

- Source: user_feedback
- Related Files: `src/YsmDep.Game/Bridge/YsmHeroSession.cs`
- Tags: minecraft-facing, transform-order, pitch, head-yaw

### Resolution

- **Resolved**: 2026-09-19T00:00:00+08:00
- **Notes**: Corrected the hierarchy and Head yaw sign for 0.1.10.

---

> 来源：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep/.learnings/LEARNINGS.md:57`；目录键：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep::LRN-20260919-002@1344a3ce`

---

## [LRN-20260924-001] correction

**Logged**: 2026-09-24T00:00:00+08:00
**Priority**: critical
**Status**: resolved
**Area**: rendering

### Summary
Fix one proven renderer invariant at a time: adding the missing white vertex COLOR did not justify replacing the translucent Shader whose atlas mapping was already correct.

### Details
0.1.9 used `Sprites/Default` first for translucent model pixels. Its UV mapping was correct, but missing mesh vertex colors made transparent planes black. 0.1.10 correctly added opaque-white vertex colors, but also changed the first Shader to `Unlit/Transparent`; the user then observed material misalignment in the actual game. The separate frame jitter came from treating render frames without a physics position update as an immediate movement stop and from deriving lean from the resulting sawtooth lateral acceleration.

### Suggested Action
Keep `Sprites/Default` as the first translucent path and supply the vertex/tint inputs it requires. Preserve movement activity briefly across physics-frame gaps and use continuous yaw velocity—not per-render position acceleration—for visual banking.

### Metadata

- Source: user_feedback
- Related Files: `src/YsmDep.Unity/Runtime/YsmMaterialFactory.cs`, `src/YsmDep.Unity/Runtime/YsmMeshFactory.cs`, `src/YsmDep.Game/Bridge/YsmHeroSession.cs`
- Tags: regression, shader, uv, vertex-color, fixed-update, jitter
- See Also: LRN-20260919-001, LRN-20260919-002

### Resolution

- **Resolved**: 2026-09-24T00:00:00+08:00
- **Notes**: 0.1.11 restores Sprite-first translucency while retaining white COLOR, and adds a tested movement activity latch.

---

> 来源：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep/.learnings/LEARNINGS.md:3`；目录键：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep::LRN-20260924-001@33885a71`

---

## [LRN-20260924-002] correction

**Logged**: 2026-09-24T00:00:00+08:00
**Priority**: high
**Status**: resolved
**Area**: animation

### Summary
Ak_Shu's long diagonal silhouette is its large dragon. The user-reported defect in that screenshot was misplaced material, not proven dragon rotation corruption.

### Details
The user corrected the visual interpretation after a preview screenshot was described as a generic exploded skeleton. Inspecting the real model showed that the selected `attacked` clip has no dragon channels. The dragon comes from the always-running pre-parallel layers: `pre_parallel5` animates the long dragon chain and `pre_parallel7` rotates its root around the character. That channel inventory did not establish the cause of the visible material corruption. A later screenshot of 夕 showed the same patchwork without the dragon.

### Suggested Action
For complex YSM screenshots, map visible components back to real bone names, then test texture UVs against actual image pixels before attributing patchwork to animation. Keep the user's stated symptom as the test target.

### Metadata

- Source: user_feedback
- Related Files: `src/YsmDep.Unity/Runtime/YsmMeshFactory.cs`, `src/YsmDep.Unity/Runtime/YsmMaterialFactory.cs`
- Tags: ysm, ak-shu, dragon, material, uv, diagnosis

### Resolution

- **Corrected**: 2026-09-25T00:00:00+08:00
- **Notes**: 0.1.12 changed animation composition but did not address the reported material problem. 0.1.13 compares UV coverage on real 夕 and Ak_Shu textures and bakes the V conversion into the mesh. Game rendering remains to be verified by the user.

---

> 来源：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep/.learnings/LEARNINGS.md:196`；目录键：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep::LRN-20260924-002@48d36056`

---

## [LRN-20261002-001] correction

**Logged**: 2026-10-02T13:17:24+08:00
**Priority**: high
**Status**: pending
**Area**: backend

### Summary
Do not label a shader or alpha-path change as a visual fix until the user's game reproducer confirms it.

### Details
The user deployed YSM-Dep 0.1.19 and confirmed internal foreground/background ordering was good, but the black transparent planes remained. The prior attribution to duplicate translucent geometry was incomplete despite passing offline tests. The installed DLL hash and BepInEx version log matched the release.
The user also deployed 0.1.21 and confirmed that pruning 551 UV footprints with entirely zero alpha did not remove the black planes; character structure remained stable. The remaining symptom cannot be solved by deleting only fully transparent faces, and material property logs alone do not prove the compiled GPU shader variant actually clips pixels.

### Suggested Action
Use a same-material offscreen GPU pixel probe to distinguish missing alpha clipping from opaque black source pixels, and keep visual verification separate from build/test success. Do not enlarge the face-pruning rule without this evidence.

### Metadata
- Source: user_feedback
- Related Files: `src/YsmDep.Unity/Runtime/YsmMaterialFactory.cs`, `src/YsmDep.Unity/Runtime/YsmTextureFactory.cs`
- Tags: rendering, alpha, runtime-verification

---

> 来源：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep/.learnings/LEARNINGS.md:33`；目录键：`misa工作区/米莎插件/YSM-人格解体/YSM-Dep::LRN-20261002-001@43d90094`

---

