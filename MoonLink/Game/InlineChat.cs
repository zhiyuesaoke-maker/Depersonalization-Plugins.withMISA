using System;
using System.Linq;
using System.Reflection;
using UnityEngine;
using MOD;
using Game;
using MultiplayerNetwork;
namespace MoonLink {
public sealed partial class Panel {
    static readonly System.Reflection.PropertyInfo requestAllowed=typeof(UIRequestPanel).GetProperty("CanUseHeldRequests",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic);
    static readonly System.Reflection.FieldInfo requestBusy=typeof(UIRequestElement).GetField("_responseInFlight",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic);
    static bool CanDecide(UIRequestPanel ui,UIRequestElement row)=>requestAllowed?.GetValue(ui) is true&&requestBusy?.GetValue(row) is false&&
        !Composing()&&!NetworkWaitRecovery.IsBlockingUIInput&&row.Button_Agree.IsInteractable()&&row.Button_Refuse.IsInteractable();
    readonly RequestHistory requests=new RequestHistory();
    bool inlineNew;
    string pressedKey="";
    static readonly MethodInfo elapsedMethod=typeof(NetworkRequestSystem).GetMethod("TryGetClientRequestElapsed",BindingFlags.NonPublic|BindingFlags.Instance);
    static readonly MethodInfo closedMethod=typeof(NetworkRequestSystem).GetMethod("IsClientRequestClosed",BindingFlags.NonPublic|BindingFlags.Instance);
    void ClearInline(){
        if(requests.Items.Count!=0)dirty=true;
        requests.Clear();inlineNew=false;pressedKey="";
    }
    static AskKind TeamKind(RequestTeamData team)=>team.RequestCaptain?AskKind.Captain:AskKind.Invite;
    bool Addressed(RequestTeamData team,string key){
        return team.RequestId==key&&team.RequestType==ERequestType.Team&&team.SelfId!=manager.NetworkPlayerId&&
            NetworkRequestSystem.GetLocalRequestRoleKey(team)==manager.NetworkPlayerId&&
            team.Decisions?.Count(d=>d!=null&&d.PlayerId==manager.NetworkPlayerId)==1;
    }
    double Remaining(string key){
        var args=new object[]{key,0f};
        if(elapsedMethod?.Invoke(manager.RequestSystem,args) is true&&args[1] is float seconds&&seconds>=0&&float.IsFinite(seconds)){
            double duration=BattleConfig.Instance.RequestWaitTime;
            if(duration>0)return Math.Max(0,duration-seconds);
        }
        return -1;
    }
    void RefreshOne(InlineRequest item){
        var pool=CoreHelper.NetworkDynamicRecord?.RequestRecord?.RequestPool;
        if(pool==null){item.Sync(AskState.Waiting,-1);return;}
        if(!pool.TryGetValue(item.Key,out var data)||!(data is RequestTeamData team)||
           team.SelfId!=item.Sender||TeamKind(team)!=item.Kind||item.Recipient!=manager.NetworkPlayerId||!Addressed(team,item.Key)){
            item.Sync(AskState.Closed,-1);return;
        }
        var state=team.Decisions.Single(d=>d!=null&&d.PlayerId==item.Recipient).State;
        if(state==ERequestDecision.Accepted)item.Sync(AskState.Accepted,-1);
        else if(state==ERequestDecision.Rejected)item.Sync(AskState.Declined,-1);
        else if(state==ERequestDecision.Timeout)item.Sync(AskState.Expired,-1);
        else if(state!=ERequestDecision.None||closedMethod?.Invoke(manager.RequestSystem,new object[]{item.Key}) is true)item.Sync(AskState.Closed,-1);
        else item.Sync(AskState.Waiting,Remaining(item.Key));
    }
    void SyncInline(){
        if(!P.MC||!manager||scopeId==""){ClearInline();return;}
        if(!detail||visible||SettingsOpen||editor||!Application.isFocused)pressedKey="";
        try{
            var pool=CoreHelper.NetworkDynamicRecord?.RequestRecord?.RequestPool;
            if(pool!=null)foreach(var pair in pool){
                if(!(pair.Value is RequestTeamData team)||!Addressed(team,pair.Key)||string.IsNullOrEmpty(team.SelfId)||
                    !names.ContainsKey(team.SelfId)||requests.Items.Any(q=>q.Key==pair.Key)||
                    !team.Decisions.Any(d=>d!=null&&d.PlayerId==manager.NetworkPlayerId&&d.State==ERequestDecision.None))continue;
                var seat=manager.ClientDynamicDatas.RoomPlayerData.PlayerDatas.FirstOrDefault(p=>p!=null&&p.PlayerId==team.SelfId);
                if(seat==null)continue;
                string name=Party.Clean(string.IsNullOrWhiteSpace(seat.RoleName)?seat.PlayerName:seat.RoleName);
                if(requests.Observe(pair.Key,team.SelfId,manager.NetworkPlayerId,name==""?Who(team.SelfId):name,TeamKind(team),Time.unscaledTime)!=null)
                    dirty=inlineNew=true;
            }
            foreach(var item in requests.Items)if(item.Pending)RefreshOne(item);
        }catch(Exception){foreach(var item in requests.Items)if(item.Pending)item.Sync(AskState.Waiting,-1);}
    }
    UIRequestElement Resolve(InlineRequest item){
        if(!P.MC||!detail||!ChatOpen||!chat.IsInDetailDisplayState||visible||SettingsOpen||editor||
           !Application.isFocused||!manager||!item.CanClick(true,true,manager.NetworkPlayerId)||
           !names.ContainsKey(item.Sender)||!requests.Items.Contains(item)||!PrefabSingleton<UIRequestPanel>.HasInstance)return null;
        var panel=PrefabSingleton<UIRequestPanel>.Instance;
        if(!panel||!panel.IsOpen||closedMethod==null)return null;
        var row=panel.Elements.SingleOrDefault(x=>x&&x.Key==item.Key);
        return row&&row.isActiveAndEnabled&&row.Button_Agree&&row.Button_Refuse&&
            row.Button_Agree.isActiveAndEnabled&&row.Button_Refuse.isActiveAndEnabled&&CanDecide(panel,row)?row:null;
    }
    void Decide(InlineRequest item,bool accept){
        try{
            RefreshOne(item);
            var row=Resolve(item);
            if(!row||!item.Claim(detail,CanDecide(PrefabSingleton<UIRequestPanel>.Instance,row),manager.NetworkPlayerId))return;
            (accept?row.Button_Agree:row.Button_Refuse).onClick.Invoke();
        }catch(Exception){item.Sync(AskState.Closed,-1);}
    }
    static GUIStyle Span(GUIStyle layout,Color color){
        var s=new GUIStyle(layout){wordWrap=false,richText=false,stretchWidth=false,alignment=TextAnchor.MiddleLeft,
            margin=new RectOffset(),padding=new RectOffset()};
        s.normal.textColor=s.hover.textColor=s.active.textColor=s.focused.textColor=color;
        return s;
    }
    void InlineText(InlineRequest item,GUIStyle layout,float width){
        var magenta=Span(layout,new Color(1,.34f,.9f));
        var plain=Span(layout,Color.white);
        var clock=Span(layout,new Color(.79f,.85f,.93f));
        var label=item.Name.Replace("<","〈").Replace(">","〉");
        bool live=item.State==AskState.Waiting;
        bool allowed=false;
        if(detail&&live)try{allowed=Resolve(item)!=null;}catch(Exception){}
        float Size(string text)=>plain.CalcSize(new GUIContent(text)).x;
        float actions=live?Size("[×]")+Size("[√]")+16:0;
        float suffix=actions+Size(item.Status)+6;
        float body=Size(item.Caption)+6;
        float available=width-50;
        bool wrap=available<suffix+body+Size("<四个汉字>");
        float maxName=Math.Max(Size("<…>"),available-body-(wrap?0:suffix));
        int chars=label.Length;
        while(chars>0&&Size("<"+label.Substring(0,chars)+(chars<label.Length?"…":"")+">")>maxName)chars--;
        if(chars>0&&char.IsHighSurrogate(label[chars-1]))chars--;
        var name="<"+label.Substring(0,chars)+(chars<label.Length?"…":"")+">";
        G.BeginVertical();G.BeginHorizontal();
        if(detail&&nativeInput&&!editor&&names.ContainsKey(item.Sender)){if(GUI.Button(GUILayoutUtility.GetRect(new GUIContent(name),magenta,new GUILayoutOption[]{G.Width(Size(name)+2)}),new GUIContent(name,label+" · 点击私聊"),magenta))Whisper(item.Sender);}else G.Label(name,magenta);G.Space(4);G.Label(item.Caption,plain);
        if(wrap){G.EndHorizontal();G.BeginHorizontal();}
        void Link(bool yes){
            string glyph=yes?"[√]":"[×]";
            var style=Span(layout,yes?new Color(.32f,1,.48f):new Color(1,.32f,.32f));
            G.Space(6);
            if(!detail){G.Label(glyph,style);return;}
            var content=new GUIContent(glyph,(yes?"同意":"拒绝")+" · "+label+(allowed?"":"（等待原版允许，请使用原版流程）"));
            Rect at=GUILayoutUtility.GetRect(content,style,new GUILayoutOption[]{G.Width(Size(glyph)+2)});
            if(!allowed){GUI.Label(at,content,style);return;}
            string token=item.Key+glyph;
            var e=Event.current;
            if(e.type==EventType.MouseDown&&e.button==0&&at.Contains(e.mousePosition))pressedKey=token;
            // Plain label style: Unity supplies clipping and press/release capture only.
            if(GUI.Button(at,content,style)&&pressedKey==token){pressedKey="";Decide(item,yes);}
        }
        if(live){Link(false);Link(true);}
        G.Space(6);G.Label(item.Status,clock);G.EndHorizontal();G.EndVertical();
    }
}
}
