using System;
using System.IO;
using MoonLink;
static class BoardCases {
    public static void Run(Action<bool,string> ok,byte[] png,string dir){
        var b=new Board();var v=b.View;
        v.Pan(new Pt(345,-123));var cursor=new Pt(50,200);
        var world=v.World(cursor);v.Zoom(cursor,2);
        ok((v.Screen(world)-cursor).Length<.001,"zoom maintains anchor");
        ok(b.Insert(0,200,100)&&(b.Items[0].Origin+b.Items[0].Extent*.5-v.Center).Length<.001,"center import");
        var pic=b.Items[0];
        b.Begin();b.Transform(0,pic,new Pt(80,40),true,false);b.Finish();
        ok(b.Items[0].Extent.X==2*b.Items[0].Extent.Y,"aspect ratio");
        b.Begin();b.Transform(0,pic,new Pt(80,0),true,true);b.Finish();
        ok(b.Items[0].Extent.X!=2*b.Items[0].Extent.Y,"right drag free");
        b.Undo();ok(b.Items[0].Extent.X==2*b.Items[0].Extent.Y,"image undo");
        b.Redo();ok(b.Items[0].Extent.X!=2*b.Items[0].Extent.Y,"image redo");
        b.Begin();b.Transform(0,pic,new Pt(10,0),false,false);b.Cancel();
        ok(b.Items[0].Origin.X==pic.Origin.X,"cancel gesture");
        v.Home();ok(v.Scale==1&&v.Center.Length==0,"home");
        ok(!b.Draw(new[]{new Pt(double.NaN,0)},5,0),"finite strokes");
        b.Draw(new[]{new Pt(-60,0),new Pt(60,0)},4,0x123456);
        ok(b.Erase(default,8,false)&&b.Items.Count==3&&b.Items[1].Points[1].X==-10&&b.Items[2].Origin.X==10,"segment split");
        b.Undo();ok(b.Items.Count==2&&b.Items[1].Color==0x123456,"restore original stroke");
        b.Begin();b.Erase(default,8,true);b.Erase(new Pt(3,2),8,true);b.Finish();
        ok(b.Items.Count==1&&b.Items[0].Image==0,"whole stroke leaves picture");
        b.Undo();b.Draw(new[]{default(Pt)},1,0);b.Redo();
        ok(b.Items.Count==3,"branch discards redo");
        b.Clear();b.Undo();ok(b.Items.Count==0,"room cleanup clears undo");
        var order=new BoardOrder();
        bool Valid(int n,string who="a")=>order.Check(1,"lobby","a",who,n,BoardOp.Remove,22);
        order.Simulate("lobby","a",true,false,true);
        ok(!order.Available&&!Valid(1),"host consent");
        order.Simulate("lobby","a",true,true,true);
        ok(!Valid(2)&&!Valid(1,"b")&&Valid(1)&&!Valid(1)&&Valid(2),"ordering owner and dedup");
        ok(!order.Check(2,"lobby","a","a",3,BoardOp.Move,12)&&!order.Check(1,"lobby","a","a",3,BoardOp.Image,524288),"version and size cap");
        order.Leave();ok(!Valid(3),"leave invalidates");
        ok(Quick.Paste(true,false,true,()=>throw new Exception())==null&&Quick.Paste(false,true,true,()=>throw new Exception())==null,"clipboard focus and permission");
        ok(Quick.Paste(true,true,true,()=>png)==png&&Quick.Paste(true,true,true,()=>new byte[1])==null,"PNG paste");
        var files=new[]{Path.Combine(dir,"avatar.png")};
        ok(Quick.Drop(true,true,false,files)==null&&Quick.Drop(true,true,true,files).Length==png.Length,"drop bounds contract");
    }
}
