using System;
using System.Collections.Generic;
using System.Linq;
namespace MoonLink {
public enum AskKind { Invite, Captain, Tpa, TpaHere }
public enum AskState { Waiting, Sent, Accepted, Declined, Expired, Closed }
public sealed class InlineRequest {
    public readonly string Key,Sender,Recipient,Name;
    public readonly double Arrival;
    public readonly AskKind Kind;
    public AskState State {get;private set;}
    public int Seconds {get;private set;}=-1;
    public bool Pending=>State==AskState.Waiting||State==AskState.Sent;
    public string Caption=>Kind switch {
        AskKind.Invite=>"邀请你加入队伍", AskKind.Captain=>"申请成为队长",
        AskKind.Tpa=>"请求传送到你这里", _=>"请求你传送过去"
    };
    public string Status=>State switch {
        AskState.Accepted=>"[已同意]",AskState.Declined=>"[已拒绝]",AskState.Expired=>"[已过期]",
        AskState.Closed=>"[原版已关闭]",AskState.Sent=>"[等待原版确认]",
        _=>Seconds<0?"[等待计时]":"["+Seconds+"s]"
    };
    internal InlineRequest(string key,string sender,string recipient,string name,AskKind kind,double now){
        Key=key;Sender=sender;Recipient=recipient;Name=name;Kind=kind;Arrival=now;
    }
    public void Sync(AskState value,double left){
        if(!Pending)return;
        if(value!=AskState.Waiting){State=value;return;}
        Seconds=double.IsFinite(left)&&left>=0&&left<=86400?(int)Math.Ceiling(left):-1;
        if(Seconds==0)State=AskState.Expired;
    }
    public bool CanClick(bool detail,bool authorized,string me)=>detail&&authorized&&Recipient==me&&
        State==AskState.Waiting&&Seconds>0&&(Kind==AskKind.Invite||Kind==AskKind.Captain);
    public bool Claim(bool detail,bool authorized,string me){
        if(!CanClick(detail,authorized,me))return false;
        State=AskState.Sent;return true;
    }
}
public sealed class RequestHistory {
    readonly List<InlineRequest> items=new List<InlineRequest>();
    public IReadOnlyList<InlineRequest> Items=>items;
    public InlineRequest Observe(string key,string sender,string me,string name,AskKind kind,double at){
        if(string.IsNullOrWhiteSpace(key)||string.IsNullOrWhiteSpace(sender)||string.IsNullOrWhiteSpace(me)||sender==me)return null;
        var item=items.Find(x=>x.Key==key);
        if(item!=null){
            if(item.Sender==sender&&item.Recipient==me&&item.Kind==kind)return item;
            item.Sync(AskState.Closed,-1);return null;
        }
        if(items.Count>=64){
            int old=items.FindIndex(x=>!x.Pending);
            if(old<0)return null;
            items.RemoveAt(old);
        }
        item=new InlineRequest(key,sender,me,name,kind,at);items.Add(item);return item;
    }
    public void Clear(){items.Clear();}
}
}
