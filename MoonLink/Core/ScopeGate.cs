using System;
using System.Text;
namespace MoonLink {
public static class ScopeGate {
    public static bool Regional(char op,string body)=>"VPBITJDNYS".Contains(op)||op=='F'&&body.Length>34&&body[33]=='B';
    public static string Stamp(string key)=>string.IsNullOrEmpty(key)?"":Simulation.Digest(Encoding.UTF8.GetBytes(key)).Substring(0,24);
    public static bool Allow(char op,string body,string stamp,string source,string target){
        if(!Regional(op,body))return stamp=="";
        return !string.IsNullOrEmpty(source)&&source==target&&stamp==Stamp(source);
    }
}
public sealed class Playout {
    readonly System.Collections.Generic.Queue<string> frames=new System.Collections.Generic.Queue<string>();
    double start,last;
    public void Reset(){frames.Clear();start=last=0;}
    public void Add(string frame,double now){
        if(now-last>.35)Reset();
        if(frames.Count==0)start=now;
        if(frames.Count>=4)frames.Dequeue();
        frames.Enqueue(frame);last=now;
    }
    public string Take(double now){
        if(now-last>.35)Reset();
        if(frames.Count==0||frames.Count==1&&now-start<.08)return null;
        return frames.Dequeue();
    }
}
}
