using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
namespace MoonLink {
public static class Route {
    public static string Forward(ulong source,ulong destination,bool destinationReady,bool mayUpload,bool acceptsImages,bool acceptsVoice,char op,string body){
        if(source==0||source==destination||destination==0||!destinationReady||op=='X'||op=='S'||op=='H'||op=='C'||op=='U'||op=='E'||op=='O'||op=='Q'||op=='L'||(op=='V'||op=='G')&&!acceptsVoice||op=='F'&&(!mayUpload||!acceptsImages))return null;
        var routed=Pack(source,op,body);
        return Parse(routed,out _,out _,out _)?routed:null;
    }
    public static string Pack(ulong client,char op,string body)=>client.ToString(CultureInfo.InvariantCulture)+","+op+","+body;
    public static bool Parse(string frame,out ulong client,out char op,out string body)=>Parse(frame,out client,out op,out body,out _);
    public static bool Parse(string frame,out ulong client,out char op,out string body,out string stamp){
        stamp="";
        if(!Relay.Strip(ref frame,out _))return Fail(out client,out op,out body);
        if(frame!=null&&frame.StartsWith("@",StringComparison.Ordinal)){
            if(frame.Length<26)return Fail(out client,out op,out body);
            stamp=frame.Substring(1,24);frame=frame.Substring(25);
        }
        client=0;op=' ';body="";
        if(frame==null||frame.Length>4500)return false;
        var f=frame.Split(new[]{','},3);
        if(f.Length!=3||f[1].Length!=1||!ulong.TryParse(f[0],NumberStyles.None,CultureInfo.InvariantCulture,out client))return false;
        op=f[1][0];body=f[2];
        switch(op){
            case 'W':return Delivery.Valid(body);
            case 'Z':return Guid.TryParseExact(body,"N",out _);
            case 'M':case 'P':case 'T':return Pair.Valid(op,body);
            case 'A':return Preferences.ValidAlias(body)&&!body.Any(char.IsSurrogate);
            case 'F':return Parcel.Parse(body,out _,out _,out _,out _,out _);
            case 'K':return body.Length<=37&&Guid.TryParseExact(body.Split(':')[0],"N",out _)&&body.Contains(":");
            case 'C':return ushort.TryParse(body,NumberStyles.None,CultureInfo.InvariantCulture,out var flags)&&flags<=1023;
            case 'X':return body=="";
            case 'H':return Guid.TryParseExact(body,"N",out _);
            case 'S':return BoardJournal.Parse(body,false,out _,out _,out _);
            case 'G':case 'V':return Speech.Valid(body);
            case 'L':return Limits(body,out _,out _);
            case 'U':return TimerRule.Parse(body,out _,out _);
            case 'E':return VersionHint(body);
            case 'O':return AssetEntry.Read(body)!=null;
            case 'Q':return Guid.TryParseExact(body,"N",out _);
            case 'N':case 'J':case 'Y':return BoardJournal.Parse(body,op!='N',out _,out _,out _);
            case 'D':return Guid.TryParseExact(body,"N",out _);
            case 'I':return Ink.Apply(body,null);
            case 'B':return Geometry(body,out _,out _);
            default:return false;
        }
    }
    public static bool VersionHint(string text){
        var fields=text.Split('|');
        return fields.Length==2&&AssetEntry.Slug(fields[0])&&AssetEntry.Slug(fields[1])&&fields[1].Length<=32&&char.IsDigit(fields[1][0]);
    }
    static bool Fail(out ulong c,out char op,out string b){c=0;op=(char)0;b="";return false;}
    public static int Strategy(string s)=>s.Split('/').Length==3?s[s.Length-1]-'0':0;
    public static bool Limits(string s,out int up,out int down){
        up=down=0;var f=s.Split('/');
        return (f.Length==2||f.Length==3&&f[2].Length==1&&"012".Contains(f[2]))&&int.TryParse(f[0],out up)&&int.TryParse(f[1],out down)&&up>=1&&up<=8192&&down>=1&&down<=8192;
    }
    public static bool Geometry(string s,out string key,out float[] rect){
        var f=s.Split('/');key=f[0];rect=new float[4];
        if(f.Length!=5||!Guid.TryParseExact(key,"N",out _))return false;
        for(int i=0;i<4;i++)if(!float.TryParse(f[i+1],NumberStyles.Float,CultureInfo.InvariantCulture,out rect[i])||
          !float.IsFinite(rect[i])||Math.Abs(rect[i])>100000||i>=2&&(rect[i]<1||rect[i]>2048))return false;
        return true;
    }
}
// Reliable transport plus a per-recipient application receipt. Only one outstanding fragment.
public sealed class Parcel {
    public const int Size=3072;
    readonly byte[] data;
    readonly string id,kind,hash;
    int index,tries;
    double after;
    public bool Done=>index*Size>=data.Length;
    public bool Failed(double now)=>tries>=4&&now>=after;
    public Parcel(string type,byte[] png,string key=null){
        if(!ValidData(type,png))throw new ArgumentException();
        data=png;id=key??Guid.NewGuid().ToString("N");kind=type;hash=Simulation.Digest(data);
    }
    static bool Types(string type)=>type=="S"||type=="A"||type=="B"||type=="W"||type=="P"||type=="O"||type=="T";
    public static bool ValidData(string type,byte[] bytes){
        if(type=="T")return AssetEntry.Table(bytes);
        if(type!="W"&&type!="O")return Types(type)&&Picture.Valid(bytes);
        try{Chime.Decode(bytes,out _);return true;}catch(System.IO.InvalidDataException){return false;}
    }
    public string Type=>kind;
    public string Key=>id;
    public static bool Sound(string body)=>body.Length>34&&body[33]=='W';
    public string Next(double now){
        if(now<after||Done||Failed(now))return null;
        int start=index*Size;
        return id+":"+kind+":"+hash+":"+data.Length+":"+index+":"+Convert.ToBase64String(data,start,Math.Min(Size,data.Length-start));
    }
    public void Sent(double now){tries++;after=now+2;}
    public bool Ack(string value){
        if(tries==0||Done||value!=id+":"+index)return false;
        index++;tries=0;after=0;return true;
    }
    public static bool Parse(string s,out string[] f,out int length,out int part,out byte[] piece,out string receipt){
        length=part=0;piece=null;receipt=null;f=s.Split(':');
        if(s.Length>4300||f.Length!=6||!Guid.TryParseExact(f[0],"N",out _)||!Types(f[1])||f[2].Length!=64||!f[2].All(Uri.IsHexDigit)||
           !int.TryParse(f[3],out length)||length<(f[1]=="T"?1:45)||length>=524288||(f[1]=="W"||f[1]=="O")&&length>96044||f[1]=="T"&&length>8192||!int.TryParse(f[4],out part)||part<0||part>(length-1)/Size)return false;
        try{piece=Convert.FromBase64String(f[5]);}catch(FormatException){return false;}
        receipt=f[0]+":"+part;
        return piece.Length==Math.Min(Size,length-part*Size);
    }
    public sealed class Inbox {
        readonly Queue<string> completed=new Queue<string>();
        byte[] bytes;
        string active;
        int expected;
        double until;
        public void ForgetAssets()=>Forget("POT");
        public void Forget(string types){
            bool Asset(string key)=>key!=null&&key.Length>33&&types.Contains(key[33]);
            if(Asset(active)){active=null;bytes=null;until=0;expected=0;}
            int count=completed.Count;
            while(count-->0){var key=completed.Dequeue();if(!Asset(key))completed.Enqueue(key);}
        }
        public string Feed(string s,double now,out string type,out byte[] png){
            png=null;type=null;
            if(!Parse(s,out var f,out int length,out int part,out var piece,out var receipt))return null;
            string key=string.Join(":",f.Take(4));
            if(completed.Contains(key))return receipt;
            if(now>=until||active!=key){
                if(part!=0)return null;
                active=key;bytes=new byte[length];expected=0;
            }
            if(part!=expected)return part<expected?receipt:null;
            Buffer.BlockCopy(piece,0,bytes,part*Size,piece.Length);until=now+45;
            if(++expected*Size>=length){
                active=null;
                if(Simulation.Digest(bytes)!=f[2]||!ValidData(f[1],bytes)){bytes=null;return null;}
                completed.Enqueue(key);if(completed.Count>64)completed.Dequeue();
                type=f[1];png=bytes;bytes=null;
            }
            return receipt;
        }
    }
}
}
