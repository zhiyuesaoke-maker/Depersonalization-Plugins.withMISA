# 月联 0.13.0 · 原设计逐项交接

基线为 0.12.0 源码，SHA-256 为 a38df7f3ff680b3e957bffa86979252c0e630dbac92c4083cdcf21b4ffa22043。原项目增量，配置继续用 v2。此文优先于历史资料。下表“接入”表示存在实际代码调用和静态验证。没有运行游戏、真实网络房间或声音设备。未核实的运行能力不能当作已验收。

## 构建和入口

解压后把 MoonLink 放在 Echo4 同级，使用 .NET 8 SDK。在 MoonLink 目录的 Windows 命令提示符中运行以下两条命令，引用根包含热更新目录与 UnityEngine.CoreModule.dll。

    Verify.cmd "D:\游戏引用\反编译源码_最新"
    VerifyPair.cmd "D:\游戏引用\反编译源码_最新"

本地版 bin/Release/netstandard2.1 使用 mod.json。多人版 bin/Pair/Release/netstandard2.1 构建时将 pair.json 写为输出目录的 mod.json。不要混装。实际使用从 Entry.OnLoad → Panel.Update / OnGUI 进入，设置页、房间大厅、展开聊天有齿轮。私人游戏中开启 MC 后，在联机页由房主授权，再由各成员自愿加入。通讯使用 room130，双方须同版本。主机可读转发内容，私聊无端到端加密。

## 状态矩阵

