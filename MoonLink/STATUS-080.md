# 0.9.0 当前说明

请先读 [原设计状态和构建入口](STATUS-090.md)、[实机验收](QA-090.md) 和 [验证记录](TEST-REPORT.md)。以下是历史版本记录。

# 月联 0.8.0 | 当前实现与核验矩阵

本轮基线为 0.7.1 恢复包，SHA-256 为 88d50e2953495e8685e7f623ed9e63fbf27497e6272b031e043855bc80cd2b50。以下所有游戏入口均待 Windows 实机核验。代码接入指 Release 编译和静态检查，离线测试不代表成功联网。

|原设计|接入入口|验证证据|边界或剩余项|
|---|---|---|---|
|① 订阅、启用、可选排除与硬无视|Entry.Catalog、View 模组页、Store|Program 配置迁移、回读、Simulation 排除|只保存可选资源偏好。通用模组资源仍未上线。工坊和已加载代码项分列。绝不改一致性结果。|
|② 齿轮、MC、焦点、历史、缩放、头像|View.OnGUI / DrawChat、Entry.RefreshHistory、Session.History、Flow、ChatPresentation|MeshCases 合流与最后头像，NativeChecks 检查实际调用|原生当前频道加同室附加行，合计最近 500 行，附加行最多 150。标签无内部 ID，点击填精确 ID。现有配置若关闭隐藏需手动开启。存在可交互子节点或已有 CanvasGroup 时保留原版，仍可能重复。像素字体需系统安装。|
|别名、头像、快捷图片|聊天页导入；联机页手动分享；QuickArt、WindowsDrop、WindowsPng、Flow、Art|PNG 结构、CRC、尺寸、三片重组、回执测试|别名带 ~ 和真实名提示。最近 8 张表情驻内存。PNG 小于 512 KiB、边长 ≤1024、高宽比 ≤6。聊天聚焦且未组字 Ctrl+V；系统拖入用独立接收窗并确认。原生表情经原按钮，按官方 factory 取图。|
|③ 三选、上下行、热传递|Link、Route、Parcel、联机页房主提议，聊天图片与标点 WAV|MeshCases、Program、ToolCases|仅限速配置可手动提议，本机默认不变。图片与音效用文件队列，128 kb/s 默认，按上下行令牌预算，允许积累突发，不含控制、转发与语音。WAV 单声道 PCM16 ≤1 秒，接收后手选，静音优先。未自动弹询。通用 factory 资源、批量/按需/自动关联图、表、版本安装仅预设或离线。禁用程序传递、热加载和自动适配。|
|④ 区域语音|Talk、WinMic、Speech、Flow.VoiceSpan，注册 InputSystemManager 按键|合成 PCM、长度、拒收、VoiceGate 测试和实际编译调用检查|仅多人版、同室、按住 Q/U/Z。需明确授权，WinMM 设备名筛选不能证明物理来源，必须自行核对。输出用 Unity 默认设备。没有 V 跨区、切换/常开、回环、独立输出或角色头顶。接收用右上提示和可选消息图标，定位与效果部分接入。80 ms 分块简易播放，可能断续，无自适应抖动缓冲或回声消除。|
|⑤ 原生板与共享批注|NativeBoard、InkSurface 挂 UIDrawPanel.rawImage，Core.Ink 每发送者独立 Board，NativePictures / BoardShare|MeshCases 红蓝撤回、重做、白块尺寸、BoardCases 分段擦除与手势|原生笔迹沿用游戏自身同步。彩色批注单独选，B/E、E 切换分段和整笔、Ctrl Z/Y、空格抓手、右键 RGB、范围圈。撤销只对批注，32 步，长笔按 256 点拆开；原版不改色、不改文档。图片左移右缩放，Shift 自由。接收几何即白块，有权限且成功解码才显示。限同时开板，不保证掉包补齐、迟加入、重开或跨分辨率一致。无限坐标目前只在本地草稿。|
|⑥ 标点、口袋、等待、弃权|ToolsAdapter、Toolbox、Markers、Link|ToolCases、NativeChecks、PartyCases|从同室名单显示头像和开关，原生按键 E 可改，标点每作者 5 个、间隔 0.5 秒、3–7 秒。远程交易、额外投票、跳过参与和改变等待时间未启用。没有把联机消息权限当成改变状态的许可。|
|命令、行内请求|CommandBar、Commands、InlineChat、Link.Incoming|CommandCases、InlineCases、MeshCases，程序集调用检查|/t /msg /tell /r /reply 同室定向，房主可读，非端到端加密。聊天提示区分提交与送达。收件人本人点原生队伍请求，原生界面不可响应时禁点。/team quit 打开本人面板。邀请、加入、踢人仍走原生 UI。/tpa /tpahere /back /tpacancel 仅解析、拒绝与离线倒计时，/givehost 禁用。|
|附加六开关|PartyView、PartyAdapter、Party|PartyCases、NativeChecks|状态、区域导航、公开骰点、任务/线索、战斗 HUD、诊断保留。只取公开数据。任务共享只标记本端已知项目、显示最后一次状态。未知丢包重传不估算。|

## 原版证据与传输边界

- 同批反编译树内 ModContext.Network 和 RuntimeModLoader 负责加载。ModNetworkChannel.cs 87、123、129、409 对应注册、发往服务端、发往客户和 262144 字节游戏上限。仅使用定向可靠信道 room080。通过游戏原有匹配后才可参与。不能与 0.7.x 或本地版混用。
- Pair 以世界代次和 RoomKey 分区，随机挑战双向回显，逐跳递增序号，12 秒超时，单帧最多 6000 字节。Link 用原版 ClientId→PlayerId、连接、私房、房主及 Loaction.RoomKey 校验。每个客机只连房主，房主只转给已就绪目标并重写来源。两秒心跳传播能力，客机缓存同伴六秒。房主开启即同意所有同室自愿加入者。恶意房主不在可信模型内。
- Parcel 单对象 3072 字节分片、每收件人四项队列、两秒重试、最多四次、SHA-256、类型白名单、内存重组和末片重放去重。回执只代表数据校验。离室清理，禁止任意路径及可执行文件。极低带宽可能超时。标点、语音、批注不走文件队列。
- UIDrawPanel.cs 1838 联机颜色读取玩家色，3489 设置本地笔色，6450 按作者索引删除。没有用 DeserializeVectorStrokeRecords 覆盖全板。NetworkTeamSystem.cs 1074、1132、1843 定义请求和离队，但缺少可由插件证明的完整交互资格。传送前后场景验证和房主交接未找到有授权的提交与结果闭环。详见历史 PROJECT-SPEC 和 TOOLS 文档的静态定位。
- 下一步优先验证真实房间的 ClientId 映射与丢包，补批注快照序列和状态回执。设备和语音先测回收、前台与切房，再改抖动缓冲。需要游戏正式授权的移动、投票、距离、交接流程继续保持关闭。
