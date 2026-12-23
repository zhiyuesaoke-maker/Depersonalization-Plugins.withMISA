# MoonLink 0.10.0

当前构建入口和逐项交接见 [STATUS-0100](STATUS-0100.md)。另见 [Windows 验收](QA-0100.md) 和 [构建记录](TEST-REPORT.md)。下文仅保留历史版本信息。

# 0.9.0 当前说明

请先读 [原设计状态和构建入口](STATUS-090.md)、[实机验收](QA-090.md) 和 [验证记录](TEST-REPORT.md)。以下是历史版本记录。

> 以下是 0.7.1 及更早的历史记录。0.8.0 当前范围、限制与入口见 [状态矩阵](STATUS-080.md)。

# 0.7 联机扩展 · 接点与验收矩阵

设置 → 月联 → 联机。六项可分开开关。右上角面板可折叠。行内请求仅跟随聊天 MC，无独立请求中心。当前完成编译、元数据及独立逻辑测试，所有游戏内行为均待实机验收。下列证据来自本批 Code/Project.Scripts.Runtime。

|功能|已接入|限制与核对点|
|---|---|---|
|队友状态|ClientDynamicDatas.RoomPlayerData、RoomData.HostPlayerId，按公开席位显示重连、离线、战斗。UINetLoadingPanel 716、1172 只读加载 UI 字典及总体滑块，NetworkGameStageSystem 2408 的上报与 2779 的预测可能并存。UINetworkPlayerPlotStatePanel 459–487 的 IsMask 对应未完成席位。|只显示本机延迟。加载百分比可能含预测。私有 UI 字段缺失时退回完成状态。NetworkWaitRecovery.CurrentContext.Participants 只列参与人，不能据此归责。|
|导航|UINetworkMapPanel 487–523 的有效地图点和 GameMapSystem.All 的 PosIndex，按地图点计算八向。点击切换追踪。UINetworkSignalInfoElement 137–155 的公开箭头和名字显示原生信号。|关地图后保留追踪对象，不推算世界位置。集合可使用原生信号或双端标点，不自动发信号。|
|骰点|UIDicePanel 5185、5260、5414–5424 的可见点数、检定文字和玩家标签，UIDiceBattlePanel 1879–1900 的对抗角色行。最近 100 条，联机设置输入搜索。|排除问号结果，不读隐藏投掷值。按可见文字变化去重，可能合并相同连续轮或漏掉快速展示。未恢复完整轮次编号和最终胜者。|
|协作|UINetGameTaskElement、UICluePanel 2970–2996 的任务链和 UIClueVerticalElement 355–371 已解锁、非全览的线索行。查看后点击待处理、我去处理、需要协助循环，最多 32 项。|默认仅本机。双端只传任务编号或带类别前缀的键摘要及状态，不传标题、正文或图。对方必须也已显示该键。详情标题回退项只在本机。未调用 ClueSharingService 发布或标记已读。仅即时增量，未同步历史。|
|战斗 HUD|UIBattlePanel 310、31378 的本机行动界面与攻击按钮状态，BattleHeroInfo.CurFightContent 的回合、CurControlRole 或 CurActionRole。CanPlayerControlBattleRole 唯一匹配才标操作者。可选行动上升沿短音。|准备状态来自本机 UI。不推断其他人未公开行动。攻击按钮不可用时可能无提示。|
|诊断|NetworkLatencyChecker 190–193、221 的本地所有者往返秒值或 Launcher 1357 的毫秒文本。保留 120 次每秒数字摘要。手动导出配置目录 session-summary.csv，重复导出覆盖，未知值 -1。|未启动 NetworkPacketMetricsRecorder。KcpDatagramMetricDroppedTotal 是指标队列丢弃数，不能当网络丢包率。没有可信的公开重传与丢包读取值。|
|聊天组队请求行|普通聊天历史内显示邀请或申请队长、姓名、计时及结果，见 INLINE.md。|仅在详情聊天与原版输入权限同时可用时接受行内点击。保持原版入口。|

## 两种输出只选一种

- Verify.cmd "引用根目录" 为默认本地版，org.paper.moonlink，clientOnly 为 true，插件定向通道代码不参与编译。
- VerifyPair.cmd "引用根目录" 为隔离实验版，org.paper.moonlink.pair，clientOnly 为 false。使用 bin/Pair/Release/netstandard2.1 内同一目录的 MoonLink.dll 和 mod.json。所有参与者须按游戏匹配要求加载同版本，不得更改声明规避匹配。两者共享工程，不混装。
- 双端实验只在私人联机探索、同一游戏房间内允许房主和一名成员互选。双方打开 MC，进入联机页在 12 秒内相互明确选择。标点和任务还须分别开启对应功能。关闭 MC、离房、换场景、掉线、结束配对或卸载清理。手动结束尝试发送退出通知，对方最迟在心跳超时后复位。启动不自动配对。
- Project.Data.Runtime/ProjectX/Modding/IModNetworkChannel 和 RuntimeModLoader 920 确认入口。ProjectX/Modding/ModNetworkChannel 87、123、129、354–371、409 对应命名注册、到服务端、到指定客户端、来源与长度、262144 字节上限。此值仅指该插件 API。本版只用可靠小包，最大 960 字节，不传图片、音频、程序或配置。无广播、无转发、无通用 RPC。
- MultiplayerNetworkManager 445–500 与连接席位双向核对来源。ML070 固定能力集，房间和世界代次、两个随机会话标识互回、递增序号，2 秒心跳、12 秒超时。独立 Consent 对入站应用帧再检查。每秒最多处理 12 帧，应用发送共用 500 毫秒间隔，可能丢弃过快操作。密集标点、协作与私信要错开。断开后需重新选择。
- /t、/msg、/tell 仅给配对人，/r 使用最后收到的定向消息。展开聊天查看最近 8 条，正文最多 160 个非代理 UTF-16 单元，控制字符和部分表情会被拒绝。仅提示已提交或未发送，没有阅读或送达回执。没有端到端加密。不要用于敏感内容。双端标点使用原版可见的手动位置，接收端独立限制最多五个和显示时间。任务显示对方标记不代表对方完成任务。
