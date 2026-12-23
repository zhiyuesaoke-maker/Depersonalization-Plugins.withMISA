using System;
using MoonLink;
static class RelayCases {
    public static void Run(Action<bool,string> ok){
        Pair[] Connect(string id){
            var h=new Pair("gen/room","host",id,0);var c=new Pair("gen/room",id,"host",0);
            h.Read(id,c.Write('H',"",1),1,out _,out _);
            c.Read("host",h.Write('H',"",1),1,out _,out _);
            h.Read(id,c.Write('H',"",2),2,out _,out _);
            return new[]{h,c};
        }
        var b=Connect("B");var c=Connect("C");
        var tb=Relay.Issue("B");var tc=Relay.Issue("C");
        var message=Delivery.Pack("B","C",Guid.NewGuid().ToString("N"),"private");
        var input=b[1].Write('R',Relay.Frame(tc,Route.Pack(2,'W',message)),3);
        ok(b[0].Read("B",input,3,out _,out var frame),"host authenticates guest B");
        ok(Relay.Strip(ref frame,out var tag)&&Relay.Accept(2,tc,tag)&&!Relay.Accept(0,"",tag),"destination ticket cannot target host");
        ok(Route.Parse(frame,out var address,out var op,out var body)&&address==2&&Delivery.Matches(body,"B","C"),"B addresses C");
        var output=c[0].Write('R',Relay.Frame(tb,Route.Forward(1,address,true,false,false,false,op,body)),3);
        ok(c[1].Read("host",output,3,out _,out var result)&&!b[1].Read("host",output,3,out _,out _),"only C reads forwarded packet");
        ok(Relay.Strip(ref result,out var source)&&Relay.Bound(source,"B")&&!Relay.Bound(source,"C")&&Route.Parse(result,out var src,out _,out var text)&&src==1&&text==message,"source seat verified");
        ok(!c[1].Read("host",output,4,out _,out _)&&!Connect("C")[1].Read("host",output,4,out _,out _),"duplicate and old connection dropped");
        ok(!Relay.Accept(2,Relay.Issue("C"),tag)&&!Relay.Accept(1,Relay.Issue("B"),source),"old media and message tickets invalid after rejoin");
        var report=new LinkReport();report.Add(LinkEvent.Left);
        ok(!report.Export().Contains("private")&&!report.Export().Contains(tag),"counts only");
    }
}
