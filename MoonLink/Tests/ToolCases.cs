using System.Threading.Tasks;
using System;
using System.IO;
using System.Linq;
using MoonLink;
static class ToolCases {
    sealed class MockInput {
        public delegate Task Handler(int code);
        public Handler Listener;
        public void RegisterKeyDownEvent(int key,Handler callback)=>Listener+=callback;
        public void UnRegisterKeyDownEvent(int key,Handler callback)=>Listener-=callback;
    }
    static byte[] Wave(int hz,int count){
        using var stream=new MemoryStream();
        using var w=new BinaryWriter(stream);
        w.Write("RIFF".ToCharArray());w.Write(36+count*2);w.Write("WAVEfmt ".ToCharArray());w.Write(16);
        w.Write((short)1);w.Write((short)1);w.Write(hz);w.Write(hz*2);w.Write((short)2);w.Write((short)16);
        w.Write("data".ToCharArray());w.Write(count*2);w.Write(new byte[count*2]);
        return stream.ToArray();
    }
    static bool Reject(byte[] b){
        try{Chime.Decode(b,out _);return false;}catch(InvalidDataException){return true;}
    }
    public static void Run(Action<bool,string> ok,string dir){
        var pins=new Pins();var room=new object();
        bool Add(double t)=>pins.TryAdd(room,"a",t,5,PinKind.Place,1,2,3);
        ok(Add(0)&&!Add(.499)&&Add(.5),"minimum interval 500ms");
        ok(Add(1)&&Add(1.5)&&Add(2)&&!Add(2.5)&&pins.Active.Count==5,"maximum five");
        ok(Add(5)&&pins.Active.Count==5,"expiration reopens slot");
        pins.Tick(new object(),"a",5.1);ok(pins.Active.Count==0,"room change");
        ok(!pins.TryAdd(null,"a",6,3,PinKind.Place,0,0,0)&&!pins.TryAdd(room,"",6,3,PinKind.Place,0,0,0),"no anonymous or roomless markers");
        ok(!pins.TryAdd(room,"a",6,2,PinKind.Place,0,0,0)&&!pins.TryAdd(room,"a",6,8,PinKind.Place,0,0,0),"3-7 s range");
        ok(!pins.TryAdd(room,"a",6,5,PinKind.Door,double.NaN,0,0),"finite coordinates");
        ok(pins.TryAdd(room,"a",6,3,PinKind.Door,0,0,0)&&pins.Active[0].Kind==PinKind.Door,"door marker");
        pins.Tick(room,"b",6.1);ok(pins.Active.Count==0,"identity change");
        ok((Pins.Edge(new Pt(400,-200),100,80)-new Pt(100,-50)).Length<.001,"offscreen projection");
        ok(Pins.AcceptKey(true,true,false,false,false,false)&&!Pins.AcceptKey(false,true,false,false,false,false)&&
            !Pins.AcceptKey(true,true,true,false,false,false)&&!Pins.AcceptKey(true,true,false,true,false,false)&&
            !Pins.AcceptKey(true,true,false,false,true,false)&&!Pins.AcceptKey(true,true,false,false,false,true),"overlay and focus guards");
        ok(Membership.Same("r","r",true,true)&&!Membership.Same("r","R",true,true)&&!Membership.Same("r","r",false,true)&&!Membership.Same("r","r",true,false),"room and presence");
        var roster=PocketList.Current(new[]{"a","b","b","c","d","e","f","g"}.Select(x=>new Member(x,x,x=="a"?"other":"r",false,null)),"r");
        ok(string.Join("",roster.Select(x=>x.Id))=="cdef","exclude duplicates and absent, limit four");
        var input=new MockInput();
        ScopedKey<MockInput,int> key=null;
        Task Signal(int code){if(key.Matches(input,code))calls++;return Task.CompletedTask;}
        key=new ScopedKey<MockInput,int>((i,k)=>i.RegisterKeyDownEvent(k,Signal),(i,k)=>i.UnRegisterKeyDownEvent(k,Signal));
        ok(key.Bind(input,1)&&key.Bind(input,1),"mock key registration");
        input.Listener(1);ok(calls==1,"no duplicate");
        key.Bind(input,2);input.Listener(1);input.Listener(2);ok(calls==2,"rebinding");
        var stale=input.Listener;key.Clear();stale(2);ok(input.Listener==null&&calls==2,"leave releases listener");
        ok(!key.Bind(null,1),"missing API");
        var sine=Chime.Synthesize();
        ok(sine.Length==6000&&sine.Any(s=>s>.05)&&sine.All(s=>Math.Abs(s)<.5),"original chime");
        var wav=Wave(24000,24000);
        ok(Chime.Decode(wav,out int hz).Length==24000&&hz==24000,"one second PCM");
        ok(Reject(Wave(24000,24001))&&Reject(Wave(48000,48001))&&Reject(Wave(7000,15)),"duration size and rate");
        var bad=wav.ToArray();bad[22]=2;
        ok(Reject(bad)&&Reject(wav.Take(80).ToArray())&&Reject(wav.Append((byte)0).ToArray()),"reject stereo truncated trailing");
        Chime.Save(dir,wav);
        try{Chime.Save(dir,bad);}catch(InvalidDataException){}
        ok(File.ReadAllBytes(Path.Combine(dir,"marker.wav")).SequenceEqual(wav),"invalid audio preserves selected file");
        var cap=new LocalOnly();ok(!cap.CanAbstain&&!cap.CanChangeWait&&!cap.CanTradeAtDistance&&!cap.CanSharePins,"network disabled");
        var opt=new Store(Path.Combine(dir,"tools"));
        opt.P.Pings=true;opt.P.PingSeconds=7;
        ok(opt.Save()&&new Store(opt.Folder).P.PingSeconds==7,"profile roundtrip");
    }
    static int calls;
}
