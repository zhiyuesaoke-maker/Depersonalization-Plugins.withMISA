# 0.13.0 当前交付

先读 STATUS-0130.md、FACTORY-0130.md 和 WEEKEND.md。以下旧版记录仅供追溯。
.NET SDK 8.0.408 新目录构建。dotnet run --project Tests 独立 281 项，引用元数据复跑本地版累计 314、多人成员版累计 328，计数有重叠。两版 Release 各零错误，均有两条 MSB3277（System.IO.Compression、System.Net.Http），186 条引用相同。CheckCanvas 零警告零错误。参见 verification.log 和 resolved.txt。没有加载游戏 DLL 或执行真实房间、设备测试。新增 Core/Relay.cs、Tests/RelayCases.cs、Game/FrameFallback.cs，交接从 Game/Link.cs 的 TickLink 与 Incoming 开始。

# 0.12.0 周末多人联调

以 STATUS-0120.md、FACTORY-0120.md、WEEKEND.md 和本轮 verification.log 为准。频道 room120，须所有端一致。Core/StaticMedia、Checkpoint 定义显示标签、批注补发和采集白名单。Game/FactoryAssets、StaticLabels、Assets 负责发布、显示、撤销和限额。Game/Link 与 Recovery 处理房主补发和图片权限，Talk、WinMic 负责设备授权。未连真实玩家。后续排查先区分未授权、来源不一致、原生图已存在、目录未送达和未找到 UI。旧版交接如下。

# 0.11.0 周末多人联调

当前入口见 STATUS-0110.md 与 WEEKEND.md。源码和测试包分开，禁止混装旧版本。Core 负责协议和纯逻辑，Game/Link、NativeChoice、FactoryAssets、PartyAdapter、Talk 与 Recovery 对接实际游戏。变更频道时同步更新双方版本与握手头。继续优先收集多人回执、UGC 补图和交易确认的实测结果。下文为历史。

# MoonLink 0.10.0

当前构建入口和逐项交接见 [STATUS-0100](STATUS-0100.md)。另见 [Windows 验收](QA-0100.md) 和 [构建记录](TEST-REPORT.md)。下文仅保留历史版本信息。

# 0.9.0 当前说明

请先读 [原设计状态和构建入口](STATUS-090.md)、[实机验收](QA-090.md) 和 [验证记录](TEST-REPORT.md)。以下是历史版本记录。

# MoonLink 0.8.0 Windows 源码

先看 [本轮矩阵](STATUS-080.md)、[测试](TEST-REPORT.md)、[实机验收](WINDOWS-QA.md)。以下旧版段落仅供追溯。

解压 MoonLink 与 Echo4 同级。使用 .NET 8 SDK，Windows 命令提示符在 MoonLink 下执行以下命令，将路径换成含 UnityEngine.CoreModule.dll 与热更新目录的同一引用根。

    Verify.cmd "D:\GameRefs\反编译源码_最新"
    VerifyPair.cmd "D:\GameRefs\反编译源码_最新"

默认本地版 bin/Release/netstandard2.1，clientOnly 为真。多人版 bin/Pair/Release/netstandard2.1，clientOnly 为假。两个版本二选一。Entry.OnLoad 是插件入口，联机页加入是协议入口。配置仍为 v2，授权、语音设备和临时限速不落盘。没有安装游戏文件、发布工坊或运行游戏 DLL。运行时仅依赖游戏已有组件和 Windows 系统 winmm.dll，未附第三方音频库。

> 以下是 0.7.1 及更早的历史记录。0.8.0 当前范围、限制与入口见 [状态矩阵](STATUS-080.md)。

# 月联 MoonLink 0.7.1 · Windows 源码与验证记录

**0.7.1 已用所供同批引用构建，尚未在游戏中运行。** [小工具说明](TOOLS-0.5.1.md) · [测试记录](TEST-REPORT.md) · [隔离验收](WINDOWS-QA.md)。Reports-0.4 仅是 0.4 历史记录。NATIVE-0.4.md 和 CHANGELOG-0.3.md 保留当时的静态证据和限制。

小工具入口为设置 → 月联 → 小工具。标点默认关闭。网络规则、投票、远程物品交互和标点分享在默认版未启用。

在游戏设置 → 月联 → 线索板勾选扩展，保存并关闭后通过游戏本来的入口打开线索板。原生工具栏使用原生画笔与原生共享规则。设置页的「进入本地线索板」打开独立草稿，Ctrl+Z/Y 只在草稿内有效。

