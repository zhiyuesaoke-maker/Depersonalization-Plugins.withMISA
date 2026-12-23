using System;
using System.Collections.Generic;
using System.Linq;
namespace MoonLink {
public readonly struct Pt {
    public readonly double X,Y;
    public Pt(double x,double y){X=x;Y=y;}
    public static Pt operator +(Pt a,Pt b)=>new Pt(a.X+b.X,a.Y+b.Y);
    public static Pt operator -(Pt a,Pt b)=>new Pt(a.X-b.X,a.Y-b.Y);
    public static Pt operator *(Pt a,double k)=>new Pt(a.X*k,a.Y*k);
    public double Length=>Math.Sqrt(X*X+Y*Y);
    public bool Valid=>Math.Abs(X)<=1e9&&Math.Abs(Y)<=1e9;
}
public sealed class Viewport {
    public Pt Center {get;private set;}
    public double Scale {get;private set;}=1;
    public Pt Screen(Pt world)=>(world-Center)*Scale;
    public Pt World(Pt screen)=>Center+screen*(1/Scale);
    public void Pan(Pt delta){var c=World(delta*(-1));if(c.Valid)Center=c;}
    public void Zoom(Pt cursor,double factor){
        if(!(factor>0))return;
        var before=World(cursor);
        Scale=Math.Max(.125,Math.Min(8,Scale*factor));
        Center=Center+(before-World(cursor));
    }
    public void Home(){Center=default;Scale=1;}
}
public sealed class Mark {
    public readonly int Image,Color;
    public readonly double Size;
    public readonly IReadOnlyList<Pt> Points;
    public Pt Origin=>Points[0];
    public Pt Extent=>Points[1]-Origin;
    internal Mark(int image,int color,double size,Pt[] points){
        Image=image;Color=color;Size=size;Points=Array.AsReadOnly(points);
    }
    public bool Hit(Pt p)=>Image>=0&&p.X>=Origin.X&&p.Y>=Origin.Y&&p.X<=Points[1].X&&p.Y<=Points[1].Y;
}
// Local layer only. Remote objects must be kept in a separate, read-only scene.
public sealed class Board {
    readonly List<Mark[]> timeline=new List<Mark[]>{Array.Empty<Mark>()};
    int cursor;
    Mark[] baseline;
    public IReadOnlyList<Mark> Items=>timeline[cursor];
    public readonly Viewport View=new Viewport();
    public void Begin(){baseline=timeline[cursor];}
    public void Finish(){
        if(baseline==null)return;
        var end=timeline[cursor];timeline[cursor]=baseline;baseline=null;
        if(end!=timeline[cursor])Commit(end);
    }
    public void Cancel(){if(baseline!=null)timeline[cursor]=baseline;baseline=null;}
    bool Commit(Mark[] marks){
        if(marks.Length>512||marks.Sum(m=>m.Points.Count)>16384)return false;
        if(baseline!=null){timeline[cursor]=marks;return true;}
        timeline.RemoveRange(cursor+1,timeline.Count-cursor-1);
        timeline.Add(marks);
        if(timeline.Count>33)timeline.RemoveAt(0);
        cursor=timeline.Count-1;return true;
    }
    public void Clear(){baseline=null;timeline.Clear();timeline.Add(Array.Empty<Mark>());cursor=0;View.Home();}
    public void Undo(){Cancel();if(cursor>0)cursor--;}
    public void Redo(){Cancel();if(cursor+1<timeline.Count)cursor++;}
    public bool Draw(IReadOnlyList<Pt> points,double size,int rgb){
        if(points.Count==0||points.Count>2048||!(size>=1&&size<=120)||points.Any(p=>!p.Valid))return false;
        return Commit(Items.Append(new Mark(-1,rgb&0xffffff,size,points.ToArray())).ToArray());
    }
    public bool Insert(int image,int width,int height){
        if(image<0||image>=12||width<1||height<1||width>1024||height>1024)return false;
        var half=new Pt(width,height)*(.5*Math.Min(1,360.0/Math.Max(width,height))/View.Scale);
        return Commit(Items.Append(new Mark(image,0,0,new[]{View.Center-half,View.Center+half})).ToArray());
    }
    public bool Transform(int index,Mark initial,Pt delta,bool resize,bool free){
        if(index<0||index>=Items.Count||initial.Image<0||Items[index].Image!=initial.Image||!delta.Valid)return false;
        var at=initial.Origin;var d=initial.Extent;
        if(!resize)at+=delta;
        else if(free)d=new Pt(Math.Clamp(d.X+delta.X,1,8192),Math.Clamp(d.Y+delta.Y,1,8192));
        else{
            double k=(d.X*(d.X+delta.X)+d.Y*(d.Y+delta.Y))/(d.X*d.X+d.Y*d.Y);
            d=d*Math.Clamp(k,1/Math.Max(d.X,d.Y),8192/Math.Max(d.X,d.Y));
        }
        if(!at.Valid||!(at+d).Valid)return false;
        var copy=Items.ToArray();copy[index]=new Mark(initial.Image,0,0,new[]{at,at+d});
        return Commit(copy);
    }
    // Clip each segment against the eraser disk, preserving both outside tails.
    public bool Erase(Pt center,double radius,bool whole){
        if(!center.Valid||!(radius>0&&radius<=120))return false;
        var result=new List<Mark>();bool changed=false;
        foreach(var m in Items){
            if(m.Image>=0){result.Add(m);continue;}
            double r=radius+m.Size/2;
            var parts=new List<Mark>();var path=new List<Pt>();
            void Flush(){if(path.Count>0)parts.Add(new Mark(-1,m.Color,m.Size,path.ToArray()));path.Clear();}
            bool hit=(m.Origin-center).Length<=r;
            if(!hit)path.Add(m.Origin);
            for(int i=1;i<m.Points.Count;i++){
                var a=m.Points[i-1];var b=m.Points[i];var d=b-a;var v=center-a;
                var len=d.Length;if(len<1e-8)continue;
                var u=d*(1/len);var t=v.X*u.X+v.Y*u.Y;
                double cross=v.X*u.Y-v.Y*u.X;
                double q=r*r-cross*cross;
                if(q<=0||t+Math.Sqrt(q)<=0||t-Math.Sqrt(q)>=len){path.Add(b);continue;}
                hit=true;if(whole)break;
                if(t-Math.Sqrt(q)>0)path.Add(a+u*(t-Math.Sqrt(q)));
                Flush();
                if(t+Math.Sqrt(q)<len){path.Add(a+u*(t+Math.Sqrt(q)));path.Add(b);}
            }
            if(!hit){result.Add(m);continue;}
            changed=true;
            if(!whole){Flush();result.AddRange(parts);}
        }
        return changed&&Commit(result.ToArray());
    }
}
public enum BoardOp { Stroke, Image, Move, Remove }
public interface IBoardChannel {
    bool Available {get;}
    void Leave();
}
public sealed class BoardOrder:IBoardChannel {
    public bool Available=>false;
    string room,peer;int seq;
    public void Leave(){room=peer=null;seq=0;}
    public void Simulate(string id,string member,bool matched,bool host,bool both){
        Leave();
        if(matched&&host&&both&&!string.IsNullOrWhiteSpace(id)&&!string.IsNullOrWhiteSpace(member)){room=id;peer=member;}
    }
    public bool Check(int version,string session,string sender,string owner,int number,BoardOp kind,int bytes){
        if(room==null||session!=room||sender!=peer||owner!=peer||version!=1||seq>=100000||number!=seq+1||
           !Enum.IsDefined(typeof(BoardOp),kind)||bytes<1||bytes>(kind==BoardOp.Image?524287:32768))return false;
        seq++;return true;
    }
}
}
