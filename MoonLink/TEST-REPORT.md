# 0.13.0 当前交付

先读 STATUS-0130.md、FACTORY-0130.md 和 WEEKEND.md。以下旧版记录仅供追溯。
.NET SDK 8.0.408 新目录构建。dotnet run --project Tests 独立 281 项，引用元数据复跑本地版累计 314、多人成员版累计 328，计数有重叠。两版 Release 各零错误，均有两条 MSB3277（System.IO.Compression、System.Net.Http），186 条引用相同。CheckCanvas 零警告零错误。参见 verification.log 和 resolved.txt。没有加载游戏 DLL 或执行真实房间、设备测试。新增 Core/Relay.cs、Tests/RelayCases.cs、Game/FrameFallback.cs，交接从 Game/Link.cs 的 TickLink 与 Incoming 开始。

# 0.12.0

SDK 8.0.408，干净目录使用 Verify.cmd、VerifyPair.cmd 等价 dotnet 命令。纯逻辑 273 项，本地含逻辑与元数据 306 项，多人含逻辑与元数据 318 项，计数重叠。两套 186 条引用清单一致。各有两条 MSB3277，涉及 System.IO.Compression、System.Net.Http，无直接依赖，需验证加载。CheckCanvas 零警告。详见 verification.log 和 resolved.txt。RecoveryCases 覆盖补发次序、去重、授权、租期回执复位和系统输入；FactoryCases 覆盖来源与扩展工厂标识；NativeChecks 只读游戏及插件 PE，不执行游戏 DLL。未启动 Windows 游戏、网络或音频设备。下文为历史。

# 0.11.0

同批六卷 7zz 校验通过，13290 文件。SDK 8.0.408，干净目录执行 Verify.cmd 及 VerifyPair.cmd 对应 dotnet 命令。纯逻辑 259 项，本地含逻辑与元数据 290 项，多人含逻辑与元数据 297 项，计数重叠。两套 186 条引用清单一致。各有两条 MSB3277，涉及 System.IO.Compression、System.Net.Http，无直接依赖，需验证加载。CheckCanvas 零警告。详见 verification.log 和 resolved.txt。未启动 Windows 游戏、游戏 DLL、网络或音频设备。下文为历史。

# 0.10.0 检查记录

.NET SDK 8.0.408，在干净解压目录运行 Verify.cmd、VerifyPair.cmd 等价 dotnet 命令。纯逻辑 245 项，本地版含逻辑和程序集元数据 275 项，多人版 279 项，三组有重叠。两版 Release 成功，各两条 MSB3277，System.IO.Compression 和 System.Net.Http，插件无直接引用，实际加载待测。CheckCanvas 成功无警告。两份 186 条实际解析引用清单相同。见 resolved.txt 和 verification.log。NativeChecks 静态读取 PE、解压钩子表并核对调用顺序，不执行游戏程序集。未测试真实 UGC、Windows、玩家网络或设备。以下为历史记录。

# 0.9.0 本轮验证

.NET SDK 8.0.408，干净目录执行 Verify.cmd、VerifyPair.cmd 的等价 dotnet 命令。逻辑 232 项；包含逻辑与 PE 元数据检查的本地版 259 项、多人版 261 项，均通过，三组有重叠。两个 Release 各有两条 MSB3277（System.IO.Compression 和 System.Net.Http），插件未直接引用，真实加载待测。CheckCanvas 零警告。186 条解析引用两版一致。见 verification.log、resolved.txt、Tests/RecoveryCases.cs、Tests/NativeChecks.cs。没有运行上传的游戏 DLL、Windows 游戏、真实设备或联机房间。历史记录如下。

# 0.8.0 本轮验证

.NET SDK 8.0.408。全六卷 7zz 测试和解包通过。干净解压执行 Verify.cmd 和 VerifyPair.cmd 等价 dotnet 命令。纯逻辑 202 项，本地含元数据 229 项、多人含元数据 230 项，三组有重叠。Release 均成功，各有 MSB3277 两条，涉及 System.IO.Compression 和 System.Net.Http，插件无直接引用，运行时绑定待测。CheckCanvas 编译无警告。两套 186 条引用清单逐字相同。见 verification.log、resolved.txt。测试只读 PE 元数据，未启动 Unity、网络房间或麦克风。

> 以下是 0.7.1 及更早的历史记录。0.8.0 当前范围、限制与入口见 [状态矩阵](STATUS-080.md)。

# MoonLink 0.7.1 验证记录
0.7.0 基线 SHA-256 a5ce0b1c84dd8615319cc4b70be6164525da20dbc3d6e000012220a826711f5a。基线内部校验通过。六卷解压成功 13,290 文件。Linux SDK 8.0.408，使用无 bin 和 obj 的源码 ZIP 干净解压后按 Verify.cmd 和 VerifyPair.cmd 等价 dotnet 命令验证。
- 184 项独立检查通过。Tests/InlineCases.cs 增加 20 项，覆盖历史合并、ID 去重、淡出、头像、身份和权限、反复提交、终态、两种传送方向投影、容量和退出清理。
- 本地与双端 Release 各 0 错误、2 条 MSB3277，涉及 System.IO.Compression 与 System.Net.Http，插件没有直接引用冲突程序集。两份实际引用报告一致，见 resolved.txt。CheckCanvas 0 警告、0 错误。
- 两种输出各通过 210 项（含 184 项）。Tests/NativeChecks.cs 用 PEReader 核对真实计时与关闭方法、插件 Update → SyncInline / RefreshHistory → Merge、OnGUI → DrawChat → InlineText、点击复核与原按钮回调，确认不存在 DrawCard。完整记录见 verification.log。
- 没有运行上传的游戏 DLL、Windows 批处理、Unity IMGUI 或联网客户端。静态调用关系不保证游戏运行时的命中、悬停、裁剪、计时更新或原版授权时机。验收见 WINDOWS-QA.md 最后一节。
