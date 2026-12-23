using System;
using System.Linq;
using UnityEngine;
namespace MoonLink {
internal interface IToolWorld {
    bool Context(out object room,out string id,out string key);
    System.Collections.Generic.IEnumerable<Member> Members(string key,string id);
    bool Bind(KeyCode key);
    void Unbind();
    bool Poll(out PinKind kind,out Vector3 point);
    Vector2 Anchor {get;}
    void Trade(string id,bool give);
    void SharePoint(PinKind kind,Vector3 pos);
}
internal sealed class Toolbox {
    readonly IToolWorld world;
    readonly Markers marks;

    readonly Preferences p;

    readonly Func<string> selectSound;
    readonly string[] keyNames={"E","G","H","J","K","P·队伍冲突"};
    readonly KeyCode[] codes={KeyCode.E,KeyCode.G,KeyCode.H,KeyCode.J,KeyCode.K,KeyCode.P};
    object current;
    string self;
    float next;

    bool showList;string selected;
    float previewUntil;
    int example;
    Member[] members=Array.Empty<Member>();
    string note="等待游戏房间";
    public Toolbox(Store store,GameObject owner,IToolWorld source,Func<string> picker){
        world=source;marks=new Markers(store,owner);
        p=store.P;selectSound=picker;
    }
    public void Leave(){
        selected=null;current=null;self=null;members=Array.Empty<Member>();showList=false;
        marks.Leave();world.Unbind();next=0;
    }
    public void Dispose(){Leave();marks.Dispose();}
    public void Refresh(){
        try{
            if(!(p.Pings||p.Pocket)||!Application.isFocused||!world.Context(out var room,out var id,out var key)){
                Leave();note="等待联机探索房间";return;
            }
            if(!ReferenceEquals(room,current)||id!=self||key!=roomKey){
                Leave();current=room;self=id;roomKey=key;
            }
            if(p.Pocket&&Time.unscaledTime>=next){
                next=Time.unscaledTime+.3f;
                members=PocketList.Current(world.Members(key,id),key).ToArray();
            }
            if(!p.Pocket){members=Array.Empty<Member>();showList=false;}
            if(!p.Pings){world.Unbind();marks.Leave();note="标点已关闭";return;}
            marks.Enter(room,id);
            if(!world.Bind(codes[p.PingKey])){note="界面或输入占用，暂不注册";return;}
            note="本机标点已注册 "+keyNames[p.PingKey];
            if(world.Poll(out var kind,out var pos)&&marks.Mark(kind,pos))world.SharePoint(kind,pos);
        }catch(Exception e){Leave();note="当前适配不可用 "+e.GetType().Name;}
    }
    string roomKey;
    public void SharedTone(byte[] b)=>marks.SharedTone(b);
    public void Audition(byte[] data)=>marks.Play(data);
    public void PingSound()=>marks.Play();
    public void Remote(Pins points)=>marks.Render(Camera.main,points);
    public void Overlay(){
        if(current==null||!Application.isFocused)return;
        if(p.Pings)marks.Render(Camera.main);
        if(!p.Pocket)return;
        var anchor=world.Anchor;
        if(GUI.Button(new Rect(anchor.x,anchor.y,114,31),"同房成员"))showList=!showList;
        if(!showList)return;
        if(members.Length==0){GUI.Box(new Rect(anchor.x,anchor.y+36,228,38),"无可确认的同房成员");return;}
        for(int i=0;i<members.Length;i++){
            var m=members[i];var old=GUI.color;
            if(!m.Agreed)GUI.color=new Color(.62f,.62f,.62f,1);
            var rect=new Rect(anchor.x,anchor.y+38+i*42,172,38);
            if(m.Agreed&&m.Id!=self){
                if(GUI.Button(rect,"选择交互"))selected=selected==m.Id?null:m.Id;
                if(selected==m.Id){
                    float x=Mathf.Clamp(rect.xMax+4,0,Screen.width-130);
                    if(GUI.Button(new Rect(x,rect.y,62,38),"给予")){world.Trade(m.Id,true);selected=null;showList=false;}
                    if(GUI.Button(new Rect(x+64,rect.y,62,38),"索取")){world.Trade(m.Id,false);selected=null;showList=false;}
                }
            }else GUI.Box(rect,m.Id==self?"本人":"未确认授权");
            if(m.Portrait is Sprite sprite&&sprite&&sprite.texture){
                var src=sprite.rect;var texture=sprite.texture;
                GUI.DrawTextureWithTexCoords(new Rect(rect.x+4,rect.y+3,32,32),texture,
                    new Rect(src.x/texture.width,src.y/texture.height,src.width/texture.width,src.height/texture.height),true);
            }
            GUI.color=old;
            if(selected!=m.Id&&rect.Contains(Event.current.mousePosition))GUI.Box(new Rect(Mathf.Clamp(rect.xMax+4,0,Screen.width-260),rect.y,260,38),m.Name+"  #"+m.Id,new GUIStyle(GUI.skin.box){richText=false});
        }
    }
    static void Info(string value)=>G.Label(value,new GUIStyle(GUI.skin.label){
        fontSize=15,wordWrap=true,richText=false,normal={textColor=new Color(.12f,.22f,.32f)}});
    static bool Toggle(bool state,string label){
        var s=new GUIStyle(GUI.skin.toggle){fontSize=16};
        s.normal.textColor=s.onNormal.textColor=s.hover.textColor=s.onHover.textColor=Color.black;
        return G.Toggle(state,label,s,G.Height(28));
    }
    public void Settings(){
        Info("01    标点    /    默认本机 · 同室授权后尝试共享");
        p.Pings=Toggle(p.Pings,"启用标点 · 建议先检查原生按键冲突");
        Info("E 也是存放物品键，P 是队伍键。建议 G。画板、输入框、物品界面和投票期间暂停。");
        p.PingKey=G.Toolbar(p.PingKey,keyNames,G.Height(32));
        p.PingEdge=Toggle(p.PingEdge,"屏幕边沿显示方位");
        Info("保留 "+p.PingSeconds+" 秒    ·    最快每 0.5 秒一次    ·    最多 5 个");
        p.PingSeconds=Mathf.RoundToInt(G.HorizontalSlider(p.PingSeconds,3,7));
        Info("提示音");
        p.PingSound=G.Toolbar(p.PingSound,new[]{"静音","原创双音","默认待提供","自定义"},G.Height(32));
        if(p.PingSound==2)Info("未提供默认素材，当前静音。");
        if(p.PingSound==3){
            Info("单声道 PCM16 WAV · 8–48 kHz · ≤ 1 秒 · 标准 44 字节头");
            if(G.Button("选择并保存本机 WAV",G.Height(30))){
                try{var path=selectSound();if(!string.IsNullOrEmpty(path))marks.Import(path);}
                catch(Exception){marks.Notice="文件不符合格式或无法保存，原音频保留。";}
            }
        }
        if(G.Button("试听",G.Height(30)))marks.Play();
        Info(note+"  "+marks.Notice);
        Info("本机示例 · 点击类型预览图标与声音");
        int pick=G.Toolbar(example,new[]{"位置","门","角色","交互"},G.Height(30));
        if(pick!=example){example=pick;marks.Play();previewUntil=Time.unscaledTime+p.PingSeconds;}
        if(G.Button("预览标点",G.Height(28))){marks.Play();previewUntil=Time.unscaledTime+p.PingSeconds;}
        G.Space(48);
        if(Event.current.type==EventType.Repaint&&Time.unscaledTime<previewUntil){
            var box=GUILayoutUtility.GetLastRect();
            Markers.Icon(box.center.x,box.center.y,(PinKind)example,Mathf.Clamp01((previewUntil-Time.unscaledTime)*3));
        }
        Info("02    四次元口袋    /    双方同意");
        p.Pocket=Toggle(p.Pocket,"显示同区成员并允许原生给予与索取请求");
        Info("仅列出已核实同房的成员。多人版需房主开放、双方勾选，仍由原生选物与确认。");
        Info("03    私房规则    /    仅计时可在多人版经全员确认生效");
        p.WaiveWait=Toggle(p.WaiveWait,"不必等我 · 未接入");
        p.Abstain=Toggle(p.Abstain,"启用弃权按钮 · 未接入");
        p.FastInteract=Toggle(p.FastInteract,"允许提议或同意计时规则 · 本次仍需在联机页确认");
        if(p.FastInteract){
            Info("期望等待时长 "+p.WaitPercent+"%（0% 请求即时，须全员确认）");
            p.WaitPercent=Mathf.RoundToInt(G.HorizontalSlider(p.WaitPercent,0,100));
        }
    }
}
}
