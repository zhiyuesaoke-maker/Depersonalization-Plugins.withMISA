# 原生线索板 · 0.4

以下位置以本批 Code/Project.Scripts.Runtime 为基准。仅记录定位点，原版源码及游戏 DLL 均不随包分发。

## 入口与职责

- Game/Entry.cs 的 Update 调用 SyncNative，Game/View.cs 的 OnGUI 调用 NativeTools。原版 UIDrawPanel.cs 1954、1987、2038、2062 打开和关闭导航。Game/NativeBoard.cs 仅在扩展开启、原版面板可见、UIRoot.Navigation.CurrentPanel 为该面板、导航就绪、没有捕获输入、文字编辑、忙状态、恢复等待或子菜单时显示。失焦、切阶段、关闭和卸载回收扩展对象。没有修改 RoleInputControl 或全局按键表。
- 原生 B 选择画笔。E 在单人模式调用原版橡皮，联网模式调用原版本人整笔删除。原版工具是切换按钮，重复点选会取消。仅在对应原生按钮可操作时选择工具。半径滑块给 SetBrushRadius 的是相对基础半径的增量。整笔删除半径由游戏固定。原版笔色读取 UIDrawPanel.cs 1838–1846、5931，联机取玩家颜色，不覆盖。RGB 任意选择仅用于本机草稿。
- UIDrawPanel.cs 11594–11642、11861、12535–12642、12755 定义视口、导航检查和拖动。按住空格时在 rawImage 下增加临时射线接收层，将真实左拖手势映射为原版中键平移，保留真实射线、相机和指针编号；松手调用 OnEndDrag。正常笔尖和鼠标输入仍交给原版 OnPointerDown、OnDrag、OnPointerUp（12686–12949）。依赖数位板将笔尖作为常规指针上报，未新增压力曲线或设备驱动。UIDrawPanel.cs 2689 在失焦时会结束当前笔并清理拖动，可能保留失焦前已绘部分。
- InputSystemManager.cs 28、64 和 UINetChatPanel.cs 494 是编辑状态与 IME 依据。聊天仅在原生详情输入框聚焦、快捷图片已开启、非组字且按下 Ctrl+V 时查询 Windows PNG 格式。无有效 PNG 时不消费该键，不读取文本。不能保证游戏独立轮询的快捷键或系统级粘贴顺序，必须实测。
- Game/NativePictures.cs 仅向原版 rawImage 增加不持久化的本地子物体。选图需要设置页单独允许，最多 12 张，复用 Core/Import.cs 的格式、校验、字节和尺寸限制。放在当前可见区域中心，编辑时左拖移动、右拖等比缩放、Shift 加右拖自由缩放。结束编辑后不拦截原版笔迹。显示开关仅切换纹理，保留布局。退出原版面板、换阶段、卸载清空。与原版标签或笔迹重叠时可能遮挡，不写入记录。

## 数据路径与限制

1. 本批程序集静态 MoveNext 调用检查见 verification.log 的 STATIC 行。UIDrawPanel.SendCompletedStrokeToClientsAsync 引用 DrawMgr.InvokeServerAddStroke，后者具有原版网络分派与本地追加分支。DrawMgr.cs 914–1016 检查存档、文档、单笔、重复 ID、数量与顺序，并写入受信作者、校验文档。插件只调用原生 UI 工具，不直接生成或调用这些提交。共同安装、可用房间、授权及匹配仍由游戏决定。未发现能授权自定义图片、远端操作或独立房主批准扩展协议的公开接口，所以没有启用扩展同步。
2. DrawStrokeHitIndex.cs 495 仅索引对应作者的绘制笔迹，UIDrawPanel.cs 6426、7262 再按作者和先后顺序处理目标。原版整笔删除与精确撤销不同，可能同时触碰本人多笔。本批未找到公开的按作者撤回最后一笔及重做接口。未清空、替换、重放或伪造原生文档来实现撤销。草稿使用 Core/Board.cs 私有历史。
3. DrawTagData.cs 516–551 的类型为标签、文字、头像、线和线索等，未见任意 PNG。MultiplayerNetwork/NetworkChatData.cs 219–237 和 MultiplayerNetwork/NetworkSystem/NetworkChatSystem.cs 127、326 为消息和表情键。没有把图片塞入消息或表情键，没有额外 RPC。聊天图像、语音及资源传输继续关闭。模拟层和本机草稿不会向原版发送内容。
4. 若后续官方提供扩展入口，应另行核验房主同意、双方能力协商、会话身份、授权和资源限额，重新评估 clientOnly 契约。当前声明用于无自定义网络协议、无序列化注入、无启动 IL 补丁的本地工具。
