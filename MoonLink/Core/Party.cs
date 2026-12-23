using System;
using System.Collections.Generic;
using System.Linq;
namespace MoonLink {
public sealed class Party {
    readonly List<string> rolls=new List<string>();
    readonly Dictionary<string,string> tasks=new Dictionary<string,string>();
    readonly Queue<string> samples=new Queue<string>();
    string current;
    bool turn;
    public int Count=>rolls.Count;
    public static string Clean(string s){
        if(string.IsNullOrEmpty(s))return "";
        return new string(s.Take(100).Where(c=>!char.IsControl(c)&&char.GetUnicodeCategory(c)!=System.Globalization.UnicodeCategory.Format).ToArray());
    }
    public bool Record(string publicResult){
        if(string.IsNullOrWhiteSpace(publicResult)||publicResult.Contains("?")||publicResult.Contains("？")){current=null;return false;}
        if(publicResult==current)return false;
        current=publicResult;rolls.Insert(0,publicResult.Substring(0,Math.Min(300,publicResult.Length)));
        if(rolls.Count>100)rolls.RemoveAt(100);return true;
    }
    public IEnumerable<string> Find(string q)=>rolls.Where(x=>x.IndexOf(q??"",StringComparison.OrdinalIgnoreCase)>=0);
    public void ClearRolls(){current=null;rolls.Clear();}
    public string Mark(string id)=>tasks.TryGetValue(id,out var s)?s:"待处理";
    public void Cycle(string id){
        if(string.IsNullOrWhiteSpace(id)||id.Length>128)return;
        if(!tasks.ContainsKey(id)){if(tasks.Count<32)tasks[id]="我去处理";}
        else if(tasks[id]=="我去处理")tasks[id]="需要协助";else tasks.Remove(id);
    }
    public void ClearTasks()=>tasks.Clear();
    public bool Turn(bool mine){bool rising=mine&&!turn;turn=mine;return rising;}
    public static string Direction(float x,float y){
        if(!float.IsFinite(x)||!float.IsFinite(y))return "";
        if(x*x+y*y<4)return "同点";
        int i=((int)Math.Round(Math.Atan2(y,x)*4/Math.PI)+8)%8;
        return new[]{"→","↗","↑","↖","←","↙","↓","↘"}[i];
    }
    public void Sample(int ping,int loading,int waiting,int reconnect){
        int Clamp(int n,int max)=>Math.Min(max,Math.Max(-1,n));
        samples.Enqueue($"{Clamp(ping,60000)},{Clamp(loading,100)},{Clamp(waiting,4)},{Clamp(reconnect,4)}");
        if(samples.Count>120)samples.Dequeue();
    }
    public string Export()=>"ping_ms,loading_percent,plot_pending,reconnecting\n"+string.Join("\n",samples);
    public void ClearSamples()=>samples.Clear();
    public void Clear(){ClearRolls();ClearTasks();ClearSamples();turn=false;}
}
}
