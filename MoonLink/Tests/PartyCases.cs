using System;
using System.Linq;
using MoonLink;
static class PartyCases {
    public static void Run(Action<bool,string> ok){
        var a=new Pair("1/r","host","b",0);
        var b=new Pair("1/r","b","host",0);
        var c=new Pair("1/r","c","host",0);
        var d=new Pair("1/other","b","host",0);
        bool Read(Pair target,string sender,byte[] data,double time)=>target.Read(sender,data,time,out _,out _);
        ok(a.Write('M',"secret",0)==null,"no message before pair");
        var hello=a.Write('H',"",1);
        ok(!Read(b,"c",hello,1)&&!Read(d,"host",hello,1),"wrong connection and room");
        ok(Read(b,"host",hello,1)&&!b.Ready(1),"challenge");
        ok(Read(a,"b",b.Write('H',"",1),1)&&a.Ready(1),"challenge echo");
        ok(Read(b,"host",a.Write('H',"",2),2)&&b.Ready(2),"mutual echo");
        var msg=a.Write('M',"测试|a",3);
        ok(b.Read("host",msg,3,out char op,out string body)&&op=='M'&&body=="测试|a","direct unicode");
        ok(!Read(c,"host",msg,3)&&!Read(b,"host",msg,3),"third client and replay");
        ok(a.Write('M',"x",3.49)==null&&a.Write('M',new string('a',161),4)==null,"rate and text bounds");
        ok(!Read(b,"host",new byte[961],4)&&!Read(b,"host",new byte[44],4),"frame limits");
        ok(a.Write('P',"1,NaN,2,3",4)==null&&Read(b,"host",a.Write('P',"1,1,2,3",4),4),"finite pin");
        ok(a.Write('T',"T1:3",5)==null&&Read(b,"host",a.Write('T',"T123:1",5),5),"task enum");
        ok(Read(b,"host",a.Write('T',"K0123456789ABCDEFFEDCBA98:2",6),6),"chain label");
        ok(!b.Alive(18)&&!Read(b,"host",msg,18),"pair timeout");
        var people=new[]{new Member("1","甲 乙","r",true),new Member("2","B","r",true)};
        ok(Commands.Whisper("/t \"甲 乙\" hello",people,"",out var id,out var content)&&id=="1"&&content=="hello","quoted recipient");
        ok(!Commands.Whisper("/r hi",people,"",out _,out _)&&Commands.Whisper("/r hi",people,"2",out id,out _)&&id=="2","confirmed reply");
        var p=new Party();
        ok(!p.Record("??")&&p.Record("公开 10 成功")&&!p.Record("公开 10 成功")&&p.Find("成功").Count()==1,"visible records");
        for(int i=0;i<110;i++)p.Record(i.ToString());
        ok(p.Count==100,"bounded history");
        ok(p.Turn(true)&&!p.Turn(true)&&!p.Turn(false)&&p.Turn(true),"turn edge");
        p.Cycle("x");ok(p.Mark("x")=="我去处理","task assignment");
        p.Cycle("x");ok(p.Mark("x")=="需要协助","task help");
        ok(Party.Direction(5,0)=="→"&&Party.Direction(-4,-5)=="↙","map axes");
        for(int i=0;i<150;i++)p.Sample(i,22,2,3);
        ok(p.Export().Split('\n').Length==121&&p.Export().EndsWith("149,22,2,3"),"numeric export");
        p.Clear();ok(p.Count==0&&p.Mark("x")=="待处理"&&!p.Export().Contains("149"),"exit clear");
    }
}
