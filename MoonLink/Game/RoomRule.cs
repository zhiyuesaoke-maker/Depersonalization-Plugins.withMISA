#if PAIR
using System;
using System.Linq;
using MOD;
using MultiplayerNetwork;
using ProjectX.Modding;
namespace MoonLink {
public sealed partial class Panel {
    const string RuleOwner="org.paper.moonlink.pair.wait";
    readonly TimerRule timer=new TimerRule();
    string proposal="",approved="",roster="";
    float proposedAt;
    bool hooked,activeRule;
    void InstallRule(){
        if(!Network.IsServer)return;
        hooked=ModHooks.Register(typeof(MOD_Entity_MultipleAreaNode).FullName,"UpdateAreaState",prefix:BeforeArea,
          parameterTypeNames:new[]{typeof(GamePlayTag.EMultipleAreaCheckType).FullName,"System.String","System.Int32","System.Int32","System.Single"},owner:RuleOwner);
    }
    void ReleaseRule(){
        if(hooked)ModHooks.UnregisterOwner(RuleOwner);
        hooked=activeRule=false;timer.Reset();proposal=approved=roster="";
    }
    string[] Guests(){
        var all=manager.ClientDynamicDatas.RoomPlayerData.PlayerDatas.Where(x=>x!=null&&x.ConnectionState!=ENetworkRoomPlayerConnectionState.Removed).ToArray();
        if(all.Length<2||all.Length>4||all.Any(x=>x.ConnectionState!=ENetworkRoomPlayerConnectionState.Connected||string.IsNullOrEmpty(x.PlayerId))||
           !all.Select(x=>x.PlayerId).OrderBy(x=>x).SequenceEqual(manager.PlayerIds.OrderBy(x=>x)))return Array.Empty<string>();
        return all.Where(x=>x.PlayerId!=manager.NetworkPlayerId).Select(x=>x.PlayerId).OrderBy(x=>x).ToArray();
    }
    bool RuleReady(){
        if(!hooked||!Network.IsServer||!P.FastInteract||timer.Percent!=P.WaitPercent||realRoom==null||!Live())return false;
        var guests=Guests();
        return roster==string.Join("|",guests)&&timer.Ready(guests,Now)&&guests.All(id=>links.Values.Any(x=>x.id==id&&Ready(x)));
    }
    bool BeforeArea(object instance,object[] args,ref object result){
        try{
            if(instance is MOD_Entity_MultipleAreaNode node&&node&&args.Length==5&&args[4] is float seconds&&seconds>0&&
               CoreHelper.IsServerOrSingle&&RuleReady()&&node.ShouldUseMultipleAreaInteraction())
                args[4]=seconds*(timer.Percent/100f);
        }catch(Exception){timer.Reset();}
        return true;
    }
    void CheckRule(){
        if(timer.Value!=""&&(!P.FastInteract||timer.Percent!=P.WaitPercent||roster!=string.Join("|",Guests())))timer.Reset();
        if(!P.FastInteract&&approved!=""){
            if(links.TryGetValue(0,out var h))Send(h,'U',"A"+approved);
            approved="";activeRule=false;
        }
        if(Now-proposedAt>4.5f){activeRule=false;approved=proposal="";}
    }
    void RuleBeat(Seat s){
        if(Network.IsServer){
            if(hooked&&timer.Value!="")Send(s,'U',(RuleReady()?"S":"P")+timer.Value);
        }else if(s.cid==0&&approved!=""&&approved==proposal&&P.FastInteract)Send(s,'U',"Y"+approved);
    }
    void RuleMessage(Seat from,string msg){
        if(!TimerRule.Parse(msg,out var n,out var op))return;
        if(Network.IsServer){timer.Vote(from.id,msg,Now);return;}
        if(from.cid!=0||op!='P'&&op!='S')return;
        bool current=op=='S'&&approved==msg.Substring(1);
        if(current!=activeRule)Push(new History.Line{Notice=true,Text=current?"房主确认计时规则已生效 · "+n+"%":"等待全员确认，计时恢复原版"});
        activeRule=current;
        proposedAt=Now;
        if(proposal==msg.Substring(1))return;
        proposal=msg.Substring(1);approved="";
        Push(new History.Line{Notice=true,Text="房主提议多人节点等待 "+n+"% · 在联机页确认，须全员同意"});
    }
    void RuleSettings(){
        if(!P.FastInteract){Text("快捷交互关闭 · 小工具页可启用");return;}
        if(Network.IsServer){
            if(!hooked){Text("原生计时挂接不可用，保持原版");return;}
            var guests=Guests();
            if(timer.Value==""){
                if(guests.Length>0&&G.Button("向全部成员提议等待 "+P.WaitPercent+"%")){
                    roster=string.Join("|",guests);timer.Start(P.WaitPercent);heartbeat=0;
                }
            }else{
                Text(RuleReady()?"全员确认 · 后续合格节点采用 "+timer.Percent+"%":"等待全员同意 · 仍用原版");
                if(G.Button("恢复原版计时"))timer.Reset();
            }
        }else if(proposal!=""&&TimerRule.Parse("P"+proposal,out var n,out _)){
            Text("仅缩放后续多人节点等待时间到 "+n+"%，不豁免参与者");
            if(approved!="")Text(activeRule?"已收到房主生效回执":"等待全员确认");
            if(approved==""&&G.Button("本次同意 "+n+"%")){approved=proposal;heartbeat=0;}
            if(approved!=""&&G.Button("撤回同意")){
                if(links.TryGetValue(0,out var h))Send(h,'U',"A"+approved);
                approved="";activeRule=false;
            }
        }
    }
}
}
#endif
