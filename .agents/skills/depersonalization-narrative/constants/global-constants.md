---
module: constants.global
load_trigger: 冷启动 / 任何引用 [VAR:xxx] 的协议
meta_tag: 核心配置
---

# 全局常数

[ID:global.constants]

本文件是系统的**唯一常数表**。所有协议中出现的 `[VAR:xxx]` 引用，必须以本文件中定义的值为准。

---

## 场景规模常数

[ID:global.scene_scale]

| 常数 ID | 值 | 说明 |
|---|---|---|
| `[VAR:global.scene_count.lower_bound]` | **8** | 最少场景数（短篇模组） |
| `[VAR:global.scene_count.typical]` | **15-25** | 典型场景数（中篇模组） |
| `[VAR:global.scene_count.upper_bound]` | **40** | 最多场景数（长篇模组） |

---

## 文本量参考

[ID:global.text_volume]

| 模组规模 | 总文本量 | 典型场景数 |
|---|---|---|
| 短篇 | 1-3万字 | 8-12 |
| 中篇 | 3-8万字 | 15-25 |
| 长篇 | 8-15万字 | 25-40 |
| 超长篇 | 15万字+ | 40+ |

注：模组单场景文本量通常在 500-3000 字之间，远短于长篇小说章节。不设字数戒律。

---

## 结构常数

[ID:global.structure]

| 常数 ID | 值 | 说明 |
|---|---|---|
| `[VAR:global.structure.buffer_ratio]` | **25%** | 缓冲场景占比（探索/闲聊/整理） |
| `[VAR:global.structure.max_branches]` | **3** | 默认最大主分支数（提醒作者工作量） |
| `[VAR:global.structure.branch_warn_threshold]` | **5** | 分支数超此值时提醒作者评估工作量 |

---

## 悬念常数

[ID:global.suspense]

| 常数 ID | 值 | 说明 |
|---|---|---|
| `[VAR:global.suspense.dormant_threshold]` | **5** | 沉睡伏笔激活阈值（场景数） |

---

## 叙事常数

[ID:global.narrative]

| 常数 ID | 值 | 说明 |
|---|---|---|
| `[VAR:global.narrative.min_safe_spacing]` | **2** | 最小安全间距（场景） |
| `[VAR:global.narrative.obscurity_rate]` | **85%** | 伏笔暗埋率（比长篇宽松） |
| `[VAR:global.narrative.core_retrieval_min]` | **70%** | 核心回收率下限 |
| `[VAR:global.narrative.info_decryption_max]` | **30%** | 单场景信息揭示上限 |
| `[VAR:global.narrative.peak_safe_spacing]` | **1** | 峰值安全间距（场景） |
| `[VAR:global.narrative.main_conflict_density_min]` | **30%** | 主冲突浓度下限 |
| `[VAR:global.narrative.macro_pacing_ratio]` | **"25:25:30:20"** | 宏观节奏比例（引入/调查/高潮/结局） |

---

## 克苏鲁特定常数

[ID:global.cthulhu]

| 常数 ID | 值 | 说明 |
|---|---|---|
| `[VAR:global.cthulhu.san_check_base]` | **0-100** | SAN值范围 |
| `[VAR:global.cthulhu.typical_san_loss]` | **1d6/1d10** | 典型SAN值损失 |
| `[VAR:global.cthulhu.breaking_point]` | **0** | SAN值归零=永久疯狂 |
| `[VAR:global.cthulhu.clue_chain_min_depth]` | **3** | 线索链最浅深度（线索A→B→C→真相） |

---

## 修改约定

- 用户可基于自己的模组规模调整场景数上限
- 修改后必须执行 `「模组：体检」` 重新校验
- 重大修改必须重启会话
