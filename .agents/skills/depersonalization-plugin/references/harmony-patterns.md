# Harmony 补丁模板

> 配套 `SKILL.md` 使用。所有类名、字段、签名先按 [source-map.md](source-map.md) 的证据顺序核对；核心效果类可先查 [type-families.md](type-families.md)。

## 1. 注册自定义类型（核心）

自定义的 `BaseBuffOption` / `ItemBaseOption` / `BaseOption` 等子类，必须让 `Mod_TypeReflectionManager.GetAllChildTypes` 把它们返回给编辑器，否则可视化编辑器里看不到。

```csharp
[HarmonyPatch(typeof(Mod_TypeReflectionManager),
              nameof(Mod_TypeReflectionManager.GetAllChildTypes))]
public static class TypeReflectionPatch
{
    [HarmonyPostfix]
    public static void Postfix(Type parentType, ref List<Type> __result)
    {
        foreach (var type in Assembly.GetExecutingAssembly().GetTypes())
        {
            if (type.IsAbstract || type.IsInterface) continue;
            if (parentType.IsAssignableFrom(type) && !__result.Contains(type))
                __result.Add(type);
        }
    }
}
```

注意：用 `parentType.IsAssignableFrom(type)` 通配所有继承树，比硬编码 `parentType == typeof(BaseBuffOption)` 更省事——一个补丁覆盖全部自定义基类。

## 2. async Task 方法的 Postfix

游戏大量方法是 `async Task`。需要让后处理发生在调用者 `await` 完成前时，应把 `__result` 替换为“等待原任务 + 执行后处理”的包装任务。只要调用者拿到的是包装后的 `Task`，后处理就属于同一等待链。

涉及 Unity 对象时优先使用 `async/await` 包装：补丁通常在 Unity 主线程创建包装任务，`await` 会捕获 Unity 的同步上下文。`ContinueWith(..., ExecuteSynchronously)` 只表示尽可能在完成原任务的线程上内联执行，**不保证该线程是 Unity 主线程**。

```csharp
[HarmonyPostfix]
public static void Postfix(ref Task __result)
{
    __result = AwaitAndPostprocess(__result);
}

private static async Task AwaitAndPostprocess(Task original)
{
    if (original != null)
        await original;

    // 在这里安全地操作 Unity 对象或做其他后处理
}
```

返回 `Task<T>` 时同理：包装函数 `await original`、取得 `T`、修改或附加状态后再 `return result`。纯计算且确认不接触 Unity API 时才考虑 `ContinueWith`。

## 3. 多重载方法的精确匹配

像 `Open` 这种有多个重载的方法，`[HarmonyPatch(typeof(X), "Open")]` 不带参数类型会抛 `AmbiguousMatchException`。用 `TargetMethod()` 手动遍历匹配。

```csharp
public static class OpenPatch
{
    static MethodBase TargetMethod()
    {
        return typeof(UIItemUsagePanel).GetMethods()
            .First(m => m.Name == "Open"
                     && m.GetParameters().Length == 1
                     && m.GetParameters()[0].ParameterType == typeof(BattleRole));
    }

    static void Postfix() { /* ... */ }
}
```

规则：
- `TargetMethod` 必须独占一个嵌套类，不能和 `[HarmonyPatch(typeof)]` 注解混用。
- 属性的 getter 用 `"get_Xxx"` 而非 `"Xxx"`，否则匹配到同名方法。

## 4. 访问 protected / private 成员

HarmonyX 不支持 `object[] __args`。`protected` 字段/属性（如 `PropertyEditor.CurrentValue`、`MyCustomTypeEditor` 的内部成员）用 `AccessTools` 反射。

```csharp
static readonly AccessTools.FieldRef<object, Transform> _panelRef =
    AccessTools.FieldRefAccess<object, Transform>(
        AccessTools.Field(typeof(PropertyEditor), "Panel"));

// 属性
var prop = AccessTools.Property(typeof(SomeType), "CurrentValue");
var val = prop.GetValue(instance);
```

## 5. 插件入口骨架

```csharp
using BepInEx;
using HarmonyLib;

[BepInPlugin("com.yourname.depersonalization.yourmod", "YourMod", "1.0.0")]
public class Plugin : BaseUnityPlugin
{
    void Awake()
    {
        var harmony = new Harmony(Info.Metadata.GUID);
        harmony.PatchAll();
        Logger.LogInfo("YourMod loaded");
    }
}
```

## 6. RTEditor 自定义窗口注册（仅编辑器扩展需要）

- 注册前确保 `m_window` 已初始化，否则 `View.Awake()` 报警告。
- 自定义窗口在 `AwakeOverride` 里把 `WindowType` 设为 `RuntimeWindowType.Custom`（默认是 Scene）。
- 窗口 GameObject 不要 `DontDestroyOnLoad`，生命周期由 `IWindowManager` 管理。
- 注册只需一次，用 `IsWindowRegistered()` 在 `Awake()` 里防重复。
