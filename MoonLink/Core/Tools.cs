using System;
using System.Collections.Generic;
using System.Linq;
namespace MoonLink {
public enum PinKind { Place, Door, Person, Interaction }
public readonly struct Pin {
    public readonly PinKind Kind;
    public readonly double X,Y,Z,Expires;
    public Pin(PinKind kind,double x,double y,double z,double expires){Kind=kind;X=x;Y=y;Z=z;Expires=expires;}
}
public sealed class Pins {
    readonly List<Pin> active=new List<Pin>(5);
    public IReadOnlyList<Pin> Active=>active;
    object room;string author;
    double last=double.NegativeInfinity;
    public void Leave(){room=null;author=null;last=double.NegativeInfinity;active.Clear();}
    public void Tick(object current,string self,double now){
        if(!ReferenceEquals(room,current)||author!=self||now<last)Leave();
        if(current==null||string.IsNullOrWhiteSpace(self)||double.IsNaN(now)||double.IsInfinity(now)){Leave();return;}
        room=current;author=self;
        active.RemoveAll(p=>p.Expires<=now);
    }
    public bool TryAdd(object current,string self,double now,int seconds,PinKind kind,double x,double y,double z){
        Tick(current,self,now);
        if(room==null||now-last<.5||active.Count>=5||seconds<3||seconds>7||!Enum.IsDefined(typeof(PinKind),kind)||
           !(Math.Abs(x)<1e8&&Math.Abs(y)<1e8&&Math.Abs(z)<1e8))return false;
        active.Add(new Pin(kind,x,y,z,now+seconds));last=now;return true;
    }
    public static bool AcceptKey(bool foreground,bool inGame,bool typing,bool panel,bool overUI,bool conflict)=>
        foreground&&inGame&&!typing&&!panel&&!overUI&&!conflict;
    public static Pt Edge(Pt delta,double halfWidth,double halfHeight){
        double k=Math.Max(Math.Abs(delta.X)/Math.Max(1,halfWidth),Math.Abs(delta.Y)/Math.Max(1,halfHeight));
        return delta*(1/Math.Max(1,k));
    }
}
public readonly struct Member {
    public readonly string Id,Name,Room;
    public readonly bool Agreed;
    public readonly object Portrait;
    public Member(string id,string name,string room,bool agreed,object portrait=null){Portrait=portrait;Id=id;Name=name;Room=room;Agreed=agreed;}
}
public static class PocketList {
    public static IEnumerable<Member> Current(IEnumerable<Member> input,string room){
        if(string.IsNullOrEmpty(room))return Array.Empty<Member>();
        return input.Where(x=>x.Room==room&&!string.IsNullOrWhiteSpace(x.Id)).GroupBy(x=>x.Id).Where(g=>g.Count()==1).Select(g=>g.First()).Take(4);
    }
}
public interface IRoomOptions {
    bool CanChangeWait {get;}
    bool CanAbstain {get;}
    bool CanTradeAtDistance {get;}
    bool CanSharePins {get;}
}
public sealed class LocalOnly:IRoomOptions {
    public bool CanChangeWait=>false;
    public bool CanAbstain=>false;
    public bool CanTradeAtDistance=>false;
    public bool CanSharePins=>false;
}
}
