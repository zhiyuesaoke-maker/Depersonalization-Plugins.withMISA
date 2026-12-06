# 编辑器 C# 扩展

需要对照原生编辑器中的效果分类、配置页与字段说明时，按 `depersonalization-editor` 的[教程资料库索引](../../depersonalization-editor/references/tutorial-library/INDEX.md)定位相应教程；运行时类型、方法签名和序列化行为仍从当前游戏 DLL 取证。

## 自定义类型注册

`Mod_TypeReflectionManager.GetSubClassNames` 会从 `parentType.Assembly.GetTypes()` 搜索。插件子类位于另一个程序集，因此仅继承 `BaseBuffOption`、`ItemBaseOption` 或 `BaseOption` 并不足以让它出现在编辑器中。

常见做法是给 `Mod_TypeReflectionManager.GetAllChildTypes` 添加 Harmony Postfix，把插件程序集内可赋值、非抽象、非接口类型并入结果：

```csharp
[HarmonyPostfix]
private static void Postfix(Type parentType, ref List<Type> __result)
{
    foreach (var type in Assembly.GetExecutingAssembly().GetTypes())
    {
        if (!type.IsAbstract && !type.IsInterface &&
            parentType.IsAssignableFrom(type) && !__result.Contains(type))
        {
            __result.Add(type);
        }
    }
}
```

补丁目标、返回集合可空性和异常类型要按当前版本验证。多个插件都扩展结果时只追加、不替换，并去重。

## 多态字段与列表

- 编辑器通常按当前 `value.GetType()` 反射可序列化字段，外层类型的特性不会自动投射到内层对象。
- 自定义子类既要进入类型枚举，也要被保存系统识别；创建、保存、关闭编辑器、重新打开四步都要测。
- 原生多态列表可复用现有 `List<TBase>` 属性编辑器，不要先造一套不兼容的 Inspector。

## RTEditor 窗口

- 注册前保证窗口依赖已初始化；用注册状态检查避免重复注册。
- 自定义窗口设置正确的 `RuntimeWindowType.Custom`。
- 窗口对象的生命周期交给 `IWindowManager`，不要无条件 `DontDestroyOnLoad`。
- 昂贵预览使用显式刷新或增量更新，不要每个字段变化都重建。

若扩展的是 MCP 编辑器桥接层，还要遵守 `depersonalization-editor/references/runtime-safety.md` 的 Unity 主线程规则。
