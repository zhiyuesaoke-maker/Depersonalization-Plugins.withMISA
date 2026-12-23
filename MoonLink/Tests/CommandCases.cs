using System;
using System.Linq;
using MoonLink;
static class CommandCases {
    public static void Run(Action<bool,string> ok){
        var people=new[]{new Member("1","小 月","a",false),new Member("2","Bob","a",false),new Member("3","bob","a",false)};
        string Run(string s)=>Commands.Run(s,people,out _);
        ok(Commands.Route("你、我",true,false)==null&&Commands.Route("、t",false,false)==null,"ordinary text");
        ok(Commands.Route("、t",true,true)==null&&Commands.Route("、t",true,false)=="/t","IME conversion");
        ok(Commands.Route("/msg 1 secret",false,false)!=null,"slash isolated");
        ok(Commands.Complete("",people).Length==3,"empty name");
        ok(Commands.Complete("/tp",people).Length==3,"verb completion");
        ok(Commands.Complete("/team j",people).Single()=="/team join ","action completion");
        ok(Commands.Complete("/team join 小",people).Single()=="/team join \"小 月\" ","argument completion");
        ok(Commands.Complete("/t b",people).SequenceEqual(new[]{"/t #2 ","/t #3 "}),"ambiguous IDs");
        ok(!Commands.Complete("/t #2 hello",people).Any(),"no completion in body");
        foreach(var verb in new[]{"msg","tell","t"}){
            var s=Run("/"+verb+" \"小 月\" secret");
            ok(s.Contains("私聊未发送")&&!s.Contains("secret"),"private failure "+verb);
        }
        ok(Run("/t Bob text").Contains("重名")&&Run("/t #2 hi").Contains("私聊未发送"),"ID resolution");
        ok(Run("/t \"小 月").Contains("引号")&&Run("/t nobody a").Contains("未找到"),"malformed or stale");
        Commands.Run("/team quit",people,out bool team);
        Commands.Run("/team quit x",people,out bool bad);
        ok(team&&!bad,"only team UI");
        ok(Commands.TeamTarget("/team invite \"小 月\"",people,"invite")=="1"&&Commands.TeamTarget("/team join #2",people,"join")=="2","addressed invite and join");
        ok(Commands.TeamTarget("/team invite Bob",people,"invite")==null&&Commands.TeamTarget("/team join #2 extra",people,"join")==null,"no ambiguous or trailing team action");
        ok(Run("/tpa #2").Contains("前往")&&Run("/tpahere #3").Contains("过来"),"direction");
        ok(Run("/givehost #2").Contains("未执行")&&Run("/r x").Contains("未发送")&&Run("/back").Contains("没有"),"disabled operations");
        var t=new Travel();
        bool Ask(string id,double at,bool here=false)=>t.Ask("room",id,"a","b",here,at);
        ok(Ask("1",0)&&t.Seconds(.1)==30&&t.Seconds(29.5)==1,"monotonic TTL");
        ok(!t.Decide("room","1","a",true,1,out _)&&!t.Decide("other","1","b",true,1,out _),"recipient and room");
        ok(!Ask("2",2)&&!t.Cancel("1","b",2)&&t.Cancel("1","a",2),"cancel own");
        ok(!Ask("2",2)&&!Ask("1",3)&&Ask("2",3),"throttle and duplicate");
        ok(t.Decide("room","2","b",true,4,out var who)&&who=="a"&&!t.Decide("room","2","b",true,4,out _),"one decision");
        ok(Ask("3",6,true)&&t.Decide("room","3","b",true,7,out who)&&who=="b","here direction");
        ok(Ask("4",9)&&t.Decide("room","4","b",false,10,out who)&&who==null,"reject");
        ok(Ask("5",12)&&!t.Decide("room","5","b",true,42,out _),"expiry");
        Ask("6",45);t.Reset();ok(!t.Decide("room","6","b",true,46,out _),"disconnect");
    }
}