工程与 Echo4 同级。唯一交付物是源码和验证记录，不含可直接安装的二进制。开发机 .NET SDK 8.0.408。目标为所供「反编译源码_最新」六卷对应的 4.0 系列 HybridCLR 接口，未核实发行小版本。不要混搭不同热更新批次。

## 0.7.1 请求行
见 [INLINE.md](INLINE.md)。仅调整请求在 MC 消息历史中的展示和点击处理，两种输出均为 0.7.1，保留 0.7 配置和双端线协议。

## 0.7 新入口与接手顺序
先读 COOP.md 与 WINDOWS-QA.md 末节。设置 → 月联 → 联机有六个独立开关，默认均关闭。聊天组队请求行跟随 MC。Game/PartyAdapter.cs 读取公开状态，Game/PartyView.cs 负责 HUD 和手动导出，Game/InlineChat.cs 负责请求行。Core/Party.cs 保管本次会话。Game/Link.cs 分本地与 PAIR 两种编译，后者使用 Core/Pair.cs 与 Consent.cs。未修改 ECHO、AIMCP、存档或真实安装。
下方命令默认构建本地版。新增同批 Unity.Netcode.Runtime.dll、Unity.Collections.dll 静态引用。双端版用 VerifyPair.cmd "同批引用根目录" 或在 build 追加 -p:PairBuild=true，输出 bin/Pair/Release/netstandard2.1。不要把根目录的本地 mod.json 复制到双端产物，不要混装。双端必须通过游戏匹配，不改原版检查结果。

## 从解压目录构建

在 MoonLink 目录用 PowerShell 执行

```powershell
dotnet run --project Tests
$root = (Resolve-Path '..\..\..\喵法源代码\反编译源码_最新').Path
dotnet build MoonLink.csproj -c Release "-p:GameRoot=$root"
dotnet run --project Tests -- "$root\UnityEngine.ImageConversionModule.dll" "bin\Release\netstandard2.1"
```

第一行无需游戏引用。也可把 $root 直接设为完整引用根目录。热更新目录下需要 Project.Scripts.Runtime、Project.Data.Runtime 等 Project.*.dll。根目录放同批 UnityEngine*.dll（含 UI、IMGUI、ImageConversion）、TMP、Project.Plugins、Sirenix、MemoryPack.Core、Steamworks 、StandaloneFileBrowser 和 UniTask，准确名称见 csproj。找不到类型时检查大小写及是否仍有 .bytes 后缀。0.7.1 构建时的 MSB3277 涉及游戏引用与标准库的 System.IO.Compression 和 System.Net.Http，保留两条警告，未强行替换系统库。缺少 SDK 则先安装 .NET 8 SDK。

仅在授权的隔离客户端把 bin/Release/netstandard2.1 内 MoonLink.dll 和 mod.json 一起放 Mods/MoonLink，重启看 Player.log 中 [MoonLink] 0.7.1 local。卸载时移除此隔离目录。未动任何用户安装。无外部运行包、附带字体、编解码器或第三方二进制。构建和测试使用 .NET SDK，Unity 与游戏由本机提供。

## 当前可测入口及局限

