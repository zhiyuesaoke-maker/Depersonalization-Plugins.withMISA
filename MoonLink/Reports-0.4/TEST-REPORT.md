# 0.4.0 验证记录

原工程 0.3 的 ZIP SHA-256 为 b3e3893af21496eefb1714e1f3946931cb45ea66d520a18b1ba21517ed8aeabf，29 项文件校验通过。恢复原版引用后基线完整构建成功，两个 MSB3277 警告。继续原工程更新，压缩后在新的解压目录运行以下检查。环境为 Linux 云电脑和 .NET SDK 8.0.408，仅静态使用游戏程序集。

| 检查 | 实际结果 |
|---|---|
| dotnet run --project Tests | 72 项离线检查通过 |
| dotnet build MoonLink.csproj -c Release，指定 GameRoot 和 ReferenceReport | netstandard2.1 完整插件构建成功，0 错误，2 警告 |
| 同一 Tests 带原版 ImageConversion 模块和构建产物目录两个参数 | 共 82 项通过，包含上述 72 项及 10 项静态检查 |
| CheckCanvas 指向本批引用 | 0 错误，0 警告 |
| PEReader 检查 | mod.json 与产物入口类型一致，OnLoad 和 OnUnload 存在，输出目录中 DLL 只有 MoonLink.dll。原版调用证据见 verification.log 的 STATIC 行 |
| Windows 实机、QTE、IME、笔尖、房主与双端联机 | 未执行，步骤见 WINDOWS-QA.md |

## 引用解析与冲突

References.targets 在 ResolveReferences 后对 ReferencePath 逐个计算 SHA-256，原始结果在 resolved.txt。另用 dotnet msbuild -t:ResolveReferences -getItem:ReferencePath 取实际路径，对 184 个文件独立复算哈希并逐个比对，全部一致。reference-paths.txt 中仅用 $(GameRoot) 和 $(Dotnet) 代替绝对路径。原版主要程序集 Project.Scripts.Runtime 的身份版本为 0.0.0.0，故以 SHA-256 区分批次。运行 Verify.cmd "本机引用根目录" 可重新生成 resolved-local.txt。

| 程序集 | SDK 选中身份版本 | Project.Scripts.Runtime 请求 | 游戏根同名文件身份版本 |
|---|---|---|---|
| System.IO.Compression | 4.1.3.0 | 4.2.0.0 | 4.0.0.0 |
| System.Net.Http | 4.1.2.0 | 4.2.0.0 | 4.0.0.0 |

两个冲突均为 MSB3277，MSBuild 优先使用主引用。verification.log 同时列出游戏根同名副本的哈希和 MoonLink 的直接 AssemblyRef。MoonLink 未直接引用这两项，没有复制或替换系统库、压制警告或添加重定向。运行时依赖仍需由对应游戏客户端验证。

## 不可推断的事项

测试未启动游戏，也未执行原游戏或上传档案内的程序集。原生笔迹共享沿用游戏的用户操作流程。模拟授权、事件去重和本地草稿撤销均无法证明双端同步，特别是逐笔网络撤销与接收端白块仍未实现。SHA256SUMS 列出除自身外的所有文件，ZIP 哈希随交付消息发送。
