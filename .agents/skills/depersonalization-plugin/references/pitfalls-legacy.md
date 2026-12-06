# 高频错误清单

> 这是旧框架中仍有价值的高频坑位提炼。它提供排查线索，不覆盖当前 DLL、匹配版本反编译源码和运行时结果；入口见 [source-map.md](source-map.md)。

## 数据访问

| 错误写法 | 正确写法 | 原因 |
|----------|----------|------|
| `res.Data.ItemFactory.RTE` | `res.ItemFactory.All` | RTE 只是编辑器模式子集 |
| `res.Data.MagicSkillData.RTE` | `res.MagicSkillData` | 它直接返回 List，不是工厂 |
| `Camera.main` | 名为 `Camera` 的相机(mask=-1, Z=100) | Camera.main 非战斗主渲染相机 |
| `itemData.IconPathReference.ResSprite` | `texRef.GetResLoad(cb)` | `[ES3NonSerializable]` 运行时为 null |

- `BaseFactory<T>.Find(id)` 搜索顺序：RTE → UGC → CloudStorage → BuildIn → 磁盘。
- 配方数据懒加载：首次打开加工面板才有值，插件主动读取前先 `PreLoadProcessData()`。

## VariableData 哨兵值

- `int.MaxValue` / `int.MinValue` 作为 +∞ / −∞ 的哨兵值。
- `_fixedValue` 在 `Value` getter 中绝对优先，只要非零就返回，会遮盖 `_finalValue`。
- `SaveGameDataTool.GetVariableDataSaveStr` 仅序列化非零值，零值字段反序列化时会用默认值。

## 资源引用运行时加载

```csharp
// 图片
texRef.GetResLoad(sprite => image.sprite = sprite);
// 音频
audioRef.GetResLoad(clip => { ... });
// 预制体
prefabRef.GetResLoad(isCopy: false, go => { ... });
// 法术图标(异步)
await magic.GetIcon(sprite => image.sprite = sprite);
```

## Harmony 补丁

| 场景 | 正确做法 | 错误做法 |
|------|---------|---------|
| `async Task` 的 Postfix | 用包装任务替换 `ref Task __result`，包装任务内 `await original` 后处理 | 只观察原任务而不替换 `__result` |
| 多重载方法 | `TargetMethod()` 手动匹配参数类型 | 不带参数类型(AmbiguousMatchException) |
| `TargetMethod` | 独占一个嵌套类 | 与 `[HarmonyPatch(typeof)]` 混用 |
| `__args` | 显式参数名匹配 | `object[] __args`(HarmonyX 不支持) |
| `protected` 成员 | `AccessTools.Property/Field` 反射 | 直接访问(编译报错) |
| 属性 getter | `"get_Xxx"` | `"Xxx"`(匹配到方法而非属性) |

- `ContinueWith(ExecuteSynchronously)` 不保证 Unity 主线程；续体会在完成原任务的线程上尽量内联。要操作 `GameObject`、`Component`、`ScriptableObject` 等 Unity 对象时，优先使用捕获 Unity 同步上下文的 `async/await` 包装任务。

## UniTask

- `Task → UniTask`：`task.ToUniTask()`。
- `UniTask.FromTask` 不存在。
- `UniTask.AsUniTask` 会引入 ValueTask 依赖导致编译错误。

## 渲染与层级

- 自建 Renderer(Line/Particle) 必须设 `sortingLayerName="Chara"` 才可见，默认 "Default" 层会被角色遮挡。
- 程序化 GameObject 设 Layer=10("Actor")。
- LineRenderer：`useWorldSpace=false`，`alignment=LineAlignment.TransformZ`(不要 View)。
- UI sortingOrder 不要超过 9000，以免遮挡系统 UI；VN 对话框用 6000。
- 不要自定义 UI Shader(全局 UI/Default2020 无源码)，需要边框就叠加 Image。

## 记录系统

- 写入全局记录后必须 `await BattleHelper.MapContent.OnRecordChange()`。
- `SaveCurRoleGameRecord` 仅在 `HallWorld` 存在时有效，战斗中调用可能返回 null。
- `ERecordType.World` 时 element 参数传 null 是安全的。

## 继承树 / 类型隔离

- `InterludeBaseOption` 与 `BaseOption` 是独立继承树，不能直接互调。
- `UIDetailedTipPanel` 物品提示只支持 `MOD_Dynamic_Item`，不支持 `ItemData`。
- `RoleData.Weapons`/`Equips` 是按 `EItemType` 过滤的 `List<MOD_Dynamic_Item>` 属性，不是独立类。
- `BattleHelper.SceneHeroData` 是静态属性(类型 `HeroRoleData`)，不是独立类。

## 编辑器渲染

- 编辑器只渲染当前 `value` 类型的字段(`GetSerializableFields` 反射 `value.GetType()`)，外部类字段即使加 `[TabGroup]` 也不会自动渲染。
- `CreatGroupData` 只读字段上的 `[TabGroup]` 特性建分页。
- 效果类显示名用 `[LabelText("EX:功能名")]` 前缀区分模组新增。
- 原生多态列表可从 `IEditorsMap.GetPropertyEditor(typeof(List<TBase>), false)` 取得 prefab，再用 `CustomListEditor.Init(target, fieldInfo, label, true)` 绑定；自定义子类仍需注册到 `Mod_TypeReflectionManager.GetAllChildTypes`。
- 编辑器中的昂贵预览不要在每次字段变化时重建；复用原生列表标题区并提供显式“刷新”按钮。

## 场景素材与 ES3

- 场景素材扩展数据适合挂在 `RTESceneTemplateConfig.LightRoot` 下的自定义 `MOD_MonoBehaviour` 上，随素材而不是随插件全局对象存活。
- 自定义组件、数据容器、多态抽象基类、`List<TBase>` 和所有具体子类都应在插件启动时调用 `ES3TypeMgr.GetOrCreateES3Type(type, true)` 注册。
- 运行时预览用的临时 `Volume`/子 GameObject 不应写进素材：在 `RTESceneTemplateConfig.Save` Prefix 清除，包装其返回的 `Task`，保存完成后重建。
- `MODHelper.LoadSceneTemplate(string, bool)` 返回 `Task<GameObject>`；加载 Postfix 也应替换成包装任务，在返回前重建扩展组件的运行时预览。

## 编码与文件损坏

- Windows PowerShell 的默认编码与无 BOM UTF-8 文件可能不一致；错误解码后再写回会造成乱码或内容损坏。
- **预防**：优先使用补丁工具；必须脚本处理时显式指定并验证编码，写后立即回读和编译。

## 并发安全

- `GetAllFactoryConfig` 共享状态有并行风险：`MODHelper.LoadCacheErrorPaths`(static)、`tarLoadUGCFiles`(有 RemoveAt)。
- 单工厂内 `LoadAllFileData` 先读到临时列表再统一 AddItem，是安全的。
