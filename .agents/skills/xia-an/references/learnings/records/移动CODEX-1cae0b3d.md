# misa工作区/应用程序和其它/移动CODEX 的 Learning 归档

此文件由 `scripts/sync-learnings.ps1` 从项目原始日志生成。通过 `CATALOG.tsv` 搜索后，只读取命中条目附近的行段。

## [ERR-20260905-001] powershell-command-separator

**Logged**: 2026-09-05T18:31:00+08:00
**Priority**: low
**Status**: resolved
**Area**: config

### Summary

A diagnostic command used `&` between two `cmd.exe /c` invocations, so PowerShell created background jobs instead of running the intended commands sequentially.

### Error

```text
The output showed Job1 and Job3 in Running state instead of directory listings.
```

### Context

- Shell: PowerShell
- Operation was read-only and caused no file or application changes.

### Suggested Fix

Issue separate tool calls or use native PowerShell commands; do not join diagnostic commands with `&`.

### Metadata

- Reproducible: yes
- Related Files: none

### Resolution

- **Resolved**: 2026-09-05T18:32:00+08:00
- **Notes**: Subsequent commands use one operation per command string or native PowerShell sequencing.

---

> 来源：`misa工作区/应用程序和其它/移动CODEX/.learnings/ERRORS.md:365`；目录键：`misa工作区/应用程序和其它/移动CODEX::ERR-20260905-001@a121039f`

---

## [ERR-20260905-002] dotnet-userprofile-resolution

**Logged**: 2026-09-05T18:44:00+08:00
**Priority**: medium
**Status**: resolved
**Area**: config

### Summary

`Environment.GetFolderPath('UserProfile')` resolved to the sandbox identity instead of the interactive Windows user's profile while provisioning portable Codex authentication.

### Error

```text
本机没有找到 C:\Users\CodexSandboxOffline\.codex\auth.json。
```

### Context

- The actual current user's Codex home was under `%USERPROFILE%\.codex`.
- Binary copies completed, but authentication provisioning did not.

### Suggested Fix

For a user-launched provisioning script, use the inherited `$env:USERPROFILE` and keep the source path explicit in diagnostics.

### Metadata

- Reproducible: yes
- Related Files: scripts/Copy-Auth-From-This-PC.ps1

### Resolution

- **Resolved**: 2026-09-05T18:45:00+08:00
- **Notes**: The script now derives the source from `$env:USERPROFILE`.

---

> 来源：`misa工作区/应用程序和其它/移动CODEX/.learnings/ERRORS.md:519`；目录键：`misa工作区/应用程序和其它/移动CODEX::ERR-20260905-002@c5fe5a5d`

---

## [ERR-20260905-003] codex-strict-config-subcommands

**Logged**: 2026-09-05T18:50:00+08:00
**Priority**: low
**Status**: resolved
**Area**: config

### Summary

Codex CLI 0.153.1 rejects `--strict-config` for at least the `login` and `features` commands.

### Error

```text
Error: `--strict-config` is not supported for `codex login`
Error: `--strict-config` is not supported for `codex features`
```

### Context

- Attempted combined config/auth and config/feature validation with `--strict-config`.
- Standalone binary and portable file checks had already passed.

### Suggested Fix

Use `codex login status` for authentication validation and the real launchers for configuration smoke tests. Do not assume every subcommand accepts this global-looking flag.

### Metadata

- Reproducible: yes
- Related Files: scripts/Check-Portable.ps1
- Recurrence-Count: 2

### Resolution

- **Resolved**: 2026-09-05T18:51:00+08:00
- **Notes**: Validation was split into supported commands.

---

> 来源：`misa工作区/应用程序和其它/移动CODEX/.learnings/ERRORS.md:479`；目录键：`misa工作区/应用程序和其它/移动CODEX::ERR-20260905-003@8f5f4753`

---

## [ERR-20260905-004] windows-powershell-utf8-bom

**Logged**: 2026-09-05T18:54:00+08:00
**Priority**: high
**Status**: resolved
**Area**: config

### Summary

Windows PowerShell 5.1 parsed UTF-8-without-BOM scripts containing Chinese text as the legacy system code page, corrupting quotes and causing parser errors.

### Error

```text
Unexpected token 'Mihomo' in expression or statement.
The string is missing the terminator: '.
```

### Context

- PowerShell 7 parsed all scripts successfully.
- The real `.cmd` launcher intentionally invokes `powershell.exe` for stock Windows compatibility.

### Suggested Fix

Store Windows PowerShell scripts containing non-ASCII text as UTF-8 with BOM, then test through the actual `.cmd` launcher.