- Game/Entry.cs 对接 IProjectXModWithContext。按原版 PrefabSingleton 的 HasInstance 和 IsOpen 判断 UIGameSetPanel、UINetChatPanel，在窗口打开时叠加左上齿轮。未找到专用设置页注册 API。Game/View.cs 和 Layout.cs 是白色 IMGUI 面板与参数适配。没有改动原生页面或全局输入。需在 Unity 检查中文字体、层级、缩放、鼠标穿透及输入焦点。0.3 增加了指针遮罩，仍需隔离客户端检查输入。
- ICatalog 分列 Steam 缓存的订阅位与本地启用偏好，以及 RuntimeModLoader 已加载代码的版本与 clientOnly 判定。二者没有可靠一一映射。排除项按来源 ID 保存，不能据此推断相同资源的跨来源归属。不会修改任何模组状态。工坊缓存未初始化时可能为空。
- 在游戏设置或展开的原生聊天左上角点齿轮，聊天页开启 MC。通过原版接收事件标记到达时间，从原版列表回填至多最近 500 条再筛选，切换频道刷新，原生表情以占位文本呈现。旧消息仅展开时可见，新消息约 8 秒渐隐，连续发送先淡出旧消息。展开滚轮上翻暂停跟随，可回到最新。顶部横条移动，缩放随设置。本人别名明确标注，保留真实姓名和 ID。按发送者 ID 在末条绘制已加载的同房头像，本人上传头像优先。原生详细输入框上方的表情按钮委托原版选择器，原生发送逻辑不变。可选系统像素字体和局部隐藏原生消息，交互列表可能仍重复。未实现跨端显示及超过 500 条的分页。
- Game/Art.cs 在聊天页选择本地头像或 12 个卡片之一并替换。通过游戏自带 SFB 打开单选对话框，不传文件。仅接受静态 8 位 RGB/RGBA PNG，拒绝动画、压缩文本、ICC 配置、超限尺寸与 CRC 错误。验证后由 Unity 解码并核对尺寸，再写固定槽位。非完整 PNG 规范解析器。卡片仅选择预览。若 Windows 原生文件选择器依赖缺失，可在游戏关闭时按下述固定名称放图，启动时读取。
- Core/Preferences.cs 在 context.Paths.PersistentDataDirectory 下 MoonLink/preferences.txt 保存。首次保存创建目录。版本 1 Nickname 迁移 Alias，版本 2 原子替换并留 .bak，未知格式只读。别名最多 39 UTF-16 单元，保留原名和 ID。Game/Art.cs 仅从同目录固定文件名读本地真彩 PNG，avatar.png 或 sticker1.png 至 sticker12.png。小于 524288 字节，边长至多 1024，纵横比至多 6，只放本人可信图片。未验证 IL2CPP 对反射方法与字段的保留。
- 同步页保存独立限速、类型和策略。动态列表来自 ResFactory 类名，部分中文映射，不等于允许传输清单。语音页设置完后可点全屏预览自己、区域或全房图标。模拟位置、填充、发光与静止效果，不读取音量。拖动自己的图标后保存千分比坐标。头像与聊天是占位示例。设备名称仅在按下同意后通过 Windows WinMM 查询，最多各 64 个，名称可能被系统截断。不会打开设备、持久化名称、推断回环设备或自动选择。撤销、切页、关闭、失焦、网络阶段变化、卸载均复位。尚未实现设备绑定、音频、原生角色挂点及快捷键。

## 原生适配核查点

- 以本批 UINetChatPanel.cs 的 _chatMessages（78–108）、ApplyChannelSelection（2264）为依据。Game/Entry.cs 仅读取 _currentChannel，房间取 RoomChatHistoryList，游戏取 GameChatHistoryList 并保留通知，其他阶段清空。字段不可用时游戏内浮层停止显示。根据原版 OnReceiveChatMessage 和 OnStageChange 订阅，OnDisable 退订并清空缓存，OnDestroy 销毁本地纹理。
- 输入框在展开和设置关闭后延后至 LateUpdate 聚焦，避开其他输入、快捷消息及表情窗口。原版 Button_Expression（约 150 行）打开选择器，原版 3046 行使用空文本独立发送。须在隔离客户端确认 IME 草稿、DeckKeyboard、遮挡、窗口坐标、频道快速切换和表情关闭后的焦点。UINetGameRoomPanel 未加入新网络事件。
- Tests 以 PEReader 静态检查 _currentChannel、Button_Expression、InputFieldPro_DetailChat、IsOpen、OpenFilePanel 和 LoadImage 签名。没有加载或运行用户 DLL。WinMM 查询和 SFB 对话框仍待 Windows 实机确认。Verify.cmd 无参数跑核心测试，传引用目录时再构建并查元数据。

## 第二阶段接口与安全边界

Core/Session.cs 的 Offline.Available 固定 false。Simulation、HostChoice、VoiceGate 只用于独立测试，没有游戏发送入口。当前声明 clientOnly 仅适用于此无启动补丁、无协议依赖、无序列化扩展的本地组件。协议功能须独立评审并拆包，不继承本声明。双端版另行编译，使用 ModContext.Network，详见 COOP.md。未使用聊天、效果或任意 RPC 传输。

- 未来官方适配器需分别绑定会话和游戏 room，原版匹配成功、版本能力一致、房主与双方明确同意才可协商。离开、取消、变更成员或权限即失效。主机策略仅模拟三选一，未接入入房提示。临时选择只能进会话，明确保存才写本地。不得同步别名、排除项、设备授权或键位。
- 仿真由本地提供可信资源描述，校验房间、版本、所有者排除、类型、ID、长度和 SHA-256，仅限 RGB24、单声道 16 kHz PCM16 和单字节策略枚举。内存 FIFO 32、缓存 16、分向令牌累计、拒绝返回 false。摘要不证明来源。未实现真实身份认证、分片、超时、按项失效、缓存淘汰或完整静态表解析。Walk 有界去重，尚未接角色卡与道具、Buff、特质增量事件。大集合须二次确认。未实现程序、插件传送、热加载和实验适配，插件差异只能提示手动安装。
- 真实语音须先有合法通道与官方按键注册，检查 Q/V 冲突并可改。区分区域与全房的接收和发送授权。麦克风、系统声音分别显式授权，常开再确认范围。显示实时输入来源，提供立即静音。设备更改、失焦、离房、卸载均停止、清缓冲并撤回授权。后续需有界抖动队列、限流、回声控制、依赖许可复核。尚无这些运行服务，不得将仿真布尔值当成权限凭证。

