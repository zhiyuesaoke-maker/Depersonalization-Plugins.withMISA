using UnityEngine;
using System;
using System.Linq;
using System.Collections.Generic;
namespace MoonLink {
public sealed partial class Panel {
    readonly string[] pages={"模组","聊天","同步","语音","线索板","小工具","联机"};
    bool moved;
    int page;
    float start;
    Vector2 scroll;
    (string id,string name,bool subscribed,bool enabled,bool? client)[] mods;
    string[] factories;
    static Color ink=new Color(.09f,.16f,.23f);
    static Color blue=new Color(.08f,.39f,.82f);
    static void Fill(Rect r,Color color){
        var old=GUI.color;GUI.color=color;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=old;
    }
    static GUIStyle Label(int size=16)=>new GUIStyle(GUI.skin.label){
        fontSize=size,richText=false,wordWrap=true,normal={textColor=ink}};
    static void Text(string text)=>G.Label(text,Label());
    static int Slider(string title,int value,int min,int max){
        Text(title+"   "+value);
        return Mathf.RoundToInt(G.HorizontalSlider(value,min,max));
    }
    static bool Tick(string name,bool value){
        var style=new GUIStyle(GUI.skin.toggle){fontSize=16,richText=false};
        style.normal.textColor=style.onNormal.textColor=style.hover.textColor=style.onHover.textColor=ink;
        return G.Toggle(value,name,style,G.Height(28));
    }
    static void Check(HashSet<string> set,string key,string label){
        if(Tick(label,set.Contains(key)))set.Add(key);else set.Remove(key);
    }
    static int Select(int value,params string[] options)=>G.Toolbar(Mathf.Clamp(value,0,options.Length-1),options,G.Height(30));
    void OnGUI(){
        if(store==null)return;
        float w=Screen.width,h=Screen.height;
        ShowVoice(w,h);
        if(!visible&&!boardOpen&&!nativeBoard)DrawParty(w,h);
        if((P.Pings||P.Pocket)&&ToolScope()&&!Editing())toolbox?.Overlay();
        if(nativeBoard&&!visible&&!detail){NativeTools(w);return;}
        if(boardOpen&&visible){DrawBoard(w,h);return;}
        if(!editor&&detail&&!visible&&P.QuickImages)QuickArt(w,h);
        if(visible&&previewing){PreviewScreen(w,h);return;}
        if(!visible&&P.MC&&ChatOpen&&!SettingsOpen)DrawChat(w,h);
        if(nativeInput&&detail&&!visible)CommandBar(w,h);
        if(!visible){
            if(!detail&&!SettingsOpen&&!LobbyOpen)return;
            var button=Gear(w,h);
            Fill(button,blue);
            if(GUI.Button(button,new GUIContent(LobbyOpen&&!detail?"       联机模组":"       月联 设置","本地增强 · 不更改联机匹配"))){
                if(detail&&chat.InputFieldPro_DetailChat&&chat.InputFieldPro_DetailChat.isFocused)
                    chat.InputFieldPro_DetailChat.DeactivateInputField();
                visible=true;Shield(true);page=detail?1:0;start=Time.unscaledTime;
                mods=catalog.Mods().ToArray();
                try{factories=catalog.Factories().ToArray();}catch{factories=Array.Empty<string>();}

            }
            var old=GUI.matrix;
            for(int i=0;i<4;i++){
                GUIUtility.RotateAroundPivot(45,new Vector2(button.x+19,button.y+18));
                Fill(new Rect(button.x+17,button.y+9,4,18),Color.white);
            }
            GUI.matrix=old;Fill(new Rect(button.x+16,button.y+15,6,6),blue);
            if(GUI.tooltip.Length>0)GUI.Box(new Rect(18,57,250,26),GUI.tooltip);
            return;
        }
        float a=Mathf.SmoothStep(0,1,(Time.unscaledTime-start)*6);
        Fill(new Rect(0,0,w,h),new Color(.03f,.07f,.12f,.58f*a));
        float width=Mathf.Min(760,w-32),height=Mathf.Min(590,h-32);
        Rect box=new Rect((w-width)/2,(h-height)/2+18*(1-a),width,height);
        Fill(box,Color.white);Fill(new Rect(box.x,box.y,width,4),blue);
        G.BeginArea(new Rect(box.x+24,box.y+18,width-48,height-36));
        G.BeginHorizontal();G.Label("月联    /    本机偏好",Label(23));
        if(G.Button("保存并关闭",G.Width(110),G.Height(32))){store.Save();visible=false;ResetPreview();pendingFocus=detail;GUI.FocusControl(null);}
        G.EndHorizontal();
        MenuTabs();
        G.Space(12);
        Text(store.Error??"联机页查看本次授权 · 不更改游戏匹配结果");
        scroll=G.BeginScrollView(scroll);
        switch(page){
            case 6:PartySettings();break;
            case 0:
                Text("普通排除停止自动分享；硬无视还禁止手动收发资源。官方匹配不变。");
                if(G.Button((expandMods?"收起":"展开")+"工坊与插件 · "+mods.Length+" 项",G.Height(32)))expandMods=!expandMods;
                if(!expandMods)break;
                Text("按名称或标识查找");filterMods=G.TextField(filterMods,64);
                foreach(var m in mods.Where(x=>(x.name+" "+x.id).IndexOf(filterMods,StringComparison.OrdinalIgnoreCase)>=0)){
                    string info=m.client.HasValue?"已加载  clientOnly "+(m.client.Value?"是":"否"):
                        (m.subscribed?"已订阅":"未订阅")+(m.enabled?" / 启用":" / 停用");
                    Check(P.Hidden,m.id,m.name+"    "+info+"    "+m.id);
                    Check(P.HardHidden,m.id,"    硬无视 · 从可选资源集排除（不改变官方校验）");
                }
                break;
            case 1:
                P.MC=Tick("MC 消息浮层 · 展开聊天时聚焦原生输入框",P.MC);
                if(P.MC){P.ChineseSlash=Tick("首字符顿号转斜杠 · 组字时暂停",P.ChineseSlash);P.WhisperTone=Tick("私聊提示音 · 需同室授权",P.WhisperTone);
                    var sample=Label(15);sample.richText=true;
                    G.Label("样式预览    <color=#888888>你</color> ⇒ <color=#ED48CF>玩家</color> 你好",sample);
                    if(P.WhisperTone&&G.Button("试听 · 本机短音",G.Height(28)))PreviewTone();
                }
                P.Avatar=Tick("每人末条消息显示可用头像 · 本人优先本机图片",P.Avatar);
                P.HideNativeRows=Tick("尝试隐藏原生消息列表 · 保留输入和交互",P.HideNativeRows);
                P.Pixel=Tick("优先已安装的像素字体 · 无匹配则使用默认",P.Pixel);
                P.QuickImages=Tick("聊天快捷图片 · 授权后点击或粘贴即共享",P.QuickImages);
                Text("显示别名 · 保留原名和 ID");
                var alias=G.TextField(P.Alias,39);
                if(Preferences.ValidAlias(alias))P.Alias=alias;
                P.ChatWidth=Slider("聊天宽度",P.ChatWidth,280,900);P.ChatHeight=Slider("聊天高度",P.ChatHeight,154,660);
                P.Zoom=Slider("缩放 %",P.Zoom,50,200);
                Text("展开聊天后拖动顶部横条移动。像素字体需本机已安装。外部拖入需窗口模式。");
                ArtCards();break;
            case 2:
                Rates();AssetSettings();
                P.Up=Slider("上行 kb/s",P.Up,1,8192);P.Down=Slider("下行 kb/s",P.Down,1,8192);
                P.Strategy=(Policy)Select((int)P.Strategy,"按需","一次性","自动");
                if(P.Strategy==Policy.Bulk)Text("一次性同步可能大量占用流量。");
                foreach(Media k in Enum.GetValues(typeof(Media))){
                    Check(P.Types,k.ToString(),new[]{"图像","音频","配置表"}[(int)k]);
                    if(!P.Types.Contains(k.ToString()))continue;
                    Check(P.Types,k+":*","    全部允许的类型");
                    if(!P.Types.Contains(k+":*"))foreach(var f in factories)
                        Check(P.Types,k+":"+f,"    "+StaticMedia.Family(f));
                }
                Text("程序传输、热加载、多人适配实验均禁用。");break;
            case 4: BoardSettings();break;
            case 5: toolbox?.Settings();break;
            case 3:
                P.Voice=Tick("语音偏好 · 本次授权另选",P.Voice);
                Text("系统声音默认关闭 · 仅支持已识别的 Windows 立体声混音输入，需单独确认");
                P.Mic=Select(P.Mic=="无"?1:0,"按设备选择","无")==1?"无":"默认";
                P.Area=Tick("接收同一区域",P.Area);P.Global=Tick("接收全房",P.Global);
                P.Mode=Select(P.Mode,"按住","切换","常开需授权");
                Text("自己的图标");
                P.Position=Select(P.Position,"下中","左上","头像下","自定义");
                P.Icon=Select(P.Icon,"无","麦克风","圆");
                P.SelfEffect=Select(P.SelfEffect,"音量填充","发光闪烁","静止");
                P.Size=Slider("图标大小",P.Size,12,80);
                previewScope=Select(previewScope,"自己","区域接收","全房接收");
                if(G.Button("全屏预览 · 模拟音量与位置",G.Height(36)))previewing=true;
                Devices();
                VoiceSettings();
                Receiver("区域",ref P.AreaTarget,ref P.AreaSize,ref P.AreaEffect);
                Receiver("全房",ref P.GlobalTarget,ref P.GlobalSize,ref P.GlobalEffect);break;
        }
        G.EndScrollView();G.EndArea();
    }
    static void Receiver(string title,ref int target,ref int size,ref int effect){
        Text(title);target=Select(target,"隐藏","头顶","聊天","两者");
        size=Slider("大小",size,12,80);effect=Select(effect,"填充","发光闪烁","静止");
    }
    void DrawChat(float w,float h){
        float width=Mathf.Min(w,P.ChatWidth*P.Zoom/100f),height=Mathf.Min(h,P.ChatHeight*P.Zoom/100f);
        var r=new Rect(Mathf.Clamp(P.X,0,w-width),Mathf.Clamp(h-P.Y-height,0,h-height),width,height);
        var e=Event.current;
        if(detail){
            if(e.type==EventType.ScrollWheel&&r.Contains(e.mousePosition)&&e.delta.y<0)readingOlder=true;
            if(readingOlder&&GUI.Button(new Rect(r.xMax-104,r.yMax-32,100,28),"回到最新")){
                readingOlder=false;scrollChat.y=100000;
            }
            Fill(new Rect(r.x,r.y,width,12),blue);
            if(e.type==EventType.MouseDrag&&new Rect(r.x,r.y,width,16).Contains(e.mousePosition)){
                moved=true;P.X=(int)(r.x+e.delta.x);P.Y=(int)(h-r.y-height-e.delta.y);e.Use();
            }
            if(GUI.Button(EmojiButton(new Rect(r.x,r.yMax-32,96,30)),"原生表情")&&chat.Button_Expression&&chat.Button_Expression.isActiveAndEnabled&&chat.Button_Expression.IsInteractable())
                chat.Button_Expression.onClick.Invoke();
        }
        G.BeginArea(new Rect(r.x,r.y+14,width,height-48));
        var style=Label(16*P.Zoom/100);style.normal.textColor=Color.white;if(P.Pixel&&pixelFont)style.font=pixelFont;
        if(detail)scrollChat=G.BeginScrollView(scrollChat);
        else {scrollChat.y=100000;G.BeginScrollView(scrollChat);G.FlexibleSpace();}
        foreach(var line in history.Rows){
            float alpha=(float)line.Alpha(Time.unscaledTime,detail||chat.InputMsging);
            if(alpha<=0)continue;
            GUI.color=new Color(1,1,1,alpha);
            G.BeginHorizontal();
            if(line.Request!=null)InlineText(line.Request,style,width);
            else FlowText(line,style,width);
            G.EndHorizontal();GUI.color=Color.white;
        }
        SpeakingRows();G.EndScrollView();
        
        string hint=detail?GUI.tooltip:"";
        G.EndArea();
        if(detail&&Event.current.rawType==EventType.MouseUp)pressedKey="";
        if(!string.IsNullOrEmpty(hint)&&Event.current.type==EventType.Repaint){
            var mouse=Event.current.mousePosition;
            GUI.Box(new Rect(Mathf.Clamp(mouse.x+12,0,Math.Max(0,w-310)),Math.Max(0,mouse.y-52),308,48),
                hint,new GUIStyle(GUI.skin.box){richText=false,wordWrap=true});
        }
    }
}
}
