# 0.13 资源接入矩阵与故障定位

按六卷对应 Code/Project.Scripts.Runtime 的直接基类计数，36 个具体类型继承 BaseFactory<T>。过去用名称后缀匹配只能命中其中 23 个，另混入只含 GlobalData 的 GlobalResFactory。现在按实际基类枚举，类型可选不表示都能提取游戏资源。以下十三类有专门的发布分支。只有编译、静态 PE 和独立逻辑测试证据，未实测真实工坊目录、Unity 布局或设备。

|来源与实际键|消费点及策略|边界|
|---|---|---|
|ItemResFactory，ItemId，IconPathReference.Key 或 IconPath|背包 UIItemElement.Image_Icon 缺图请求，自动取本人背包并展开 BuffsLink|跳过蒙版和已有图|
|BuffResFactory，Id，IconPathReference.Key、IconPath、EffectClip、EndClip|UIItemManagementBuffElement 和 HUDBuffElement 补图，自动取本人 Buff 和关联图、开始与结束音，结束音名追加 -end|短 WAV 仅手动试听或设为本次标点，不代替游戏效果|
|MythicalItemResFactory，ItemId，IconReference.Key、Localization_Name.InputText|UIMythicalItemElement 和 UICharacterMythicalItemInfoElement 缺图，后者空名称，RoleMythicalItemDatas 的 MythicalId 作自动根|不写入等级、投影或属性|
|NetworkEmojiResFactory，Key，EmojiPngFilePath|Flow.DrawEmoji 原生贴图缺失时请求并绘制，聊天接收与历史重绘均走该路径|须本机有同源 UGC 表情定义，键须符合安全短标识；不读游戏 StreamingAssets|
|CharacterBattleSkillFactory，Id，BattleSkillIconReference.Key 或 BattleSkillIcon|UIDeckCardElement 和 UICharacterSpecailSkillInfoElement 缺图，自动取 BattleSkills 与 BuffsLink|只取 UseCustomIcon 的自制图，不替换本体技能图|
|TraitResFactory，Id，Localization_Name.InputText|UICharacterBaseTraitElement、UICharacterTraitInfoElement 的 Text_UnSelectedName，自动取 Traits 并展开 BuffsLink|只补空白名称|
|CareerResFactory，Id，Name.InputText|UICareerSelectElement.Text_ItemName，自动取本人职业|不改解锁与技能|
|CommonBattleEffectShowFactory，Id 和序号，EffectShow.EffectShows 前 16 项中的最多 3 个 PlaySoundData.AudioClip|同步页手动请求、试听、本次标点或一次性接收|只读非循环短 WAV，不运行演出或代码|
|PartnerResFactory，PartnerId，HeadCoverIcon.Key|手动请求、目录缩略图、一次性接收|未绑定角色身份或原生头像|
|RelationSkillResFactory，Id，RelationSprite.Key|手动请求、目录缩略图、一次性接收|未绑定战斗 HUD|
|SkinAnimItemResFactory，Key 与 IconPath|UIAppearanceLibraryPartElement.FreshView 的 Image_Icon 空槽|不改装配和模型|
|CharacterCreationDataResFactory，FormUGC，HeadIcon 和 HeadIconReferenece|UICharGenModelElement.Image_Head 与 UIChooseRoleModelElement.Image_HeadIcon，自动取本人 Custom_HeadIcon|不改身份与建角表|
|ExtraAnimResFactory，EffectName、动画序号、帧序号，AnimSprite.Key|RTECustomAnimConfig.PlayUpdateCurAnim 918–948 决定当前帧，FrameFallback.LateUpdate 跟随 CurSpriteConfig，补 CurUIRender 空帧|每效果前 4 动画各前 8 帧，最多观察 16 个 UI 播放器。跳过内部资源、图集、世界渲染器和编辑器，未传动画定义|

## 其余 23 类

逐项核对本批记录，以下都没有接入原生回填。仅允许用户按类别整理自备静态目录。后续需要可归属的 UGC 键、明确的公开显示槽及撤回条件。没有新增安全的原生音频回填，已有短音仅限试听和标点。

