using System;
namespace MoonLink {
// Relay only the successor records of a live, authenticated author's identical starting record.
public static class Checkpoint {
    public const int Permit=256;
    public static bool Pixels(int flags)=>(flags&(512|16|1))==(512|16|1);
    public static bool Active(int flags)=>(flags&(Permit|16))==(Permit|16);
    public static string[] Tail(BoardJournal journal,string start,int source,int target,bool sameRoom){
        if(!sameRoom||!Active(source)||!Active(target)||journal==null||
            !BoardJournal.Parse(start,false,out var epoch,out var n,out _)||
            epoch!=journal.Epoch||n>=journal.Count||journal.Record(n)!=start)return Array.Empty<string>();
        var frames=new string[Math.Min(3,journal.Count-n-1)];
        for(int i=0;i<frames.Length;i++)frames[i]=journal.Record(n+i+1);
        return frames;
    }
    public static bool Next(BoardJournal journal,string frame)=>journal!=null&&journal.Count!=0&&
        BoardJournal.Parse(frame,false,out var epoch,out var n,out _)&&epoch==journal.Epoch&&n==journal.Count;
}
public static class CaptureSource {
    public static bool SystemAudio(string name){
        string s=(name??"").Trim().ToLowerInvariant();
        return s.StartsWith("stereo mix",StringComparison.Ordinal)||s.StartsWith("立体声混音",StringComparison.Ordinal)||
            s.StartsWith("what u hear",StringComparison.Ordinal)||s.StartsWith("what you hear",StringComparison.Ordinal);
    }
    public static bool CanArm(string name,bool system,bool explicitConsent,int mode){
        if(string.IsNullOrWhiteSpace(name)||!explicitConsent||mode<0||mode>2)return false;
        if(system)return SystemAudio(name)&&mode==0;
        var s=name.ToLowerInvariant();
        return !SystemAudio(name)&&(s.Contains("microphone")||s.Contains("麦克风"))&&!s.Contains("mix")&&!s.Contains("virtual")&&!s.Contains("loopback")&&!s.Contains("混音")&&!s.Contains("回环")&&!s.Contains("虚拟");
    }
}
}
