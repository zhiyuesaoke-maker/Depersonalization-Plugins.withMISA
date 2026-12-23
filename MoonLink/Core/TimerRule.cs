using System;
using System.Linq;
using System.Collections.Generic;
namespace MoonLink {
public sealed class TimerRule {
    readonly Dictionary<string,double> approvals=new Dictionary<string,double>();
    public string Value {get;private set;}="";
    public int Percent {get;private set;}=100;
    public static bool Parse(string s,out int percentage,out char op){
        percentage=0;op=' ';
        if(s==null||s.Length<35||s.Length>37||!"PAYS".Contains(s[0])||s[33]!='/'||
           !Guid.TryParseExact(s.Substring(1,32),"N",out _)||!int.TryParse(s.Substring(34),out percentage)||percentage<0||percentage>100)return false;
        op=s[0];return true;
    }
    public void Start(int percent){
        if(percent<0||percent>100)throw new ArgumentOutOfRangeException();
        approvals.Clear();Percent=percent;Value=Guid.NewGuid().ToString("N")+"/"+percent;
    }
    public void Reset(){Value="";Percent=100;approvals.Clear();}
    public void Vote(string who,string message,double now){
        if(Value==""||!Parse(message,out _,out var op)||message.Substring(1)!=Value||op=='P'||op=='S')return;
        if(op=='Y')approvals[who]=now;else approvals.Remove(who);
    }
    public bool Ready(string[] guests,double now)=>Value!=""&&guests.Length>0&&guests.Length<=3&&guests.Distinct().Count()==guests.Length&&
        guests.All(x=>!string.IsNullOrEmpty(x)&&approvals.TryGetValue(x,out var t)&&now>=t&&now-t<4.5);
}
}
