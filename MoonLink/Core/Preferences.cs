using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace MoonLink {
public enum Decision { Local, Temporary, Save }
public enum Policy { Demand, Bulk, Automatic }
public enum Media { Picture, Sound, Table }
public sealed class Preferences {
    public string Alias="", Mic="默认", Speaker="默认", LocalKey="Q", GlobalKey="V";
    public bool Limit=true,Separate;
    public int SelfEffect;
    public int ChatWidth=440,ChatHeight=220;
    public int ImageRate=128,SoundRate=128,TableRate=128;
    public bool Pings, PingEdge=true, Pocket, WaiveWait, Abstain, FastInteract;
    public int PingKey, PingSeconds=5, PingSound=1, WaitPercent=100;
    public bool BoardEnabled, BoardImport, BoardImages=true, BrushRing=true, QuickImages;
    public bool ChineseSlash, WhisperTone=true;
    public bool TeamStatus,Navigation,DiceLog,Tasks,BattleHud,Diagnostics,TurnTone=true;
    public bool HideNativeRows=true;
    public bool MC, Pixel, Avatar=true, Voice=true, Area=true, Global=true;
    public int IconX=500, IconY=700, Zoom=100, X=24, Y=220, Up=128, Down=128, Mode, Position, Icon=1, Size=32,
        AreaTarget=1, GlobalTarget=2, AreaSize=32, GlobalSize=24, AreaEffect, GlobalEffect;
    public HashSet<string> Hidden=new HashSet<string>(), HardHidden=new HashSet<string>(), Types=new HashSet<string>();
    public Policy Strategy;
    public static bool ValidAlias(string s)=>s!=null && s.Length<40 &&
        !s.Any(c=>char.IsControl(c)||"<>[]".Contains(c)||char.GetUnicodeCategory(c)==System.Globalization.UnicodeCategory.Format);
    public void Check(){
        if(ChatWidth<280||ChatWidth>900||ChatHeight<154||ChatHeight>660)throw new InvalidDataException();
        if(PingKey<0||PingKey>5||PingSeconds<3||PingSeconds>7||PingSound<0||PingSound>3||WaitPercent<0||WaitPercent>100)throw new InvalidDataException();
        if(!ValidAlias(Alias)||Zoom<50||Zoom>200||Up<1||Down<1||Up>8192||Down>8192||
           !Enum.IsDefined(typeof(Policy),Strategy)||LocalKey==GlobalKey) throw new InvalidDataException();
    }
}
// Only store public preference fields. Device consent and session state never enter this object.
public sealed class Store {
    readonly string path;
    public string Folder=>Path.GetDirectoryName(path);
    public Preferences P {get;private set;}=new Preferences();
    public string Error {get;private set;}
    public Store(string folder){
        path=Path.Combine(folder,"preferences.txt");
        try{
            if(!File.Exists(path))return;
            if(new FileInfo(path).Length>131072)throw new InvalidDataException();
            var lines=File.ReadAllLines(path);
            if(lines.Length==0||!(lines[0]=="1"||lines[0]=="2"))throw new InvalidDataException();
            var p=new Preferences();
            foreach(var line in lines.Skip(1)){
                var pair=line.Split(new[]{'='},2);
                var f=typeof(Preferences).GetField(pair[0]=="Nickname"?"Alias":pair[0]);
                if(f==null||f.IsStatic)throw new InvalidDataException();
                var value=Uri.UnescapeDataString(pair[1]);
                if(f.GetValue(p) is HashSet<string> set)set.Add(value);
                else f.SetValue(p,f.FieldType.IsEnum?Enum.Parse(f.FieldType,value):Convert.ChangeType(value,f.FieldType));
            }
            p.Check(); P=p;
        } catch(Exception e){Error="配置只读，已保留原件 "+e.GetType().Name;}
    }
    public bool Save(){
        if(Error!=null)return false;
        try{
            P.Check();
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            var s=new StringBuilder("2\n");
            foreach(var f in typeof(Preferences).GetFields()){
                object v=f.GetValue(P);
                foreach(var item in (v as IEnumerable<string>)??new[]{v.ToString()})
                    s.Append(f.Name).Append('=').AppendLine(Uri.EscapeDataString(item));
            }
            if(Encoding.UTF8.GetByteCount(s.ToString())>131072)throw new InvalidDataException();
            File.WriteAllText(path+".tmp",s.ToString());
            if(File.Exists(path))File.Replace(path+".tmp",path,path+".bak");
            else File.Move(path+".tmp",path);
            return true;
        }catch(Exception e){Error="保存失败 "+e.GetType().Name;return false;}
    }
}
public interface ICatalog {
    IEnumerable<(string id,string name,bool subscribed,bool enabled,bool? client)> Mods();
    IEnumerable<string> Factories();
}
public sealed class HostChoice {
    public Policy? Session {get;private set;}
    public void Apply(Store store,Decision d,Policy offered){
        if(!Enum.IsDefined(typeof(Policy),offered))throw new ArgumentException();
        Session=d==Decision.Temporary?offered:(Policy?)null;
        if(d==Decision.Save){store.P.Strategy=offered;store.Save();}
    }
}
}
