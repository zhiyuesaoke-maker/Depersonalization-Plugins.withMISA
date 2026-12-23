# MoonLink 0.10.0

当前构建入口和逐项交接见 [STATUS-0100](STATUS-0100.md)。另见 [Windows 验收](QA-0100.md) 和 [构建记录](TEST-REPORT.md)。下文仅保留历史版本信息。

# 月联 Windows 0.9.0 增量交接

基线 0.8.0 完整 ZIP 的 SHA-256 为 0d00d357b10cefc79e954e60e4ad5c98feb1ffd8944bef6ca78948be3e2e270d。原项目、配置 v2、两个构建和原版匹配机制保留。本页优先于历史资料。所有游戏入口都还需要 Windows 验收。

## 接手与运行

解压 MoonLink 到 Echo4 同级。在 Windows 命令提示符内进入 MoonLink，安装 .NET 8 SDK 后执行以下两条命令。引用根应包含 UnityEngine.CoreModule.dll 和热更新目录。

    Verify.cmd "D:\游戏引用\反编译源码_最新"
    VerifyPair.cmd "D:\游戏引用\反编译源码_最新"

本地版 bin/Release/netstandard2.1 保持 clientOnly。多人版 bin/Pair/Release/netstandard2.1 的清单要求匹配。只取同一输出目录的清单和插件，版本二选一。不要混用 0.8.x。Entry.OnLoad 加载 Panel，Update 进入 RefreshParty 和 Pump。玩家从设置 → 月联 → 聊天开启 MC，在私人游戏内进联机页，房主主动授权后各人选择加入。房主可读中转内容，私聊无端到端加密。房主自己无需与两个客机同区才能转发二人之间的同区消息。

## 需求 → 接点 → 已核验证据 → 剩余项

|需求|代码接点与当前行为|验证|限制|
|---|---|---|---|
|① 订阅与分享偏好|Entry.Catalog、Preferences、AssetIndex。显示工坊订阅、启用、已加载代码项和 clientOnly，普通排除与硬排除均阻止自备目录分享|Program、RecoveryCases 硬排除和真实临时目录|不修改官方校验。只排除可选内容，没有大厅专用折叠清单|
|② MC 与消息|View、Flow、InlineChat、CommandBar、ChatPresentation。齿轮、统一历史、头像和别名提示、行内原生请求、聚焦、历史滚动、淡出、拖动、缩放、宽高、系统像素字体|InlineCases、CommandCases、MeshCases、入口 IL|最多 500 行，附加历史 150 行。原生列表含交互控件等情况仍可能重复。未测分辨率与输入法|
|② 图片|QuickArt 12 槽，每屏六张可滚动。聚焦且无组字 Ctrl+V，卡片拖到原生输入框，外部 PNG 用临近聊天的临时 Windows 窗口确认。原生表情按钮和工厂读取保留|InputCases、MeshCases、PNG 大小与 CRC、元数据|外部拖放未直接挂接游戏窗口。头像、表情和聊天别名在本人显式选择后分享。小于 512 KiB，边长至多 1024，高宽比至多 6|
|③ 主机配置|Link 首次握手向客机提议上下行和资源策略，通过聊天提示到联机页选本机、临时、明确保存。Assets.Rates 总限额和图、音、标签分限额，默认上下行 128 kb/s|RecoveryCases、Program、真实 Pump 绑定|加入自愿频道后提示，非自动接受。不会开启接收权限。令牌允许突发，关闭用户限额仍受协议安全上限约束。只计本机文件收发，未计房主中转|
|③ 静态资源|Assets、AssetEntry、Parcel。手动发布与请求，明确确认一次性，自动轮询自己可见的背包 64、Buff 32、特质 32 个 ID，按 factory 和名称匹配。原生 NetworkEmojiResFactory.Find/GetEmojiSprite 缺图时尝试缓存。静态标签只读，音效手选，插件 ID 与版本提示|RecoveryCases 文件扫描、类型、路径、版本、摘要，MeshCases 分片、重试、重复回执。NativeChecks 核对 Pump、Incoming 调用|只读授权提供的自备文件。没有导出游戏资产、改写工厂、替换原版道具贴图、通用配置热加载或递归整张角色卡。请求某 ID 会向房主暴露对该资源的需求。安装手动，程序传输、适配和热执行禁用|
|④ 同区与全局麦|Talk、WinMic、WinSpeaker、Pair、ScopeGate。区域 Q/U/Z，全局 V/N/M，游戏按键注册，按住、切换、指定范围常开，实体设备名确认，默认或具体输出，语音优先于文件。发送状态与停用按钮、本人位置、聊天和可见角色上方标识|RecoveryCases 区域、全局、丢帧、乱序、过期，MeshCases 合成 PCM，NativeChecks 核对 AudioTick→Poll|未访问真实音频设备。只支持明确选择且名称可识别的麦克风，名称不能证明物理来源。系统声音回环不提供。80 ms 简易语音有断续风险，无回声消除，头像下方和头顶均为近似位置，游戏按键冲突需手调。常开仅在有效探索输入且有接收者时生效|
|⑤ 原生板|NativeBoard、InkSurface、BoardJournal、Recovery、BoardShare。保留原生笔迹，彩色批注使用原生画布子层。RGB、B/E、空格抓手、范围圈、Ctrl Z/Y、本人末图删除、左键移动、右下角等比、右键自由。按世界、区域、作者和记录代次补发，关闭板仍收记录，重新开板挂载，图片授权独立|BoardCases、RecoveryCases 迟加入、重放、跳号、删除、重做、白块几何，NativeChecks 原生绘制绑定|有界日志回放，非持久服务端快照。每作者 384 条和四图，全板最多十二图。达到上限后新增仅本地。发起者离房或换区清理，只有作者仍在且持有记录才能恢复。重连后要重新授权。一个区域按一个原生画板处理。无限视图仍限本地草稿，不改原版笔色、原版撤销或原生尺寸上限|
|⑥ 标点和房规|ToolsAdapter、Markers、Link。授权同区标点、音效、方向、每作者五个、至少 0.5 秒、3–7 秒，口袋列同室真实头像和开关状态|ToolCases 和 ScopeGate；只读游戏元数据|远程给予索取、弃权、缩短等待及豁免未开放，待用户默认音效。原生 QTE 和交互抢键未实测|
|聊天命令|Commands、Flow、Link。/msg /t /tell /r /reply 可跨模组区域定向；/team quit 打开本人界面；真实组队请求在聊天内响应|CommandCases、InlineCases、MeshCases、RecoveryCases|邀请、加入、踢人仍依赖原生 UI。/tpa /tpahere /tpacancel /back 仅解析和离线模型。/givehost 未启用|
|六个体验开关|PartyAdapter、PartyView。状态、区域导航、已公开骰点、任务协作、战斗 HUD、脱敏诊断|PartyCases、NativeChecks|任务状态按同区分享，信息依赖原生公开界面，无全量抓包或虚构丢包统计|

