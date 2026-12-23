using System;
using System.Collections.Generic;
using UnityEngine;
namespace MoonLink {
internal sealed class LocalCanvas {
    readonly Store store;
    readonly Func<bool> Composing;
    readonly Func<Texture2D> pickImage;
    readonly Action<Texture2D> release;
    readonly Action<bool> setOpen;
    Preferences P=>store.P;
    public LocalCanvas(Store preferences,Func<Texture2D> picker,Action<Texture2D> destroy,Action<bool> open,Func<bool> composing){
        Composing=composing;
        store=preferences;pickImage=picker;release=destroy;setOpen=open;
    }
    static readonly Color blue=new Color(.08f,.39f,.82f),ink=new Color(.09f,.16f,.23f);
    static void Fill(Rect rect,Color c){
        var old=GUI.color;GUI.color=c;GUI.DrawTexture(rect,Texture2D.whiteTexture);GUI.color=old;
    }
    static GUIStyle Label()=>new GUIStyle(GUI.skin.label){normal={textColor=ink},fontSize=16};
    enum Tool { Pen,Erase,Delete,Select }
    enum Gesture { None,Pan,Ink,Erase,Move,Scale,Free }
    readonly Board board=new Board();
    readonly List<Texture2D> pictures=new List<Texture2D>();
    readonly List<Pt> trace=new List<Pt>();
    Tool tool;
    Gesture gesture;
    bool space,help,menu;
    int chosenMark=-1;
    Mark initialMark;
    Pt grab,offset,lastErase;
    Vector2 anchor;
    float pen=5,rubber=24,red=42,green=99,blueValue=225;
    string status="";
    int RGB=>((int)red<<16)|((int)green<<8)|(int)blueValue;
    public void CancelGesture(){gesture=Gesture.None;board.Cancel();trace.Clear();space=false;initialMark=null;}
    public void CloseBoard(){CancelGesture();setOpen(false);help=menu=false;chosenMark=-1;}
    public void ClearBoard(){
        CloseBoard();board.Clear();status="";
        foreach(var pic in pictures)if(pic)release(pic);
        pictures.Clear();
    }
    void AddPicture(){
        if(!P.BoardImport){status="请先允许本机图片导入";return;}
        if(pictures.Count>=12){status="当前会话图片已达 12 张";return;}
        try{
            var pic=pickImage();
            if(!pic)return;
            if(!board.Insert(pictures.Count,pic.width,pic.height)){release(pic);status="画板容量已满";return;}
            pictures.Add(pic);chosenMark=board.Items.Count-1;tool=Tool.Select;status="已在视野中心插入";
        }catch(Exception){status="无法导入，请检查 PNG 格式、尺寸及 512 KiB 限制";}
    }
    static Vector2 V(Pt p)=>new Vector2((float)p.X,(float)p.Y);
    static Pt Point(Vector2 p)=>new Pt(p.x,p.y);
    Vector2 ToUI(Pt p)=>V(board.View.Screen(p)+offset);
    static void Segment(Vector2 a,Vector2 b,float width,Color color){
        var old=GUI.matrix;var d=b-a;
        GUIUtility.RotateAroundPivot(Mathf.Atan2(d.y,d.x)*Mathf.Rad2Deg,a);
        Fill(new Rect(a.x-width/2,a.y-width/2,d.magnitude+width,width),color);
        GUI.matrix=old;
    }
    void Stroke(IReadOnlyList<Pt> path,int rgb,double width){
        var c=new Color((rgb>>16)/255f,((rgb>>8)&255)/255f,(rgb&255)/255f);
        for(int i=0;i<path.Count;i++){
            var a=ToUI(path[Math.Max(i-1,0)]);var b=ToUI(path[i]);
            float t=(float)(width*board.View.Scale);
            if(Math.Max(a.x,b.x)<-t||Math.Min(a.x,b.x)>Screen.width+t||Math.Max(a.y,b.y)<-t||Math.Min(a.y,b.y)>Screen.height+t)continue;
            Segment(a,b,Math.Max(1,t),c);
        }
    }
    Rect Bounds(Mark m){
        var a=ToUI(m.Origin);var b=ToUI(m.Points[1]);
        return new Rect(a.x,a.y,b.x-a.x,b.y-a.y);
    }
    Rect Handle(Mark m){
        var b=ToUI(m.Points[1]);return new Rect(b.x-8,b.y-8,16,16);
    }
    void Scene(Vector2 mouse){
        Fill(new Rect(0,0,Screen.width,Screen.height),new Color(.9f,.93f,.96f));
        var origin=ToUI(default);
        for(float x=origin.x%48;x<Screen.width;x+=48)Fill(new Rect(x,0,1,Screen.height),new Color(.7f,.78f,.9f,.3f));
        for(float y=origin.y%48;y<Screen.height;y+=48)Fill(new Rect(0,y,Screen.width,1),new Color(.7f,.78f,.9f,.3f));
        for(int i=0;i<board.Items.Count;i++){
            var m=board.Items[i];
            if(m.Image<0){Stroke(m.Points,m.Color,m.Size);continue;}
            var box=Bounds(m);
            if(P.BoardImages)GUI.DrawTexture(box,pictures[m.Image],ScaleMode.StretchToFill);
            else Fill(box,Color.white);
            if(chosenMark==i)Fill(Handle(m),blue);
        }
        Stroke(trace,RGB,pen);
        if(P.BrushRing&&tool!=Tool.Select&&mouse.y>94&&!space&&!menu){
            float radius=(float)((tool==Tool.Pen?pen:rubber)*board.View.Scale*.5);
            var a=mouse+new Vector2(radius,0);
            for(int i=1;i<=32;i++){
                float angle=i*Mathf.PI/16;var b=mouse+new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*radius;
                Segment(a,b,1,ink);a=b;
            }
        }
    }
    void HistoryStep(bool redo){CancelGesture();chosenMark=-1;if(redo)board.Redo();else board.Undo();}
    void Pick(Tool t){CancelGesture();tool=t;chosenMark=-1;menu=false;}
    void Pointer(Event e){
        var mouse=e.mousePosition;var screen=Point(mouse)-offset;var world=board.View.World(screen);
        if(e.type==EventType.KeyUp&&e.keyCode==KeyCode.Space){space=false;e.Use();return;}
        if(e.type==EventType.KeyDown){
            if(e.control&&e.keyCode==KeyCode.Z)HistoryStep(false);
            else if(e.control&&e.keyCode==KeyCode.Y)HistoryStep(true);
            else if(e.keyCode==KeyCode.Space)space=true;
            else if(e.keyCode==KeyCode.B)Pick(Tool.Pen);
            else if(e.keyCode==KeyCode.E)Pick(Tool.Erase);
            else if(e.keyCode==KeyCode.Escape)CloseBoard();
            else return;
            e.Use();return;
        }
        if(e.type==EventType.MouseUp&&gesture!=Gesture.None){
            if(gesture==Gesture.Ink&&!board.Draw(trace,pen,RGB))status="画板已满";
            board.Finish();gesture=Gesture.None;trace.Clear();initialMark=null;e.Use();return;
        }
        if(e.type==EventType.MouseDrag&&gesture!=Gesture.None){
            if(gesture==Gesture.Pan)board.View.Pan(Point(e.delta));
            else if(gesture==Gesture.Ink&&trace.Count<2048&&(world-trace[trace.Count-1]).Length>.25)trace.Add(world);
            else if(gesture==Gesture.Erase){
                var diff=world-lastErase;
                int n=Math.Clamp((int)Math.Ceiling(diff.Length/(rubber*.4)),1,64);
                for(int i=1;i<=n;i++)board.Erase(lastErase+diff*((double)i/n),rubber/2,tool==Tool.Delete);
                lastErase=world;
            }
            else if(initialMark!=null)board.Transform(chosenMark,initialMark,world-grab,gesture!=Gesture.Move,gesture==Gesture.Free);
            e.Use();return;
        }
        if(mouse.y<94||mouse.y>Screen.height-44||menu||help)return;
        if(e.type==EventType.ScrollWheel&&gesture==Gesture.None){board.View.Zoom(screen,Math.Pow(1.12,-e.delta.y));e.Use();return;}
        if(e.type!=EventType.MouseDown||gesture!=Gesture.None)return;
        grab=world;
        if(BoardInput.Pan(e.button==2,space,e.button==0))gesture=Gesture.Pan;
        else if(chosenMark>=0&&chosenMark<board.Items.Count&&Handle(board.Items[chosenMark]).Contains(mouse)){
            initialMark=board.Items[chosenMark];board.Begin();gesture=e.button==1?Gesture.Free:Gesture.Scale;
        }else if(e.button==1){menu=true;anchor=mouse;}
        else if(tool==Tool.Select){
            chosenMark=-1;
            for(int i=board.Items.Count-1;i>=0;i--)if(board.Items[i].Hit(world)){
                chosenMark=i;initialMark=board.Items[i];board.Begin();gesture=Gesture.Move;break;
            }
        }else if(tool==Tool.Pen){gesture=Gesture.Ink;trace.Clear();trace.Add(world);}
        else {gesture=Gesture.Erase;board.Begin();lastErase=world;board.Erase(world,rubber/2,tool==Tool.Delete);}
        e.Use();
    }
    public void DrawBoard(float w,float h){
        offset=new Pt(w*.5,h*.5+25);
        var e=Event.current;
        if(!Application.isFocused||((e.type==EventType.KeyDown||e.type==EventType.KeyUp)&&Composing())){CancelGesture();return;}
        if(e.type==EventType.Repaint)Scene(e.mousePosition);
        Fill(new Rect(0,0,w,94),Color.white);
        float step=(w-16)/9;
        string[] titles={"画笔 B",tool==Tool.Delete?"整笔删除":"橡皮 E","选择","导入图片","撤销","重做","显示图","说明","返回"};
        for(int i=0;i<titles.Length;i++){
            var r=new Rect(8+i*step,6,step-3,34);
            if(e.type==EventType.MouseDown&&e.button==1&&i<=1&&r.Contains(e.mousePosition)){
                Pick(i==0?Tool.Pen:Tool.Erase);anchor=new Vector2(r.x,46);menu=true;e.Use();
            }
            if(!GUI.Button(r,titles[i]))continue;
            switch(i){
                case 0:Pick(Tool.Pen);break;
                case 1:Pick(tool==Tool.Erase?Tool.Delete:Tool.Erase);break;
                case 2:Pick(Tool.Select);break;
                case 3:AddPicture();break;
                case 4:HistoryStep(false);break;
                case 5:HistoryStep(true);break;
                case 6:P.BoardImages=!P.BoardImages;break;
                case 7:help=!help;break;
                case 8:CloseBoard();break;
            }
        }
        float unit=(w-80)/3;
        red=Channel(8,unit,"R",red);green=Channel(8+unit,unit,"G",green);blueValue=Channel(8+2*unit,unit,"B",blueValue);
        Fill(new Rect(w-60,47,48,34),new Color(red/255,green/255,blueValue/255));
        GUI.Box(new Rect(6,h-40,w-148,34),"本机 · "+tool+"    "+Math.Round(board.View.Scale*100)+"%    "+status);
        if(GUI.Button(new Rect(w-136,h-40,130,34),"回到中心"))board.View.Home();
        if(help)GUI.Box(new Rect(w/2-240,108,480,114),"Ctrl Z / Y 撤销和重做    B 画笔    E 橡皮\n再次点橡皮切换整笔删除 · 右键调整大小\n空格加左键或中键平移 · 滚轮缩放\n拖动图片角标等比缩放 · 右键拖动自由缩放\n再点说明关闭");
        if(menu){
            float x=Mathf.Clamp(anchor.x,0,w-250),y=Mathf.Clamp(anchor.y,44,h-160);
            Fill(new Rect(x,y,246,154),Color.white);
            GUI.Label(new Rect(x+8,y+6,226,28),"笔宽 "+(int)pen+"   橡皮 "+(int)rubber,Label());
            pen=GUI.HorizontalSlider(new Rect(x+8,y+38,224,20),pen,1,120);
            rubber=GUI.HorizontalSlider(new Rect(x+8,y+66,224,20),rubber,2,120);
            if(GUI.Button(new Rect(x+8,y+94,110,42),"画笔"))Pick(Tool.Pen);
            if(GUI.Button(new Rect(x+124,y+94,110,42),"橡皮"))Pick(Tool.Erase);
        }
        Pointer(e);
    }
    static float Channel(float x,float width,string title,float value){
        GUI.Label(new Rect(x,50,64,28),title+" "+(int)value,Label());
        return GUI.HorizontalSlider(new Rect(x+64,56,width-74,18),value,0,255);
    }
}
}
