# 夏安的工作区经验索引

共 285 条去重记录，分布在 17 个范围。记录是历史经验，可能随项目版本变化；当前代码、游戏 DLL 和实际运行结果优先。

## 使用

1. 激活技能时只读本索引，了解检索方式。
2. 任务涉及过往经验时，对 [CATALOG.tsv](CATALOG.tsv) 用 `rg -n` 搜索项目名、问题词或 ID；先看摘要、状态和来源。
3. 按 `ArchivePath` 和 `ArchiveLine` 读取命中记录附近的行段；需要新证据时再查当前项目。不要整载目录表或全部归档。

```powershell
rg -n '关键词' '<技能目录>/references/learnings/CATALOG.tsv'
```

## 范围

| 项目范围 | 记录数 |
|---|---:|
| `<workspace>` | 49 |
| `misa工作区/米莎插件/编辑器加加加` | 44 |
| `misa工作区/米莎插件/撤回触发器V2` | 4 |
| `misa工作区/米莎插件/多动症V2` | 4 |
| `misa工作区/米莎插件/房间全屏图` | 4 |
| `misa工作区/米莎插件/房间音乐组` | 7 |
| `misa工作区/米莎插件/酷炫代码特效vol2` | 21 |
| `misa工作区/米莎插件/内置浏览器V2` | 4 |
| `misa工作区/米莎插件/优化与美术` | 13 |
| `misa工作区/米莎插件/战斗背景` | 7 |
| `misa工作区/米莎插件/AI助手` | 5 |
| `misa工作区/米莎插件/BetterTooltip_reborn` | 24 |
| `misa工作区/米莎插件/Echo源码` | 9 |
| `misa工作区/米莎插件/YSM-人格解体/YSM-Dep` | 55 |
| `misa工作区/虚无与梦想workspace` | 8 |
| `misa工作区/应用程序和其它/人格解体助手` | 4 |
| `misa工作区/应用程序和其它/移动CODEX` | 23 |

归档由 [sync-learnings.ps1](../../scripts/sync-learnings.ps1) 从工作区 `.learnings` 生成；原始日志仍在各项目。
