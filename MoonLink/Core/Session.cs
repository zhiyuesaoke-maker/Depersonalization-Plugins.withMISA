using System;
using System.Linq;
using System.Collections.Generic;
using System.Security.Cryptography;

namespace MoonLink {
public sealed class History {
    public sealed class Line {
        public string Id, Name, Text, Delivery;
        public double At,Arrival;
        public InlineRequest Request;
        public bool Own, Last, Direct, Outgoing, Notice; public string Art,Emoji;
        public double Alpha(double now,bool open)=>open?1:Math.Min(1,Math.Max(0,At+8-now));
    }
    readonly List<Line> rows=new List<Line>();
    public IReadOnlyList<Line> Rows=>rows;
    public void Add(string id,string name,string text,bool own,double now,string emoji=null,bool notice=false){
        if(string.IsNullOrWhiteSpace(text))return;
        foreach(var row in rows)if(row.Id==id)row.Last=false;
        rows.Add(new Line{Emoji=emoji,Notice=notice,Id=id,Name=name,Text=text.Substring(0,Math.Min(1024,text.Length)),Own=own,Last=true,At=now,Arrival=now});
        if(rows.Count>500)rows.RemoveAt(0);
        if(now>=0)for(int i=rows.Count-7;i>=Math.Max(0,rows.Count-14);i--)
            rows[i].At=Math.Min(rows[i].At,now-7.2-(rows.Count-7-i)*.15);
    }
    // Rebuild after native channel filtering. Preserve arrival order separately
    // from the accelerated fade time, which can change as newer rows arrive.
    public void Merge(RequestHistory requests,IEnumerable<Line> extra=null){
        if(requests.Items.Count==0&&extra==null)return;
        var combined=rows.Where(r=>r.Request==null).Concat(extra??Enumerable.Empty<Line>()).Concat(requests.Items.Select(q=>
            new Line{Request=q,Name=q.Name,Id=q.Sender,Text=q.Caption,Arrival=q.Arrival}))
            .OrderBy(r=>r.Arrival).ToArray();
        rows.Clear();
        foreach(var line in combined.Skip(Math.Max(0,combined.Length-500))){
            line.At=line.Arrival;rows.Add(line);
        }
        var seen=new HashSet<string>();for(int k=rows.Count-1;k>=0;k--){var x=rows[k];x.Last=x.Request==null&&!x.Notice&&!x.Outgoing&&seen.Add(x.Id);}
        for(int i=6;i<rows.Count;i++){
            double at=rows[i].Arrival;
            if(at<0)continue;
            for(int j=Math.Max(0,i-13);j<=i-6;j++)rows[j].At=Math.Min(rows[j].At,at-7.2-(i-6-j)*.15);
        }
    }
    public void Clear()=>rows.Clear();
}
public interface ITransport {
    bool Available {get;}
    void Cancel();
}
public sealed class Offline:ITransport {
    public bool Available=>false;
    public void Cancel(){}
}
public sealed class Budget {
    double tokens,last;
    public bool Take(int bytes,int kbps,double time){
        if(bytes<=0||kbps<1||kbps>8192||time<last||double.IsNaN(time)||double.IsInfinity(time))return false;
        tokens=Math.Min(524288,tokens+(time-last)*kbps*125);
        last=time;
        if(tokens<bytes)return false;
        tokens-=bytes;return true;
    }
}
// Isolated simulation only. Approval metadata comes from the local allowlist.
public sealed class Simulation {
    public sealed class Resource {
        public string Room, Owner, Id, Hash, Type;
        public int Version, Width, Height, Length;
        public Media Kind;
    }
    readonly Dictionary<string,byte[]> cache=new Dictionary<string,byte[]>();
    readonly Queue<string> queue=new Queue<string>();
    readonly Preferences p;
    string room;
    readonly Consent consent=new Consent();
    long generation,serial;
    Budget up=new Budget();
    public int Count=>cache.Count;
    public Simulation(Preferences settings){p=settings;}
    public bool Begin(string session,int version,bool host,bool local,bool peer,bool officialMatch){
        Cancel();
        const Capability grant=Capability.Resources;
        if(!consent.Open(version,session,++generation,"local","peer",officialMatch,host?grant:0,local?grant:0,peer?grant:0))return false;
        room=session;return true;
    }
    public void Cancel(){cache.Clear();queue.Clear();room=null;consent.Leave();serial=0;up=new Budget();}
    public static string Digest(byte[] data){
        using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(data)).Replace("-","");
    }
    public bool Request(string key){
        if(room==null||string.IsNullOrEmpty(key)||key.Length>64||queue.Count>=32||queue.Contains(key)||cache.ContainsKey(key))return false;
        queue.Enqueue(key);return true;
    }
    public bool Accept(Resource expected,string key,string session,int version,byte[] data,double elapsed){
        if(room==null||room!=session||expected==null||expected.Room!=room||version!=expected.Version||version<1||
           queue.Count==0||queue.Peek()!=key||key!=expected.Id||cache.Count>=16||string.IsNullOrEmpty(expected.Owner)||
           p.HardHidden.Contains(expected.Owner)||p.Hidden.Contains(expected.Owner)||!p.Types.Contains(expected.Kind.ToString())||
           !(p.Types.Contains(expected.Kind+":*")||p.Types.Contains(expected.Kind+":"+expected.Type))||
           data==null||data.Length<1||data.Length>=524288||data.Length!=expected.Length)return false;
        switch(expected.Kind){
            case Media.Picture: // raw RGB24
                if(expected.Width<1||expected.Width>1024||expected.Height<1||expected.Height>1024||
                   expected.Width*expected.Height*3!=data.Length)return false;
                break;
            case Media.Sound: if(data.Length%2!=0||data.Length>320000)return false;break; // 16 kHz mono PCM16
            case Media.Table: if(data.Length!=1||data[0]>2)return false;break; // Policy enum only
            default:return false;
        }
        if(Digest(data)!=expected.Hash||!up.Take(data.Length,p.Up,elapsed)||!consent.Admit(1,room,generation,"peer","local",Capability.Resources,serial+1,data.Length,p.Down,elapsed))return false;
        serial++;queue.Dequeue();cache.Add(key,(byte[])data.Clone());return true;
    }
    public static IEnumerable<string> Walk(IEnumerable<string> roots,Func<string,IEnumerable<string>> edges){
        var seen=new HashSet<string>();
        var todo=new Queue<string>(roots.Take(64));
        while(todo.Count>0&&seen.Count<128){
            var id=todo.Dequeue();
            if(!seen.Add(id))continue;
            yield return id;
            foreach(var child in edges(id).Take(16))if(todo.Count<128)todo.Enqueue(child);
        }
    }
}
public enum Scope { Area, Global }
public sealed class VoiceGate {
    public bool Active {get;private set;}
    public Scope Current {get;private set;}
    public bool Start(Preferences p,Scope scope,bool deviceReady,bool approved,bool sessionAllowed,bool system,bool systemApproved,bool alwaysConfirmed){
        Stop();
        if(!p.Voice||p.Mic=="无"||!deviceReady||!approved||!sessionAllowed||
           (system&&!systemApproved)||(p.Mode==2&&!alwaysConfirmed))return false;
        Current=scope;return Active=true;
    }
    public void Stop()=>Active=false;
}
}
