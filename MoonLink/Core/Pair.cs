using System;
using System.Linq;
using System.Text;
using System.Globalization;
namespace MoonLink {
// A single authenticated host/client pair, both already opted in. No forwarding.
public sealed class Pair {
    readonly UTF8Encoding enc=new UTF8Encoding(false,true);
    readonly string local,remote,scope,nonce=Guid.NewGuid().ToString("N");
    readonly Consent permit=new Consent(),speechPermit=new Consent();
    readonly double start;
    string other="";
    long sent,last,voiceSent,voiceLast;
    double heard,next,lastTime,window;
    int count,voiceCount;
    bool confirmed;
    const Capability grant=Capability.Whisper|Capability.Pins|Capability.Tasks|Capability.Resources;
    public Pair(string room,string me,string peer,double now){
        local=me;remote=peer;start=heard=lastTime=now;
        scope=Convert.ToBase64String(enc.GetBytes(room??""));
        if(!speechPermit.Open(1,room,1,me,peer,true,Capability.Voice,Capability.Voice,Capability.Voice))throw new ArgumentException();
        if(scope.Length>256||!permit.Open(1,room,1,me,peer,true,grant,grant,grant))throw new ArgumentException();
    }
    public bool Alive(double now)=>now>=lastTime&&now-heard<12;
    public bool Ready(double now)=>confirmed&&Alive(now);
    public static bool SpeechPacket(char op,string body){
        if(op!='R'||string.IsNullOrEmpty(body))return false;
        int sep=body.IndexOf(',');
        return sep>0&&sep+2<body.Length&&body[sep+2]==','&&(body[sep+1]=='G'||body[sep+1]=='V');
    }
    public byte[] Write(char op,string body,double now){
        if(!Alive(now)||!Valid(op,body)||op!='H'&&(!Ready(now)||op!='X'&&op!='R'&&now<next))return null;
        lastTime=now;
        if(op!='H'&&op!='R')next=now+.5;
        bool audio=SpeechPacket(op,body);
        return enc.GetBytes((audio?"MV130|":"ML130|")+scope+"|"+nonce+"|"+other+"|"+(audio?++voiceSent:++sent).ToString(CultureInfo.InvariantCulture)+"|"+op+"|"+body);
    }
    static bool Token(string s)=>s.Length==32&&Guid.TryParseExact(s,"N",out _);
    public static bool Valid(char op,string body){
        if(op=='R')return Route.Parse(body,out _,out _,out _);
        if(body==null||body.Length>160||body.Any(c=>char.IsControl(c)||char.IsSurrogate(c)||char.GetUnicodeCategory(c)==UnicodeCategory.Format))return false;
        switch(op){
            case 'X':case 'H':return body=="";
            case 'M':return !string.IsNullOrWhiteSpace(body);
            case 'T':if(body.Length==27&&body[0]=='K'&&body[25]==':'&&"012".Contains(body.Last()))return body.Skip(1).Take(24).All(Uri.IsHexDigit);
                return body.Length>3&&body.Length<14&&body[0]=='T'&&body[body.Length-2]==':'&&"012".Contains(body.Last())&&body.Skip(1).Take(body.Length-3).All(char.IsDigit);
            case 'P':return Point(body,out _,out _,out _,out _);
            default:return false;
        }
    }
    public static bool Point(string s,out PinKind kind,out float x,out float y,out float z){
        kind=0;x=y=z=0;var f=s.Split(',');
        if(f.Length!=4||f[0].Length!=1||f[0][0]<'0'||f[0][0]>'3')return false;
        kind=(PinKind)(f[0][0]-'0');
        bool Coord(string a,out float v)=>float.TryParse(a,NumberStyles.Float,CultureInfo.InvariantCulture,out v)&&Math.Abs(v)<100000;
        return Coord(f[1],out x)&&Coord(f[2],out y)&&Coord(f[3],out z);
    }
    public bool Read(string authenticated,byte[] bytes,double now,out char op,out string body){
        op=' ';body="";
        if(!Alive(now)||authenticated!=remote||bytes==null||bytes.Length>6000||bytes.Length<40)return false;
        bool audio=bytes[1]=='V';
        if(now-window>=1){count=voiceCount=0;window=now;}
        if(audio?++voiceCount>50:++count>60)return false;
        string[] f;
        try{f=enc.GetString(bytes).Split(new[]{'|'},7);}catch(DecoderFallbackException){return false;}
        if(f.Length!=7||f[0]!=(audio?"MV130":"ML130")||f[1]!=scope||!Token(f[2])||f[2]==nonce||
           other!=""&&other!=f[2]||f[3]!=""&&f[3]!=nonce||f[5].Length!=1||
           !long.TryParse(f[4],NumberStyles.None,CultureInfo.InvariantCulture,out long serial)||serial<=(audio?voiceLast:last)||
           !Valid(f[5][0],f[6])||SpeechPacket(f[5][0],f[6])!=audio)return false;
        var k=f[5][0];
        if(k=='H'||k=='X'){
            if(k=='X'&&(!confirmed||f[3]!=nonce))return false;
            if(confirmed&&f[3]!=nonce)return false;
            other=f[2];confirmed=f[3]==nonce;
        }else{
            var feature=audio?Capability.Voice:k=='R'?Capability.Resources:k=='M'?Capability.Whisper:k=='P'?Capability.Pins:Capability.Tasks;
            if(!confirmed||f[3]!=nonce||!(audio?speechPermit:permit).Admit(1,GetScope(),1,remote,local,feature,serial,bytes.Length,8192,now-start))return false;
        }
        if(audio)voiceLast=serial;else last=serial;heard=lastTime=now;op=k;body=f[6];return true;
    }
    string GetScope()=>enc.GetString(Convert.FromBase64String(scope));
}
}
