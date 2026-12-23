using System;
using System.Linq;
using System.Threading.Tasks;
using MOD;
using Game;
using UnityEngine;
namespace MoonLink {
public sealed partial class Panel {
#if PAIR
    bool HostAllows()=>Network.IsServer?hostActions:links.TryGetValue(0,out var host)&&Ready(host)&&(host.flags&128)!=0;
    Seat pendingAction;
    string pendingName,pendingArea;
    float expires,cooldown;
    Task nativeCall;object callScope;
    string AcceptInvite(string player){
        if(!GameStage||!detail||!Application.isFocused)return "未执行 · 请在游戏聊天中确认";
        var rows=requests.Items.Where(q=>q.Kind==AskKind.Invite&&q.Sender==player&&q.Recipient==manager.NetworkPlayerId&&q.State==AskState.Waiting).ToArray();
        if(rows.Length!=1)return "未找到唯一有效的本人邀请";
        var row=rows[0];
        Decide(row,true);
        return row.State==AskState.Sent?"已交原生邀请处理 · 结果见原消息":"当前不可确认，请核对原生邀请";
    }
    string Invite(string player){
        if(pendingAction!=null||!detail||!chat||!Application.isFocused)return "未发起邀请";
        var result=ScheduleChoice(player,"邀请组队");
        if(pendingAction!=null&&pendingAction.id==player&&pendingName=="邀请组队"&&!chat.TryExitDetailChatByShortcut()){
            pendingAction=null;return "未退出聊天，邀请取消";
        }
        return result;
    }
    void IToolWorld.Trade(string player,bool give){
        Push(new History.Line{Notice=true,Text=ScheduleChoice(player,give?"给予道具":"索取道具")});
    }
    string ScheduleChoice(string player,string action){
        if(realRoom==null||pendingAction!=null||nativeCall!=null||Now<cooldown||!HostAllows())return "未执行 · 检查频道、房主许可及操作间隔";
        var seat=links.Values.FirstOrDefault(x=>x.id==player);
        if(!Ready(seat)||!LocalTo(seat)||action!="邀请组队"&&(!P.Pocket||!PocketPeer(player)))return "未执行 · 需要同区及双方授权";
        pendingAction=seat;pendingName=action;pendingArea=roomKey;expires=Now+1.5f;
        return "正在核验原生选项 · "+action;
    }
    void RunChoice(){
        if(nativeCall!=null&&nativeCall.IsCompleted){
            if(nativeCall.IsFaulted){_ = nativeCall.Exception;if(realRoom!=null&&callScope==realRoom)Push(new History.Line{Notice=true,Text="原生操作异常，请检查原版状态"});}
            nativeCall=null;callScope=null;
        }
        var seat=pendingAction;if(seat==null)return;
        pendingAction=null;
        try{
            var me=manager.NetworkPlayerId;
            if(!Application.isFocused||Now>expires||!Ready(seat)||!links.TryGetValue(seat.cid,out var current)||current!=seat||
               !HostAllows()||pendingArea!=roomKey||!LocalTo(seat)||CoreHelper.ControlledRoleKey!=me||CoreHelper.PlayerId!=me||
               pendingName!="邀请组队"&&(!P.Pocket||!PocketPeer(seat.id)))throw new InvalidOperationException();
            if(detail||!ToolScope()||Editing()||Composing()||!CoreHelper.MapHero||!CoreHelper.MapHero.IsEnableControl){
                pendingAction=seat;return;
            }
            if(!CoreHelper.RoleInfos.TryGetValue(seat.id,out var role)||role==null||role.Key!=seat.id)throw new InvalidOperationException();
            var menu=role.GetOptions(me,false);
            var option=menu.Options.SingleOrDefault(x=>x?.OptionNameKey?.KeyData?.TarKey==pendingName);
            if(option?.Callback==null||option.Callback.GetInvocationList().Length!=1||option.CheckLock()||option.UnitOccupancyBussy()||
                option.CanTriggerActionCostCallback!=null||menu.IsInteractionAvailable?.Invoke()!=true)throw new InvalidOperationException();
            cooldown=Now+3;
            callScope=realRoom;nativeCall=option.Callback.Invoke();
            Push(new History.Line{Notice=true,Text=pendingName+"已交给游戏 · 请以原生确认和结果为准"});
        }catch(Exception){Push(new History.Line{Notice=true,Text="未确认执行 · 原生选项不可用、已锁定或环境变化"});}
    }
#else
    void IToolWorld.Trade(string player,bool give){}
    void RunChoice(){}
#endif
}
}
