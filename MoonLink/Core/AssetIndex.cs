using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Collections.Generic;
namespace MoonLink {
public sealed class AssetEntry {
    public string Owner,Factory,Name,Hash,Key;
    public int Length;
    public Media Kind;
    public byte[] Bytes;
    public string Descriptor=>"1|"+Owner+"|"+Factory+"|"+Name+"|"+(int)Kind+"|"+Length+"|"+Hash;
    public static bool Slug(string s)=>!string.IsNullOrEmpty(s)&&s.Length<=64&&s.All(c=>char.IsLetterOrDigit(c)||c=='_'||c=='-'||c=='.')&&!s.Contains("..")&&!s.StartsWith(".");
    public bool Allowed(Preferences p,bool manual=false)=>(manual||!p.Hidden.Contains(Owner))&&!p.HardHidden.Contains(Owner)&&p.Types.Contains(Kind.ToString())&&(p.Types.Contains(Kind+":*")||p.Types.Contains(Kind+":"+Factory));
    public static AssetEntry Read(string desc){
        var f=desc.Split('|');
        if(f.Length!=7||f[0]!="1"||!Slug(f[1])||!Slug(f[2])||!Slug(f[3])||!f[2].EndsWith("Factory",StringComparison.Ordinal)||
           !int.TryParse(f[4],out int k)||k<0||k>2||!int.TryParse(f[5],out int n)||n<1||n>=(k==0?524288:k==1?96045:8193)||f[6].Length!=64||!f[6].All(Uri.IsHexDigit))return null;
        return new AssetEntry{Owner=f[1],Factory=f[2],Name=f[3],Kind=(Media)k,Length=n,Hash=f[6],Key=Simulation.Digest(Encoding.UTF8.GetBytes(desc)).Substring(0,32)};
    }
    public string Wire=>Kind==Media.Picture?"P":Kind==Media.Sound?"O":"T";
    public bool MatchesFrame(string frame){
        var f=frame.Split(':');
        return f.Length==6&&f[0]==Key&&f[1]==Wire&&f[2]==Hash&&f[3]==Length.ToString(System.Globalization.CultureInfo.InvariantCulture);
    }
    public bool Accept(byte[] b)=>b!=null&&Length==b.Length&&Hash==Simulation.Digest(b)&&Parcel.ValidData(Wire,b);
    // Static labels only. No commands, code, type names, arbitrary object deserialization or gameplay rules.
    public static bool Table(byte[] b){
        if(b==null||b.Length==0||b.Length>8192)return false;
        try{
            var lines=new UTF8Encoding(false,true).GetString(b).TrimEnd('\r','\n').Split('\n');
            return lines.Length<=32&&lines.All(line=>{
                var pair=line.TrimEnd('\r').Split('=');
                return pair.Length==2&&Slug(pair[0])&&pair[1].Length<=100&&pair[1].All(c=>char.IsLetterOrDigit(c)||" -_，。".Contains(c));
            });
        }catch(DecoderFallbackException){return false;}
    }
    public static IEnumerable<AssetEntry> Scan(string folder,Preferences p,ISet<string> owners,ISet<string> factories){
        bool Safe(string path)=>(File.GetAttributes(path)&FileAttributes.ReparsePoint)==0;
        if(!Directory.Exists(folder)||!Safe(folder))yield break;
        int total=0,count=0;
        foreach(var path in Directory.EnumerateFiles(folder).Take(128)){
            if(!Safe(path))continue;
            var bits=Path.GetFileNameWithoutExtension(path).Split('~');
            if(bits.Length!=3||!bits.All(Slug)||!owners.Contains(bits[0])||!factories.Contains(bits[1]))continue;
            int k=Array.IndexOf(new[]{".png",".wav",".labels"},Path.GetExtension(path).ToLowerInvariant());
            if(k<0||new FileInfo(path).Length>=524288)continue;
            using var stream=File.OpenRead(path);
            if(stream.Length>=524288)continue;
            var b=new BinaryReader(stream).ReadBytes((int)stream.Length);
            var a=Read("1|"+string.Join("|",bits)+"|"+k+"|"+b.Length+"|"+Simulation.Digest(b));
            if(a==null||!a.Allowed(p)||!a.Accept(b))continue;
            if(++count>32||(total+=b.Length)>4194304)yield break;
            a.Bytes=b;yield return a;
        }
    }
}
}