## 验收

verification.log 记录 0.7.1 的离线测试、独立编译与完整工程构建。当前 resolved.txt 由 References.targets 按 ReferencePath 输出。运行 Verify.cmd "游戏引用根目录" 可生成 resolved-local.txt。可用 dotnet build CheckCanvas -c Release -p:UnityRoot=引用目录 独立编译画板、Windows 查询代码与领域层，该目录需含 UnityEngine.*.dll。Tests/Program.cs 用临时目录与 mock，不执行游戏 DLL。带两个参数时还检查元数据、入口和输出目录。下一步隔离客户端验证设置开关与存档无关、重启偏好、原生聊天和表情独立、切换频道及房间不残留、超限图拒绝、卸载无重复订阅、无网络与设备访问。获得授权后另测无插件端兼容。未进行 Windows 游戏启动、真实房间、麦克风或音频测试。

## 0.6 命令交接
先读 PROJECT-SPEC.md。设置 → 月联 → 聊天开启 MC，展开原版详情聊天。建议先点击「/ 命令」验证独立编辑器。Game/Entry.cs 负责阶段、生命周期和每帧绑定，Game/CommandBar.cs 监听原生 TMP 输入变化，独立 TMP 子控件收集命令，Game/View.cs 提供入口、名字点击和提示音试听。Core/Commands.cs 无 Unity 依赖，Travel 仅供 Tests/CommandCases.cs 离线验证。不注入网络或启动补丁。新增 ChineseSlash 和 WhisperTone 沿用 v2 配置反射读写。默认版未接私聊，双端版仅作隔离测试，不要使用敏感内容。

Windows 实机优先检查子控件激活、原版发送按钮与同帧键盘事件、中文 IME 和 Esc。监听器只针对详情输入框，原版快捷话术、虚拟键盘和其他插件直接写入不在拦截保证范围。场景或阶段更换卸载监听器并清空命令历史，关闭编辑器恢复原框。消息正文不写入命令历史，最多 32 条语法或非私聊命令。候选来自游戏内玩家快照，未适配大厅昵称。后续应把可信身份和已确认回执交由正式传输适配器提供。

## 0.6.1 交接
先读 SETTINGS.md、PROJECT-SPEC.md、SESSION.md。原版同批 Code/Project.Scripts.Runtime 的 UINetChatPanel.cs 44、2354–2361、5403–5418 分开提供简聊列表、详情滚动内容、输入框和按钮。UINetSimpleChatListElement.cs 644–656、871–877 管理逐条 CanvasGroup 淡出。Game/ChatPresentation.cs 不碰单行和动画，只给无现有组、无 Selectable 的消息根加自有 CanvasGroup。关闭、失焦、换视图或卸载时先恢复再销毁。若树内有交互项则保留原版。开关默认关，列表渲染缺失时请关闭。与原版可能不同步，例如通知和表情。
头像每半秒从 Game/ToolsAdapter.cs 的同房快照取一次，按发送 ID 匹配，跳过 packed 图集和缺图。字体只查询本机，卸载释放。Game/CommandBar.cs 追加详情 onSubmit 保护，对应原版 193、223–255、4069 的延帧读取，保留原版监听。斜杠前空白也进入独立编辑，顿号须首位，组合串和原版 IME 阻塞取并集。Esc 仍可触发原版 697。MOD_Entity_Hero 439、962–975 的附近触发状态和 InputSystemManager 2419 的物品键用于额外让出 E。未发现独立 QTE 保证。
Game/WindowsDrop.cs 只在按钮点击后创建独立临时 STATIC 窗口和消息线程，不接管游戏窗口。Win32 拖放与 Unity/IL2CPP 兼容待测。为方便切换文件管理器，主动拖放时允许失焦，30 秒截止接收；回到游戏才显示路径确认。切换阶段、关闭详情、禁用快捷图片、打开命令、卸载均取消。非拖放时失焦清预览。没有针对游戏窗口的全局拖放监听。