- AchievementResFactory · Name、Introduction 缺成就纯显示槽，不能改变成就
- CharacterTemplateResFactory · Id、CareerId 与建角规则相关
- CharatorResFactory · CharacterIconReference 缺安全的角色身份映射
- CommonShopResFactory · RoleImgReference 缺 ShopKey 到活动商店的绑定
- DamageAttrInteractionFactory · 伤害交互规则不传
- DescriptionTemplateFactory · 描述模板涉及数据解析，不直接注入
- ExploreInitiativeSkillResFactory · Sprite 缺可确认归属的绑定字段
- GameAchievementTableFactory · IconReference、SteamId 涉及解锁身份
- HelpSystemResFactory · 内嵌帮助文档缺独立来源
- InterludeStudyFactory · VacatId 学习规则不传
- InterludeVacationFactory · VacatId 休假结果不传
- ItemProcessResFactory · 配方影响游戏状态
- MonsterBattleSkillFactory · 继承图标涉及未公开敌方信息
- NetworkPassiveSkillFactory · 被动效果与触发器不可下发
- NetworkSkillDataFactory · BaseEffectElement.Icon 尚未与 UINetGameSkillElement 唯一对应
- QuickChatDefaultResFactory · SlotIndex、Content、BindEmojiKey 不写入用户输入
- RTEPlayerModDataFactory · 模组日期与玩法记录不传
- RoleModelResFactory · HeadIcons、AnimationList 无授权的远端模型替换契约
- SceneTemplateResFactory · ScenePreviewImg 为编辑器预览
- SpeakerConfigFactory · RoleName、TestStr 不触发语音合成
- SpineAnimResFactory · 骨骼 JSON 与图集缺纯图显示槽
- TermFactory · Name、Des 缺公开绑定 Term ID
- TutorialResFactory · roomKey 关联教程触发条件

## 操作、范围与恢复

同步页先选图像、音频、配置表和子类型。房主启用发布，逐项确认作者授权，点击核对并发布。访客选择本次接收和本机偏好。按需访问对应空槽或点请求；一次性还需另行确认；自动仅对自身角色遍历。总根上限 128，深度 5，每节点最多 16 个子项，总计最多 192 个节点。分类与手动排除沿用原设置。自动选择会向房主透露关联 ID。未开启类型、来源 ID 不符、数据不在已生效的 UGC 集合、冲突或原版已经有内容时不回填。贴图和名称只改显示组件，后续原生刷新优先。重用格子和撤销时只清除仍为本插件所写的显示值。

发布目录先读自备文件，再读获许可的工坊项目。只接受同目录或 Project_Depersonal 内实际文件，表情另查其中的 Emojis 相对路径。拒绝越界、重解析点、网络路径。手工 Share 文件需另由用户确认拥有使用权。目录最多 32 项、4 MiB；遍历有界，超出请选更少的类型。PNG 小于 512 KiB，最长边 1024，接收工厂贴图总预算 8388608 像素。PCM WAV 单声道 16 位、8–48 kHz、最长一秒、最多 96044 字节。标签表最多 8192 字节、32 行，回填只接受单个 name= 字段且内容白名单最多 40 字符，带〔共享〕前缀。无通用配置反序列化。

每片 3072 字节，逐片回执，重试间隔 2 秒，最多 4 次发送。目录版本由房主生成，每两秒通告，换版或超过 9 秒不续约时撤销补图、补名、已选目录声音和相关接收记录，不清空其他媒体的回执。撤销不保证收回已送达的副本。客机不能向其他人发布工厂目录。离房清空，不写入游戏安装或存档。实际可用性需按 WEEKEND.md 实测。

## 画板与声音

联机页三端分别确认房主加速。房主复用原先在内存中按作者维护的 BoardJournal，最多 384 条、4 张图几何。只在原作者向迟加入者转发的起始记录与缓存内容、版本和序号一致时，补发最多三条连续后继记录，每接收者至少间隔 0.3 秒。接收端只收来自房主的匹配作者、同区、同代、下个序号。补发丢失后原有游标继续。未授权时回到作者自行重传。不会离线托管作者内容，不传图片字节快照。原作者与接收方都要允许收发图片、开启板及显示图片才请求原图。关闭显示清除远端像素，保留几何。

系统声音仅在 Windows 枚举到 Stereo Mix、立体声混音、What U Hear 或 What You Hear 输入时提供。需本人确认枚举、允许系统声音、点名设备、按住发送。不开常开与切换模式。设备识别依赖 WinMM 名称，请核对操作系统实际输入路由。不提供任意扬声器 WASAPI 回环。输出无只禁接收，停止发送请松键或点击顶部撤权。失焦、离房和输入设备名称变更撤权。

