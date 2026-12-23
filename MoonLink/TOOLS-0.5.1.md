> 以下是 0.7.1 及更早的历史记录。0.8.0 当前范围、限制与入口见 [状态矩阵](STATUS-080.md)。

> 0.7 说明：下文描述默认本地版或早期离线契约。联机页、双端实验版及差异以 [COOP.md](COOP.md) 为准。

# 小工具 0.5.1 · 同批接口核对
下列行号来自所供 Code/Project.Scripts.Runtime，除特别注明均是 .cs 文件。仅做静态检查，方法公开不意味着获得改变多人规则的权限。

## 本地入口
设置 → 月联 → 小工具。Game/Toolbox.cs 负责配置、预览和生命周期，Game/ToolsAdapter.cs 实现 IToolWorld，Core/RoomReader.cs 管理绑定和成员判断，Game/Markers.cs 负责投影和播放。标点默认关闭。可选原创双音、静音或主动选择标准单声道 PCM16 WAV（8–48 kHz，最多一秒）。用户默认音效待提供。AudioClip.SetData 经精确 float[]、int 反射重载调用，避开本批跨度类型引用编译错误，元数据已验证，运行时裁剪仍需检查。

- InputSystemManager 431–546 注册与解除，2483 的 KeyEvent 返回 Task。回调记录鼠标与帧，消费前复核绑定、房间、窗口和焦点。ProjectUIInputModule 497、UINavigationController 5175、MOD_Entity_Hero 271–336 控制输入范围。2359、2419 原生 P 是队伍键，E 是存放键。P 冲突拒绝，E 在操作提示或仓库时让出，建议 G。未确认独立 QTE 状态接口，依赖原生控制权和面板守卫，需实机核对。无全局吞键。
- InputListenerManager 3129–3171 为主相机三维射线。插件取最近非触发碰撞，不驱动物理模拟。仅对同室且有可见渲染器的 Door、Role、具提示或交互条件的 Node 分类，其余按普通位置处理。空地回退至主角深度 XY 平面。相机遮挡、无碰撞对象、不同深度需实测。固定世界点，不追踪单位。每人本地最多五个，间隔至少 500 ms，3–7 秒，屏外方向可关。
- InputSystemManager 1990、MOD_Entity_BaseUnit 1956–1982、BattleRoom 942–995 核对主角实际房间与活动状态。切换房间实例、RoomKey、自己身份或失焦清空并解绑。MultiplayerNetworkManager 3444 的 PlayerIds 属于会话。UINetPlayerListDataHelper 39–60 的玩家快照再与该列表及 Units 的 Loaction.RoomKey 取交集，约每 300 ms 更新，排除重复，最多四名。UITeammateInfoElement 1040、1103 取已显示角色头像和本人按钮锚点，缺少时尝试已加载 HeadIcon.ResSprite（Project.Data.Runtime/TextureResourceReference 405），未加载则文字回退，锚点缺失回退左上。压暗代表未确认授权，不能判断对方设置。

## 多人功能边界
- MOD_Entity_MultipleAreaNode 1311、1698、1906–2026 由服务端处理进出、人数、执行者与倒计时。MOD_Entity_BaseUnit 8697、9082 还处理临时区域。NetworkConfig 120 默认 MultipleConfirmedWaitTime 为 2。未找到按成员豁免或双方授权缩短的扩展点。等待选项及百分比只存意向。
- UINetVotePanel 339、942 校验票数，1196 的 Button_Skip 绑定不足以证明弃权。UINetPollVotePanel 560、703 按候选项提交。MultiplayerNetwork/NetworkVoteRecordData 20、65–113、2023 的 Abandoned 属于整场记录，NetworkVoteRecordPlayerData 964–972 没有独立弃权字段。未提交任何票。
- MOD_Entity_PlayerRole 23–64、2552–2589 原生选项涉及附近触发和提示。NetworkTradeSystem 282–446、650、1071、1319、1513–1524 校验角色控制、物品与数量并走请求确认。1971–2010 的 CanTradeBetween 未证明允许远程交易。成员列表只读，给予索取仍用原版近身入口。
- 未确认带双方能力、房主授权及同室分发的插件标点接口。Core/Tools.cs 的 LocalOnly 保持关闭。没有利用聊天、画笔或任意 RPC 转发。后续需要官方授权契约才替换 IRoomOptions，并单独验证离房取消和重复事件。
