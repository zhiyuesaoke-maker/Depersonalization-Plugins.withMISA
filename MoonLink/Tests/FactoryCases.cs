using System;
using System.Linq;
using System.IO;
using MoonLink;
static class FactoryCases {
    public static void Run(Action<bool,string> ok,string folder){
        string root=Directory.CreateDirectory(Path.Combine(folder,"ugc")).FullName;
        var path=Path.Combine(root,"own.png");File.WriteAllText(path,"test");
        ok(Origin.Below(root,"own.png")&&Origin.Below(root,path)&&!Origin.Below(root,"../ugc/own.png")&&!Origin.Below(root,Path.Combine(folder,"outside.png")),"UGC root isolation");
        ok(Origin.Match("12","12",root,"")&&!Origin.Match("12","13",root,path)&&Origin.Match("12","",root,path)&&!Origin.Match("12","",root,""),"exact source or evidenced cache");
        var edges=Origin.Walk(new[]{"trait"},x=>x=="trait"?new[]{"buff"}:x=="buff"?new[]{"item"}:new[]{"trait"});
        ok(string.Join(",",edges)=="trait,buff,item","bounded cyclic role dependencies");
        ok(Origin.Walk(new[]{"root"},x=>new[]{x+"a"}).Count()==6,"five level maximum");
        var p=new Preferences();p.Types.UnionWith(new[]{"Picture","Picture:*"});
        var asset=new AssetEntry{Owner="ugc.12",Kind=Media.Picture};
        p.Hidden.Add("ugc.12");
        ok(!asset.Allowed(p)&&asset.Allowed(p,true),"soft exclusion requires explicit request");
        p.HardHidden.Add("ugc.12");ok(!asset.Allowed(p,true),"hard exclusion blocks manual request");
        var descriptor="1|ugc.12|CharacterBattleSkillFactory|42|0|200|"+new string('a',64);
        ok(AssetEntry.Read(descriptor)!=null&&AssetEntry.Read(descriptor.Replace("CharacterBattleSkillFactory","../../invalid"))==null,"skill factory descriptor and slug");
        var timer=new TimerRule();timer.Start(30);
        var a=new[]{"a","b"};
        var yes="Y"+timer.Value;
        timer.Vote("a",yes,1);ok(!timer.Ready(a,1),"unanimity requires every guest");
        timer.Vote("b",yes,1);ok(timer.Ready(a,2)&&!timer.Ready(a,6)&&!timer.Ready(new[]{"a","a"},2),"lease freshness and unique participants");
        timer.Vote("b","A"+timer.Value,2);ok(!timer.Ready(a,2),"revocation");
        timer.Start(0);timer.Vote("a",yes,3);ok(!timer.Ready(new[]{"a"},3),"no stale consent after rule change");
        ok(Route.Parse(Route.Pack(0,'U',"P"+timer.Value),out _,out _,out _)&&!TimerRule.Parse("P"+timer.Value.Split('/')[0]+"/101",out _,out _),"bounded timer request");
        ok(TimerRule.Parse("S"+timer.Value,out _,out _)&&Route.Forward(1,2,true,true,true,true,'U',"S"+timer.Value)==null,"server status cannot be relayed by guest");
        var people=new[]{new Member("one","小 月","r",false),new Member("two","重名","r",false),new Member("three","重名","r",false)};
        ok(Commands.KickTarget("/team kick \"小 月\"",people)=="one"&&Commands.KickTarget("/team kick 重名",people)==null&&Commands.KickTarget("/team kick #two",people)=="two","native team button target unique");
    }
}