|原设计|实际接点|证据|尚未完成或需核验|
|---|---|---|---|
|① 订阅、启用、无视|NativeMenu.Gear、View、Entry.Catalog、AssetEntry.Allowed。大厅按名称或 ID 搜索折叠列表，显示工坊和代码项。普通排除阻止主动发布、自动请求和自动补图，仍可手动单次请求；硬排除同时禁止手动请求|FactoryCases、Program、NativeChecks|仅控制可选分享，不能把共同安装模组改为 clientOnly。官方 UGC 设置与校验保持原样|
|② MC 与设置|NativeMenu、View、Flow、ChatPresentation。齿轮按设置菜单、大厅名框、详细聊天根定位。白色面板、页签下划线、滑入与悬停。Name 点击按唯一名、引号或 ID 补全，别名带真实姓名提示。单流聊天、行内组队请求、末条头像、淡出、历史滚动、缩放和宽高|CommandCases、InlineCases、MeshCases、NativeChecks|最近 500 行，附加行最多 150。原生列表含可操作子节点时可能重复。字体来自系统。输入法、遮挡、头像锚点须实机核对|
|② 图片与表情|Art、QuickArt、WindowsDrop、WindowsPng、Flow。头像底边等比，PNG 小于 512 KiB，边长至多 1024，高宽比至多 6。滚动 12 槽，聚焦时 Ctrl+V 和卡片拖放，外部拖放使用临近输入栏的临时窗口并确认。原生表情走原按钮|InputCases、MeshCases|未直接接管游戏窗口的系统拖放事件。别名和自定义头像需本人发起。表情图内存缓存最近八张|
|③ 主机配置与策略|Link、Assets。频道首次握手提议上下行和策略，本机、临时、明确保存。默认上下行 128 kb/s，可分类限速。一次性需另行确认，按需含缺图请求，自动按本人角色数据扩展|RecoveryCases、Program、NativeChecks|提议不自动开启接收。限流采用允许突发的文件预算，不包含服务器中转、语音和控制消息|
|③ 真实 UGC 工厂|FactoryAssets、Origin、Assets。读取实际激活且安装完成的工坊项目、当前生效的十三类记录（详见 FACTORY-0130.md），核对来源和文件边界。读取 PNG 和 Buff 效果短 WAV。自动遍历本人道具、特质、Buff 及可静态确定的物品变更依赖。缺失时在原生 UIItemElement 、UIItemManagementBuffElement 和 HUDBuffElement 补空图，退出时只撤销本插件设置的图|FactoryCases 覆盖根目录、归属、循环、边界；NativeChecks 验证编译后调用|实际 UGC 的 SourceId、CachePath、资源键格式和原生 UI 层次需真机验证。仅内存、图集、非文件键、来源不明时不导出。不覆盖已有贴图。仅部分 UI 动画帧，未覆盖骨骼、完整音频库、通用玩法配置表或所有工厂映射|
|③ 自备目录与代码|AssetEntry、Parcel、VersionHints。保留 Share 目录，可选静态 labels、PNG 和短 WAV。版本只提示 ID 与版本，用户从可信渠道手动安装|RecoveryCases、MeshCases|不注入静态标签到游戏规则，不传可执行程序，不热加载或自动适配|
|④ 语音|Talk、WinMic、WinSpeaker、Speech、Pair。区域 Q、全局 V，按住、单击、指定范围常开；重新绑定字母、F1–F12、鼠标侧键，过滤已知冲突。明确枚举和确认实体输入，默认输出、无或指定输出。本人图形、位置、大小、动效和常驻发送提示；他人聊天与可见角色上方图标。失焦、切区、退出、设备变化停止|合成 PCM、乱序、失效、丢帧、ScopeGate、NativeChecks|未实测 WinMM。仅支持明确勾选并确认的立体声混音类输入，按住发送。没有默认自动选麦、任意扬声器回环或回声消除。输入“无”不采集。80 ms 分块和四帧队列可能断续。按键与第三方冲突、角色遮挡和状态栏坐标待测|
|⑤ 原生板与批注|NativeBoard、InkSurface、Recovery、BoardJournal、BoardShare。在原生 Draw Viewport 下，彩色批注模式空格左拖可平移至各轴 ±64000，回中心复位；原笔模式保留原生抓手。RGB、B/E、整笔及分段、范围圈、Ctrl Z/Y 限本人批注，右键自由和右下角等比缩图，白块和删除、迟加入及缺口重传|BoardCases、RecoveryCases、NativeChecks|有限扩展，仅平移批注及图层，不扩写原版文档。每作者 384 条、四图，全板十二图，撤回 32 步。作者在线保有记录时可补发，增加三方同意的房主内存补发，仅在线同区。切区或原作者离会清理。未实现无限原版画布|
|⑥ 快捷交互|RoomRule、TimerRule。正式 ModHooks 前缀只在私人房主端调整后续多人节点倒计时入参。全员主动确认同一提案，收到生效回执，撤销或超时恢复原版|FactoryCases 覆盖缺席、重复成员、过期、撤销、改比例。NativeChecks 从游戏 DLL 元数据读取真实织入表并检查原生调用顺序|0% 传入 0 秒，能否同帧触发由游戏决定。已经启动的计时不追改。尚未实测节点复制、断线回执和其他插件共存|
|⑥ 其他工具|ToolsAdapter、Markers、Toolbox。授权后同区标点、每人 5 个、0.5 秒间隔、3–7 秒、边缘指示、同室成员头像|ToolCases、ScopeGate、同批静态源码|个人免等待、弃权未开启。同区给予索取走下文原生选项。无用户默认音效。QTE 由原生焦点及控制权守卫，需实测|
|命令与请求|Commands、CommandBar、NativeMenu.FocusMember、InlineChat。定向私聊、回复、补全、中文顿号与原生组队行内响应。/team quit 打开本人面板并尝试聚焦离开按钮；/team kick 唯一解析后仅队长尝试聚焦目标的可用交互按钮，不自动决定|CommandCases、FactoryCases、InlineCases、MeshCases、NativeChecks|最终点选由原生界面完成。/team invite 交给原生回调，join 仅响应唯一待处理的本人邀请。TPA、TPAHere、撤回及 back 保留解析和离线倒计时，真实传送和 givehost 关闭|
|六项体验|PartyAdapter、PartyView。队友状态、区域导航、公开骰点、任务协作、战斗 HUD、脱敏诊断|PartyCases、NativeChecks|依赖公开界面，未提供未知丢包重传数据，未开启全量抓包|

## 真实工厂操作与边界

以 FACTORY-0130.md 为准，列出 36 类中 13 类的发布读取和消费范围，另 23 类只做自备目录。包括特质、职业、神话物品单一名称 schema，战斗技能图标、联机表情、Buff 结束音、公共战斗短音、伙伴及关系技能图像。按需、自动、撤销、上限和隐私限制详见该表。所有游戏运行项待实机验收。

## 原生授权复核与限制

RuntimeModLoader 776、920 与 CodeModNetworkManifest 96 表明分配通信对象与豁免匹配是两套机制。只有明确 clientOnly 且无 IL 补丁的本地构建使用该声明。多人版需要共同安装，本轮没有验证带插件与未装成员混排。正式通道定向发送，不改匹配结果。

MOD_Entity_MultipleAreaNode 1752–1782、1858–1881、1906–2026 中，服务器正常读取 MultipleConfirmedWaitTime。前缀只调整五参数 UpdateAreaState 的最后一个浮点值并始终允许原方法运行。原方法重新取人数，检查参与、执行者和触发条件后才启动计时。没有替换 CheckPlayerCount。需所有非移除席位在线、玩家名单相等、各自通过身份握手并明确同意，授权每两秒续期，超过 4.5 秒失效。更换成员、离线、退会或修改比例使规则失效。撤销有网络传播时间。插件卸载和退会解除自有钩子。

