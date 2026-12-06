# 插件自定义类型进入编辑器

适用：插件子类已能编译，但编辑器的效果或条件列表里找不到，或保存后重载失败。

## 最小契约

本地反编译快照 `Assembly-CSharp/Mod_TypeReflectionManager.cs`（2026-10-01 核对）：

```csharp
public static List<Type> GetAllChildTypes(Type parentType, bool isAddThis = false)
```

非接口类型随后进入 `GetSubClassNames`，它先枚举 `parentType.Assembly.GetTypes()`。插件派生类在插件程序集，因此需要确认当前项目是否已有给 `GetAllChildTypes` 追加插件类型的补丁。没有时再按 [harmony-patterns.md](harmony-patterns.md) 中的注册模板实现；只追加可实例化、可赋值、未重复的类型。

## 验证顺序

1. 目标子类能被插件程序集加载，且基类与编辑器当前字段类型一致。
2. `GetAllChildTypes` 的结果实际包含该子类；目标重载和补丁命中有日志证据。
3. 在编辑器创建实例，保存，关闭并重新打开；检查字段值和具体子类类型都恢复。

列表 UI 或 RTEditor 窗口的细节只在任务涉及它们时读 [editor-extension.md](editor-extension.md)。保存失败时追序列化对象图和 ES3 注册，不能把“列表中可见”当作持久化成功。当前 DLL 或运行结果与本卡不同时以其为准。
