using System;
using MoonLink;
static class InputCases {
    public static void Run(Action<bool,string> ok){
        ok(BoardInput.Eligible(true,true,false,false,false),"native panel owns focus");
        ok(!BoardInput.Eligible(false,true,false,false,false)&&!BoardInput.Eligible(true,false,false,false,false),"lost focus and QTE above board");
        ok(!BoardInput.Eligible(true,true,true,false,false)&&!BoardInput.Eligible(true,true,false,true,false)&&!BoardInput.Eligible(true,true,false,false,true),"IME field busy capture");
        ok(BoardInput.Tool(false,true,false,true)==NativeCommand.None,"E outside native scope");
        ok(BoardInput.Tool(true,true,false,true)==NativeCommand.OwnDelete&&BoardInput.Tool(true,false,false,true)==NativeCommand.Erase,"network E limited to own deletion");
        ok(BoardInput.Tool(true,true,true,false)==NativeCommand.Pen,"B selects game pen");
        ok(BoardInput.Pan(false,true,true)&&BoardInput.Pan(true,false,false)&&!BoardInput.Pan(false,true,false),"Space + left and middle");
        ok(!BoardInput.MayPaste(true,true,true,true)&&!BoardInput.MayPaste(true,false,false,true)&&BoardInput.MayPaste(true,true,false,true),"paste and IME gate");
        var pa=new Board();var pb=new Board();
        var stroke=new[]{new Pt(10,20),new Pt(14,24)};
        pa.Draw(stroke,2,0xff0000);pb.Draw(stroke,2,0x0000ff);pa.Undo();
        ok(pa.Items.Count==0&&pb.Items.Count==1&&pb.Items[0].Color==0x0000ff,"isolated draft A undo leaves B (simulation)");
        var order=new BoardOrder();order.Simulate("room-a","A",true,true,true);
        ok(order.Check(1,"room-a","A","A",1,BoardOp.Stroke,10),"simulation initial stroke");
        order.Leave();order.Simulate("room-b","A",true,true,true);
        ok(!order.Check(1,"room-a","A","A",1,BoardOp.Stroke,10)&&order.Check(1,"room-b","A","A",1,BoardOp.Stroke,10),"simulation new room rejects stale room");
    }
}