个人豁免涉及多人节点参与人数与执行者权威；没有发现允许将个人排除同时保持原版任务参与语义的契约。UINetVotePanel.TrySyncVoteAsync 与 UINetPollVotePanel.ServerSubmitPollSelection 按票数和候选提交，Button_Skip 不代表个人弃权。NetworkVoteSystem.CalculateVoteResult 和 ServerCompleteVoteCheck 没有已验证的个人空票结算。NetworkMapSystem.RegisterMapChangeEvent 只提供地图变化通知，没有核实同时验证位置、碰撞、接受和回滚的传送事务。NetworkLobbyRoomSystem.ClientLeaveRoomAsync 与 NetworkTeamSystem.ServerSetCaptain 不提供游戏服务器迁移。保留禁用。退队及踢人仍需在原生面板核对操作。

## 0.11 新链路

* Game/NativeChoice.cs 使用同区真实角色 BattlePlayerRole.GetOptions(me,false)，仅取唯一未锁定且未被占用的目标选项，重查 IsInteractionAvailable。只使用自身角色。房主通过本次频道能力位 128 开放，客机不得自报此位。口袋另需双方位 8。能力心跳约两秒，撤回传播有延迟。已交给游戏的操作由游戏继续管理。口袋可在同区尝试，不保证任意距离可用。
* NetworkRequestSystem.CanInteract 检查双方忙碌和战斗。verification.log 的 OPTION 对应原生异步回调，含 CheckRoleInRoom、PlayerGiveItem、PlayerRequestItem、RequestJoinTeam。AUTH 显示选物前 CanTradeBetween。NetworkTradeSystem 1071、1513 还会检查调用者控制权、交易双方及 IsValidTradeSelection，344 起核对物品和数量。NetworkTeamSystem.ServerRequestJoinTeam 1157 起检查队长控制权并创建目标决定。join 只走 InlineChat.Decide 的原生同意按钮，不替别人决定。未在游戏中观察成交或入队。
* 私聊 W 带随机令牌和双方身份摘要，主机重查来源、目标与当前成员，接收端再核验并返回 Z。仅收件人消息流接收后确认，10 秒无确认显示未确认。属于应用回执，无法证明已读，房主仍能读取。MeshCases 通过多对 Pair、Route、Delivery 和 Parcel 实例验证转发、回执、旧座位、重放与末片丢失，不运行 Unity 或实际网络。
* 初次握手可在 35 秒窗口重试，已连接后超时需重新加入。断房及切换世界清理贴图、语音和权限。可选 HUD 读取异常与通道分离。发送轮转服务各成员，工厂资产每片核对描述及哈希，最终回执丢失可重回，不重复安装。原生图标仅补可见空槽，跳过蒙版道具和已覆盖图像。计数在同步页。需 Windows 验证 MonoBehaviour、回调、字体与实际声音。

## 0.13 差异与证据边界

- RuntimeModLoader 776 与 CodeModNetworkManifest 96、437 按 clientOnly、IL 补丁、标识、版本和哈希决定匹配。本地 org.paper.moonlink 仅按无启动 IL 的本地声明使用。org.paper.moonlink.pair 必需共同安装，不能和仅本地版或旧版组成此频道。拒绝实况待测。
- ModNetworkChannel 77、87、123、129、344–371 注册频道，客机上送，房主逐席发送，单包上限 262144 字节。Game/Link 把房主身份纳入会话。新席位由房主分配绑定本次加入的票据。客机提交目标票据，房主通过原生 sender 与 Pair 核验，再换成来源票据，仅单播目标。票据不是密钥。离席通知清理媒体、待回执、头像及批注。租期到期清理，频道结束须重新授权。Core/Relay 与 Tests/RelayCases 独立运行协议对象，未模拟 Unity 调度或 Steam 网络。
- 目录换版、撤回接收能力清掉相应工厂发送队列，不丢普通表情；临时配置能主动恢复。只提议限速及策略，类别授权、设备、同意与玩法不随配置启用。请求行姓名沿用 Whisper，聊天收起不可点击。诊断自愿开启。
- 资源详见 FACTORY-0130.md。验收按 WEEKEND.md。尚无 Windows 游戏证据，尤其须检查 UI 池复用、加载时序、区域切换及断线重入。此前缺少授权路径的功能维持限制。
