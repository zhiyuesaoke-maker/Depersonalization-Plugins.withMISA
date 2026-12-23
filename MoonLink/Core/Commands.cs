using System;
using System.Collections.Generic;
using System.Linq;
namespace MoonLink {
public static class Commands {
    static readonly string[] verbs="help msg t tell r reply tpa tpahere tpacancel back team givehost".Split(' ');
    static readonly string[] actions="invite join quit kick".Split(' ');
    public static string Route(string text,bool chinese,bool composing){
        if(string.IsNullOrEmpty(text))return null;
        var trimmed=text.TrimStart();
        if(trimmed.StartsWith("/",StringComparison.Ordinal))return trimmed;
        return chinese&&!composing&&text[0]=='、'?"/"+text.Substring(1):null;
    }
    static string Next(ref string text,out bool closed){
        text=text.TrimStart();closed=true;
        if(text.StartsWith("\"",StringComparison.Ordinal)){
            int i=text.IndexOf('"',1);
            if(i<0){closed=false;return text.Substring(1);}
            string name=text.Substring(1,i-1);text=text.Substring(i+1);
            closed=text.Length==0||char.IsWhiteSpace(text[0]);return name;
        }
        int n=0;while(n<text.Length&&!char.IsWhiteSpace(text[n]))n++;
        string word=text.Substring(0,n);text=text.Substring(n);return word;
    }
    static bool Starts(string s,string q)=>s.StartsWith(q,StringComparison.OrdinalIgnoreCase);
    public static string Target(Member m,Member[] all){
        var name=m.Name;
        if(string.IsNullOrWhiteSpace(name)||name[0]=='#'||name.Contains('"')||name.Any(char.IsControl)||all.Count(x=>x.Name.Equals(name,StringComparison.OrdinalIgnoreCase))!=1)return "#"+m.Id;
        return name.Any(char.IsWhiteSpace)?"\""+name+"\"":name;
    }
    public static string[] Complete(string line,Member[] all){
        bool slash=line.StartsWith("/",StringComparison.Ordinal);
        string rest=slash?line.Substring(1):line, prefix="";
        if(slash){
            var verb=Next(ref rest,out _).ToLowerInvariant();
            if(rest=="")return verbs.Where(x=>Starts(x,verb)).Select(x=>"/"+x+" ").ToArray();
            prefix="/"+verb+" ";
            if(verb=="team"){
                var action=Next(ref rest,out _).ToLowerInvariant();
                if(rest=="")return actions.Where(x=>Starts(x,action)).Select(x=>prefix+x+" ").ToArray();
                if(!actions.Contains(action)||action=="quit")return Array.Empty<string>();
                prefix+=action+" ";
            }else if(!new[]{"msg","t","tell","tpa","tpahere","givehost"}.Contains(verb))return Array.Empty<string>();
        }
        var q=Next(ref rest,out bool closed);
        if(closed&&rest!="")return Array.Empty<string>();
        return all.Where(m=>Starts(m.Name,q)||Starts("#"+m.Id,q)).Select(m=>prefix+Target(m,all)+" ").ToArray();
    }
    public static bool Whisper(string line,Member[] all,string last,out string id,out string body){
        id=body="";if(string.IsNullOrEmpty(line)||line[0]!='/'||line.Length>512||line.Any(char.IsControl))return false;
        var rest=line.Substring(1);string v=Next(ref rest,out bool ok).ToLowerInvariant();
        if(!ok||!new[]{"msg","tell","t","r","reply"}.Contains(v))return false;
        string token=v=="r"||v=="reply"?"#"+last:Next(ref rest,out ok);
        if(!ok||token==""||token=="#"||rest.Trim()=="")return false;
        var found=all.Where(m=>token[0]=='#'?m.Id==token.Substring(1):string.Equals(m.Name,token,StringComparison.OrdinalIgnoreCase)).ToArray();
        if(found.Length!=1)return false;id=found[0].Id;body=rest.Trim();return true;
    }
    public static string KickTarget(string line,Member[] list)=>TeamTarget(line,list,"kick");
    public static string TeamTarget(string line,Member[] list,string action){
        if(string.IsNullOrEmpty(line)||!line.StartsWith("/")||line.Length>512||line.Any(char.IsControl))return null;
        var rest=line.Substring(1);
        if(Next(ref rest,out _).ToLowerInvariant()!="team"||Next(ref rest,out _).ToLowerInvariant()!=action)return null;
        string token=Next(ref rest,out var valid);
        if(!valid||token==""||rest.Trim()!="")return null;
        var hits=list.Where(m=>token[0]=='#'?m.Id==token.Substring(1):string.Equals(token,m.Name,StringComparison.OrdinalIgnoreCase)).ToArray();
        return hits.Length==1?hits[0].Id:null;
    }
    public static string Run(string line,Member[] all,out bool openTeam){
        openTeam=false;
        if(line==null||!line.StartsWith("/",StringComparison.Ordinal)||line.Length>512||line.Any(char.IsControl))return "格式无效 · 未发送";
        var rest=line.Substring(1);
        var verb=Next(ref rest,out bool valid).ToLowerInvariant();
        if(!valid||!verbs.Contains(verb))return "未知命令 · /help · 未发送";
        if(verb=="help")return "/team invite 邀请，join 接受唯一待处理邀请，quit 打开原版面板。同室授权后 /t 与 /r 可用。传送与转让未开放。";
        if(verb=="r"||verb=="reply")return "没有已确认的私聊对象 · 未发送";
        if(verb=="back")return "没有已确认的合法返回点";
        if(verb=="tpacancel")return "没有待处理的传送请求";
        if(verb=="team"){
            var a=Next(ref rest,out valid).ToLowerInvariant();
            if(!valid||!actions.Contains(a))return "/team invite|join|kick 玩家 或 /team quit";
            if(a=="quit"){
                openTeam=rest.Trim()=="";
                return openTeam?"请在原生队伍面板确认离队":"/team quit 不接受参数";
            }
        }
        string token=Next(ref rest,out valid);
        if(!valid||token=="")return "请输入玩家名或 #角色ID · 空格名加双引号";
        var matches=all.Where(m=>token[0]=='#'?m.Id==token.Substring(1):string.Equals(m.Name,token,StringComparison.OrdinalIgnoreCase)).ToArray();
        if(matches.Length!=1)return matches.Length==0?"未找到当前玩家 · 未发送":"重名，请用 #角色ID · 未发送";
        if(verb=="msg"||verb=="t"||verb=="tell")return rest.Trim()==""?"用法 /t 玩家 正文":"私聊未发送 · 未确认定向通道";
        if(rest.Trim()!="")return "多余参数 · 未执行";
        if(verb=="team")return "未执行 · 请用原版玩家交互申请或管理队伍";
        if(verb=="givehost")return "未执行 · 未确认房主交接接口";
        return (verb=="tpa"?"前往对方":"邀请对方过来")+" · 未发送，缺少授权传送接口";
    }
}
// Offline only. Caller supplies authenticated identities and monotonic seconds.
public sealed class Travel {
    string from,to,room,id;
    double until,next;
    readonly HashSet<string> seen=new HashSet<string>();
    public bool Here {get;private set;}
    public int Seconds(double now)=>id==null||!double.IsFinite(now)?0:(int)Math.Ceiling(Math.Min(30,Math.Max(0,until-now)));
    public bool Ask(string scope,string key,string sender,string recipient,bool here,double now){
        if(!double.IsFinite(now)||now<next||Seconds(now)>0||sender==recipient||seen.Count>=256||
            new[]{scope,key,sender,recipient}.Any(x=>string.IsNullOrWhiteSpace(x)||x.Length>128)||!seen.Add(key))return false;
        room=scope;id=key;from=sender;to=recipient;Here=here;until=now+30;next=now+3;return true;
    }
    // Offline projection only. No transport or movement. Only the recipient may
    // project the current request, and the shared view cannot execute travel.
    public InlineRequest Describe(RequestHistory stream,string viewer,string senderName,double now){
        if(id==null||viewer!=to||!double.IsFinite(now)||now<until-30)return null;
        var row=stream.Observe("travel/"+id,from,to,senderName,Here?AskKind.TpaHere:AskKind.Tpa,until-30);
        row?.Sync(AskState.Waiting,Seconds(now));
        return row;
    }
    public bool Decide(string scope,string key,string actor,bool accept,double now,out string traveler){
        traveler=null;if(scope!=room||key!=id||actor!=to||Seconds(now)==0)return false;
        if(accept)traveler=Here?to:from;
        id=null;return true; // never authorizes movement
    }
    public bool Cancel(string key,string actor,double now){
        if(id!=key||actor!=from||Seconds(now)==0)return false;
        id=null;return true;
    }
    public void Reset(){id=from=to=room=null;seen.Clear();next=until=0;Here=false;}
}
}
