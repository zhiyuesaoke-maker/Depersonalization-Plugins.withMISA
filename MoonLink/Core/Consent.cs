using System;
using System.Linq;
namespace MoonLink {
// One authenticated peer pair per instance. Grants and time MUST be supplied by
// the trusted adapter, never inferred from an incoming message. No wire transport.
[Flags] public enum Capability { None=0, Resources=1, Whisper=2, Travel=4, Pins=8, Board=16, Voice=32, Tasks=64 }
public sealed class Consent {
    const Capability Known=(Capability)127;
    string room,self,peer;
    long epoch,sequence;
    double last;
    int windowCount;
    double window;
    Budget incoming;
    Capability enabled;
    readonly Travel pending=new Travel();
    public void Leave(){
        room=self=peer=null;enabled=0;sequence=0;windowCount=0;window=last=0;
        incoming=null;pending.Reset();
    }
    static bool Valid(string x)=>!string.IsNullOrWhiteSpace(x)&&x.Length<=128&&!x.Any(char.IsControl);
    public bool Open(int version,string scope,long generation,string local,string remote,bool matched,
        Capability hostGrant,Capability localGrant,Capability remoteGrant){
        Leave();
        var shared=hostGrant&localGrant&remoteGrant&Known;
        if(version!=1||!matched||!Valid(scope)||!Valid(local)||!Valid(remote)||local==remote||
            generation<=epoch||shared==0)return false;
        room=scope;epoch=generation;self=local;peer=remote;enabled=shared;incoming=new Budget();return true;
    }
    public bool Admit(int version,string scope,long generation,string authenticatedSender,string recipient,
        Capability feature,long serial,int length,int kbps,double seconds){
        int flag=(int)feature;
        if(room==null||scope!=room||version!=1||generation!=epoch||authenticatedSender!=peer||recipient!=self||
            flag<=0||(flag&(flag-1))!=0||(enabled&feature)!=feature||serial<=sequence||
            length<1||length>(feature==Capability.Resources?524287:feature==Capability.Voice?4096:2048)||
            !double.IsFinite(seconds)||seconds<last)return false;
        if(seconds-window>=1){window=seconds;windowCount=0;}
        last=seconds;
        if(windowCount>=64||!incoming.Take(length,kbps,seconds))return false;
        windowCount++;sequence=serial;return true;
    }
    public bool ReceiveTravel(int version,string scope,long generation,string sender,string recipient,long serial,
        string request,bool here,double seconds){
        return Admit(version,scope,generation,sender,recipient,Capability.Travel,serial,256,128,seconds)
            &&pending.Ask(scope,request,sender,recipient,here,seconds);
    }
    public bool DecideTravel(string request,bool accept,double seconds,out string mover){
        mover=null;
        if(room==null||!double.IsFinite(seconds)||seconds<last)return false;
        last=seconds;return pending.Decide(room,request,self,accept,seconds,out mover);
    }
}
}
