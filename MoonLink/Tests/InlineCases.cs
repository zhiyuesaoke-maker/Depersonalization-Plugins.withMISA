using System;
using System.Linq;
using MoonLink;
static class InlineCases {
    public static void Run(Action<bool,string> ok){
        var stream=new RequestHistory();
        var req=stream.Observe("one","a","me","纸月",AskKind.Invite,1);
        ok(stream.Observe("one","a","me","纸月",AskKind.Invite,2)==req&&stream.Items.Count==1,"stable ID and timestamp");
        ok(stream.Observe("bad","me","me","self",AskKind.Invite,1)==null,"no self request");
        ok(!req.CanClick(true,true,"me"),"unknown timer disabled");
        req.Sync(AskState.Waiting,28.25);
        var h=new History();
        h.Add("a","纸月","before",false,0);
        h.Add("a","纸月","after",false,2);
        h.Merge(stream);h.Merge(stream);
        ok(h.Rows.Count==3&&h.Rows[1].Request==req&&h.Rows[1].Text=="邀请你加入队伍"&&req.Status=="[29s]","same history before / request / after");
        ok(h.Rows.Last().Last&&!h.Rows[0].Last,"avatar unaffected");
        ok(h.Rows[1].Alpha(10,false)==0&&h.Rows[1].Alpha(10,true)==1,"fade and reopen");
        ok(!req.Claim(false,true,"me")&&!req.Claim(true,false,"me")&&!req.Claim(true,true,"else"),"closed and wrong authority");
        var second=stream.Observe("two","a","me","纸月",AskKind.Captain,3);
        second.Sync(AskState.Waiting,3);
        ok(second.Caption=="申请成为队长"&&second.CanClick(true,true,"me"),"captain semantics");
        ok(req.Claim(true,true,"me")&&!req.Claim(true,true,"me")&&second.CanClick(true,true,"me"),"per-ID single decision");
        req.Sync(AskState.Waiting,13);ok(req.State==AskState.Sent,"in flight remains locked");
        req.Sync(AskState.Accepted,0);req.Sync(AskState.Closed,-1);
        ok(h.Rows[1].Request.Status=="[已同意]","native result updates in place");
        second.Sync(AskState.Waiting,0);second.Sync(AskState.Waiting,30);
        ok(!second.CanClick(true,true,"me")&&second.Status=="[已过期]","timeout never revives");
        var third=stream.Observe("three","b","me","x",AskKind.Invite,4);
        third.Sync(AskState.Declined,4);ok(third.Status=="[已拒绝]","original UI rejected");
        var fourth=stream.Observe("four","a","me","x",AskKind.Invite,5);
        ok(stream.Observe("four","b","me","x",AskKind.Invite,6)==null&&fourth.State==AskState.Closed,"identity mismatch invalidated");
        var travel=new Travel();travel.Ask("r","1","a","me",false,6);
        ok(travel.Describe(stream,"other","a",7)==null,"travel recipient filter");
        var row=travel.Describe(stream,"me","a",7);
        ok(row.Caption=="请求传送到你这里"&&row.Seconds==29&&!row.CanClick(true,true,"me"),"tpa projection, no action");
        ok(travel.Describe(stream,"me","a",36)==row&&row.State==AskState.Expired,"travel expiry");
        travel.Ask("r","2","a","me",true,37);
        ok(travel.Describe(stream,"me","a",37).Caption=="请求你传送过去","tpahere projection");
        for(int i=0;i<100;i++)stream.Observe("s"+i,"b","me","x",AskKind.Invite,40+i)?.Sync(AskState.Closed,0);
        ok(stream.Items.Count==64,"bounded request history");
        h.Clear();stream.Clear();h.Merge(stream);ok(h.Rows.Count==0,"leave clears request history");
    }
}