### Metadata

- Reproducible: yes
- Related Files: scripts/*.ps1

### Resolution

- **Resolved**: 2026-09-05T18:55:00+08:00
- **Notes**: All `.ps1` files were mechanically rewritten as UTF-8 with BOM.

---

> 来源：`misa工作区/应用程序和其它/移动CODEX/.learnings/ERRORS.md:440`；目录键：`misa工作区/应用程序和其它/移动CODEX::ERR-20260905-004@4a5a8e98`

---

## [ERR-20260905-005] powershell-null-character-replacement

**Logged**: 2026-09-05T19:12:00+08:00
**Priority**: low
**Status**: resolved
**Area**: config

### Summary

The `String.Replace(char, char)` overload cannot remove a NUL character by passing an empty string as the replacement.

### Error

```text
Cannot convert value "" to type "System.Char". String must be exactly one character long.
```

### Context

- Clash Verge's `sysproxy.exe query` emits UTF-16-style NUL characters in captured PowerShell output.

### Suggested Fix

Use PowerShell regex replacement: `-replace "`0", ''`.

### Metadata

- Reproducible: yes
- Related Files: none

### Resolution

- **Resolved**: 2026-09-05T19:13:00+08:00
- **Notes**: The query output was parsed successfully with regex replacement.

---

> 来源：`misa工作区/应用程序和其它/移动CODEX/.learnings/ERRORS.md:403`；目录键：`misa工作区/应用程序和其它/移动CODEX::ERR-20260905-005@a80a7841`

---

## [ERR-20260905-006] codex-exec-invalid-approval-flag

**Logged**: 2026-09-05T19:50:00+08:00
**Priority**: low
**Status**: resolved
**Area**: cli

### Summary

`codex exec` does not accept the interactive CLI's `-a` approval flag.

### Error

```text
unexpected argument '-a' found
```

### Resolution

Pass the supported configuration override `-c approval_policy=never` and keep the touch session in read-only sandbox mode.

---

> 来源：`misa工作区/应用程序和其它/移动CODEX/.learnings/ERRORS.md:342`；目录键：`misa工作区/应用程序和其它/移动CODEX::ERR-20260905-006@50992b76`

---

## [ERR-20260905-007] incomplete-codex-windows-bundle

**Logged**: 2026-09-05T19:58:00+08:00
**Priority**: high
**Status**: resolved
**Area**: dependencies

### Summary

Copying only `codex.exe` omitted Windows helper executables needed by non-interactive execution.

### Error

```text
codex-code-mode-host.exe was missing beside codex.exe.
```

### Resolution

Copied `codex-code-mode-host.exe`, `codex-command-runner.exe`, and `codex-windows-sandbox-setup.exe` beside the portable binary and added them to self-checks.

---

> 来源：`misa工作区/应用程序和其它/移动CODEX/.learnings/ERRORS.md:319`；目录键：`misa工作区/应用程序和其它/移动CODEX::ERR-20260905-007@4d9dd964`

---

## [ERR-20260905-008] codex-child-lock-after-timeout

**Logged**: 2026-09-05T20:05:00+08:00
**Priority**: medium
**Status**: resolved
**Area**: process-management

### Summary

A timed-out `codex exec` connectivity test left the child process running, which then locked the portable `codex.exe` during a component refresh.

### Error

```text
The process cannot access the file because it is being used by another process.
```

### Resolution

Stopped only the process whose executable path matched the portable binary. The touch launcher now owns and terminates its Codex child on Stop or window close.

---

> 来源：`misa工作区/应用程序和其它/移动CODEX/.learnings/ERRORS.md:296`；目录键：`misa工作区/应用程序和其它/移动CODEX::ERR-20260905-008@cb4a7e21`

---

## [ERR-20260905-009] apply-patch-context-mismatch

**Logged**: 2026-09-05T20:22:00+08:00
**Priority**: low
**Status**: resolved
**Area**: documentation

### Summary

A combined patch expected wording that was not present in `SECURITY.md`, so patch validation rejected the entire batch.

### Resolution

Read the actual file and applied smaller patches with exact context. No partial changes were made by the rejected patch.

---

> 来源：`misa工作区/应用程序和其它/移动CODEX/.learnings/ERRORS.md:279`；目录键：`misa工作区/应用程序和其它/移动CODEX::ERR-20260905-009@68b8500b`

---

## [ERR-20260905-010] powershell-member-access-whitespace

**Logged**: 2026-09-05T20:49:00+08:00
**Priority**: low
**Status**: resolved
**Area**: diagnostics

### Summary

A space between `$_` and `.FullName` caused the final file-inventory command to fail parsing.

### Error

```text
Unexpected token '.FullName.Substring' in expression or statement.
```

### Resolution

Removed the space and reran the read-only inventory successfully.

---

> 来源：`misa工作区/应用程序和其它/移动CODEX/.learnings/ERRORS.md:256`；目录键：`misa工作区/应用程序和其它/移动CODEX::ERR-20260905-010@64e6793b`

---

## [ERR-20260905-011] firefox-smoke-single-dash-options

**Logged**: 2026-09-05T21:28:00+08:00
**Priority**: low
**Status**: resolved
**Area**: tests

### Summary

The first Firefox headless smoke test used legacy single-dash option spellings. Firefox exited without error but ignored screenshot generation.

### Error

```text
Firefox 没有生成测试截图。
```

### Context

- `-headless` and `-screenshot` were used against Firefox 155.0.
- `firefox.exe --help` documents `--headless`, `--screenshot`, `--profile`, and `--new-instance`.

### Resolution

Changed the launcher and smoke test to the currently documented double-dash options and retested with a renderable internal page.

---

> 来源：`misa工作区/应用程序和其它/移动CODEX/.learnings/ERRORS.md:228`；目录键：`misa工作区/应用程序和其它/移动CODEX::ERR-20260905-011@9bd53fb5`

---

## [ERR-20260905-012] firefox-content-process-blocked-in-sandbox

**Logged**: 2026-09-05T21:34:00+08:00
**Priority**: low
**Status**: resolved
**Area**: tests

### Summary

Firefox headless mode could start in the restricted Codex shell, but the sandbox blocked its tab subprocess, so no screenshot was produced.

### Error

```text
Failed to launch tab subprocess ... GeckoChildProcessHost.cpp
```

### Resolution

Repeated the same read-only smoke test outside the restricted shell. Firefox generated the screenshot, loaded `about:policies`, showed the portable policies as active, exited cleanly, and retained a valid Mozilla signature.

---

> 来源：`misa工作区/应用程序和其它/移动CODEX/.learnings/ERRORS.md:205`；目录键：`misa工作区/应用程序和其它/移动CODEX::ERR-20260905-012@ff5d12c3`

---

## [ERR-20260905-013] powershell-foreach-direct-pipeline

**Logged**: 2026-09-05T22:02:00+08:00
**Priority**: low
**Status**: resolved
**Area**: diagnostics

### Summary

Three read-only Clash Verge diagnostics attempted to pipe a bare `foreach` statement directly into `Format-Table`/`Format-List`, which PowerShell rejected during parsing.

### Error

```text
An empty pipe element is not allowed.
```

### Resolution

Assigned the `foreach` output to a variable first, then piped that collection to the formatter.

### Metadata

- Reproducible: yes
- Related Files: none
- Recurrence-Count: 3

---

> 来源：`misa工作区/应用程序和其它/移动CODEX/.learnings/ERRORS.md:176`；目录键：`misa工作区/应用程序和其它/移动CODEX::ERR-20260905-013@bdfff7b2`

---

## [ERR-20260905-014] guessed-clash-launcher-script-name

**Logged**: 2026-09-05T22:24:00+08:00
**Priority**: low
**Status**: resolved
**Area**: diagnostics

### Summary

A read-only inspection guessed `scripts/Start-ClashVerge.ps1`; the actual file is `scripts/Start-PortableClashVerge.ps1`.

### Error

```text
Cannot find path '...\scripts\Start-ClashVerge.ps1' because it does not exist.
```

### Resolution

Read the `.cmd` wrapper first and used its exact referenced script path.

### Metadata

- Reproducible: yes
- Related Files: `Start-Clash-Verge.cmd`, `scripts/Start-PortableClashVerge.ps1`

---

> 来源：`misa工作区/应用程序和其它/移动CODEX/.learnings/ERRORS.md:148`；目录键：`misa工作区/应用程序和其它/移动CODEX::ERR-20260905-014@4d53cdc4`

---

## [ERR-20260905-015] selftest-overwrote-working-proxy-port

**Logged**: 2026-09-05T22:32:00+08:00
**Priority**: medium
**Status**: resolved
**Area**: tests

### Summary

`Check-Portable.ps1` ran the browser self-test in a restricted process context that could not inspect an external Clash Verge process, so the self-test rewrote Firefox from the verified port `7897` to the standalone fallback port `17890`.

### Error

```text
network.proxy.http_port changed from 7897 back to 17890 after Check-Portable.ps1.
```

### Resolution

When no running Clash Verge process is visible, the self-test now prefers the portable Clash Verge merged profile before the standalone Mihomo profile. Normal launch still detects the actual running Clash Verge profile and port.

### Metadata

- Reproducible: yes
- Related Files: `scripts/Start-PortableChatGPT.ps1`, `scripts/Check-Portable.ps1`

---

> 来源：`misa工作区/应用程序和其它/移动CODEX/.learnings/ERRORS.md:120`；目录键：`misa工作区/应用程序和其它/移动CODEX::ERR-20260905-015@5b15ddf7`

---

## [ERR-20260905-016] browser-profile-read-denied-by-sandbox

**Logged**: 2026-09-05T22:41:00+08:00
**Priority**: low
**Status**: resolved
**Area**: diagnostics

### Summary

A read-only inventory of host Firefox, Chrome, and Edge profile locations was denied by the workspace sandbox.

### Error

```text
Access to the path 'C:\Users\Administrator\AppData\...\User Data' is denied.
```

### Resolution

Stopped attempting to inspect or migrate host-browser secrets. The supported design uses an isolated portable Firefox session established by one interactive sign-in.

### Metadata

- Reproducible: yes
- Related Files: `private/firefox-profile/`

---

> 来源：`misa工作区/应用程序和其它/移动CODEX/.learnings/ERRORS.md:92`；目录键：`misa工作区/应用程序和其它/移动CODEX::ERR-20260905-016@fa8dd32b`

---

## [ERR-20260905-017] assumed-missing-learnings-file

**Logged**: 2026-09-05T22:45:00+08:00
**Priority**: low
**Status**: resolved
**Area**: diagnostics

### Summary

Attempted to read `.learnings/LEARNINGS.md` before confirming that the file existed.

### Error

```text
Cannot find path '...\.learnings\LEARNINGS.md' because it does not exist.
```

### Resolution

Created the missing learning log using the skill's required format.

### Metadata

- Reproducible: yes
- Related Files: `.learnings/LEARNINGS.md`

---

> 来源：`misa工作区/应用程序和其它/移动CODEX/.learnings/ERRORS.md:64`；目录键：`misa工作区/应用程序和其它/移动CODEX::ERR-20260905-017@7b103bdd`

---

## [ERR-20260906-018] volume-cmdlets-denied-in-sandbox

**Logged**: 2026-09-06T13:20:00+08:00
**Priority**: low
**Status**: resolved
**Area**: diagnostics

### Summary

`Get-Volume` and `Get-Partition` were denied while inspecting the portable drive from the restricted workspace process.

### Error

```text
Get-Volume: 拒绝访问
Get-Partition: 拒绝访问
```

### Resolution

Repeated the read-only inventory outside the restricted process with approval and obtained the NTFS filesystem and ADATA SP580 device information through CIM.

### Metadata

- Reproducible: yes
- Related Files: none

---

> 来源：`misa工作区/应用程序和其它/移动CODEX/.learnings/ERRORS.md:3`；目录键：`misa工作区/应用程序和其它/移动CODEX::ERR-20260906-018@134eef7c`

---

## [ERR-20261007-001] apply-patch-context-mismatch

**Logged**: 2026-10-07T16:31:26+08:00
**Priority**: low
**Status**: resolved
**Area**: docs

### Summary
A combined model-update patch did not match the touch UI title context and applied no changes.

### Error
```text
apply_patch verification failed: Failed to find expected lines in scripts/Start-TouchChat.ps1
```

### Context
- A multi-file patch depended on an exact UI title line that differed from the current file contents.
- The patch was atomic; target files were unchanged.

### Suggested Fix
Use narrow patches based on exact, freshly-read context and verify each file after editing.

### Metadata
- Reproducible: yes
- Related Files: scripts/Start-TouchChat.ps1, scripts/Start-PortableCodex.ps1, README.md

### Resolution
- **Resolved**: 2026-10-07T16:31:26+08:00
- **Notes**: Re-inspected source; will apply independent minimal patches and run static checks.

---

> 来源：`misa工作区/应用程序和其它/移动CODEX/.learnings/ERRORS.md:32`；目录键：`misa工作区/应用程序和其它/移动CODEX::ERR-20261007-001@4f313cc5`

---

## [FEAT-20260905-001] portable-chatgpt-browser

**Logged**: 2026-09-05T21:20:00+08:00
**Priority**: high
**Status**: resolved
**Area**: frontend

### Requested Capability

Provide a browser that belongs only to the USB package, opens ChatGPT with the user's existing account, keeps ordinary ChatGPT cloud chat synchronization, and does not place the browser profile on the public computer.

### User Context

The user works on school-provided Windows computers, including touch devices, and prioritizes account safety over forensic zero-trace guarantees.

### Complexity Estimate

medium

### Implemented Solution

Bundled a Mozilla-signed Firefox core with an isolated USB profile, portable cache/temp/download directories, Mihomo proxy integration, password-saving and telemetry restrictions, per-launch signature validation, and a signed-source update workflow.

### Known Authentication Boundary

Codex `auth.json` does not authenticate ChatGPT web. The user must sign in once inside the portable Firefox profile on a trusted computer; that browser session then travels with the profile, subject to normal session expiry and OpenAI security re-verification.

### Metadata

- Frequency: first_time
- Related Features: portable-codex, portable-mihomo, touch-chat

---

> 来源：`misa工作区/应用程序和其它/移动CODEX/.learnings/FEATURE_REQUESTS.md:33`；目录键：`misa工作区/应用程序和其它/移动CODEX::FEAT-20260905-001@3229e0bc`

---

## [FEAT-20260906-002] secure-fast-browser-mode

**Logged**: 2026-09-06T13:21:00+08:00
**Priority**: high
**Status**: pending
**Area**: config

### Requested Capability

Improve portable Firefox responsiveness when the project is run over USB without placing reusable ChatGPT credentials or personal browser data on the host computer.

### User Context

The browser is used from a 58.2 GiB TOSHIBA TransMemory USB drive formatted as exFAT on school computers. The deployed Firefox profile and runtime cache contain hundreds of small files, a poor workload for this medium. Account safety matters more than forensic zero-trace behavior, but the persistent authenticated profile must remain on the USB device.

### Complexity Estimate

medium

### Suggested Implementation

Add a safe fast mode that stages only immutable Mozilla program files in a versioned host cache, disables the disk network cache in favor of memory, reduces session/history write frequency, keeps cookies and site storage in the USB profile, and removes ephemeral host temp data on clean exit. Do not stage the whole authenticated profile outside the USB device.

### Metadata

- Frequency: first_time
- Related Features: portable-chatgpt-browser

---

> 来源：`misa工作区/应用程序和其它/移动CODEX/.learnings/FEATURE_REQUESTS.md:3`；目录键：`misa工作区/应用程序和其它/移动CODEX::FEAT-20260906-002@2d0e5ce4`

---

## [LRN-20260905-001] correction

**Logged**: 2026-09-05T22:46:00+08:00
**Priority**: high
**Status**: resolved
**Area**: config

### Summary

The portable ChatGPT browser must not imply that Codex `auth.json` automatically signs in ChatGPT web.

### Details

OpenAI documents that ChatGPT web keeps its authenticated session in the browser, while Codex CLI caches its own credentials in `auth.json` or the OS credential store. The two caches are not interchangeable. A fresh isolated Firefox profile therefore starts signed out even when the bundled Codex CLI is already authenticated.

### Suggested Action

Require one interactive ChatGPT web sign-in inside the portable Firefox profile on a trusted computer, then preserve that profile on the encrypted USB. Make the one-time sign-in requirement prominent in user-facing instructions and never claim that verification can be bypassed.

### Metadata

- Source: user_feedback
- Related Files: `README.md`, `private/firefox-profile/`, `private/codex-home/auth.json`
- Tags: authentication, firefox, codex, portability

---

> 来源：`misa工作区/应用程序和其它/移动CODEX/.learnings/LEARNINGS.md:30`；目录键：`misa工作区/应用程序和其它/移动CODEX::LRN-20260905-001@c5282e63`

---

## [LRN-20260906-002] correction

**Logged**: 2026-09-06T13:28:00+08:00
**Priority**: medium
**Status**: resolved
**Area**: diagnostics

### Summary

Do not infer that the workspace drive is the user's target USB device.

### Details

The editable source project is on `E:` (ADATA SP580), while the actual deployed portable copy is on `I:` (TOSHIBA TransMemory, USB, exFAT). Performance conclusions must be based on the deployed medium, not the workspace location.

### Suggested Action

Enumerate removable disks and match the user-provided model or volume label before profiling portable-media performance.

### Metadata

- Source: user_feedback
- Related Files: none
- Tags: storage, usb, diagnostics

---

> 来源：`misa工作区/应用程序和其它/移动CODEX/.learnings/LEARNINGS.md:3`；目录键：`misa工作区/应用程序和其它/移动CODEX::LRN-20260906-002@5b7053c8`

---

