using System;
using System.Collections.Generic;
namespace MoonLink {
// One mailbox per authenticated seat. Tokens are never reused across joins.
public sealed class Delivery {
    readonly Queue<string> seen=new Queue<string>();
    readonly Dictionary<string,History.Line> pending=new Dictionary<string,History.Line>();
    static string Tag(string from,string to)=>ScopeGate.Stamp(from)+"."+ScopeGate.Stamp(to)+":";
    public static string Pack(string from,string to,string token,string body)=>Tag(from,to)+token+":"+body;
    public static bool Valid(string s)=>s!=null&&s.Length>83&&s[24]=='.'&&s[49]==':'&&s[82]==':'&&Guid.TryParseExact(s.Substring(50,32),"N",out _)&&Pair.Valid('M',s.Substring(83));
    public static bool Matches(string s,string from,string to)=>Valid(s)&&s.StartsWith(Tag(from,to),StringComparison.Ordinal);
    public bool First(string id){
        if(seen.Contains(id))return false;
        seen.Enqueue(id);if(seen.Count>96)seen.Dequeue();return true;
    }
    public void Track(string id,History.Line line){pending[id]=line;line.Delivery="待确认";}
    public bool Confirm(string id){
        if(!pending.TryGetValue(id,out var line))return false;
        pending.Remove(id);line.Delivery="已送达";return true;
    }
    public void Expire(double now){
        if(pending.Count==0)return;
        foreach(var id in new List<string>(pending.Keys)){
            var row=pending[id];if(now-row.Arrival<10)continue;
            row.Delivery="未确认";pending.Remove(id);
        }
    }
}
}
