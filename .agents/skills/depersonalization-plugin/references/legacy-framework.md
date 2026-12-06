# 人格解体 (Depersonalization) - 游戏知识文档

> **历史归档，不是当前接口真源。** 本文基于旧版本源码与逆向观察整理，已知包含过时或错误签名（例如把当前版本的 `BaseBuffOption`、`BaseBuffCheck` 写成抽象类）。优先使用 [source-map.md](source-map.md)、[type-families.md](type-families.md) 与当前源码。

---

## 目录

- [1. 技术栈概览](#1-技术栈概览)
- [2. 游戏整体架构](#2-游戏整体架构)
- [3. 源码目录结构](#3-源码目录结构)
- [4. 核心类结构](#4-核心类结构)
- [5. 数据持久化系统](#5-数据持久化系统)
- [6. 战斗系统](#6-战斗系统)
- [7. 角色与属性系统](#7-角色与属性系统)
- [8. Buff系统](#8-buff系统)
- [9. 配置表系统](#9-配置表系统)
- [10. 资源引用系统](#10-资源引用系统)
- [11. 编辑器面板规范](#11-编辑器面板规范)
- [12. 全局记录系统](#12-全局记录系统)
- [13. UI系统](#13-ui系统)
- [14. 渲染与相机](#14-渲染与相机)
- [15. 模组开发工作流](#15-模组开发工作流)
- [16. 常用工具方法速查](#16-常用工具方法速查)
- [17. 易错点与注意事项](#17-易错点与注意事项)
- [18. 物品与装备系统](#18-物品与装备系统)
- [19. 世界与场景系统](#19-世界与场景系统)
- [20. MOD功能体系（TCF）](#20-mod功能体系tcf)
- [21. 插曲系统](#21-插曲系统)
- [22. 音频与特效系统](#22-音频与特效系统)
- [23. 存档系统](#23-存档系统)
- [24. 枚举大全](#24-枚举大全)
- [25. 角色配置与创建](#25-角色配置与创建)
- [26. 战斗技能系统](#26-战斗技能系统)
- [27. 伤害与检定系统](#27-伤害与检定系统)
- [28. MODHelper 静态方法大全](#28-modhelper-静态方法大全)
- [29. Mod_TypeReflectionManager 方法大全](#29-mod_typereflectionmanager-方法大全)
- [30. 任务链系统](#30-任务链系统)
- [31. 商店/交易系统](#31-商店交易系统)
- [32. 对话系统](#32-对话系统)
- [33. 地图/导航系统](#33-地图导航系统)
- [34. 成就系统](#34-成就系统)
- [35. 教程/引导系统](#35-教程引导系统)
- [36. 本地化/国际化系统](#36-本地化国际化系统)
- [37. 关系/阵营系统](#37-关系阵营系统)
- [38. 线索/结局/CG 补充系统](#38-线索结局cg-补充系统)

---

## 1. 技术栈概览

| 项目 | 技术 |
|------|------|
| 游戏引擎 | Unity 2D |
| UI系统 | TextMeshPro + UGUI |
| 模组框架 | BepInEx |
| 编辑器序列化 | Sirenix Odin Inspector |
| 数据持久化 | ES3 (Easy Save 3) + MemoryPack |
| 反编译工具 | dnSpy / ILSpy |
| 异步框架 | UniTask |
| 插件位置 | `Arcanic/plugins/` |

---

## 2. 游戏整体架构

```
┌─────────────────────────────────────────────────────────┐
│                    游戏启动入口                           │
│              BepInEx Chainloader                        │
│                   ↓                                      │
│           插件 Awake() / Start()                         │
└────────────────────────┬────────────────────────────────┘
                         ↓
┌─────────────────────────────────────────────────────────┐
│                   世界管理层                              │
│  ┌──────────────┐  ┌──────────────┐  ┌───────────────┐ │
│  │  HallWorld   │  │  GameWorld   │  │ WorldInstance │ │
│  │  (大厅/主界面)│  │  (战斗场景)  │  │  (世界实例)   │ │
│  └──────┬───────┘  └──────┬───────┘  └───────────────┘ │
└─────────┼─────────────────┼─────────────────────────────┘
          ↓                 ↓
┌─────────────────────────────────────────────────────────┐
│                   数据/资源层                             │
│  ┌──────────────┐  ┌──────────────┐  ┌───────────────┐ │
│  │  ResManager  │  │  SaveManager │  │  ES3 持久化   │ │
│  │ (资源工厂群) │  │  (存档管理)  │  │ (文件读写)    │ │
│  └──────┬───────┘  └──────────────┘  └───────────────┘ │
└─────────┼───────────────────────────────────────────────┘
          ↓
┌─────────────────────────────────────────────────────────┐
│                   战斗逻辑层                              │
│  ┌──────────────┐  ┌──────────────┐  ┌───────────────┐ │
│  │ BattleHelper │  │  BattleRole  │  │   BuffData    │ │
│  │ (战斗核心)   │  │ (战斗角色)   │  │  (Buff效果)   │ │
│  └──────────────┘  └──────────────┘  └───────────────┘ │
│  ┌──────────────┐  ┌──────────────┐  ┌───────────────┐ │
│  │  RoleData    │  │  DamageData  │  │ BattleSkill   │ │
│  │ (角色数据)   │  │ (伤害数据)   │  │ (战斗技能)    │ │
│  └──────────────┘  └──────────────┘  └───────────────┘ │
└─────────────────────────────────────────────────────────┘
          ↓
┌─────────────────────────────────────────────────────────┐
│                   表现/渲染层                             │
│  ┌──────────────┐  ┌──────────────┐  ┌───────────────┐ │
│  │  RoleModel   │  │  HUDElement  │  │  UI面板群     │ │
│  │ (角色模型)   │  │ (战斗HUD)    │  │ (UI系统)      │ │
│  └──────────────┘  └──────────────┘  └───────────────┘ │
└─────────────────────────────────────────────────────────┘
```

### 核心数据流

```
配置表 (BaseSheetData)
  → ES3序列化保存到磁盘
  → ResManager加载
  → 运行时实例 (BuffData/RoleData/ItemData...)
  → 战斗逻辑消费
  → 存档 (SaveManager/ES3)
```

---

## 3. 源码目录结构

### 官方源码 (`Scripts/`)

```
Scripts/
├── AI/                        # AI相关（OpenAI聊天机器人）
├── CTS/                       # AVG演出系统
│   ├── AvgPresenter.cs        # AVG表现器
│   ├── AvgPresenterHelper.cs  # AVG辅助
│   └── OptionOperationPresenter.cs
├── Debug/                     # 调试面板
├── Game/                      # ★ 游戏核心
│   ├── Battle/                # 战斗系统
│   │   ├── AI/                # 战斗AI
│   │   ├── Action/            # 战斗行动/骰子
│   │   ├── Buff/              # Buff数据
│   │   ├── Card/              # 技能/法术
│   │   ├── Config/            # 战斗配置/存档
│   │   ├── FX/                # 战术特效
│   │   ├── Helper/            # ★ BattleHelper等核心辅助
│   │   ├── Math/              # 战斗数学
│   │   ├── Mgr/               # ★ 资源工厂群 (ResManager等)
│   │   ├── Role/              # 角色模型/数据
│   │   ├── UI/                # 战斗UI
│   │   └── World/             # 游戏世界 (HallWorld/GameWorld)
│   ├── Common/                # ★ 通用数据结构
│   │   ├── VariableData.cs    # 泛型数值容器（核心！）
│   │   └── DiceVariableData.cs # 骰子数值容器
│   ├── Config/                # 游戏配置
│   ├── Core/                  # 世界记录系统
│   └── FX/                    # 特效组件
├── GamePlayEvent/             # ★ 探索场景功能体系
│   ├── BaseOption.cs          # 功能基类（100+子类）
│   ├── BaseBranchCheck.cs     # 分支检查基类
│   └── ...                    # 各种Option/Check子类
├── InterludeEvent/            # ★ 插曲系统
│   ├── InterludeBaseOption.cs # 插曲功能基类（18子类）
│   └── BaseCheck.cs           # 插曲检查基类
├── BattleSkillEvent/          # ★ 战斗技能事件
│   ├── BattleSkillBaseCheck.cs
│   └── BattleSkillBaseOption.cs
├── MOD/                       # ★ MOD数据体系
│   ├── Table/                 # 配置表数据类
│   │   ├── ItemData.cs        # 物品（含WeaponConfigData/EquipConfigData）
│   │   ├── BuffTableData.cs   # Buff配置
│   │   ├── MagicData.cs       # 法术
│   │   ├── MythicalItemData.cs # 神话物品
│   │   ├── ItemProcessData.cs # 加工配方
│   │   └── BattleSkillTableData.cs # 战斗技能配置
│   ├── Dynamic/               # 运行时动态数据
│   │   ├── MOD_Dynamic_Item.cs    # 运行时物品实例
│   │   └── MOD_Dynamic_Trait.cs   # 运行时特质实例
│   ├── DamageData.cs          # 伤害数据
│   ├── Buff_*.cs              # Buff效果/检查子类（80+）
│   ├── Item_*.cs              # 物品效果子类（40+）
│   ├── Career_*.cs            # 职业效果/检查子类
│   └── BattleRandomEvent_*.cs # 战斗随机事件
├── VisualEditor/              # ★ 可视化编辑器
│   ├── Common/                # 编辑器通用UI组件
│   ├── VE_*Table.cs           # 各类配置表编辑器
│   └── UI*EditorElement.cs    # 编辑器元素
├── Workshop/                  # 创意工坊
├── Steamworks.NET/            # Steam集成
└── Mod_TypeReflectionManager.cs  # ★ 反射管理器（类型注册核心）
```

### 反编译源码 (`Assembly-CSharp/`)

包含完整的游戏DLL反编译代码，覆盖所有运行时类。

---

## 4. 核心类结构

### 4.1 基类体系

```
MOD_ES3Data                    # 所有可序列化数据的基类
├── BaseSheetData              # 配置表数据基类（Buff/Item/Magic等）
├── VariableData<T>            # 泛型数值容器
├── MapRecordValue             # 记录键值对
├── BaseResourceReference      # 资源引用基类
├── BuffData                   # Buff运行时数据
├── BaseOption                 # 探索场景功能基类（100+子类）
├── InterludeBaseOption        # 插曲功能基类（18子类，独立继承树）
├── BaseBuffOption             # Buff效果基类（80+子类）
├── ItemBaseOption             # 物品效果基类（40+子类）
├── CareerBaseOption           # 职业效果基类
├── BaseBuffCheck              # Buff检查基类（60+子类）
├── BaseBranchCheck            # 分支检查基类
├── ActionCostBaseTriggerData  # 触发器基类
├── ItemAffixData              # 物品词缀
├── DamageData                 # 伤害数据
├── LocalizationKeyData        # 本地化Key数据
└── MODNetworkSerializable     # 网络序列化基类
    ├── MOD_Dynamic_Item       # 运行时物品实例
    └── MOD_Dynamic_Trait      # 运行时特质实例

MOD_MonoBehaviour              # MonoBehaviour扩展基类
├── MOD_Entity_BaseUnit        # 基础实体单元
│   └── MOD_Entity_Role        # 角色实体
│       ├── MOD_Entity_Npc     # NPC实体
│       └── MOD_Entity_Hero    # 英雄实体
└── RoleModel                  # 角色模型组件

Singleton<T>                   # 单例模式
├── ResManager                 # 资源管理器
├── SaveManager                # 存档管理器
├── HallWorld                  # 大厅世界
└── GameWorld                  # 游戏世界

MonoSingleton<T>               # MonoBehaviour单例
├── CreatorProjectManager      # 编辑器项目管理

PrefabSingleton<T>             # 预制体单例（UI面板常用）
├── UIDetailedTipPanel         # 物品详情提示
├── UIItemUsagePanel           # 物品使用面板
├── AudioManager               # 音频管理
├── UIOptionOperationPanel     # 选项操作面板
├── UINarratorPanel            # 旁白面板
└── UIDicePanel                # 骰子面板
```

### 4.2 VariableData\<T\> — 泛型数值容器

```csharp
[MemoryPackable]
[Serializable]
public partial class VariableData<T> : MOD_ES3Data, IMOD_MemoryData
    where T : struct
{
    [MemoryPackOrder(0)] public T _finalValue;      // 最终值（Fresh计算结果）
    [MemoryPackOrder(1)] public T _baseValue;       // 基础值（用户设置）
    [MemoryPackOrder(2)] public T _recordFinalValue; // 记录值
    [MemoryPackOrder(3)] public T _fixedValue;       // 固定值（buff覆盖，最高优先级）
    [MemoryPackOrder(4)] public T _maxValue;         // 最大值
    [MemoryPackOrder(5)] public T _minValue;         // 最小值
    [MemoryPackOrder(6)] public T _maxFixedValue;    // 最大固定值
    [MemoryPackOrder(7)] public T _minFixedValue;    // 最小固定值

    // _sources / _fixSources / _maxSources / _minSources / _maxFixSources / _minFixSources
    // 均为 List<VariableSource>，记录来源

    public T Value    // 读取优先级：_fixedValue != 0 → _fixedValue，否则 _finalValue
    public T MaxValue // 读取优先级：_maxFixedValue != 0 → _maxFixedValue，否则 _maxValue
}
```

**关键行为**：
- `Value` getter 中 `_fixedValue` 绝对优先，只要非零就返回，无视 `_finalValue`
- `Fresh()` 方法：`_finalValue = _baseValue + sum(_sources)`，然后做 min/max 钳制
- `Assign(T value)`：设置 `_baseValue`，调用 `Fresh()`
- `AssignFixed(T value, source)`：添加到 `_fixSources`，设置 `_fixedValue`
- **哨兵值**：`int.MaxValue` / `int.MinValue` 用于表示 +∞ / −∞

### 4.3 BattleRole — 战斗角色

```csharp
public class BattleRole : MOD_ES3Data
{
    public RoleData Data;                        // 角色数据
    public RoleModel Model;                      // 角色模型 [ES3NonSerializable]
    public bool IsHero;                          // 是否英雄
    public bool IsAlly;                          // 是否友方
    public bool IsDeath => Data.LifeState == ELifeState.Death;
    public List<EDamageType> HitTypes;           // 回合中受到的伤害类型 [ES3NonSerializable]
    public BattleActiveBehaviorData CurrentBehaviourData; [ES3NonSerializable]
    public BattleDefenceData CurrentDefenceData;  [ES3NonSerializable]

    // 骰子
    public DiceResultData RollConDice;            // 体质骰 [ES3NonSerializable]
    public DiceResultData RollAgiDice;            // 敏捷骰 [ES3NonSerializable]
    public DiceResultData RollPowDice;            // 力量骰 [ES3NonSerializable]

    // 战斗状态
    public bool IsActionSelectionFinish;          // 行动选择完成 [ES3NonSerializable]
    public bool IsActiveEscape;                   // 主动逃跑 [ES3NonSerializable]
    public List<EBattleActionType> OffActionTypes; // 禁止行动类型 [ES3NonSerializable]
    public bool IsSummonRole;                     // 是否召唤角色 [ES3NonSerializable]
    public bool IsGrabbed;                        // 被抓取 [ES3NonSerializable]
    public GrabRoleData GrabData;                 // 抓取数据 [ES3NonSerializable]
    public int BattleActionOrder;                 // 战斗行动顺序 [ES3NonSerializable]

    // 幸运
    public bool UseLuckAtk;                       // 使用幸运攻击 [ES3NonSerializable]
    public bool IsLuckAtkEffected;                // 幸运攻击是否生效 [ES3NonSerializable]
    public bool LuckAtkNoCost;                    // 幸运攻击无消耗 [ES3NonSerializable]

    // 关键方法
    public bool IsUnableAct { get; }              // 无法行动(死亡/昏迷/梦境转化)
    public List<MOD_Dynamic_Item> AllItem { get; } // 所有物品
    public Task OnHit(BattleRole attacker, int damage, DamageData, DamageAdditionalData, ...);
    public Task SetDamage(uint damage, bool playAnim = true, ...);
    public Task RecoverSelf(int value, ...);
    public Task SetLiftState(ELifeState state, ...);
    public Task TriggerBuffs(EBuffTriggerType trigger, params object[] args);
    public bool HaveItem(int id);
    public bool HaveArmor() / int GetArmorValue();
    public bool HaveRoleTag(ERoleTag tag);
    public Task AddBattleSkill(int id, bool isMonsterSkill, string sourceKey);
    public Task AddMagicSkill(int id, string sourceKey);
    public Task SetAbnormalState(EAbnormalState state);
}
```

### 4.4 BattleNpcRole — 战斗NPC角色

```csharp
public class BattleNpcRole : BattleRole
{
    public bool IsHeroNpc;       // 是否英雄NPC
    public bool IsPartner;       // 是否伙伴
    public string RoleLibraryKey; // 角色库键

    public NpcRoleData NpcData { get; } // 将Data转为NpcRoleData
}
```

### 4.5 RoleData — 角色数据

```csharp
public class RoleData
{
    public string Name { get; }                  // 已处理本地化的名字
    public string Des { get; }                   // 角色描述
    public TextureResourceReference HeadIcon;    // 头像
    public LocalizationKeyData NameKeyData;      // 名字本地化Key

    // 属性系统
    public VariableData<int> HP;
    public VariableData<int> SAN;
    public VariableData<int> MP;
    public VariableData<int> Armor;              // 护甲
    public VariableData<int> Speed;              // 速度
    public VariableData<int> Dodge;              // 闪避
    public VariableData<int> DamageBonus;        // 伤害加成
    public DiceVariableData Luck;                // 幸运

    // 装备（实际是 List<MOD_Dynamic_Item> 按EItemType过滤的属性）
    public List<MOD_Dynamic_Item> Weapons;       // 武器列表
    public List<MOD_Dynamic_Item> Equips;        // 装备列表

    // Buff
    public List<BuffData> Buffs;

    // 生命状态
    public ELifeState LifeState;
    public EAbnormalState AbnormalState;
    public ESanState SanState;

    // 角色标签
    public List<ERoleTag> RoleTags;
    public ERoleType RoleType;
}
```

### 4.6 RoleModel — 角色模型

```csharp
public class RoleModel : MOD_MonoBehaviour
{
    // 位置锚点
    public Vector3 CenterPos => Trans_Center.position;
    public Vector3 HeadPos   => Trans_Head.position;
    public Vector3 BottomPos => Trans_Base.position;
    public Transform Trans_Head, Trans_Center, Trans_Base, Trans_Front, Trans_Back;

    // 渲染
    public SpriteRenderer SpriteRender;
    public SpriteRenderer ShadowSprite;
    public Animator Anim;
    public PlaySpriteAnimation SpriteAnim;

    // 扩展
    public Transform Scale;           // 缩放根节点
    public Transform ExtendPoint;     // 扩展挂点
    public List<GameObject> FxList;   // 特效列表

    // 关联
    public BattleRole Role;
    public MOD_Entity_Role MapModel;
}
```

---

## 5. 数据持久化系统

### 5.1 ES3 (Easy Save 3)

游戏使用 ES3 作为核心持久化方案，支持同步/异步读写。

```csharp
// 基本读写
ES3.Save<T>(key, value, filePath);
T data = ES3.Load<T>(key, filePath);

// 异步加载（带文件级锁）
ES3.LoadAsync<T>(key, filePath, callback);
```

**ES3文件写入流程**：
1. ES3Writer 写到 `path + ".tmp"`（临时文件）
2. `CommitBackup()`：
   - 存在正式文件 → 复制为 `.tmp.bak` → 删除正式 → `.tmp` 重命名为正式 → 删除 `.tmp.bak`
   - 不存在正式文件 → 直接 `.tmp` 重命名

**ES3异步加载锁粒度**：
- `ConcurrentDictionary<string, SemaphoreSlim> _loadLocks`
- key = 文件路径，不同文件独立锁，天然支持跨文件并发

### 5.2 MemoryPack

用于 `VariableData<T>` 等运行时类的二进制序列化，通过 `[MemoryPackable]` 和 `[MemoryPackOrder]` 特性标注。

### 5.3 SaveGameDataTool — VariableData 序列化

配置表中 `VariableData` 的自定义字符串编码序列化：

```csharp
// 序列化格式示例：
// "fv100bv50fx30" → _finalValue=100, _baseValue=50, _fixedValue=30
// 字段缩写：fv=_finalValue, bv=_baseValue, fx=_fixedValue, ...

// ⚠️ 仅序列化非零值！零值字段被跳过，可能导致反序列化时使用默认值
public static string GetVariableDataSaveStr(VariableData<int> variableData)
{
    // _finalValue != 0 才写入
    // _baseValue != 0 才写入
    // ...
}
```

### 5.4 配置表保存链路

```
ConfigEditorViewModel.KeyClickSaveRoom()
  → BaseSheetData.Save()
  → MODHelper.SaveTable<T>(path, data)
    → ES3.Save<T>(key, data, filePath)     ← 同步写磁盘
    → CreatorHelper.ImportAsset(...)        ← 异步
  → EditorSheetConfig.Refresh()             ← 保存完成后刷新
```

**保存路径生成**：
```csharp
CreatorHelper.ConfigPath
  → CreatorHelper.GetConfigPath(CreatorHelper.ProjectDirectory)
  → projectPath + "/" + ProjectName + "/Assets/Resources/Config"

// ProjectDirectory 来源
PlayerPrefs.GetString("RTE_ProjectDirectory", Application.persistentDataPath + "/")
```

### 5.5 场景素材自定义组件持久化（ES3）

场景素材的根组件是 `RTESceneTemplateConfig`，其中 `LightRoot` 是光照与后处理对象的根节点。需要让插件配置跟随单个场景素材保存时，可以把自定义 `MOD_MonoBehaviour` 挂到 `LightRoot`，不要放在 `DontDestroyOnLoad` 的全局对象上。

插件程序集里的类型不会天然拥有 ES3 类型描述。启动时应显式注册完整对象图：

```csharp
Type[] types =
{
    typeof(MySceneExtensionHost),
    typeof(MySceneExtensionData),
    typeof(MyEffectBase),
    typeof(List<MyEffectBase>),
    typeof(MyConcreteEffect)
};

foreach (Type type in types)
    ES3TypeMgr.GetOrCreateES3Type(type, true);
```

ES3 的 GameObject 读取器会根据保存的类型信息调用 `go.AddComponent(type)`，再用相应 ES3Type 写回字段。因此自定义组件本身、数据容器、多态基类、列表和所有具体子类都要可解析。

运行时预览对象（临时 `Volume`、`VolumeProfile`、子 GameObject 等）不能混入素材存档。推荐链路：

```text
RTESceneTemplateConfig.Save Prefix
  → 清除运行时预览对象
  → 原 Save 返回 Task
  → 用 async 包装任务替换 __result
  → await 原任务
  → 重建预览对象

MODHelper.LoadSceneTemplate(string path, bool isDefaultLoadPath = true)
  → 返回 Task<GameObject>
  → Postfix 用包装任务替换 __result
  → await 后从结果树找到自定义 Host 并重建预览
```

---

## 6. 战斗系统

### 6.1 BattleHelper — 战斗核心

```csharp
// 角色查找
BattleNpcRole GetTarNpcRole(string npcKey)     // 通过NpcKey查找敌方
BattleRole GetTarRoleInfo(string key)           // 通用Key查找
MOD_Entity_Role GetTarRoleEntity(string key)    // 获取角色实体
MOD_Entity_Npc GetTarNpcModel(string npcKey)    // 获取NPC模型
MOD_Entity_BaseUnit GetTarNode(string nodeKey)  // 获取节点
MOD_Entity_BaseUnit GetNodeOrNpc(string key)    // 节点或NPC
MOD_Entity_BaseUnit GetUnit(string key, bool byDataKey = false)
BattleNpcRole GetEnemyRole(RoleData data)

// 队伍
List<BattleRole> GetHeroTeamRoleList()                    // 当前队伍
List<BattleRole> GetAllTeamRoleList(bool containsHero)    // 所有队伍
List<BattleRole> GetHeroBackupTeamRoleList()              // 后备队
BattleRole SceneHeroData.Role                              // 主角

// 伤害计算
int CalculationDamage(DamageData, BattleRole source, BattleRole target, DamageAdditionalData)
```

**GetHeroTeamRoleList 内部逻辑**：
```
SceneHeroData.TeamPosTable (Dictionary<string,int>) 按Value排序
  → key == "hero" → SceneHeroData.Role
  → key 在 SceneHeroData.TeamMate 中 → BattleHelper.GetTarNpcRole(key)
  → 过滤 null
```

**SceneHeroData**：不是独立类，是 `BattleHelper.SceneHeroData` 静态属性，类型为 `HeroRoleData`。

### 6.2 BattleFightContent — 战斗内容管理

```csharp
public class BattleFightContent
{
    // 核心引用
    public BattleRoom Room;
    public BattlePlayerRole Hero;
    public FightCreateInfo CreateInfo;
    public BattleLogRecorder LogRecorder;

    // 队伍列表
    public List<BattleRole> AllAllies;           // 所有友方（含逃跑）
    public List<BattleRole> Allies;              // 当前友方
    public List<BattleNpcRole> AllEnemies;       // 所有敌方
    public List<BattleNpcRole> CurWaveEnemies;   // 当前波次敌方
    public List<BattleRole> EscapeAllies;        // 逃跑友方
    public List<BattleNpcRole> EscapeEnemies;    // 逃跑敌方
    public List<BattleNpcRole> TmpEnemies;       // 临时敌方
    public List<BattleRole> AllGrabbedRoles;     // 被抓取角色
    public List<BattleRemovedRole> AllRemovedRoles; // 被移除角色

    // 战斗状态
    public EFightPhase CurrentPhase;             // 当前战斗阶段
    public EFightResult CurrentResult;           // 当前战斗结果
    public int CurWave;                          // 当前波次
    public int Round;                            // 当前回合
    public bool IsFightOver;
    public bool IsRunning;
    public BattleRole CurControlRole;            // 当前控制角色
    public BattleRole CurActionRole;             // 当前行动角色
    public List<BattleRole> SequenceList;        // 行动序列列表

    // 数据表
    public Dictionary<BattleRole, int> ImmuDeathTable;           // 免死表
    public Dictionary<int, string> BattleAIStrategyKeyTable;     // AI策略键表
    public Dictionary<BattleRole, int> ActiveBehaviorRewardOrPunishDice; // 主动行为奖惩骰
    public Dictionary<BattleRole, int> DefenceBehaviorRewardOrPunishDice; // 防御行为奖惩骰
    public List<MapRecordValue> BattleRecords;                   // 战斗记录
    public List<MOD_Dynamic_Item> ThrownWeapons;                 // 投掷武器

    // 静态常量
    public static int MAX_ONE_SIDE_ROLE_COUNT = 4;  // 单侧最大角色数

    // 关键方法
    void Install(FightCreateInfo, bool isRestart, bool enableBattleEnhance);
    Task UnInstall(bool unInstallRole = false);
    void Run();
    Task CheckFightOver(bool includeRound = false, bool closeRoleIcon = true);
    Task EnterPhase(EFightPhase phase);
    Task AddRoleToCurrentWaveEnemies(BattleNpcRole, int posIndex, bool isTempRole);
    Task AddSummonRole(BattleRole target, int id, bool isFront, bool isPartner, ...);
    Task RemoveAllSummonRoles(bool playFadeAnim);
    Task SwitchRolePosition(BattleRole sourceRole, BattleRole targetRole);
    Task EscapeBattle(BattleRole role, bool isSelfActionEscape);
    Task GrabRole(BattleRole source, BattleRole grabTarget, bool ignoreRoleTag, ...);
    Task RemoveBattleRole(BattleRole, UnityAction<string> callBack);
    Task TriggerBattleEndEffect();
    Task ChangeGameDifficultyInBattle(EGameDifficulty);
    void AddBattleRecord(string key, int count, float value);
    bool HaveBattleRecord(string key);
    MapRecordValue GerBattleRecord(string key);
}
```

### 6.3 BattleActiveBehaviorData — 战斗行为数据

```csharp
public class BattleActiveBehaviorData : BattleActionData
{
    // 继承自 BattleActionData
    public BattleRole Self;                    // 行动角色 [ES3NonSerializable]
    public DiceResultData RollDice;            // 投骰结果

    // 行为配置
    public EBattleActionType ActionType;       // 行动类型 [ES3NonSerializable]
    public BattleSkillData BattleSkillData;    // 战斗技能数据 [ES3NonSerializable]
    public MagicSkillData MagicData;           // 法术数据 [ES3NonSerializable]
    public int MagicEffectCount;               // 法术效果次数(默认1)
    public ETargetSelect TargetSelectType;     // 目标选择类型

    // 目标
    public List<BattleRole> Targets;           // 目标列表 [ES3NonSerializable]
    public List<BattleRole> CurDiceCheckTargets; // 当前骰子检定目标 [ES3NonSerializable]
    public BattleRole InterceptTarget;         // 拦截目标 [ES3NonSerializable]

    // 状态
    public bool IsRunning;
    public bool ActionFinish;
    public bool NeedPursueAttack;              // 需要追击攻击
    public int PursueAttackCount;              // 追击攻击次数(默认1)
    public int ExtraAttackCount;               // 额外攻击次数
    public bool MagicNoCost;                   // 法术无消耗 [ES3NonSerializable]

    // 属性
    public bool IsAOEAction { get; }           // 是否AOE行动
    public bool IsAttackAction { get; }        // 是否攻击行动
    public bool IsRangeWeaponAttack { get; }   // 是否远程武器攻击
    public bool CanPursueAttack { get; }       // 能否追击攻击

    // 关键方法
    Task EquipSkill(BattleSkillData data);
    Task EquipMagic(MagicSkillData data);
    override Task Run();
    Task DiceCheckProcess();
    Task ActionEffectProcess(EDiceResult result, List<BattleRole> targets, ...);
    Task TriggeOptionEffect(EBattleSkillTrigger trigger, ParamTransmitionData data);
    Task ClearOnActionEnd();
}
```

### 6.4 战斗常量

```csharp
BattleFightContent.MAX_ONE_SIDE_ROLE_COUNT = 4  // 单侧最大角色数

// 波次敌人硬编码上限（非MAX_ONE_SIDE_ROLE_COUNT）：
_UpdateCustomWaveCurrentWaveEnemies: Count == 3
UpdateCurrentWaveEnemies: Count == 3
AddRoleToCurrentWaveEnemies: Count == 4
```

### 6.5 伤害计算

```csharp
// DamageData 结构
public class DamageData : MOD_ES3Data
{
    public EDamageType DamageType;             // 伤害类型
    public EAttackEffectType AttackType;       // 抵抗类型
    public List<EDamageAttr> AddAttrs;         // 附加属性
    public string Value;                       // 伤害值(字符串表达式)
    public float DB_Bonus;                     // DB伤害倍数
    public bool WithSuckBlood;                 // 附带吸血效果
    public float SuckBloodRatio;               // 吸血效果系数
    public bool UseCommonEffect;               // 使用通用表现效果
    public int CommonEffectId;                 // 通用表现id(默认1)
    public EffectShowData EffectShow;          // 表演序列
    public bool IsDirectDeath;                 // 直接死亡(无视伤害免疫)
    public bool IsNotBlock;                    // 不阻塞

    // 播放伤害
    Task Play(BattleRole self, BattleRole target, EventModifier hitCallback, ...);
    Task Play(BattleRole self, List<BattleRole> targets, EventModifier hitCallback, ...);
}

// DamageAdditionalData
public class DamageAdditionalData
{
    public EDamageSourceType SourceType;       // 伤害来源类型
    public bool IsWeaponDamage;                // 是否武器伤害
    public MOD_Dynamic_Item Weapon;            // 武器
    public bool IsDirectDamage;                // 是否直接伤害
    public bool MaxHpDamage;                   // 最大HP伤害
    public bool MaxDamage;                     // 最大伤害
    public bool IsCritical;                    // 是否致命一击
    public bool IsImmuneMax;                   // 是否免疫上限
    public bool EnableChangeDamageValue;       // 启用改变伤害值
    public List<EBattleAttackAddEffectType> AddEffectTypes; // 附加效果类型
    public DiceValueData BonusDamage;          // 奖励伤害
    public EDiceResult DiceResult;             // 骰子结果
    public int ExtraItemAddDamage;             // 额外物品增加伤害
    public int MagicId;                        // 法术ID
    public float DamageRatio;                  // 伤害倍率(默认1.0)
}
```

### 6.6 骰子与检定

```csharp
// CheckSelectOperationData — 技能选择数据
public class CheckSelectOperationData : MOD_ES3Data
{
    public List<SkillSelectData> BestChecks;      // 合适的技能
    public List<SkillSelectData> GenerallyChecks;  // 一般的技能
    public List<SkillSelectData> BadChecks;        // 不合适的技能
    public List<BaseSelectData> PassSelects;       // 必定成功的技能
    public bool IsEmptyData { get; }

    // 执行检定
    public Task Run(UnityAction<BaseSelectData, BattleRole> callback,
        MOD_Entity_Role target, ...);
}

// SkillSelectData — 技能选择数据
public class SkillSelectData : BaseSelectData
{
    public CheckData UseCheck;   // 使用的检定

    CheckDiceData GetDiceData(BattleRole role, bool isCompareDice);
    override Task GetResult(UnityAction<EDiceResult> callback, BattleRole role, ...);
    override Task GetResultByCompare(UnityAction<EDiceResult> callback, BattleRole role, ...);
}

// BaseSelectData — 基础选择数据
public class BaseSelectData : MOD_ES3Data
{
    public string _baseKey;
    public ESelectSkillState State;  // [ES3NonSerializable]
    public bool IsExploreNpcInteract; // [ES3NonSerializable]

    virtual string GetShowDesc();
    virtual string GetKey();
    virtual Task GetResult(UnityAction<EDiceResult> callback, BattleRole role, ...);
    virtual Task GetResultByCompare(UnityAction<EDiceResult> callback, BattleRole role, ...);
}
```

---

## 7. 角色与属性系统

### 7.1 角色朝向

```csharp
public enum ERoleDir { Right, Left, Fixed }

// 转向实现（MOD_Entity_Role.FreshDir）
// 朝右：Model.transform.localEulerAngles = (0, 0, 0)
// 朝左：Model.transform.localEulerAngles = (0, 180, 0)
// Fixed：不改变朝向

// 注意：绕Y轴旋转，不是flipX或localScale.x=-1
// FX挂在Model子节点下时，转身自动跟随
// 人物默认朝右，侧身面向屏幕
// X轴=前后方向，Y轴=上下方向，Z轴=屏幕深度方向
```

### 7.2 MOD_Entity_Role

```csharp
public class MOD_Entity_Role : MOD_Entity_BaseUnit
{
    public RoleModel Model;
    public AIPath PathFind;
    public RVOController RVO;
    public ERoleDir Dir;
    public EState CurrentState;
    public EMapRoleState State;
    public ETriggerAuthority TriggerAuthority;
    public Seeker Seek;
    public Transform Target;
    public MOD_Entity_BaseUnit CurrentNestElement;
    public MOD_Entity_BaseUnit CurrentTriggerElement;
    public List<MOD_Entity_BaseUnit> AreaElements;
    public bool IsAutoMove;
    public RoleMoveStateData CurrentMoveData;
    public string ModelKey;

    public void FreshDir(ERoleDir dir);
    public void LookAtTarget(Transform target);
    public void SetSeekerLayer(ESeekerType type);
}
```

### 7.3 MOD_Entity_BaseUnit — 基础实体单元

```csharp
public class MOD_Entity_BaseUnit : MOD_MonoBehaviour
{
    public string Key;
    public MOD_Data_BaseUnit Data;
    public InteractHUDElement InteractHUD;  // [ES3NonSerializable]
    public List<GameObject> FxList;

    // 属性
    public bool IsExitValidOption { get; }
    public bool IsExitSee { get; }
    public bool IsExitTrigger { get; }
    public BattleRoom Room { get; }
    public MOD_Entity_Role Role { get; }
    public MOD_Entity_Npc Npc { get; }
    public MOD_Entity_Hero Hero { get; }
    public MOD_Entity_Node Node { get; }
    public MOD_Entity_Door Door { get; }

    // 方法
    virtual Task Install(MOD_Data_BaseUnit unitData, BattleRoom room);
    T GetSaveRecord<T>() where T : BaseSaveRecordData, new();
    Task CreateHUD(bool stateChange = false, ...);
    virtual Task UnInstall();
    virtual Task Reload();
    virtual Task SetActive(bool active);
    virtual OperationViewData GetTagOptions(bool isForce = false);
    void AddFxElement(GameObject fx, FXRecordData fxRecord = null);
    void ClearFxElement();
    void RemoveFxElement(string name);
    Task ShowRemoteDialog(DialogBoxData data, RoleModel model, bool isClose = false);
    Task AutoFlyToPos(Vector3 targetPos, float speed, Func<Task> onComplete = null);
}
```

### 7.4 MOD_Entity_Npc — NPC实体

```csharp
public class MOD_Entity_Npc : MOD_Entity_Role
{
    public BattleNpcRole BattleRole;
    public Vector3 UpTarPos;
    public bool RestUpPos;
    public Vector3 NpcStartPos;
    public bool EscapePassState;
    public List<BaseRelation> Relations;
    public List<BaseTrustOption> TrustOptions;

    // 属性
    public ENpcType NpcType { get; }
    public bool IsRefuseRelation { get; }
    public RoleRelationData RelationConfig { get; }
    public NpcRoleData NpcData { get; }
    public int NormalSkillCount { get; }

    // 方法
    override Task Install(MOD_Data_BaseUnit unitData, BattleRoom room);
    BattleNpcRole CreateInitNpc(MOD_Data_Npc npcData);
    Task SetRelationState(ERelationState state, MOD_Entity_BaseUnit unit);
    void LookAtHero(bool isForce = false);
    void EnterAIState(MOD_Entity_Role.EState state);
    List<Vector3> GetCirclePatrolPath();
}
```

### 7.5 ESeekerType

```csharp
public enum ESeekerType
{
    Base,   // 地面层，graphMask=1，SpriteRender.sortingOrder=0
    Hight,  // 高层，graphMask=2，SpriteRender.sortingOrder=4
}
```

### 7.6 护甲系统

```csharp
// BattleRole 护甲方法
bool HaveArmor()       // 是否有护甲
int GetArmorValue()    // 获取护甲值

// RoleData.GetRoleExtraAttrValue(ERoleExtraAttribute type)
// ERoleTag.IgnoreArmor 标签会使护甲直接返回0
// 护甲值来源：Armor.Value + 装备护甲累加
```

---

## 8. Buff系统

> 此节的 `BaseBuffOption`、`BaseBuffCheck` 抽象类声明及必覆写方法已过时。新代码先读 [效果类型任务卡](effect-options.md)；准确生命周期以本地 `MOD/BaseBuffOption.cs`、`BuffData.cs` 和当前游戏 DLL 为准。

### 8.1 BaseBuffOption — Buff效果基类

```csharp
// 命名空间 MOD
public abstract class BaseBuffOption : MOD_ES3Data
{
    public abstract Task OnAction(BuffData buff, BattleRole target, object[] paramArgs = null);
    public abstract Task OnRemove(BuffData buff, BattleRole target);
}
```

### 8.2 BaseBuffCheck — Buff检查基类

```csharp
// 命名空间 MOD
public abstract class BaseBuffCheck : MOD_ES3Data
{
    public virtual bool IsReach(BuffData data, params object[] args); // 默认返回 false
    public List<BattleRole> GetTargets(BuffData buff, BattleRole buffTarget,
        BaseBuffOption.EBuffOptionTargetType targetType,
        BaseBuffOption.BuffTargetAdditionalData targetAddData);
}
```

**BaseBuffCheck 子类列表**（60+个）：
Buff_NotCheck, Buff_OtherBuffLayerAddCheck, Buff_StealOrTransferItemCheck, Buff_BulletOrChargeCheck, Buff_DiceGoodAtSkillCheck, Buff_DiceValueCheck, DiceResultCheck, TeammatesCountCheck, Buff_RoleBattleBehaviorCompleteCheck, Buff_RoleAttrResultCheck, BuffRecordCheck, Buff_ProcessItemCheck, Buff_CheckUseSameSkillWithLast, Buff_ItemChargingCheck, Buff_SelfCheckEscape, Buff_TraitStateCheck, Buff_TraitStateChangeCheck, Buff_BattleCanEscapeCheck, Buff_ExploreRelationSkillCheck, Buff_GetStorageItemCheck, Buff_TargetCharacterIdCheck, Buff_SelfCharacterIdCheck, Buff_HeroHaveEnterModuleMythicalItemCheck, Buff_SelfIsAllyCheck, Buff_BattleResultCheck, Buff_BuffChangeCheck, Buff_MagicGetTypeCheck, Buff_SkipMagicCostCheck, Buff_RuleModuleClueCountCheck, Buff_ConvertToGameBranchCheck, Buff_FilterCheck, Buff_CheckBattleActionOption, Buff_SelfLastActionCheck, Buff_SelfSanStateCheck, Buff_BattleTriggerKeyCheck, Buff_HaveMarkedRoleCheck, Buff_SelfLifeStateCheck, Buff_HaveRoleCheck, Buff_BattleRecordCheck, Buff_BattleRoundCheck, Buff_SelfHeroCheck, Buff_RuleModuleStageCheck, Buff_TargetRoleTypeheck, Buff_BaseWeaponIDCheck, Buff_WeaponIDCheck, Buff_WeaponTypeCheck, Buff_CurrentTargetTypeCheck, Buff_CurrentWeapon, Buff_HitTypeCheck, Buff_InSceneCheck, Buff_AICheck, Buff_DamageCheck, Buff_EnemyBuffCheck, Buff_SelfBuffTypeNumCheck, Buff_SelfBuffCheck, Buff_HaveActionCheck, Buff_ChanceCheck, Buff_EffectRoundCheck, Buff_LayerCheck, Buff_SelfValueCheck

### 8.3 自定义效果注册（Harmony补丁）

```csharp
[HarmonyPatch(typeof(Mod_TypeReflectionManager),
              nameof(Mod_TypeReflectionManager.GetAllChildTypes))]
public static class TypeReflectionPatch
{
    [HarmonyPostfix]
    public static void Postfix(Type parentType, ref List<Type> __result)
    {
        if (parentType != typeof(BaseBuffOption)) return;
        foreach (var type in Assembly.GetExecutingAssembly().GetTypes())
        {
            if (type.IsAbstract || type.IsInterface) continue;
            if (parentType.IsAssignableFrom(type) && !__result.Contains(type))
                __result.Add(type);
        }
    }
}
```

### 8.4 Buff转接通用Option

```csharp
[LabelText("转接通用option功能")]
public class Buff_ConvertToGameOption : BaseBuffOption
{
    [LabelText("模组标识")]
    [ValueDropdown("@MODHelper.Modules")]
    public string ModuleKey;

    public List<BaseOption> Opts = new List<BaseOption>();
}
```

### 8.5 BuffData 关键字段

```csharp
public class BuffData
{
    public List<MapRecordValue> BuffRecords;  // Buff记录
    // ...
}
```

### 8.6 Buff显示相关

```csharp
// Buff_ShowHUDAttValueOption — 显示头顶数值
public class Buff_ShowHUDAttValueOption : BaseBuffOption
{
    public int Value;     // 显示数字
    public bool IsHit;    // true=红字受击，false=绿字恢复
}
```

### 8.7 BuffTableData 特效字段

```csharp
public EBuffFXPlayType FxPlayType;  // 特效播放类型 (None/Stable/Effective)
public ItemFxInfoData UseFxPrefab;  // 特效
public bool PlayFxInBattle;         // 战斗中播放特效
public bool PlayFxInExplore;        // 探索中播放特效
```

---

## 9. 配置表系统

### 9.1 配置表路径结构

| 路径前缀 | 数据类型 | ID字段 |
|----------|----------|--------|
| `Resources/Config/Game/Buff` | BuffTableData | Id |
| `Resources/Config/Game/Item` | ItemData | ItemId |
| `Resources/Config/Game/Magic` | MagicData | Id |
| `Resources/Config/Game/MythicalItem` | MythicalItemData | Index |
| `Resources/Config/Game/Charator` | CharacterData | CharacterId |
| `Resources/Config/Game/ItemProcess` | ItemProcessData | Id |
| `Resources/Config/Game/BattleSkill` | BattleSkillTableData | Id |

### 9.2 BaseSheetData — 配置表基类

```csharp
public class BaseSheetData : MOD_ES3Data
{
    [Button("保存")]
    [ShowIf("EditorShowSaveBtn", true)]
    public virtual void Save();  // 异步保存

    public Task Save(string overrideFolderName);
}
```

### 9.3 ResManager — 资源管理器

```csharp
var res = Singleton<ResManager>.Instance;

// 快捷属性（推荐）
res.ItemFactory.All              // 当前已加载的物品列表
res.ItemFactory.Find(id)         // 按ID查找
res.ItemFactory.GetData(id)      // 返回 MOD_Dynamic_Item 运行时实例
res.BuffFactory.All              // Buff列表
res.CharaFactory.All             // 角色列表
res.MythicalFactory.All          // 神话物品列表
res.MagicSkillData               // List<MagicData>（直接是List，不是工厂）
res.ItemProcessResFactory.ProcessDatas  // 配方列表

// ⚠️ 易错点
// ✗ res.Data.ItemFactory.RTE       — RTE 只是编辑器模式子集
// ✓ res.ItemFactory.All            — 快捷属性返回完整列表
```

### 9.4 BaseFactory\<T\> — 数据来源层级

```csharp
public class BaseFactory<T>
{
    public List<T> BuildIn;        // 游戏本体内置数据
    public List<T> UGC;            // 创意工坊/模组数据
    public List<T> RTE;            // 编辑器运行时数据（仅编辑器模式有值）
    public List<T> CloudStorage;   // 云存储数据
    public List<T> All { get; }    // 合并后的完整列表

    public T Find(int id);  // 搜索顺序：RTE → UGC → CloudStorage → BuildIn → 磁盘
}
```

**GetAllFactoryConfig 加载顺序**：
1. BuildIn → 2. CloudStorage → 3. RTE → 4. UGC → 5. extraUGCItemFiles → 6. buildDLCItemFiles

### 9.5 配置表视图操作

```csharp
// 新建配置并打开编辑器视图
new BuffTableData().CreatorConfigView("");
new ItemData().CreatorConfigView("");
new MagicSkillData().CreatorConfigView("");
new MythicalItemData().CreatorConfigView("");
new CharacterData().CreatorConfigView("");

// 打开已有配置
buffTableData.CreatorConfigView("");
```

### 9.6 MagicData 配置表

```csharp
public class MagicData : BaseSheetData
{
    public int Id;
    public LocalizationMagicKeyData Name;              // .GetValue() 获取名称
    public LocalizationMagicKeyData MagicDesc;         // 法术简介
    public LocalizationMagicKeyData EffectDesc;        // 法术效果描述
    public TextureResourceReference SpritePathReference;
    public EMagicType Type;
    public List<MagicCostData> Costs;
    public List<BattleSkillEffectData> MagicEffectList;
    public List<int> BuffsLink;
    // ... 完整字段见源码
}
```

### 9.7 配方数据懒加载

```csharp
// 配方数据不是启动时加载的，首次打开加工面板才加载
// 插件主动触发：
try { Singleton<ResManager>.Instance.PreLoadProcessData(); } catch { }

// 读取
var recipes = Singleton<ResManager>.Instance.ItemProcessResFactory?.ProcessDatas;
```

### 9.8 编辑器项目管理器

```csharp
ProjectItem selected = MonoSingleton<CreatorProjectManager>.Instance
    .ResProject.SelectedItem;
string relativePath = selected.RelativePath(false);
bool isFolder = selected.IsFolder;
int id = Convert.ToInt32(selected.Name);
```

---

## 10. 资源引用系统

### 10.1 基类与三种引用类型

```csharp
// 基类
public class BaseResourceReference : MOD_ES3Data
{
    [LabelText("文件名")]
    [ValueDropdown("GetAllReferenceFileName")]
    public string Key;
    public List<string> GetAllReferenceFileName()
        => ResourceLibraryHelper.GetAllReferenceFileName(this.GetReferenceType());
}

// 音频
public class AudioResourceReference : BaseResourceReference
{
    public EAudioReferenceType ReferenceType; // Bgm / Sound / Voice
    [ES3NonSerializable] public AudioClip Clip;
}

// 图片
public class TextureResourceReference : BaseResourceReference
{
    public ETextureReferenceType ReferenceType;
    [ES3NonSerializable] public Sprite ResSprite;
}

// 预制体
public class PrefabResoureReference : BaseResourceReference
{
    public EPrefabReferenceType ReferenceType; // Effect / RoleModel / SpecModel
    [ES3NonSerializable] public GameObject ResGameObject;
}
```

### 10.2 枚举速查

**EAudioReferenceType**：

| 枚举值 | 说明 |
|--------|------|
| Bgm | 背景音乐 |
| Sound | 音效 |
| Voice | 配音 |

**ETextureReferenceType**（从1001起）：

| 枚举值 | ID | 说明 |
|--------|-----|------|
| HeadIcon | 1001 | 头像Icon |
| CG | 1002 | CG资源 |
| CloseUp | 1003 | 特写资源 |
| ItemIcon | 1004 | 道具Icon |
| Mythological | 1005 | 神话物品 |
| SkillIcon | 1006 | 技能Icon |
| BuffIcon | 1007 | BuffIcon |
| MagicIcon | 1008 | 法术Icon |
| ModuleCover | 1009 | 模组封面 |
| RelationSkillIcon | 1010 | 通用交互技能Icon |
| CharaSprite | 1011 | 角色立绘 |
| MeshMapNodeIcon | 1012 | 规则模组节点Icon |
| TextModScene | 1013 | 文字模组场景图 |
| ExploreSkillIcon | 1014 | 探索主动行动Icon |
| Logo | 1015 | 游戏Logo |
| OptionTipIcon | 1016 | 选项提示Icon |
| GameAchievement | 1017 | 游戏成就Icon |
| RoleModelAnim | 1018 | 人物模型动画 |
| ShopRoleTexture | 1019 | 商店人物立绘 |
| MapBg | 1020 | 地图背景 |
| SceneTexture | 1021 | 场景资源 |
| ScenePreviewImg | 1022 | 场景缩略图 |
| ExtraAndEffect | 1023 | 额外动画与特效 |

**EPrefabReferenceType**（从10001起）：

| 枚举值 | ID | 说明 |
|--------|-----|------|
| Effect | 10001 | 特效 |
| RoleModel | 10002 | 人物模型 |
| SpecModel | 10003 | 特殊模型 |

### 10.3 运行时资源加载

```csharp
// ResSprite/MagicSprite 等标记 [ES3NonSerializable] 的字段运行时为null
// 正确的运行时加载方式：使用扩展方法

// 图片
TextureResourceReference texRef = itemData.IconPathReference;
texRef.GetResLoad(sprite => { image.sprite = sprite; });

// 音频
AudioResourceReference audioRef = ...;
audioRef.GetResLoad(clip => { ... });

// 预制体
PrefabResoureReference prefabRef = ...;
prefabRef.GetResLoad(isCopy: false, go => { ... });

// 法术图标（异步回调）
MagicSkillData magic = ...;
await magic.GetIcon(sprite => { image.sprite = sprite; });
```

---

## 11. 编辑器面板规范

### 11.1 Odin Inspector 常用特性

```csharp
// 分组
[BoxGroup("组名")]          // 方框分组
[FoldoutGroup("组名")]      // 可折叠分组
[TabGroup("标签名")]        // 标签页分组

// 标签与提示
[LabelText("显示名称")]     // 字段显示名
[Tooltip("鼠标悬停提示")]
[TextArea(min, max)]        // 多行文本框

// 条件显示
[ShowIf("布尔字段名")]      // 条件显示
[HideIf("布尔字段名")]      // 条件隐藏

// 数值限制
[Range(min, max)]           // 滑动条

// 下拉
[ValueDropdown("@MODHelper.Modules")]      // 模组下拉
[ValueDropdown("@MODHelper.EditorConfigCharacterList")]  // 角色ID下拉(int)
```

### 11.2 效果类显示名规范

```csharp
[LabelText("EX:功能名")]   // EX: 前缀区分官方效果和模组新增
[Serializable]
public class Buff_EX_XXX : BaseBuffOption { ... }
```

### 11.3 编辑器列表元素

```csharp
// UI_VE_Accordion_Fold.Fresh(object, int, UnityAction<int>)
// → 折叠标题绘制入口
// → Text_Title 字段，格式："Index:{index}  {LabelText或TypeName}"

// UIDrawContainerElement.Fresh(object, int, UIDrawTypeElement)
// → 另一种列表元素绘制
// → Text_TypeName 字段，格式："{index}--{LabelText或TypeName}"

// 两者都通过 Mod_TypeReflectionManager.GetLabelText(Type) 获取显示名
```

### 11.4 复用原生多态列表编辑器

编辑器已有 `CustomListEditor`，无需自行重做“添加 / 折叠 / 删除 / 子类选择”结构：

```csharp
IEditorsMap editorsMap = IOC.Resolve<IEditorsMap>();
Type listType = typeof(List<MyEffectBase>);
GameObject prefab = editorsMap.GetPropertyEditor(listType, false);
GameObject editorObject = UnityEngine.Object.Instantiate(prefab, parent, false);

CustomListEditor listEditor = editorObject.GetComponent<CustomListEditor>();
FieldInfo field = typeof(MyData).GetField(nameof(MyData.Effects));
listEditor.Init(data, field, "扩展效果列表", true);
```

- 多态元素的候选类型来自 `Mod_TypeReflectionManager.GetAllChildTypes`；插件自定义基类也必须纳入类型注册补丁。
- `CustomListEditor.AddEleBtn` 是标题区的“添加”按钮，可在其父节点并列放置“刷新”等扩展按钮。
- 插入官方面板时优先设置 sibling index 到目标分隔节点之前；父节点有 `LayoutGroup` 就交给布局系统，没有则记录后续节点原坐标并按列表实际高度下移，销毁扩展 UI 时恢复。
- 后处理等昂贵预览不要监听每个字段变化自动重建；用手动刷新按钮，在进入页面、素材加载和保存完成时做必要同步。

---

## 12. 全局记录系统

### 12.1 RecordHelper 扩展方法

```csharp
public static class RecordHelper
{
    // ── 战斗内记录 ──
    MapRecordValue SaveRecord(this string key, ERecordType type, MOD_Entity_BaseUnit element)
    MapRecordValue LoadRecord(this string key, ERecordType type, MOD_Entity_BaseUnit element)
    void DeleteRecord(this string key, ERecordType type, MOD_Entity_BaseUnit element)

    // ── 大厅记录 ──
    MapRecordValue SaveHallRecord(this string key, ERecordType type, MOD_Entity_BaseUnit element)
    MapRecordValue LoadHallRecord(this string key, ERecordType type, MOD_Entity_BaseUnit element)
    void DeleteHallRecord(this string key, ERecordType type, MOD_Entity_BaseUnit element)

    // ── 主人公全局记录（跨存档持久）──
    MapRecordValue SaveCurRoleGameRecord(this string key)
    MapRecordValue LoadCurRoleGameRecord(this string key)
    void DeleteCurRoleGameRecord(this string key)

    // ── 特质/道具/Buff记录 ──
    MapRecordValue SaveRecord(this string key, MOD_Dynamic_Trait element)
    MapRecordValue SaveRecord(this string key, MOD_Dynamic_Item element)
    MapRecordValue SaveRecord(this string key, BuffData element)
    // ... 对应 Load/Delete
}
```

### 12.2 记录存储位置

| 方法组 | 存储位置 | 持久范围 |
|--------|----------|----------|
| `SaveRecord(ERecordType.World, null)` | `SceneHeroData.Info.EventRecords` | 当前战斗局 |
| `SaveHallRecord(ERecordType.World, null)` | `HallWorld.HallData.EventRecords` | 大厅存档 |
| `SaveCurRoleGameRecord()` | `HallWorld.HallData.RoleGameRecords` | 主人公跨局持久 |
| `SaveRecord(MOD_Dynamic_Trait)` | `MOD_Dynamic_Trait.Records` | 特质生命周期 |
| `SaveRecord(MOD_Dynamic_Item)` | `MOD_Dynamic_Item.Record.Records` | 道具生命周期 |
| `SaveRecord(BuffData)` | `BuffData.BuffRecords` | Buff生命周期 |
| `BattleFightContent.BattleRecords` | `BattleFightContent` | 当前战斗局 |

### 12.3 MapRecordValue 结构

```csharp
public class MapRecordValue : MOD_ES3Data
{
    public string Key;   // 记录标识键
    public float Value;  // 浮点数值
    public int Count;    // 整数值
}
```

### 12.4 记录变更通知

```csharp
// 写入全局记录后必须调用
if (BattleHelper.MapContent != null)
    await BattleHelper.MapContent.OnRecordChange();
```

---

## 13. UI系统

### 13.1 面板单例模式

```csharp
// PrefabSingleton<T> — UI面板通用模式
PrefabSingleton<UIDetailedTipPanel>.Instance
PrefabSingleton<UIItemUsagePanel>.Instance

// 预制体路径通过 ResourceConfig 特性标记
[ResourceConfig("UI/Prefabs/UIDetailedTipPanel/UIDetailedTipPanel", false)]
public class UIDetailedTipPanel : PrefabSingleton<UIDetailedTipPanel> { ... }
```

### 13.2 UIDetailedTipPanel — 物品提示面板

```csharp
// 物品详细提示只支持 MOD_Dynamic_Item，不支持直接传 ItemData
PrefabSingleton<UIDetailedTipPanel>.Instance.Open(
    dynamicItem,
    transform.position,           // 锚点位置
    new Vector3(-5f, 0f, 0f),    // 偏移
    ETipAlignmentType.LeftCenter,
    true,   // isCommonItemTip
    true,   // openAffixInfo
    null,   // role
    false); // isEquiped

// 关闭
PrefabSingleton<UIDetailedTipPanel>.Instance.Close();
```

**ETipAlignmentType**：Center, LeftCenter, LeftTop, LeftBottom, RightCenter, RightTop, RightBottom, TopCenter, BottomCenter

### 13.3 UIItemUsagePanel — 物品使用面板

```csharp
// 打开（物品选择模式）
Task Open(List<MOD_Dynamic_Item> items, List<ItemSelectData> selectData,
          UnityAction<int> callback, bool isSelectItem,
          bool isSkillConsume = false, bool isThrowItem = false, bool isNoCost = false);

// 打开（角色物品菜单）
Task Open(BattleRole role);

void Close();
```

### 13.4 HUDElement — 战斗HUD

```csharp
// ResourceConfig路径：UI/Prefabs/Common/HUDElement
public class HUDElement
{
    public RoleModel Model;
    public Text Text_HP;              // HP显示（格式：当前/最大）
    public Transform Trans_Armor;     // 护甲区域
    public Image Image_ArmorIcon;
    public Text Text_Armor;
    public FastPrefabPool Pool_HudNum;
    public Transform Trans_HudNum;

    // 核心方法
    void UpdateRoleInfo();            // LateUpdate每帧调用
    void ShowHudNum(int num, Transform pos, bool isHit);  // 显示跳字
    void ShowMissTip(Transform pos);  // 显示MISS
}
```

**跳字动画**：UIHudNumElement，Animator驱动（状态名"Hide"），每0.2秒播放队列中下一个

### 13.5 UIHudNumElement — 伤害跳字

```csharp
public class UIHudNumElement
{
    public Text Text_Value;
    public float Duration;
    public bool IsPlayingAnim;

    void SetElement(int num, bool isHit, object callback);
    async Task PlayShowAnim();
}
```

### 13.6 对话框系统

```csharp
// DialogBoxData 完整结构
public class DialogBoxData
{
    public bool IsNarrator;                          // 是否旁白
    public TargetData Target_Role;                   // 说话角色
    public UIDialogBoxElement.EType ShowType;        // Dialog/Expression/Remote
    public HeadIconData.EExpression Expression;      // 表情差分
    public string HeadIconStr;                       // 头像差分关键字
    public LocalizationKeyData Localization_DesKey;  // 对话文本
    public float Time;                               // 停留时间（0=点击继续）
    public LocalizationKeyData Override_Localization_Name;
    public bool IsCloseHead;
    public TextureResourceReference OverHeadReferenece;
    public bool IsCloseVoice;
    public string OverrideSpeaker;                   // @MODHelper.AllSpeakers
    public TextureResourceReference CloseupReference; // 特写
}

// TargetData 真实字段
public class TargetData
{
    public bool IsHero;
    public bool IsOnlyMainPlayer;
    public bool IsUseTriggerElement;
    public string TargetNodeKey;
    public string TargetNpcKey;
    public EShowType ShowType;  // None/Node/Npc
}
```

### 13.7 UI Canvas 层级

```
VN对话框：sortingLayerName="UI", sortingOrder=6000
游戏角色层最高：SortingLayer="Chara", sortingOrder=9999
不要超过9000以免遮挡系统UI
```

### 13.8 UIImageSwitch 组件

```csharp
// SetImage(int index) → SetSprite() + ActiveObj()
// SetSprite() 只改 _targetImage.sprite，不改 color
// 结论：直接改 Image.color 不会被覆盖，安全
```

### 13.9 UI Shader

```
全局Canvas默认Shader：UI/Default2020（自定义URP适配，无源码）
灰度效果：GrayGraphics.cs 使用 UI/Default_Gray
结论：不要自定义UI Shader，替代方案为叠加Image做边框
```

---

## 14. 渲染与相机

### 14.1 相机结构（战斗场景）

```
UICamera           mask=4128   depth=0   pos=(0, 22, 0)
Camera             mask=-1     depth=0   pos=(-2, -8, 100)  ← 主渲染相机
UIBackgroundCamera mask=65536  depth=9
Camera             mask=0      depth=10                      ← 不渲染，忽略
Main Camera        mask=6103   depth=10  pos=(0.6, -0.6, -10) ← Camera.main，非主渲染
UICamera           mask=65568  depth=75
```

**注意**：`Camera.main` 不是战斗时的主渲染相机，真正渲染场景的是名为 `Camera` 的相机（mask=-1，Z=100）

### 14.2 2D渲染排序

```
角色SpriteRenderer:
  sortingLayerName = "Chara"
  sortingOrder     = 0

LineRenderer / ParticleSystemRenderer 默认:
  sortingLayerName = "Default" ← 会被Chara层遮挡

正确设置:
  sortingLayerName = "Chara"
  sortingOrder     = 1   // 正数=角色前，负数=角色后，0=同层
```

**LineRenderer 配置**：
```csharp
lr.useWorldSpace    = false;
lr.alignment        = LineAlignment.TransformZ;  // 不要用View
lr.sortingLayerName = "Chara";
lr.sortingOrder     = -1;
```

**ParticleSystemRenderer 配置**：
```csharp
var rend = go.GetComponent<ParticleSystemRenderer>();
rend.sortingLayerName = "Chara";
rend.sortingOrder     = -1;
```

### 14.3 SortingOrder 参考值

```
地面层角色 SpriteRender.sortingOrder  = 0
高层角色   SpriteRender.sortingOrder  = 4
地面层阴影 ShadowSprite.sortingOrder  = -1
高层阴影   ShadowSprite.sortingOrder  = 2
```

### 14.4 完整Layer表

```
0=Default, 1=TransparentFX, 2=Ignore Raycast
3=[空], 4=Water, 5=UI, 6=Occlusion
7=RoleBuff, 8=Post, 9=Scene, 10=Actor
11=Hide, 12=Light, 13=Shelter
14=Occlusion_Base, 15=Occlusion_Hight
16=RoleTrigger, 17=NoBlurUI, 18=UIScene
19-31=[空]
```

**关键Layer**：
- Layer 10 = "Actor" — 角色/程序化GameObject应设置为此Layer
- SortingLayer "Chara" — 角色渲染层，自建Renderer必须设置为此层才可见

### 14.5 URP 后处理叠加

- 摄像机滤镜（Bloom、Vignette、ColorAdjustments 等）属于 URP 后处理，通过全局 `Volume` + `VolumeProfile` 配置。
- 屏幕空间 UI Image/Canvas 的颜色或纹理叠加在视觉上类似滤镜，但技术上不经过 URP 后处理管线。
- 多个 Volume 可以与官方预设同时生效；同一种 `VolumeComponent` 会按 priority、weight 和参数 override 状态混合，并不是把同一效果完整渲染第二遍。
- 列表顺序可映射为递增 priority；“覆盖”可用 weight=1，“混合”可用 `[0,1]` 权重。
- 游戏总开关是 `PlayerPrefs.GetInt("PostEffect", 1)`；插件后处理应尊重它。

---

## 15. 模组开发工作流

### 15.1 开发规则

| 规则 | 说明 |
|------|------|
| 先讨论框架，再生成代码 | 新功能先确认设计方案、参数、结构，获得同意后才开始写代码 |
| 主动询问，不要猜测 | 需要源码/类结构/字段信息时，告诉用户搜索关键词 |
| 文件组织 | 默认单文件；已有子项目、职责边界或用户明确要求时可拆分，并在缺少工程文件时补 `.csproj` |
| 不擅自补充未确认功能 | 可以提议但不要直接实现未经确认的功能 |
| 补充原则 | 翻源码时发现新知识，总结出来新增到文档 |

### 15.2 跨模组文件路径发现

```csharp
// 1. 从DLL路径截取workshop根目录
string location = Assembly.GetExecutingAssembly().Location;
// 截取到 .../workshop/content/1477070/

// 2. 解析libraryfolders.vdf覆盖多Steam库
string vdf = Path.Combine(steamappsDir, "libraryfolders.vdf");
Regex.Matches(content, "\"path\"\\s*\"([^\"]+)\"");

// 3. 遍历所有模组子文件夹
Directory.GetDirectories(workshopRoot);
```

**写入 vs 读取策略**：
- **写入**：只写本插件DLL所在模组的目录
- **读取**：遍历所有模组的对应目录，取第一个匹配

### 15.3 游戏资源相对路径

```
模组根目录/
└── Project_Depersonal/
    └── Assets/
        └── Values/       ← 全局记录JSON存储位置
        └── Resources/    ← 游戏资源（只读，游戏合并加载）
```

### 15.4 JSON读写

```csharp
// 读取（正则解析）
var pattern = new Regex(
    "\"(?<key>[^\"]+)\"\\s*:\\s*(?<val>-?[0-9]*\\.?[0-9]+|\"[^\"]*\")",
    RegexOptions.Multiline);

// float解析（跨语言安全）
float.TryParse(str, NumberStyles.Float, CultureInfo.InvariantCulture, out float val);
```

### 15.5 UniTask 与 Task 互转

```csharp
// Task → UniTask（正确）
UniTask result = task.ToUniTask();

// ⚠️ UniTask.FromTask 不存在
// ⚠️ UniTask.AsUniTask 会引入 ValueTask 依赖导致编译错误
```

### 15.6 Unity扩展字段技巧

```csharp
// Unity不支持扩展字段，用字典模拟
private static readonly Dictionary<TTarget, object> propertyStore = new();

public static object GetMyProperty(this TTarget instance)
    => propertyStore.TryGetValue(instance, out var val) ? val : null;

public static void SetMyProperty(this TTarget instance, object value)
    => propertyStore[instance] = value;
```

### 15.7 ImporterModel 注册机制

```csharp
// IOC Fallback 不会因组件销毁而消失
IOC.RegisterFallback<IImporterModel>(delegate()
{
    if (this.IsDestory) return null;
    if (this.m_importer == null)
    {
        this.m_importer = GetModelsRoot().AddComponent<ImporterModel>();
        this.ImportCallBack += this.m_importer.SetPath;
    }
    return this.m_importer;
});
```

### 15.8 RTEditor 窗口注册

```csharp
// 注意事项：
// 1. 注册前必须确保 m_window 已初始化，否则 View.Awake() 里报警告
// 2. 自定义窗口 WindowType 默认是 Scene，应在 AwakeOverride 里设为 RuntimeWindowType.Custom
// 3. isFree=true 时窗口自由浮动，isFree=false 时尝试停靠编辑器布局
// 4. 窗口 GameObject 不要 DontDestroyOnLoad，生命周期由 IWindowManager 管理
// 5. 注册只需一次，建议在 Plugin.Awake() 里用 IsWindowRegistered() 检查防重复
```

---

## 16. 常用工具方法速查

### 16.1 GameHelper

```csharp
GameHelper.Alloc<T>(path)          // Resources.Load + Instantiate
GameHelper.Recycle(transform, true) // DestroyImmediate销毁
GameHelper.LoadRes<T>(path)        // Resources.Load（不Instantiate）
```

### 16.2 特效Layer

```csharp
// 游戏特效回收时SetLayer("Default")
// 程序化特效直接使用Default Layer即可
// 角色相关应设Layer=10("Actor")
```

### 16.3 角色合成执行

```csharp
// 三个重载
Task ProcessItem(int id, ItemProcessScheme Data);
Task ProcessItem(ItemProcessScheme Data, bool isBigFailure);
Task ProcessItem(int id, ItemProcessScheme Data, List<ItemAffixData> itemAffixDatas, bool isDouble = false);

// 主要用法
await roleData.ProcessItem(targetItemId, selectedScheme);
```

### 16.4 NpcEachDialogOption

```csharp
public class NpcEachDialogOption
{
    public List<EachData> Dialogs;          // 对话行列表（不是Datas）
    public bool IsSkipDialog;
    public bool IsAutoPlay;
    public float AutoPlayInterval = 2f;
    public bool IsLoop;
    public int LoopCount;
}
```

### 16.5 HeadIconData.EExpression 枚举

```
Default, Diff_01 ~ Diff_09（共10种差分）
```

---

## 17. 易错点与注意事项

### 17.1 数据访问

| 错误写法 | 正确写法 | 原因 |
|----------|----------|------|
| `res.Data.ItemFactory.RTE` | `res.ItemFactory.All` | RTE只是编辑器子集 |
| `res.Data.MagicSkillData.RTE` | `res.MagicSkillData` | MagicSkillData直接返回List |
| `Camera.main` | 名为"Camera"的相机 | Camera.main非主渲染相机 |
| `itemData.IconPathReference.ResSprite` | `texRef.GetResLoad(cb)` | [ES3NonSerializable]运行时为null |

### 17.2 VariableData 哨兵值

- `int.MaxValue` / `int.MinValue` 作为 ∞ / −∞ 的哨兵值
- `_fixedValue` 在 Value getter 中绝对优先，残留哨兵值会遮盖 `_finalValue`
- `SaveGameDataTool.GetVariableDataSaveStr` 仅序列化非零值，零值字段会丢失

### 17.3 并发安全

- `BaseFactory<T>.LoadAllFileData`：先全部读到临时列表，读完后统一AddItem，单工厂内安全
- `GetAllFactoryConfig` 共享状态有并行风险：`MODHelper.LoadCacheErrorPaths`（static）、`tarLoadUGCFiles`（有RemoveAt）

### 17.4 其他

- `InterludeBaseOption` 与 `BaseOption` 是独立继承树，不能直接互调
- `UIDetailedTipPanel` 物品提示只支持 `MOD_Dynamic_Item`，不支持 `ItemData`
- `SaveCurRoleGameRecord` 仅在 `HallWorld` 存在时有效，战斗中调用可能返回null
- 配方数据需要 `PreLoadProcessData()` 后才有值
- `ERecordType.World` 时 element 参数传 null 是安全的
- `RoleData.Weapons` 和 `RoleData.Equips` 实际是 `List<MOD_Dynamic_Item>` 属性（按EItemType过滤），不是独立类
- `BattleHelper.SceneHeroData` 是静态属性（类型 `HeroRoleData`），不是独立类

### 17.5 编辑器分页系统（MyCustomTypeEditor）

```
编辑器分页构建链路：
  CreateElementEditors(object value)
    → GroupDatas.Clear()
    → 遍历 value.GetType().GetSerializableFields()
    → 对每个字段调用 CreateElementEditor(fieldInfo, fieldType)
      → EditorsMap.GetPropertyEditor(type)  // 获取 prefab
      → Instantiate + Init(CustomTypeFieldAccessor[])  // 绑定值
      → CreatGroupData(component, memberInfo)  // 读取 [TabGroup] 特性建分页
      → _allChildEditors.Add(component)
    → 遍历 GetSerializableProperties()（仅 [ShowInInspector]）
    → DefaultOnClickGroup(GroupDatas[0])  // 默认选中第一个分页
```

**关键发现**：

1. **`CreatGroupData` 只读取字段上的 `[TabGroup]` 特性**：遍历 `GroupDatas` 查重，不存在则新建 `RunTimeTableGroupData`，将 editor 加入 `ChildEditors`
2. **`CreateElementEditor` 只处理当前 `value` 类型的字段**：`GetSerializableFields()` 反射的是 `value.GetType()` 的字段，不会扫描外部类
3. **外部类的字段不会自动渲染**：如果配置数据类（如 `ItemTooltipExtConfig`）不是 `ItemData` 的字段，即使加了 `[TabGroup("Tooltip扩展")]`，编辑器也不会自动渲染它
4. **`CurrentValue` 是 `protected` 属性**：`PropertyEditor<object>.CurrentValue` 不可从外部直接访问，需要 `AccessTools.Property` 反射
5. **`MyCustomTypeEditor` 在全局命名空间**：不在 `Battlehub.RTEditor` 命名空间下（尽管源码文件在该目录）
6. **`TableGroupPanel` 是 `Transform` 类型**：不是 `RectTransform`，是 `protected` 字段
7. **`Panel` 是 `PropertyEditor` 基类的属性**：返回 `Transform`，是编辑器内容区域的父节点，位于 Canvas 内

### 17.6 Harmony 补丁注意事项

| 场景 | 正确做法 | 错误做法 |
|------|---------|---------|
| `async Task` 方法的 Postfix | 用包装任务替换 `ref Task __result`，包装任务 `await original` 后执行处理 | 只观察原任务而不替换 `__result` |
| 多个 `Open` 重载的方法 | `TargetMethod()` 手动遍历 + 参数类型匹配 | `[HarmonyPatch(typeof(X), "Open")]` 不带参数类型（AmbiguousMatchException） |
| `TargetMethod` 与普通注解 | `TargetMethod` 必须独占一个嵌套类，不能和 `[HarmonyPatch(typeof)]` 混用 | 同一类内既有 `TargetMethod` 又有 `[HarmonyPatch]` 注解 |
| `__args` 参数 | HarmonyX 不支持 `object[] __args`，用显式参数名匹配 | `Prefix(object[] __args)` 会报 "does not contain a valid index" |
| `protected` 成员访问 | `AccessTools.Property/Field` 反射 | 直接 `__instance.CurrentValue`（编译报错） |
| `get_Xxx` 属性补丁 | `[HarmonyPatch(typeof(X), "get_Xxx")]` | `[HarmonyPatch(typeof(X), "Xxx")]`（匹配到方法而非属性） |

`ContinueWith(ExecuteSynchronously)` 不等于“切回 Unity 主线程”，它只会尝试在完成原任务的线程上内联。涉及 Unity API 时使用 `async/await` 包装任务以保留调用时的 Unity 同步上下文。

### 17.7 UIDetailedTipPanel 字段速查

```
// 两种 tooltip 类型对应不同的背景字段
PanelType == EDetailTipType.CommonItem  → Image_ItemTip (Image)
PanelType == EDetailTipType.FixedItem   → Image_ScrollItemDetailInfoRootBG (Image, 反射获取)
                                           Trans_ScrollItemDetailInfoRoot (Transform)
                                           Trans_ScrollItemDetail (Transform)

// 通用
Image_BG          — 通用背景 Image
Rect_Content      — 内容区域 RectTransform（反射获取）
IsOpen            — 面板是否打开
PanelType         — EDetailTipType 枚举
```

### 17.8 编码与文件损坏

- PowerShell 写入含中文的 .cs 文件时，UTF-8 BOM 编码可能导致行末中文字符被截断为 `�?`
- 截断后下一行代码会被挤到注释行末，导致变量/方法声明消失（编译报"当前上下文中不存在"）
- **预防**：写文件后立即 `Read` 验证，或避免中文注释与代码同行

---

## 18. 物品与装备系统

### 18.1 ItemData — 物品配置表

```csharp
public class ItemData : BaseSheetData
{
    public const string FolderName = "Game/Item";
    public int ItemId;                              // 道具ID
    public string UniqueKey;                        // 道具标识(模组用)
    public LocalizationItemKeyData ItemName;        // 道具名称
    public LocalizationItemKeyData ItemDes;         // 道具描述
    public LocalizationItemKeyData ItemEffectDes;   // 效果描述
    public TextureResourceReference IconPathReference; // 道具icon
    public int Price;                               // 道具价格
    public int ChargingCount;                       // 道具充能(0-10)
    public List<ReplaceChargingConfigData> ReplaceChargingConfig; // 替换充能消耗配置(枪械)
    public bool AutoDestruct;                       // 充能为0时自动拆解
    public ItemDisassembleData Disassemble;         // 拆解配置
    public bool IsCantDisboard;                     // 无法卸下
    public List<string> TagList;                    // 自定义标记列表
    public List<EItemAttr> ItemAttrValue;           // 关键词列表
    public int MythicalId;                          // 关联神话投影
    public EItemType ItemType;                      // 道具类型(默认Item)
    public List<ItemAffixData> ItemStaticAffixList; // 静态道具词缀
    public List<ItemAffixData> ItemDynamicAffixList;// 动态道具词缀
    public bool IsBindCharacter;                    // 绑定角色
    public List<int> BuffsLink;                     // 关联Buff
    public List<int> Terms;                         // 关联术语
    public List<ItemInfoData> ConfigData;           // 多效果配置
    public BaseEquipmentConfigData EquipmentConfigData; // 武器&装备配置(多态)
    public ThrowItemInfoData ThrowConfigData;       // 可投掷配置
    public List<Item_CheckOption> GetItemOpts;      // 获取道具时的效果
    public List<BaseModuleEndingOption> EndingOpts; // 结算触发事件

    // 属性
    public WeaponConfigData Weapon { get; }  // ItemType==Weapon时返回
    public EquipConfigData Equip { get; }    // ItemType==Equipe时返回
    public bool CanThrow { get; }
    public bool IsMythical { get; }
}
```

### 18.2 WeaponConfigData — 武器配置（即WeaponData）

```csharp
public class WeaponConfigData : BaseEquipmentConfigData
{
    public List<EWeaponType> WeaponTypes;    // 武器类型列表
    public EExploreSkill CheckSkill;         // 武器检定技能
    public EExploreSkill UniteCheckSkill;    // 联合检定技能
    public EDiceCheckType DiceCheckType;     // 战斗投点检测类型(默认OneByOne)
    public EDiceResultCheckType ResultCheckType; // 战斗投点结果类型(默认Any)
    public bool DoubleWeapon;                // 双手武器
    public ETargetSelect TargetSelect;       // 目标选择
    public EAttackType AttackType;           // 武器攻击类型(Melee/Remote)
    public bool DifferentRondom;             // 随机时选择不同角色
    public int RandomCount;                  // 随机选择的数量
    public int AttackCount;                  // 每回合攻击次数
    public int ContinuousAttackCount;        // 单次攻击的连续次数(默认1)
    public DamageData Damage;                // 伤害效果
    public bool NeedReloadEffect;            // 需要播放装弹音效
    public int ReloadEffect;                 // 枪械装填效果(默认3)

    // 属性
    public bool IsGunWeapon { get; }   // WeaponTypes.Contains(Gun)
    public bool IsSkillWeapon { get; } // WeaponTypes.Contains(Skill)
}
```

### 18.3 BaseEquipmentConfigData — 装备通用基类

```csharp
public class BaseEquipmentConfigData : MOD_ES3Data
{
    public bool ShowConfirmEquipPopup;       // 装备时显示确认弹窗
    public LocalizationItemKeyData ConfirmEquipDesc; // 确认弹窗多语言
    public List<ItemConfigInfoData> InfoDatas; // 使用配置
    public bool EnableOverrideDesc;          // 启用覆写多语言
    public LocalizationItemKeyData OverrideDesc; // 覆写效果多语言
    public List<ChangeAttrData> Arrts;       // 属性变化(装备专用)
    public List<ChangeSkillData> Skills;     // 装备后的技能变化
    public DefenseData Def;                  // 防御效果
}
```

### 18.4 EquipConfigData — 装备配置（即EquipData）

```csharp
public class EquipConfigData : BaseEquipmentConfigData
{
    public EEquipType EquipType;  // 装备类型(Book/Cloth)
}
```

### 18.5 ItemAffixData — 物品词缀

```csharp
[MemoryPackable]
public class ItemAffixData : MOD_ES3Data
{
    [MemoryPackOrder(0)] public bool IsStatic;              // 是否为静态词缀
    [MemoryPackOrder(1)] public EItemStaticAffixType StaticAffixType;  // 静态词缀类型
    [MemoryPackOrder(2)] public EItemDynamicAffixType DynamicAffixType; // 动态词缀类型
    [MemoryPackOrder(3)] public int Level;                  // 等级(默认1)
    [MemoryPackOrder(4)] public List<EHeroAttribute> Attr;  // 属性
    [MemoryPackOrder(5)] public List<EExploreSkill> Skill;  // 技能
    [MemoryPackOrder(6)] public List<ERoleExtraAttribute> ExtraAttr; // 额外属性

    public bool IsValueChange { get; }  // 是否为数值变化类词缀
}
```

### 18.6 MOD_Dynamic_Item — 运行时物品实例

```csharp
[MemoryPackable]
public class MOD_Dynamic_Item : MODNetworkSerializable
{
    [MemoryPackOrder(0)] public int Id;                     // 物品配置ID
    [MemoryPackOrder(1)] public string SourceKey;           // 运行时唯一标识
    [MemoryPackOrder(2)] public EItemInState InState;       // 道具位置(InBag/InEquip/InHand)
    [MemoryPackOrder(3)] public DiceValueData DamageDice;   // 伤害数值
    [MemoryPackOrder(4)] public bool IsFixedDamageType;     // 是否有固定伤害类型
    [MemoryPackOrder(5)] public EDamageType FixedDamageType;// 伤害类型变化
    [MemoryPackOrder(6)] public bool IsLockedOnNpc;         // 是否绑定
    [MemoryPackOrder(7)] public long GetTimeStamp;          // 获取时间戳
    [MemoryPackOrder(8)] public int LastMagicId;            // 上次法术ID
    [MemoryPackOrder(9)] public string TargetRoleKey;       // 所属角色Key
    [MemoryPackOrder(10)] public VariableData<int> ExtraContinuousAttackCount; // 额外连续攻击次数
    [MemoryPackOrder(11)] public bool CanUse;               // 是否可使用
    [MemoryPackOrder(12)] public bool ToRemove;             // 是否待移除
    [MemoryPackOrder(13)] public int Charge;                // 充能
    [MemoryPackOrder(15)] public ItemRecordData Record;     // 道具记录
    [MemoryPackOrder(16)] public List<ItemAffixData> ItemDynamicAffixList; // 动态词缀列表

    // 属性
    public MOD.ItemData Config { get; }      // 配置(懒加载)
    public bool IsEmptyItem { get; }         // Id==0 或 Config==null
    public int Armor { get; }                // 护甲值(含词缀加减)
    public bool IsRangeWeapon { get; }       // 远程武器
    public bool IsGunWeapon { get; }         // 枪械
    public EEquipType EquipType { get; }     // 装备类型
    public string Name { get; }              // 物品名称
    public bool IsUseBullet { get; }         // 远程且无充能=使用子弹
    public bool IsNeedBoth { get; }          // 双手武器
    public EItemType ItemType { get; }       // 物品类型
    public bool HaveCanEatConfig { get; }    // 有可食用效果
    public bool HaveCanUseConfig { get; }    // 有可使用效果
    public bool HaveCanThrowConfig { get; }  // 有可投掷效果
    public bool IsCloth { get; }             // 衣物
    public bool IsBook { get; }              // 书籍
    public bool IsStoryItem { get; }         // 剧情道具
    public bool IsMythItem { get; }          // 神话物品
    public BattleRole SourceRole { get; }    // 所属战斗角色

    // 关键方法
    Task EquipItem(BattleRole role, bool showConfirmEquipPopup);
    Task UnEquipItem(BattleRole role, bool isClear);
    Task EquipWeapon(BattleRole role, int index, bool showConfirmEquipPopup);
    Task UnEquipWeapon(BattleRole role, bool isClear);
    Task RemoveItem(BattleRole role);
    Task ConsumeItem(BattleRole role, int chargeConsumed);
    bool HaveAttr(EItemAttr attr);
    Task AddItemAffix(BattleRole role, EItemDynamicAffixType type, int level);
    Task RemoveItemAffix(BattleRole role, EItemDynamicAffixType type);
    Task ChangeItemAffixLevel(BattleRole role, EItemDynamicAffixType type, int level);
    bool CheckCanUseInBattle();
    bool CheckCanThrowInBattle();
    Task DisassembleOrDestroy(BattleRole role);
    Task<string> GetFullDescribe(bool showAffixDes);
}
```

### 18.7 MOD_Dynamic_Trait — 运行时特质实例

```csharp
[MemoryPackable]
public class MOD_Dynamic_Trait : MODNetworkSerializable
{
    [MemoryPackOrder(0)] public int Id;                     // 特质配置ID
    [MemoryPackOrder(1)] public string SourceKey;           // 运行时唯一标识
    [MemoryPackOrder(2)] public string TargetRoleKey;       // 所属角色Key
    [MemoryPackOrder(3)] public ETraitState FutureState;    // 未来状态
    [MemoryPackOrder(4)] public ETraitState CurrentState;   // 当前状态(Wake/Sleepy)
    [MemoryPackOrder(5)] public int RepeatCount;            // 重复获得次数
    [MemoryPackOrder(6)] public bool IsInitGet;             // 是否为初始获得的特质
    [MemoryPackOrder(7)] public List<MapRecordValue> Records; // 记录列表
    [MemoryPackOrder(8)] public List<ConceptTraitTriggerRecord> ConceptTriggerRecords;
    [MemoryPackOrder(9)] public List<CrazyTraitTriggerRecord> CrazyTriggerRecords;

    // 属性
    public RoleData Role { get; }            // 所属角色数据
    public TraitData Config { get; }         // 特质配置(懒加载)
    public bool IsGoodTrait { get; }         // 是否为好特质
    public bool IsCrazyTrait { get; }        // 是否为疯狂特质
    public string Name { get; }              // 名称(含重复次数)

    // 关键方法
    Task Install(string roleKey, TraitData config, bool isSleep);
    Task AwakeTrait(bool showCrazyTraitHint, bool triggerBuffEffect, bool checkAchievement);
    Task SleepTrait(RoleData role);
    Task TriggerTrait(EGameEvent_GamePlay eventId, params object[] param);
    Task TriggerTrait(EGameEvent_Role eventId, params object[] param);
    Task TriggerTrait(EGameEvent_Time eventId, params object[] param);
    Task OnRemoveTrait(bool isUninstallRole);
    Task TriggerConceptTraitEffect(EConceptTraitTrigger trigger, int exploreSkillId, int battleSkillId, ...);
    Task TriggerCrazyTraitEffect(ECrazyTraitTrigger trigger, params object[] param);
}
```

### 18.8 MythicalItemData — 神话物品配置

```csharp
public class MythicalItemData : BaseSheetData
{
    public const string FolderName = "Game/MythicalItem";
    public TextureResourceReference IconReference;        // 图标(ReferenceType=Mythological)
    public TextureResourceReference ProjectionIconReference; // 投影图标
    public int Index;                                     // 配置索引
    public int ItemId;                                    // 关联物品Id
    public LocalizationMythicalItemKeyData Localization_Name;  // 名称
    public LocalizationMythicalItemKeyData Localization_Des;   // 关联物品介绍
    public LocalizationMythicalItemKeyData Localization_Effct; // 效果说明
    public MythicalItemEvenData TriggerEven;              // 触发列表
    public bool DefaultUnLock;                            // 默认解锁
    public bool IsMod;                                    // 是否为模组(运行时)
}
```

### 18.9 ItemProcessData — 加工配方

```csharp
public class ItemProcessData : BaseSheetData
{
    public int Id;                               // 合成成功道具Id
    public int BigSuccessId;                     // 大成功道具Id
    public int FailureId;                        // 失败道具Id
    public int BigFailureId;                     // 大失败道具Id
    public List<ItemAffixData> ItemAffixDatas;   // 大成功前缀list
    public LocalizationItemKeyData ProcessDes;   // 合成描述
    public List<string> ModList;                 // 可开启模组list
    public bool IsShow;                          // 是否显示
    public EItemResultType ProcessType;          // 加工结果类型
    public List<ItemProcessScheme> ItemProcessSchemes; // 加工方案列表
    public int BindingMagic;                     // 绑定法术(-1=无)
    public string BindingClueKey;                // 绑定非规则模组线索
    public int BindingItem;                      // 绑定道具(-1=无)
}

// ItemProcessScheme — 加工方案
public class ItemProcessScheme : MOD_ES3Data
{
    public bool CanMakeDirectly;                 // 是否直接不过任何技能成功
    public CheckSelectOperationData CheckSelectOperationData; // 加工使用的技能
    public List<ItemProcessAttrCostData> ExtraAttrCosts; // 二级属性消耗
    public List<ItemProcessItemCostData> ItemCosta; // 道具消耗
    public int OriginCount;                      // 零件消耗
    public EItemProcessType EItemProcessType;    // 加工过程类型(NewItem/Repair)
    public bool CanRemedy;                       // 是否可以重来
}
```

### 18.10 MagicCostData — 法术消耗

```csharp
[MemoryPackable]
public class MagicCostData : MOD_ES3Data
{
    public ERoleDataChangeType DataType;    // 数据类型(Attr/Extra/Skill/Item)
    public EHeroAttribute Attribute;        // 基础属性(DataType==Attr时)
    public ERoleExtraAttribute ExtraAttr;   // 二级属性(DataType==Extra时)
    public EExploreSkill Skill;             // 技能(DataType==Skill时)
    public BattleItemFilter.SelfItemFilterData ItemFilter; // 道具筛选(DataType==Item时)
    public string Count;                    // 消耗数量(字符串格式，支持骰子表达式)
    public EMagicCostType CostType;         // 消耗类型(Once/PerRound)
}
```

---

## 19. 世界与场景系统

### 19.1 HallWorld — 大厅世界

```csharp
public class HallWorld : Singleton<HallWorld>
{
    public bool IsInModule;
    public HallWorldInstance HallInstance;
    public bool IsUninstalling;
    public GameHallData HallData;                    // 大厅数据
    public List<ModulePackageData> ModulePackDatas;
    public List<EnterModuleTeammateData> EnterModuleTeammateDatas;
    public bool IsEnter;
    public bool IsStart;

    // 属性
    public string CurrentModuleKey { get; set; }     // 从HallData.HallModule取值
    public RoleSaveData CurrentRole { get; set; }    // 从HallData.RoleSave/EditorSave取值
    public List<StoryModuleData> AllModules { get; }
    public List<RoleLibraryData> ALLRole { get; }

    // 关键方法
    Task EnterGame();
    Task Install(bool clearRoom = false);
    Task UnInstall();
    Task Init(bool startGame = false);
    void EnterModule(bool isPrefab = false, string moduleKey = "", string bornRoom = "", bool resetPoint = false);
    Task FinishModule(EndingExperienceData data, StoryModuleData module, EModuleClearMode clearType);
    void BackToHall();
    void SaveHall();
    Task Save();
    void RestartGame(bool isDeleteSave = true);
    bool ChangeSpacePoint(int value);
    int GetSpacePoint();
    void AddMythicalItems(List<int> list, string moduleKey, bool addPoint = false);
    void AddLibraryRole(int id);
    Task AddLibraryPartner(PartnerData data);
    RoleLibraryData GetLibRole();
    StoryModuleData GetCurrentModule();
    StoryModuleData GetModule(string key);
    List<MOD_Dynamic_Item> GetItems(RoleData libRoleData);
    void SetModuleKey(string key, bool isReset = false);
    void FreshModule();
}
```

### 19.2 GameWorld — 游戏世界

```csharp
public class GameWorld : Singleton<GameWorld>
{
    public BattleFightContent FightContent;          // 战斗内容
    public EFightResult FightResult;
    public bool IsAnyAllyEscape;
    public bool IsAllEnemyEscape;
    public HeroRoleData HeroData;                    // 主角数据
    public List<NpcRoleData> AlliesData;
    public List<NpcRoleData> EnemiesData;
    public List<List<NpcRoleData>> CustomWaveEnemiesData;
    public bool IsRestartBattle;
    public bool IsExitBattle;
    public WorldInstance GameInstance;
    public CommonSignal Sign;
    public bool IsUninstalling;

    // 关键方法
    Task Install(GameWorldCreateInfo createInfo);
    Task UnInstall(bool unInstallRole = false);
    Task EnterBattle(string sceneKey, List<BattleRole> allies, List<BattleNpcRole> enemeys,
        BattleOverCheckData overCheck, bool canEscape = false, ...);
    Task ExitBattle(bool unInstallRole = false, bool isRestarGameExit = false);
    Task RestartBattle(bool fullState = false);
    void ReStartGame();
}
```

### 19.3 GameHallData — 大厅数据（即HallData）

```csharp
public class GameHallData : MOD_ES3Data
{
    public bool IsInModule;
    public int SpacePoint;                           // 空间点数
    public RoleSaveData RoleSave;                    // 角色存档
    public RoleSaveData EditorSave;                  // 编辑器存档
    public MythicalData HallMythicalData;             // 神话物品数据
    public List<MapRecordValue> EventRecords;         // 大厅事件记录
    public HallModuleData HallModule;                 // 模组数据
    public HallLibraryData HallLibrary;               // 角色库数据
    public HallPartnerData PartnerData;               // 伙伴数据
    public TutorialRecordData TutorialRecord;         // 教程记录
    public List<RuleModuleClueRecord> RuleModuleClueDatas; // 规则模组线索
    public List<RoleGameRecordData> RoleGameRecords;  // 主人公全局记录
    public List<CustomizationCharacterTemplateData> CustomizationCharacterTemplates;
    public bool GameDifficultySelected;
    public EGameDifficulty GameDifficulty;
    public GameRecordData RecordData;
}
```

### 19.4 WorldInstance — 世界实例

```csharp
public class WorldInstance : GameWorldInstance
{
    public GameWorldCreateInfo CreateInfo;

    // 属性
    public ModuleRecordData Data { get; }  // 来自CreateInfo.RecordData

    // 继承自 GameWorldInstance
    public WorldRecord World;
    public MapContent Content;
    public CommonSignal Sign;
    public bool IsInitOver;
    public bool IsUninstalling;
    public EPlotState PlotState { get; }

    // 关键方法
    override Task Install<T>(GameWorldCreateInfo createInfo);
    Task AddPlotKey(string key);
    Task RemovePlotKey(string key);
    Task CreateCharacer(BattlePlayerRole battlePlayerRole, string defaultModel);
    Task ClearMap(bool uninstallRole);
    Task SetStage(MOD_Pack_Stage stageData, ModuleRecordData Data, string bornRoom = "", int activeBranch = 0);
    Task SetRuleModuleStage(string stageKey, ModuleRecordData Data, bool isModuleStart = false);
    Task AddGameTime(float changeValue);
    Task TriggerOpts(List<IOptionFunction> opts, MOD_Entity_BaseUnit element);
}
```

### 19.5 场景与模组生命周期识别

持久化视觉层或全局运行时对象需要区分两类边界：

```csharp
// Unity 场景切换（房间、战斗等都会触发）
SceneManager.activeSceneChanged += OnActiveSceneChanged;

// 当前模组键：战斗/世界记录优先，大厅状态作回退
string moduleKey = BattleHelper.Record?.ModuleKey;
if (string.IsNullOrEmpty(moduleKey)
 && Singleton<HallWorld>.HasInstance
 && Singleton<HallWorld>.Instance.IsInModule)
{
    moduleKey = Singleton<HallWorld>.Instance.CurrentModuleKey;
}
```

创建全局效果时记录 `SceneManager.GetActiveScene().handle` 和当前 `ModuleKey`。场景 handle 改变时清理“离开场景销毁”的对象；当前模组键与记录值不同时清理“离开模组销毁”的对象。同一逻辑组被再次设置时，应以最新生命周期策略覆盖旧策略。

---

## 20. MOD功能体系（TCF）

### 20.1 BaseOption — 探索场景功能基类

```csharp
// 命名空间 GamePlayEvent
public class BaseOption : MOD_ES3Data, IOptionFunction
{
    [HideInInspector] public string _baseKey;

    public string BaseKey { get; }  // 调用 GetKey()

    virtual Task Run(MOD_Entity_BaseUnit element);       // 执行功能
    virtual Task Enter(MOD_Entity_BaseUnit element, bool isBlock = true); // 进入功能
    virtual string GetKey();                              // 获取键值
    virtual bool CheckEnter(MOD_Entity_BaseUnit element); // 检查能否进入，默认true
    void FreshBaseKey();                                  // 刷新键值为新HashCode
}
```

**BaseOption 直接子类**（100个，GamePlayEvent命名空间）：

SwitchDeathRoomOption, ShowSystemColorTips, SetWeatherOption, CheckSwitchOption, CheckOption, ListOption, RestRoleState, HeroCamouflageOption, AreaRoleSetStateOption, UseNpcConfigEnterFightOption, HeroLookToNodeOption, SetTimeScale, AwakeElmentOption, LookToTargetOption, LookToHeroOption, ChangeRoomPath, RoleSetRoleNearbyPos, LoadRestartGameOption, UnitFlyTargetPos, RoleMoveRoleNearby, TeleportRolePosOption, SetRoleLayerOption, SetRoleMoveStateOption, RoleAttackAnimtorOption, BackToHomeOption, PlayAlpha, PlayAnimtorOption, PlayAnimOption, FreshTransferMapOption, EditorMapPower, SaveMapRecord, RolePerformaceDataOption, RoleRelationDataOption, OpenMapView, RoleActionNegativeOption, SwitchRoomPlotIndexOption, SetRoleRelationStateOption, SwitchRoomIndexOption, BackCurrentActiveRoomOption, LeaveCurrentActiveRoomOption, EnterRoomOption, SetRoleNpcTypeOption, LeavePersonRoom, RoleUseTransPosOption, MedicineOption, EnterFightOption, RoleMoveByWayOption, EnterPersonRoom, OpenPlayerLeavingMessage, SetRoomActiveOption, RoleMoveToRoomOption, StealItemOption, SleightOfHandOption, SkillCompareOption, ActiveHeroModelOption, PlayShaderFxOption, PlayDeathFxOption, DeletFXOption, SetDoorStateOption, ShowFXToNodeOption, PlayUnitNodeAnimatorOption, ScreenForwardSwitchOption, ChangeItemChargeOption, RoleGiveItemOption, SetVolumeEffectOption, OpenDevListPanel, SetUnitNodeSpriteOption, OpenModPanel, ShowFXSreenOption, OpenInterludePanelOption, AddAllItemOption, ShowStoryTimePanelOption, PartnerOption, DeleteItemOption, LibraryOption, ActiveUnitNodeOption, UnBlockOptions, ChooseTutorialOption, ActiveNpcAndFadeOption, ClearAvgShowContent, RuleModuleIntegrationOption, SetCameraBlendTimeOption, ModuleSelectOption, BackCameraToHeroOption, AddEquipToRoleOption, FreshRuleModuleMeshMapOption, RoleWeaponConfiscateOption, CameraFollowToNpcOption, AddItemOption, TransferRoleItemOption, CameraFollowToNodeOption, SwitchRoleModelOption, AddMagicOption, NumLoopOption, CameraShakeOption, StorageOption, ChangeRuleModuleRoomEnterRecord, BackRoomCameraSizeOption, CameraSizeOption, ScenarioConfigOption

### 20.2 其他功能基类（独立继承树）

| 基类 | 命名空间 | Run方法签名 | 子类数 |
|------|---------|------------|--------|
| ItemBaseOption | MOD | `Run(MOD_Dynamic_Item, BattleRole source, BattleRole target, MOD_Dynamic_Item sourceItem)` | ~40 |
| BaseBuffOption | MOD | `OnAction(BuffData, BattleRole, object[])` | ~80 |
| CareerBaseOption | MOD | `Run(BattleRole target, params object[] args)` | 7 |
| DamageAttrInteractionBaseOption | MOD | `Run(BattleRole source, BattleRole target)` | 2 |
| BattleRandomEventBaseOption | MOD | `Run(BattleRole role)` | 8 |
| BattleSkillBaseOption | BattleSkillEvent | `Run(BattleActiveBehaviorData, ParamTransmitionData)` | - |
| InterludeBaseOption | InterludeEvent | `Run(InterludeControl, HeroRoleData)` | 18 |

**ItemBaseOption 子类**（~40个）：
Item_DiceCheckOption, TriggerRoleConceptTraitEffect, Item_WrenchEffectOption, Item_BurningGemstoneThrowEffet, Item_BurningGemstoneEffet, Item_WakeOrSleepCrazyTraitOption, WakeCrazyTraitOption, Item_AIReselectTargetOption, Item_BattleRecordOption, Item_ChangeBuffLayerOption, Item_CheckOption, Item_AddAttrMaxValueOption, Item_UnEquipItemOption, Item_ConvertToGameOption, Item_ClearBattleActionOption, Item_PlayEffectShowOption, Item_GrowUpCheck, Item_PursueAttack, Item_Bringback, Item_AddItemExtraDamage, Item_EnableExtraStrick, Item_RandomEnemyBuff, Item_ChangeExploreDiceResult, Item_ChangeBattleDiceResult, Item_ChangeAttackCount, Item_ChangeLifeState, Item_ChangeNoConsumeLuckCount, Item_ChangeAttackRewardDiceCountOption, Item_ChangeFixedDamageTypeOption, Item_DamageOption, Item_ChargingOption, Item_DestoryItemOption, Item_RandomAddMagicOption, Item_AddMagicOption, Item_AddItemOption, Item_CoverBattleSkillOption, Item_HideBattleSkillOption, Item_ImmuneDamageOption, Item_ImmuneBuffOption, Item_AddTraitOption, Item_RemoveBuffOption, Item_AddBuffOption, Item_ExtraAttrOption, Item_RemoveRecordOption, Item_SaveRecordOption, Item_RoleAttrOption, Item_ToGameFuntionOption

### 20.3 ActionCostBaseTriggerData — 触发器基类

```csharp
public class ActionCostBaseTriggerData : MOD_ES3Data
{
    [TabGroup("基础配置")] public EActionCostTriggerType TriggerType;
    [TabGroup("基础配置")] public int TriggerActionCost;
    [TabGroup("基础配置")] public bool CanClear;
    [TabGroup("基础配置")] public int TriggerLimitCount = 1;
    [TabGroup("基础配置")] public LocalizationKeyData TriggerLoc;
    public List<BaseBranchCheck> Checks = new();
    public List<BaseOption> Opts = new();           // 触发效果列表
    public string _baseKey;

    string BaseKey { get; }
    bool IsReach(MOD_Entity_BaseUnit element);       // Checks全满足则true
    virtual Task TriggerOptions(MOD_Entity_BaseUnit element); // 触发所有Opts
}
```

子类：`RuleModuleStageTriggerData`

### 20.4 BaseBranchCheck — 分支检查基类

```csharp
public class BaseBranchCheck : MOD_ES3Data, IBranchCheck
{
    [HideInInspector] public string _key;
    public string Key { get; }
    string GetKey();
    virtual bool IsReach(MOD_Entity_BaseUnit element); // 默认返回true
}
```

### 20.5 检查体系总览

| 检查基类 | 命名空间 | IsReach签名 | 子类数 |
|---------|---------|------------|--------|
| BaseBranchCheck | 全局 | `IsReach(MOD_Entity_BaseUnit)` | - |
| BaseBuffCheck | MOD | `IsReach(BuffData, params object[])` | 60+ |
| InterludeEvent.BaseCheck | InterludeEvent | `IsReach(InterludeControl, HeroRoleData)` | 5 |
| CareerBaseCheck | MOD | `IsReach(RoleData, RoleLibraryData, params object[])` | 13 |
| BattleSkillBaseCheck | BattleSkillEvent | `IsReach(BattleRole)` | 14+ |
| BattleRandomEventBaseCheck | MOD | `IsReach(BattleRole)` | 1 |

---

## 21. 插曲系统

### 21.1 InterludeBaseOption — 插曲功能基类

```csharp
// 命名空间 InterludeEvent
// ⚠️ 与 BaseOption 是独立继承树，不能直接互调
public class InterludeBaseOption : MOD_ES3Data
{
    [HideInInspector] public string _baseKey;
    public string BaseKey { get; }

    virtual string GetKey();
    virtual Task Run(InterludeControl interludeCtrl, HeroRoleData roleData = null);
    Task Enter(InterludeControl interludeCtrl, HeroRoleData roleData = null);
}
```

**InterludeBaseOption 子类**（18个）：
ChangeSanToMinPowAndSanMax, ChangeRoleInterludeTime, AddRoleRandomTrait, SetInterludeTxtBg, PlayAudioOption, BackInterludeStartBgm, SwitchBgmOption, InterludeCompleteOption, SanCheckOption, DiceCheckOption, CheckOption, JumpToTarChooseOption, SaveRecordOption, ShowCenterDialogOption, ChangeSpeOption, ChangeRoleItemOption, ChangeSpacePointOption, ChangeRoleValueOption

### 21.2 InterludeEvent.BaseCheck — 插曲检查基类

```csharp
public class BaseCheck : MOD_ES3Data, IInterludeBranchCheck
{
    virtual bool IsReach(InterludeControl ctrl, HeroRoleData roleData = null); // 默认返回false
}
```

子类：InterludeRoleProfessionCheck, InterludeLifeStateCheck, SpacePointCheck, AttrCheck, RecordCheck

---

## 22. 音频与特效系统

### 22.1 AudioManager

```csharp
// 访问方式
PrefabSingleton<AudioManager>.Instance

// BGM 淡入淡出切换
void SetBgmFadeInOut(AudioClipData audio, float fadeTime);

// 当前播放的BGM引用
AudioClipData CurrentBgm;  // 属性
```

### 22.2 AudioTrigger — 房间背景音乐触发器

```csharp
[LabelText("背景音乐触发器")]
public class AudioTrigger : MOD_ES3Data
{
    [LabelText("默认背景音乐")]
    public AudioClipData DefaultAudio = new AudioClipData
    {
        AudioReference = new AudioResourceReference { ReferenceType = EAudioReferenceType.Bgm }
    };

    [LabelText("条件触发重载")]
    public List<RoomAudioTriggerData> AudioTriggers;

    void PlayBgm();
    // → 遍历AudioTriggers，找到第一个Checks全通过的
    // → AudioManager.SetBgmFadeInOut(Audio, 1f)
    // → 无匹配时使用DefaultAudio
}
```

### 22.3 特效系统

```csharp
// ItemFxInfoData — 特效配置数据
public class ItemFxInfoData
{
    public bool UseFrameEffect;        // 是否使用帧动画特效
    public string EffectName;          // 帧动画特效名
    public PrefabResoureReference FxRes; // 资源引用特效
    public string FxPath;              // 旧版路径特效(已过时)
}

// RoleModel 特效方法
role.Model.RemoveFrameFx(string effectName);  // 帧动画特效移除
role.Model.RemoveFx(string key);              // 资源引用特效移除

// MOD_Entity_BaseUnit 特效方法
void AddFxElement(GameObject fx, FXRecordData fxRecord = null);
void ClearFxElement();
void RemoveFxElement(string name);

// EBuffFXPlayType — Buff特效播放类型
// None, Stable("持续播放"), Effective
```

---

## 23. 存档系统

### 23.1 SaveManager

```csharp
// 访问方式
Singleton<SaveManager>.Instance

// 方法列表
void Save(SaveData saveData);           // 执行单个存档槽的保存
void SaveHallData();                    // 保存大厅数据
void SaveHallWorld();                   // 保存大厅世界(含World/Record)
void DeleteRoleSaveData();              // 删除当前角色存档
bool CheackMoudleSave(string moduleKey);// 检查指定模组是否有存档
bool CheackHaveMoudleSaveData(bool includeAuto); // 是否有任意模组存档
bool CheckHaveExitSaveData();           // 是否有退出存档
void LoadNearistSave();                 // 加载最近的存档
```

### 23.2 SaveData — 单个存档槽

```csharp
public class SaveData
{
    public string Key;          // "Invisible"/"Auto"/数字
    public bool IsEmpty;        // 是否为空(默认true)
    public bool IsAuto;         // 是否为自动存档
    public string Name;         // 存档名
    public string Note;         // 备注
    public DateTime SaveTime;   // 存档时间
    public string FolderPath;   // 存档文件夹路径
    [ES3NonSerializable] public Texture2D _screenshot;
}
```

### 23.3 PlayerSaveRecord — 角色的所有存档槽

```csharp
public class PlayerSaveRecord
{
    public SaveData InvisibleData;   // 退出存档(始终存在)
    public SaveData AutoData;        // 自动存档(始终存在)
    public List<SaveData> Saves;     // 手动存档列表(Key递增)
}
```

### 23.4 RoleSaveData — 角色存档引用

```csharp
public class RoleSaveData
{
    public string SaveKey;              // → RoleLibraryData.Key
    public PlayerSaveRecord SaveRecord; // 该角色的所有存档
}
```

---

## 24. 枚举大全

### 24.1 角色与属性

**EHeroAttribute** — 主属性：
None, STR("力量"), DEX("敏捷"), INT("智力"), POW("意志"), CON("体质")

**ERoleExtraAttribute** — 额外属性（从101起）：
None, CurrentHp=101("当前血量"), CurrentSan("当前精神值"), CurrentMp("当前魔法值"), AddDamage("徒手伤害"), Gold=106("金钱"), Bullet("子弹"), Luck("幸运"), Armor=112("护甲值"), HpRover("每回合耐久回复"), MpRover("每回合魔法回复"), Parts=117("零件"), Dodge("闪避"), Speed("速度"), MoonLightStone("月光石")

**ERoleType** — 角色类型：
Human("人类"), Monster("怪物"), MythicalCreature("神话生物"), GreatOldOnes("旧日支配者"), Investigator("调查员"), Partner("伙伴")

**ERoleTag** — 角色标签：
None, CanCommunicate("可对话"), CannotSelect("不可选定为目标"), BeCharmed("被魅惑"), CannotUseLuck("不可燃运"), MagicImmu("法术免疫"), CannotSelectSp("不可被旧日支配者和神话生物选为目标"), IgnoreArmor("护甲失效"), CanBeGrabbed("可被抓取"), GiftBox("礼物盒角色"), IgnoreCannotSelectLimit("忽略不可选定目标限制")

**ELifeState** — 生命状态：
None, Healthy("健康"), SevereWound("重伤"), Death("倒下")

**EAbnormalState** — 异常状态（[Flags]）：
None=0, Coma=1("昏迷")

**ESanState** — 精神状态：
None("正常"), Full("充沛"), Weak("衰弱"), Collapse("衰竭")

**ERoleHideState** — 隐藏状态（[Flags]）：
None=0, Normal=1("通常"), Stealth=2("潜行"), Disguise=4("乔装"), MobileStealth=8("移动时隐匿")

**EExploreSkill** — 探索技能（从101起非连续）：
None, Combat=101("斗殴"), LongRange=102("远程攻击"), Motion=201("运动"), Stealth=203("隐匿"), Listen=301("感知"), Scout=302("侦察"), Persuade=403("交涉"), Psychology=405("心理学"), Erudite=501("博学"), Occultism=502("神秘学"), SleightOfHand=601("能工巧匠"), Medicine=603("医疗")

### 24.2 战斗相关

**EBattleActionType** — 战斗行动类型：
None, Attack("攻击"), Skill("技艺"), Magic("法术"), Throw("投掷"), Escape("逃跑")

**EFightPhase** — 战斗阶段：
None, LookStage("观察阶段"), PreprepareStage("准备阶段"), ActionStage("行动阶段"), ResultStage("结算阶段")

**EFightResult** — 战斗结果：
None, HeroWin("我方获胜"), EnemeyWin("敌方获胜")

**EDiceResult** — 骰子结果：
None, GreatSuccess("大成功"), Success("成功"), GreatFail("大失败"), Fail("失败"), DiffSuc("困难成功-技能对抗使用")

**EDiceType** — 骰子类型：
None, Normal("通常检定"), CompareDice("对抗检定")

**EDiceCheckType** — 骰子检定类型：
None, OneByOne("逐个检定"), AllTogether("所有同时检定")

**EDiceResultCheckType** — 骰子结果检查类型：
None, Any("任一检定结果满足条件即可生效"), All("所有检定结果满足条件才生效")

**EDiceValueType** — 骰子值类型：
None, Skill("技能检定"), Attr("基础属性检定"), ExtraAttr("额外属性检定"), Custom("自定义技能检定"), Unite("联合技能检定")

**EExDiceType** — 额外骰类型：
Normal, Reward, Punish

**ESkillType** — 技能类型：
None, Attack("攻击类"), Effect("效果类"), All("攻击加效果类")

**ETargetSelect** — 目标选择类型：
None, Self("自身"), Enemy_Single("敌方单体"), Enemy_All("敌方全体"), Enemy_Random("敌方随机"), Self_All("我方全体"), Self_Random("我方随机"), Self_Single("我方单体"), All_Single("敌我单体"), All_Random("敌我随机"), All("敌我全体"), Fixed("固定目标"), Ally_Single_ExceptSelf("除自己外的友方"), All_Single_ExceptSelf("除自己外的敌我单体")

**ETargetType** — 效果目标类型：
Self, SelectTarget, AllAlly, AllEnemy, CurDiceTarget, RandomEnemyExceptSelectTarget, AllAllyExceptSelectTarget, GrabbedRole, AllEnemyExceptSelectTarget, RandomAlly, RandomEnemy

### 24.3 伤害相关

**EDamageType** — 伤害类型：
Ordinary("普通伤害"), Explosion("爆炸伤害"), Magic("法术伤害")

**EDamageValueType** — 伤害值类型：
None, Random("随机伤害"), Max("满值伤害")

**EAttackType** — 攻击类型：
None, Melee("近战"), Remote("远程"), Both("均可")

**EAttackEffectType** — 攻击效果类型：
None("既可闪避也可反击"), NoDodging("不可闪避"), NoStrikeBack("不可反击"), NoDodgingAndStrikeBack("不可闪避不可反击")

**EDamageAttr** — 伤害附加属性：
None, FireSource("燃烧"), Flammable("易燃"), Explosive("易爆"), Bleed("流血"), Fracture("骨折"), Poison("中毒"), ArmorPiercing("破甲"), ArmorDestory("毁甲"), DouseFire("灭火"), Electric("电击"), Paralysis("麻痹"), BreakAction("打断"), LightFire("点燃"), Perceive("洞察"), Blunt("钝器")

### 24.4 物品与装备

**EItemType** — 物品类型：
None, Item=1("道具"), Weapon=2("武器"), Equipe=3("装备")

**EWeaponType** — 武器类型：
None("普通"), Power("力量型"), Dexterity("灵活型"), Skill("技巧型"), Shield("盾牌型"), Gun("枪械")

**EEquipType** — 装备槽类型：
None, Book("书籍"), Cloth("衣物")

**EItemAttr** — 物品关键词：
None=0, Only=1("唯一"), StoryProp=2("剧情道具"), Mythical=3("神话物品"), CanThrow=5("可投掷"), CannotSell=6("不可出售"), CareerItem=7("职业道具"), MagicItem=8("法术伤害")

**EItemInState** — 物品位置：
None, InBag, InEquip, InHand

**EItemUseTag** — 物品使用标签：
None, Eat=1001("食用"), Use=1002("使用")

**EItemStaticAffixType** — 静态词缀：
None=0, LightSource=1, FireSource=2("燃烧"), Inflammable=3("易燃物"), Explosive=4("易爆物"), Electric=5("电击"), Paralysis=6("麻痹"), BreakAction=7("打断"), LightFire=8("点燃"), Perceive=9("洞察")

**EItemDynamicAffixType** — 动态词缀：
None=0, Bleed=1("锐器"), Fracture=2("钝器"), ArmorPiercing=3("破甲"), ArmorDestory=4("毁甲"), IncreaseDamage=5("锋利"), DecreaseDamage=6("损坏"), AddArmor=7("壁垒"), RemoveArmor=8("破损"), RewardRoll=9("奖励骰"), PunishRoll=10("惩罚骰"), ValueIncrease=11("数值提升"), ValueDecrease=12("数值下降"), AddCharge=13("耐久"), RemoveCharge=14("残缺"), Poison=15("淬毒"), FractureOnly=16("骨折")

**EItemResultType** — 加工结果类型：
None, All=1, Weapon=2, Equipe=3, Drug=4, Magic=5, Other=6

**EItemProcessType** — 加工过程类型：
None=0, NewItem=1, Repair=2

### 24.5 Buff相关

**EBuffType** — Buff类型：
None, Basic("基础buff"), Psychologic("心理buff"), Item("物品buff"), Other("其他种类buff")

**EBuffEffectType** — Buff效果类型：
None, Positive("正面buff"), Negative("负面buff"), Neutral("中性buff")

**EBuffOverlyingType** — Buff叠加类型：
None, OverlyLayer("叠加层数"), Single("独立"), Replace("替换"), Multiple("多个存在")

**EBuffFXPlayType** — Buff特效播放类型：
None, Stable("持续播放"), Effective

**EBuffTriggerType** — Buff触发时机（88个值+None，值域0~89，跳过9和10）：

| 值 | 名称 | 标签 |
|----|------|------|
| 0 | None | |
| 1 | Stable | "创建时" |
| 2 | RoundStart | "回合开始" |
| 3 | RoundEnd | "回合结束" |
| 4 | ActionStart | "行动开始" |
| 5 | ActionEnd | "行动结束" |
| 6 | Attack | "攻击时" |
| 7 | Damage | "攻击命中时" |
| 8 | BeHit | "被击时" |
| 11 | LayerAdded | "层数增加时" |
| 12 | BattleEnd | "战斗结束时" |
| 13 | Death | "死亡时" |
| 14 | BeDamage | "被造成伤害时-生命变化后" |
| 15 | BeforeRoundStart | "回合开始前" |
| 16 | BattleStart | "战斗开始时" |
| 17 | EquipSkill | "选取技能后" |
| 18 | AfterDiceCheck | "骰子检定后" |
| 19 | EquipWeapon | "装备武器时" |
| 20 | BeforeDeath | "死亡前" |
| 21 | ExtraDice | "计算额外骰后" |
| 22 | BeforeExtraDice | "计算额外骰之前" |
| 23 | SanChange | "San值变换" |
| 24 | ModuleClear | "模组结算时" |
| 25 | GetBattleDice | "获取战斗骰子结果" |
| 26 | AfterDeath | "死亡后" |
| 27 | OnActionCostInRuleModule | "规则模组消耗行动力时" |
| 28 | LayerRemoved | "层数减少时" |
| 29 | LayerChanged | "层数变化时" |
| 30 | ChangeTeammate | "队伍变化时" |
| 31 | QuitTeam | "退出队伍时" |
| 32 | HpChange | "血量变化时" |
| 33 | Healed | "受到治疗时" |
| 34 | SpecificTrigger | "指定触发" |
| 35 | ImmuDeath | "免疫死亡效果触发时" |
| 36 | EnterRoom | "进入房间时" |
| 37 | SanStateChange | "精神状态变化时" |
| 38 | BuffChanged | "自身buff变化时" |
| 39 | AfterBattleAction | "执行战斗行为后" |
| 40 | ClueChanged | "线索变化时" |
| 41 | EnterBattle | "进入战斗时" |
| 42 | BeStealed | "被偷窃后" |
| 43 | GetStorageItem | "拿取储存箱物品时" |
| 44 | ExploreActionEnd | "探索中进行行动后" |
| 45 | AIAfterEquipSkill | "AI选取技能结束后" |
| 46 | TraitStateChanged | "特质状态变化时" |
| 47 | TriggerConceptTrait | "触发信念效果时" |
| 48 | EnemyDeathInBattle | "战斗中敌方被消灭时" |
| 49 | StrickBackStart | "反击开始时" |
| 50 | StrickBackFinish | "反击结束时" |
| 51 | ThrowItemStart | "投掷开始时" |
| 52 | ThrowItemFinish | "投掷结束时" |
| 53 | AfterCrazyTraitWake | "疯狂特质激活后" |
| 54 | BeforeDamageCalculation | "受击伤害计算开始前" |
| 55 | ClearEnemyActionSuccess | "技能或效果成功清理敌人行动" |
| 56 | AttrChange | "自身属性变化时" |
| 57 | CauseAttrChange | "自身导致角色属性变化时" |
| 58 | CauseAddBuff | "自身导致角色增加buff时" |
| 59 | FirstEnterRoom | "第一次进入新房间时" |
| 60 | ItemProcessSuccess | "加工成功后" |
| 61 | ExploreNpcInteractCheck | "探索中与npc进行交互检定后" |
| 62 | AttackDodgeSuccess | "战斗中闪避攻击成功后" |
| 63 | OtherAttrChangeInBattle | "战斗中非自身属性变化时" |
| 64 | LifeStateChangeBeforeFIghtOverCheck | "战斗中生命状态变化后战斗结果检查前" |
| 65 | EnemyQuitTeamInBattle | "战斗中退出队伍时(敌方用)" |
| 66 | UnEquipWeapon | "装备卸下时" |
| 67 | BattleBehaviorDamage | "战斗行为造成伤害时" |
| 68 | BeforeSteal | "偷窃前" |
| 69 | AfterSteal | "偷窃后" |
| 70 | BeforeRoundEnd | "回合结束前" |
| 71 | Revive | "复活时" |
| 72 | AddSummonRole | "召唤物增加时" |
| 73 | SummonRoleDie | "召唤物死亡时" |
| 74 | OtherBuffLayerAdded | "其它buff层数增加时" |
| 75 | LuckCost | "燃运重投幸运强化扣除幸运前" |
| 76 | LuckAtk | "幸运强化前" |
| 77 | AgainLuckRoll | "燃运重投" |
| 78 | RemoveSelf | "移除自身时" |
| 79 | BeforeBattleStart | "战斗开始前" |
| 80 | AfterTransferItem | "被转移道具后" |
| 81 | AddLuck | "增加幸运时" |
| 82 | ReduceLuck | "扣除幸运时" |
| 83 | BeforeMagicTrigger | "法术触发前" |
| 84 | AfterMagicTrigger | "法术效果触发后" |
| 85 | AllyBuffChange | "队友buff变化时" |
| 86 | BattleBehaviorCostBullet | "战斗行为扣除弹药时" |
| 87 | FinishModule | "完成模组时" |
| 88 | EnemyAddedInBattle | "战斗中敌方队伍增员时" |
| 89 | BeDamage_Before | "被造成伤害时-生命变化前" |

### 24.6 特质相关

**ETraitType** — 特质类型：
None, Encounter("遭遇"), Personality("人格"), Concept("信念"), Experience("经历"), Opportunity("机遇"), Crazy("疯狂")

**ETraitState** — 特质状态：
None, Wake, Sleepy

### 24.7 法术相关

**EMagicType** — 法术类型：
None, Attack("攻击"), Defence("防御"), Gain("增益"), Effect("功能")

**EMagicCostType** — 法术消耗类型：
None, Once, PerRound

### 24.8 游戏事件

**EGameEvent_GamePlay** — 游戏流程事件（从200起）：
None, AddExperience=200, SkillCheckOver=201, FightOver=202, EnterModule=203, FinishModule=204, SwitchTeammateElement=205, ExperienceSleep=206, SelectLockedOption=207, UnlockLockedOption=208, HumanDeathInBattle=209, DeleteTraitAndSave=210, EnterFight=211, SpecificTrigger=299

**EGameEvent_Role** — 角色事件（从100起）：
None, AttrChange=100, SpecChange=101, TeamChange=102, BuffChange=103, LifeStateChange=104, WeaponChange=105, BagItemChange=106, EquipMythicalItem=107, UnequipMythicalItem=108, BattleSelfSanReduceByEnemyAction=109, BeforeReduceSan=110, BuffTriggerred=111

**EGameEvent_Time** — 时间事件：
None, RoundChange=2("回合发生变化时")

**EGameEvent_BattleTrigger** — 战斗触发事件（从400起）：
None, EnterBattle=400, ActionStart=401, ActionEnd=402, GetHit=403, RoundChange=404, GetDamage=405

### 24.9 触发与场景

**ETriggerType** — 通用触发类型（非连续）：
None=0, Init=1("通用_节点创建时"), Reached=3("视角房间_按钮点击时"), LeaveDistance=4("通用_距离远离时"), Distance=8("通用_距离靠近时"), PlotChange=10("通用_事件记录变更"), LeaveTrigger=11("通用_离开触发器范围时"), ActiveTrigger=12("通用_节点激活时"), EnterRoom=13("通用_进入房间时"), ActiveBranch=14("通用_房间分支激活时"), UseItem=15("通用_使用道具时"), StagePointChange=17("通用_地图行动点变化时"), ModuleClear=18("通用_模组结算时"), SceneClick=19("大厅房间_场景按钮点击时"), LeaveRoom=20("通用_离开房间时"), RuleModuleActionPointChange=21("玩法模组_消耗行动点时"), RuleModuleCloseMeshMapPanel=22("玩法模组_关闭地图界面时"), RuleModuleOpenMeshMapPanel=23("玩法模组_打开地图界面时"), RuleModuleEnterRoom=24("玩法模组_到达网格节点时"), AfterActionStageChange=25("玩法模组_阶段切换后"), RuleModuleHeroMoveRoom=26("玩法模组_英雄移动房间")

**ERoomType** — 房间类型：
None, ExploreRoom, VisualRoom, TextRoom, MeshRoom

**EModuleType** — 模组类型：
Exploration("探索模组"), Text("文字模组"), Rule("规则模组")

**EModuleClearMode** — 模组结算模式：
None, Normal("正常结算"), OnlyLoad("不进入结算界面"), AutoCalculate("结算后无法回到模组"), LoadAndBack("结算后可再次进入模组")

**ENpcType** — NPC类型：
None, Npc("NPC"), Enemey("敌人") // 注意拼写

**EPatrolType** — 巡逻类型：
None, CirclePatrol, Fixed

### 24.10 配置表

**ESheetType** — 配置表类型：
None, Career("职业"), Trait("特质"), Trait_Reward("特质-奖励类"), Trait_Limit("特质-限制类"), Buff("Buff"), Magic("魔法"), Item("道具"), RoleSkill("角色技能"), MonsterSkill("怪物技能"), Charator("角色"), RelationSkillData("通用交互技能"), GameAchievementTableData("成就"), MythicalItem("神话物品"), Speaker("Speaker"), SceneTempate("场景模板"), ExploreInitiativeSkill("探索主动技能"), ExtraAnim("额外动画"), Partner("伙伴"), CommonBattleEffectShow("通用战斗表现效果"), Term("术语")

### 24.11 AI相关

**EActionPreferType** — AI目标偏好：
MostHp, LeastHp, Lately, Furthest, ExistItem, ExistRole, ExistBuff

**EActionPreferBuffType** — AI Buff偏好：
None, Exist, Least, Most

---

## 25. 角色配置与创建

### 25.1 CharacterData — 角色配置表

```csharp
public class CharacterData : BaseSheetData
{
    public int CharacterId;
    public LocalizationCharacterKeyData CharacterName;
    public List<LocalizationCharacterKeyData> CharacterNamePool; // 名字池
    public bool UseNamePool;
    public LocalizationCharacterKeyData CharacterDes;
    public List<LocalizationCharacterKeyData> BattleTips;

    // 五大属性
    public int Constitution;   // 体质
    public int Intelligence;   // 智力
    public int WillPower;      // 意志
    public int Strength;       // 力量
    public int Dexterity;      // 敏捷

    // 移动与感知
    public int WalkSpeed;      // 移动速度 → RoleData.ActionSpeed
    public int AlarmDistance;   // 警戒距离 → RoleData.AlertDis

    // 角色类型与标签
    public ERoleType CharacterType;     // 角色类型(字段名！不是RoleType)
    public List<ERoleTag> CharacterTags; // → RoleData.RoleTags
    public List<string> CustomTags;      // 自定义Tag

    // 模型
    public string RoleModeName;         // 模型名称

    // 战斗AI
    public bool CanControlInBattle;     // 战斗中可操作 → RoleData.CanControlAI
    public NpcAI AI;                    // 战斗AI配置

    // 配置列表（NameToIdList类型）
    public NameToIdList Bufflist;              // Type=ESheetType.Buff
    public NameToIdList Specialist;            // Type=ESheetType.Trait
    public NameToIdList Magiclist;             // Type=ESheetType.Magic
    public NameToIdList CharacterSkillList;    // 非人类角色技能
    public NameToIdList MonsterSkillList;      // 怪物技能
    public NameToIdList ItemBagList;           // 初始背包道具
    public NameToIdList ItemBagBindList;       // 绑定道具
    public NameToIdList ItemPoolList;          // 随机道具池

    // 武器与道具
    public int BaseWeapon;              // 基础武器ID(默认100)
    public int MinItemCount;            // 随机道具数量下限
    public int MaxItemCount;            // 随机道具数量上限

    // 方法
    void Fresh();              // FreshIcon() + CaculateAttr()
    void CaculateAttr();       // 计算HP/MP/SV/DB/Dodge/Speed
    Task<GameObject> GetRoleModelObject();
}
```

### 25.2 CharacterData → RoleData 字段名对照表

| CharacterData字段 | RoleData字段 | 说明 |
|---|---|---|
| Constitution | CON属性 | 体质 |
| CharacterType | RoleType | 角色类型 |
| WalkSpeed | ActionSpeed | 移动速度 |
| AlarmDistance | AlertDis | 警戒距离 |
| CharacterTags | RoleTags | 角色Tag |
| CanControlInBattle | CanControlAI | AI可控制 |

---

## 26. 战斗技能系统

### 26.1 BattleSkillData — 战斗技能运行时数据

```csharp
public class BattleSkillData : MOD_ES3Data
{
    public int Id;
    public bool IsMonsterSkill;
    public string SourceKey;
    public BattleRole Role;              // [ES3NonSerializable]
    public MOD_Dynamic_Item MasterHandWeapon;  // [ES3NonSerializable]
    public MOD_Dynamic_Item OffHandWeapon;     // [ES3NonSerializable]
    public MOD_Dynamic_Item CurrentWeapon;     // [ES3NonSerializable]
    public List<MOD_Dynamic_Item> SelectItems; // [ES3NonSerializable]
    public List<string> SourceKeyRecord;
    public List<int> CoverList;

    // 属性
    public BattleSkillTableData Config { get; set; }  // 技能配置(支持覆盖)
    public string Name { get; }
    public ESkillType SkillType { get; }
    public bool IsItemSkill { get; }
    public bool IsUnarmedSkill { get; }  // Id==2
    public int ShowPriority { get; }

    // 关键方法
    Task GetIcon(UnityAction<Sprite> callBack);
    void Reload(BattleRole role);
    DiceCheckData GetDiceCheckData(bool isOffhandWeaponDice);
    DamageData GetDamageData(bool isOffhandEffect);
    int GetSkillEffectCount(bool isOffhand);
    void UpdateValidTargetSelectData(BattleRole source);
    Task Clear(BattleActiveBehaviorData data);
    Task TriggeOptionEffect(EBattleSkillTrigger trigger, ParamTransmitionData data);
}
```

### 26.2 BattleSkillTableData — 战斗技能配置表

```csharp
public class BattleSkillTableData : BaseSheetData
{
    public int Id;
    public bool IsCover;
    public LocalizationBattleSkillKeyData Name;
    public LocalizationBattleSkillKeyData Description;
    public LocalizationBattleSkillKeyData EffectDesc;
    public bool IsMonster;
    public int ShowPriority;
    public ESkillType SkillType;
    public EBattleActionType ActionType;
    public EAttackType TriggerWeaponType;
    public bool IsMachiningSkill;
    public bool IsUseItem;
    public bool CannotBeCancelled;
    public bool HideInSkillSelectList;
    public List<int> BuffsLink;
    public TextureResourceReference BattleSkillIconReference;
    public TextureResourceReference MonsterSkillIconReference;
    public TextureResourceReference CustomSkillElementIconReference;

    // 显示条件
    public List<BattleSkillBaseCheck> ShowCheck;
    public bool AnyCheckReach;

    // 目标选择
    public List<TargetSelectData> TargetSelectDatas;
    public bool UseWeaponSelectCount;
    public int MaxSelectCount;  // 默认1

    // 骰子配置
    public bool NeedDice;
    public bool UseWeaponDiceConfig;
    public EDiceType DiceType;
    public EDiceCheckType DiceCheckType;
    public EDiceResultCheckType ResultCheckType;
    public bool IgnoreSelfDice;
    public bool IgnoreTargetDice;
    public DiceCheckConfigData DiceConfig;
    public int SkillValue;  // 自定义技能值(怪物)

    // 伤害配置
    public bool NeedDamage;
    public bool DirectDamage;
    public bool UseWeaponDamage;
    public DamageData CustomDamage;
    public EDamageValueType DamageValueType;  // 默认Random
    public bool IsCritical;
    public float DamageRatio;  // 默认1.0
    public bool DisableOffhandWeapon;

    // 效果配置
    public List<BattleSkillEffectData> EffectList;

    // 绑定角色
    public bool BindingCharacter;
    public bool BindingHero;
    public int BindingCharacterId;
    public List<BattleSkillBindingCharacterData> BindingDataList;
}
```

### 26.3 BattleSkillEffectData — 战斗技能效果数据

```csharp
public class BattleSkillEffectData : MOD_ES3Data
{
    public EBattleSkillTrigger Trigger;          // 效果触发节点
    public List<BattleSkillBaseCheck> EffectChecks; // 效果生效条件
    public List<BattleSkillBaseOption> EffectOption; // 效果列表
    public bool AnyCheckReach;                    // 任一条件通过即可
}
```

---

## 27. 伤害与检定系统

### 27.1 伤害计算流程

```
BattleActiveBehaviorData.Run()
  → DiceCheckProcess()              // 骰子检定
  → DiceShowAndTriggerEffectProcess() // 骰子展示+触发效果
  → ActionEffectProcess()           // 行动效果处理
    → BattleHelper.CalculationDamage() // 伤害计算
      → DamageData.Play()            // 播放伤害表现
      → BattleRole.OnHit()           // 被击中处理
        → BattleRole.SetDamage()     // 设置伤害
```

### 27.2 检定流程

```
CheckSelectOperationData.Run()
  → 显示技能选择列表(BestChecks/GenerallyChecks/BadChecks/PassSelects)
  → 玩家选择技能
  → SkillSelectData.GetResult()
    → CheckDiceData 计算骰子配置
    → 投骰 → EDiceResult
  → 回调通知结果
```

---

## 28. MODHelper 静态方法大全

### 数据加载/保存

```csharp
static Task SaveTable<T>(this List<T> all) where T : BaseSheetData
static Task SaveTable<T>(this List<T> all, string pathName) where T : BaseSheetData
static Task SaveTable<T>(string pathName, T data) where T : BaseSheetData
static T LoadTable<T>(string path, string loadKey = "Data") where T : BaseSheetData
static Task DeleteTable<T>(string pathName, T data) where T : BaseSheetData
static Task GetConfigDatas<T>(string folderName, UnityAction<List<T>> callback, ...) where T : class
static Task<List<T>> GetConfigDatas<T>(string folderName, EResLoadType type) where T : class
static Task<List<T>> GetConfigDatas<T>(string folderName, string loadKey = "Data") where T : class
static Task GetAllFactoryConfig(List<ResLoadInfoData> allInfoDatas, EResLoadType resLoadType)
static Task<T> GetCommonConfigData<T>(EResLoadType loadMode, string saveKey, string fileName)
static Task<GlobalData> GetGlobalData()
static ModuleConfig LoadModule(string moduleKey)
```

### 模组管理

```csharp
static List<string> GetModuleKeys()
static List<string> GetAllModuleKeys()
static List<string> GetRuleModuleKeys()
static ECreatorMode GetModuleMode(string moduleKey)
static ModuleConfig GetModuleData(string chapter)
static MOD_Pack_Map GetModuleMap(string chaptId)
static List<string> GetModuleRoomKeys(string moduleKey)
static List<string> GetAllMapKey(string moduleKey)
```

### 房间/场景

```csharp
static Task<MOD_Data_Room> LoadRoom(string moduleKey, string roomKey)
static string GetBattleScenePath(string path)
static string GetModuleSavePath(string moduleKey)
static string GetRoomSavePath(string path, string moduleKey, string roomKey)
static List<string> GetBattleSceneKeys()
```

### 角色/模型

```csharp
static Task LoadRoleModel(string modelName, UnityAction<GameObject> callback)
static RoleModelData GetTarRoleModel(string modelName)
static HeadIconData GetRoleModelHeadIcon(RoleModelData modelData, string headKey)
```

### 插曲系统

```csharp
static List<InterludeData> GetCustomInterludeTable()
static string GetCustomInterludeConfigPath(string moduleKey)
static List<InterludeSaveData> GetInterludeSaveData()
static void SaveCustonInderludeData(InterludeData customData)
static void SaveInterludeCompleteKey(List<string> keyData)
```

> 原始文档在此处截断；保留到这里仅供历史检索。
