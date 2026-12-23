using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using MultiplayerNetwork;
using Game;
using MOD;
namespace MoonLink {
public sealed partial class Panel {
    readonly Party party=new Party();
    readonly List<string> status=new List<string>();
    readonly Dictionary<string,string> names=new Dictionary<string,string>();
    readonly Dictionary<string,string> areas=new Dictionary<string,string>();
    readonly Dictionary<string,string> publicTasks=new Dictionary<string,string>();
    string fight="",diag="",tracked="",query="",exportNote="",scopeId="";
    float scanAt,sampleAt,nextLatency;
    NetworkLatencyChecker localLatency;
    readonly List<string> signals=new List<string>();
    int LocalPing(){
        try{
            if(!localLatency&&Time.unscaledTime>=nextLatency){
                nextLatency=Time.unscaledTime+3;
                localLatency=UnityEngine.Object.FindObjectsOfType<NetworkLatencyChecker>().FirstOrDefault(x=>x&&x.IsOwner&&x.IsSpawned);
            }
            if(localLatency&&localLatency.IsSpawned&&localLatency.IsOwner){
                float s=localLatency.GetLatency();
                if(s>0&&s<60)return Mathf.RoundToInt(s*1000);
            }
        }catch(Exception){}
        return -1;
    }
    static readonly System.Reflection.FieldInfo loadingProgress=typeof(UINetLoadingPanel).GetField("_playerProgress",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance);
    static string Progress(UINetLoadingPanel panel,string id){
        try{
            if(loadingProgress?.GetValue(panel) is Dictionary<string,float> values&&values.TryGetValue(id,out float v)&&v>=0&&v<=1)return " · 加载显示 "+Mathf.RoundToInt(100*v)+"%";
        }catch(Exception){}
        return " · 未确认加载完成";
    }
    static string Shown(Text t)=>t&&t.isActiveAndEnabled&&t.canvas&&t.canvas.enabled&&t.color.a>0?Party.Clean(t.text):"";
    string Who(string id)=>id!=null&&names.TryGetValue(id,out string n)?n:"未确认";
    void ClearParty(){
        localLatency=null;signals.Clear();party.Clear();status.Clear();names.Clear();areas.Clear();publicTasks.Clear();
        fight=diag=tracked=query=exportNote=scopeId="";scanAt=sampleAt=0;ClearInline();EndLink();
    }
    void RefreshParty(){
        try{
            var room=manager?manager.ClientDynamicDatas?.RoomData:null;
            var seats=manager?manager.ClientDynamicDatas?.RoomPlayerData?.PlayerDatas:null;
            if(room==null||seats==null||string.IsNullOrEmpty(room.HostPlayerId)||string.IsNullOrEmpty(manager.NetworkPlayerId)||
                !seats.Any(x=>x!=null&&x.PlayerId==manager.NetworkPlayerId&&x.ConnectionState==ENetworkRoomPlayerConnectionState.Connected)){
                if(scopeId!="")ClearParty();return;
            }
            string stamp=room.CreateAt+"|"+room.HostPlayerId+"|"+manager.NetworkPlayerId+"|"+manager.GameStageSystem.WorldGeneration;
            if(scopeId!=stamp){ClearParty();scopeId=stamp;}
            if(Time.unscaledTime<scanAt)return;scanAt=Time.unscaledTime+.2f;
            names.Clear();areas.Clear();status.Clear();diag="";
            var visibleSeats=seats.Where(x=>x!=null&&!string.IsNullOrEmpty(x.PlayerId)&&x.ConnectionState!=ENetworkRoomPlayerConnectionState.Removed).Take(4).ToArray();
            foreach(var p in visibleSeats)names[p.PlayerId]="["+(p.Index+1)+"] "+Party.Clean(string.IsNullOrEmpty(p.RoleName)?p.PlayerName:p.RoleName);
            TickLink();
            // Optional HUD data can be unavailable during transitions. Never tear
            // down an authenticated channel solely because a widget failed.
            try{
            if(P.TeamStatus||P.Diagnostics){
                var load=PrefabSingleton<UINetLoadingPanel>.HasInstance?PrefabSingleton<UINetLoadingPanel>.Instance:null;
                int percent=load&&load.IsOpen&&load.Slider_Process?Mathf.RoundToInt(100*load.Slider_Process.normalizedValue):-1;
                var plot=PrefabSingleton<UINetworkPlayerPlotStatePanel>.HasInstance?PrefabSingleton<UINetworkPlayerPlotStatePanel>.Instance:null;
                var waiting=plot&&plot.IsOpen?plot.GetComponentsInChildren<UIPlayerTagElement>(false).Where(x=>x.IsMask).Select(x=>x.PlayerIndex).ToArray():Array.Empty<int>();
                string latency=MonoSingleton<Launcher>.HasInstance?Shown(MonoSingleton<Launcher>.Instance.Text_Latency):"";
                if(!int.TryParse(new string(latency.Where(char.IsDigit).ToArray()),out int ping))ping=LocalPing();
                int reconnect=0;
                foreach(var p in visibleSeats){
                    bool retry=p.ConnectionState==ENetworkRoomPlayerConnectionState.Reconnecting;
                    if(retry)reconnect++;
                    var state=retry?"重连中":p.ConnectionState==ENetworkRoomPlayerConnectionState.Offline?"离线":p.ConnectionState==ENetworkRoomPlayerConnectionState.Connected?"在线":"未知";
                    if(waiting.Contains(NetworkHelper.GetIndexByPlayerId(p.PlayerId)))state+=" · 剧情等待";
                    if(GameStage&&CoreHelper.RoleInfos!=null&&CoreHelper.RoleInfos.TryGetValue(p.PlayerId,out var role)&&role!=null&&role.SelfInBattle)state+=" · 战斗";
                    if(percent>=0)state+=manager.GameStageSystem.LoadingFinishPlayers?.Contains(p.PlayerId)==true?" · 已加载":Progress(load,p.PlayerId);
                    status.Add((p.PlayerId==room.HostPlayerId?"房主 ":"")+Who(p.PlayerId)+" "+state);
                }
                diag=(ping<0?"本机延迟未知":ping+" ms")+(percent>=0?" · 总加载 "+percent+"%":"")+" · 重连 "+reconnect;
                if(NetworkWaitRecovery.IsBlockingLocalControl)diag+=" · 正在等待";
                if(P.Diagnostics&&Time.unscaledTime>=sampleAt){party.Sample(ping,percent,waiting.Length,reconnect);sampleAt=Time.unscaledTime+1;}
            }
            if(!P.Diagnostics){party.ClearSamples();exportNote="";}
            if(P.Navigation&&GameStage)ReadMap();else {tracked="";signals.Clear();}
            if(P.TeamStatus&&NetworkWaitRecovery.IsBlockingLocalControl){
                var ids=NetworkWaitRecovery.CurrentContext?.Participants;
                if(ids!=null)status.Add("等待事件参与者（非责任判定） "+string.Join("、",ids.Where(names.ContainsKey).Take(4).Select(Who)));
            }
            if(P.DiceLog&&GameStage)ReadDice();else{party.ClearRolls();query="";}
            if(P.Tasks&&GameStage)ReadTasks();else{party.ClearTasks();publicTasks.Clear();}
            ReadBattle();
            }catch(Exception){status.Clear();signals.Clear();publicTasks.Clear();diag="当前界面数据不可用";fight="";}
        }catch(Exception){ClearParty();}
    }
    void ReadMap(){
        signals.Clear();
        if(PrefabSingleton<UINetworkMapSignalPanel>.HasInstance){
            var panel=PrefabSingleton<UINetworkMapSignalPanel>.Instance;
            foreach(var item in panel.GetComponentsInChildren<UINetworkSignalInfoElement>(false).Take(4)){
                if(!item.Image_RoleArrow||!item.Image_RoleArrow.isActiveAndEnabled)continue;
                var v=item.Image_RoleArrow.rectTransform.localRotation*Vector3.right;
                signals.Add("信号 "+Shown(item.Text_RoleName)+" "+Party.Direction(v.x*10,v.y*10));
            }
        }
        if(!names.ContainsKey(tracked))tracked="";
        if(!PrefabSingleton<UINetworkMapPanel>.HasInstance)return;
        var map=PrefabSingleton<UINetworkMapPanel>.Instance;
        if(!map.IsOpen)return;
        var self=map.PlayerPoints.FirstOrDefault(x=>x&&x.isActiveAndEnabled&&x.Rect);
        foreach(var point in map.OtherPoints){
            if(!point||!point.isActiveAndEnabled||!point.Rect||string.IsNullOrEmpty(point.Id)||!names.ContainsKey(point.Id)||point.Id==manager.NetworkPlayerId)continue;
            var data=manager.GameMapSystem.All.FirstOrDefault(x=>x!=null&&x.PlayerId==point.Id);
            if(data==null)continue;
            string arrow="";
            if(self){var d=point.Rect.position-self.Rect.position;arrow=Party.Direction(d.x,d.y);}
            areas[point.Id]=arrow+" 区域 "+data.PosIndex;
        }
    }
    void ReadTasks(){
        if(PrefabSingleton<UINetGamePanel>.HasInstance){
            foreach(var row in PrefabSingleton<UINetGamePanel>.Instance.GetComponentsInChildren<UINetGameTaskElement>(false)){
                var label=Shown(row.Text_TaskName);
                if(row.ShowConfig!=null&&label!=""&&publicTasks.Count<32)publicTasks["T"+row.ShowConfig.TaskId]=label;
            }
        }
        if(PrefabSingleton<UICluePanel>.HasInstance&&PrefabSingleton<UICluePanel>.Instance.IsOpen){
            foreach(var row in PrefabSingleton<UICluePanel>.Instance.GetComponentsInChildren<UIClueVerticalElement>(false)){
                if(row.Data==null||row.Data.IsLock||row.Data.IsAll||string.IsNullOrEmpty(row.Data.Key)||row.Data.IsRuleModuleClue&&!row.Data.IsActive)continue;
                var title=Shown(row.Text_TargetClueName);
                if(title!=""&&!title.Contains("？")&&publicTasks.Count<32)
                    publicTasks["K"+Simulation.Digest(System.Text.Encoding.UTF8.GetBytes("clue/"+row.Data.Key)).Substring(0,24)]="线索 "+title;
            }
            foreach(var row in PrefabSingleton<UICluePanel>.Instance.TaskChainElementList){
                if(!row||!row.isActiveAndEnabled||row.Data==null||string.IsNullOrEmpty(row.Data.ChainKey))continue;
                string title=Shown(row.Text_SelectedName)+Shown(row.Text_UnSelectedName);
                if(title!=""&&publicTasks.Count<32)publicTasks["K"+Simulation.Digest(System.Text.Encoding.UTF8.GetBytes("task/"+row.Data.ChainKey)).Substring(0,24)]=title;
            }
        }
        if(PrefabSingleton<UIClueDetailPanel>.HasInstance){
            var panel=PrefabSingleton<UIClueDetailPanel>.Instance;
            string label=Shown(panel.Text_Name);
            if(panel.IsOpen&&label!=""&&publicTasks.Count<32)publicTasks["C"+label]="线索 "+label;
        }
    }
    void ReadDice(){
        string record="";
        if(PrefabSingleton<UIDicePanel>.HasInstance&&PrefabSingleton<UIDicePanel>.Instance.IsOpen){
            var d=PrefabSingleton<UIDicePanel>.Instance;
            string result=Shown(d.Text_CheckResult);
            string pts=Shown(d.Text_AloneCountLeft)+Shown(d.Text_AloneCountRight);
            if(pts=="")pts=Shown(d.Text_AgainstCountLeft)+Shown(d.Text_AgainstCountRight);
            if(result!=""&&pts!=""){
                string vs=Shown(d.Text_AgainstCountOne)+Shown(d.Text_AgainstCountTwo);
                var players=d.GetComponentsInChildren<UIPlayerTagElement>(false).Select(x=>"#"+(x.PlayerIndex+1)).Distinct().Take(4);
                record=string.Join(" ",players)+" "+Shown(d.Text_DiceNameTxt)+" "+Shown(d.Text_CheckTarget)+" "+pts+(vs!=""?" 对 "+vs:"")+" "+result;
            }
        }
        if(PrefabSingleton<UIDiceBattlePanel>.HasInstance){
            var panel=PrefabSingleton<UIDiceBattlePanel>.Instance;
            if(panel.IsOpenRoll&&panel.Button_EnterBtn&&panel.Button_EnterBtn.isActiveAndEnabled){
                var rows=new List<string>();
                foreach(var row in panel.GetComponentsInChildren<UIMultipleRoleElement>(false).Take(4)){
                    string points=string.Join(" ",row.GetComponentsInChildren<UIMultipleCheckDiceElement>(false).Select(d=>Shown(d.Text_CheckNum)).Where(v=>v!=""));
                    string summary=Shown(row.Text_NormarlResult)+" "+Shown(row.Text_IconResult);
                    if(points!=""||summary.Trim()!="")rows.Add(Shown(row.Text_NameTxt)+" "+Shown(row.Text_CheckInfo)+" "+points+" "+summary);
                }
                if(rows.Count>0)record="对抗 · "+string.Join(" / ",rows);
            }
        }
        party.Record(record);
    }
    void ReadBattle(){
        fight="";
        var b=PrefabSingleton<UIBattlePanel>.HasInstance?PrefabSingleton<UIBattlePanel>.Instance:null;
        bool open=b&&b.IsOpen;
        if(open&&P.TeamStatus)status.Add("本机战斗 · "+b.ShowType);
        if(!P.BattleHud||!open){party.Turn(false);return;}
        bool mine=b.ShowType==UIBattlePanel.EShowType.ActionSelect&&b.Trans_SelectAction&&b.Trans_SelectAction.gameObject.activeInHierarchy&&
            b.Button_Attack&&b.Button_Attack.isActiveAndEnabled&&b.Button_Attack.IsInteractable();
        if(party.Turn(mine||b.ShowType==UIBattlePanel.EShowType.TargetSelect)&&mine&&P.TurnTone&&Application.isFocused)PreviewTone(true);
        fight=Shown(b.Text_RoundTip)+" "+(mine?"本机可选行动":b.ShowType==UIBattlePanel.EShowType.MultiplayerSelectFinish?"已准备 · 等待队友":b.ShowType.ToString())+" "+Shown(b.Text_ActionTitle);
        var fightData=CoreHelper.BattleHeroInfo?.CurFightContent;
        if(fightData!=null){
            fight="第 "+fightData.Round+" 回合 · "+fight;
            var actor=mine?fightData.CurControlRole:fightData.CurActionRole;
            if(actor!=null&&actor.Data!=null){
                fight+=" · "+Party.Clean(actor.Data.Name);
                var owners=names.Keys.Where(id=>fightData.CanPlayerControlBattleRole(actor,id)).Take(2).ToArray();
                if(owners.Length==1)fight+=" · "+Who(owners[0]);
            }
        }
    }
}
}
