using System;
using MoonLink;
static class ConsentCases {
    public static void Run(Action<bool,string> ok){
        ok(Commands.Route("   /msg A private",false,false)=="/msg A private"&&Commands.Route("  、普通",true,false)==null,"reserved slash after whitespace, exact Chinese prefix");
        var c=new Consent();
        const Capability w=Capability.Whisper,t=Capability.Travel;
        bool Open(long epoch,Capability host,Capability local,Capability remote,bool match=true)=>
            c.Open(1,"room",epoch,"me","other",match,host,local,remote);
        bool Msg(long n,double time=1,int bytes=32)=>c.Admit(1,"room",1,"other","me",w,n,bytes,128,time);
        ok(!Msg(1)&&!Open(1,0,w,w)&&!Open(1,w,0,w)&&!Open(1,w,w,0),"default deny and three grants");
        ok(!Open(1,w,w,w,false)&&!Open(1,t,w,w),"official match and shared scope");
        ok(!c.Open(2,"room",1,"me","other",true,w,w,w)&&!c.Open(1,"room",1,"me","me",true,w,w,w),"version and self");
        ok(Open(1,w|t,w|t,w),"intersection");
        ok(!c.ReceiveTravel(1,"room",1,"other","me",1,"a",false,1),"travel not granted");
        ok(!c.Admit(1,"room",1,"other","third",w,1,20,128,1)&&!c.Admit(1,"room",1,"third","me",w,1,20,128,1),"target and authenticated identity");
        ok(!c.Admit(1,"else",1,"other","me",w,1,20,128,1)&&!c.Admit(1,"room",2,"other","me",w,1,20,128,1),"room and generation");
        ok(!Msg(1,1,2049)&&!Msg(1,double.NaN)&&!Msg(1,0),"size time and byte rate");
        ok(Msg(2)&&!Msg(2)&&!Msg(1)&&!Msg(3,.5),"strict sequence and monotonic clock");
        for(int i=3;i<=65;i++)if(!Msg(i))throw new Exception("unexpected rate limit");
        ok(!Msg(66)&&Msg(66,2),"64 events per second");
        c.Leave();ok(!Msg(67,3)&&!Open(1,w,w,w),"closed epoch not reusable");
        ok(Open(2,t,t,t)&&c.ReceiveTravel(1,"room",2,"other","me",1,"q",false,1),"admitted travel request");
        c.Leave();ok(!c.DecideTravel("q",true,2,out _),"exit forgets request");
        ok(Open(3,t,t,t)&&c.ReceiveTravel(1,"room",3,"other","me",1,"q",true,1)&&
           c.DecideTravel("q",true,2,out var who)&&who=="me","new scope here semantics");
        ok(Quick.LocalPng(@"C:\照片\猫.PNG")&&!Quick.LocalPng(@"\\server\share\cat.png")&&!Quick.LocalPng(@"C:\..\cat.png"),"local drop paths");
        ok(!Quick.LocalPng(@"C:\a:b.png")&&!Quick.LocalPng(@"C:\x.png.exe")&&!Quick.LocalPng("C:\\x\u202e.png"),"drop type and controls");
        var h=new History();h.Add("1","same","a",false,0);h.Add("2","same","b",false,1);h.Add("1","same","c",false,2);
        ok(!h.Rows[0].Last&&h.Rows[1].Last&&h.Rows[2].Last,"last portrait keyed by id");
    }
}