## 资源使用与协议

1. 在同步页双方勾选所需大类及工厂，房主开启本次目录发布，客机允许接收。房主首次点发布会创建插件持久目录 MoonLink/Share。文件由作者另行准备，勿放游戏本体、未经授权的素材或私人数据。
2. 扁平文件名为 已启用模组标识~工厂类名~资源ID.扩展名，例如 ugc.42~ItemResFactory~24.png、ugc.42~ItemResFactory~24.labels 和 ugc.42~NetworkEmojiResFactory~wave.png。用实际载入的标识替换示例。PNG 受聊天图片限制，WAV 只支持标准单声道 PCM16、8 至 48 kHz、最多一秒。labels 为 UTF-8 的静态键值行，如 title=药剂，最多 32 行 8192 字节。仅展示，禁止执行。
3. 发布只扫前 128 个文件，不递归，拒绝重解析点，最多 32 项 4 MiB。协议 v1 描述绑定类型、工厂、名称、长度与 SHA-256，数据按 3072 字节分片。客机只接受已请求的目录数据，校验后留在内存，不写远端路径。相同键内容更新时建议退出频道重新建立缓存。自动策略只处理显式匹配的直接 ID，手动需求可在同步页选择。普通聊天媒体有独立授权。
4. 正式 ModNetworkChannel 使用 room090。NetworkLobbyRoomData.CreateAt 与 NetworkGameStageSystem.WorldGeneration 组成会话，StageChanged 和身份变化时重置。非全局操作另校验实际 Loaction.RoomKey 和区域标识，房主不信任载荷声称的发送人。每跳独立随机挑战和递增序列。语音使用不可靠投递和独立序号，最多四帧队列，积压丢旧、超过 350 ms 清空。文件与控制使用可靠投递，双方仍共享底层游戏网络。UI 失焦、禁用、设备变化、退出、卸载停止采集，不落盘。
5. 画板每作者独立顺序记录，缺口只确认连续游标，发送者定期对齐和重发。图片先同步几何，双方允许后按图 ID 请求，关闭显示时白块保留。不同角色不能在载荷里指定其他作者。没有修改官方笔迹集合。

## 原版授权复核

NetworkGameStageSystem 31–49、281、343、426 为世界代次，NetworkLobbyRoomData 415 为房间创建时间。UINetworkMapSignalPanel 427 使用 GetTarRoleEntity，新增头顶标识只尝试同区可见实体。ModNetworkChannel 123、129、409 的可靠参数和 262144 字节上限来自游戏。代码只用定向投递。

UINetVotePanel.CanEditVote、TrySyncVoteAsync 和 UINetPollVotePanel.ServerSubmitPollSelection 使用原生票数或候选项；Button_Skip 引用不证明可弃权。NetworkTradeSystem.PlayerRequestItem 650、PlayerGiveItem 1319、CanTradeBetween 1971–2010 的记录授权检查不证明可以跳过 MOD_Entity_PlayerRole 的附近触发。MOD_Entity_MultipleAreaNode 1906–2026 服务端确认参与者和计时。NetworkTeamSystem.RequestJoinTeam 1074、ServerRequestJoinTeam 1132、LeaveTeam 1843 没有替代 UI 资格检查的授权声明。MOD_Entity_Door 进房未提供任意同意传送与可回退事务。RequestTeamCaptain 属于队长请求，非房主交接。未发现可安全启用这些改变的完整授权路径。

后续优先完成实机权限和断线测试，再评估官方资源许可、跨区时机、设备抖动、画板日志压缩与房规支持。旧文件中 0.8 的同区限制、语音和画板能力说明只用于追溯。
