using System;
using System.Linq;
using System.Globalization;
namespace MoonLink {
// Exactly one journal per authenticated sender. No author selector in the payload.
public sealed class Ink {
    public readonly Board Sheet=new Board();
    public static string Pack(char mode,int size,int color,Pt[] points){
        return mode+"/"+size+"/"+color+"/"+string.Join(",",points.Select(p=>Math.Round(p.X).ToString(CultureInfo.InvariantCulture)+","+Math.Round(p.Y).ToString(CultureInfo.InvariantCulture)));
    }
    public static bool Apply(string body,Ink target){
        if(body=="U"||body=="R"){
            if(body=="U")target?.Sheet.Undo();else target?.Sheet.Redo();
            return true;
        }
        if(string.IsNullOrEmpty(body)||body.Length>4200)return false;
        var f=body.Split('/');
        if(f.Length!=4||f[0].Length!=1||!"PED".Contains(f[0][0])||!int.TryParse(f[1],out int size)||size<1||size>48||
           !int.TryParse(f[2],out int color)||color<0||color>0xffffff)return false;
        var coords=f[3].Split(',');
        if(coords.Length%2!=0||coords.Length<2||coords.Length>(f[0]=="P"?512:64))return false;
        var pts=new Pt[coords.Length/2];
        for(int i=0;i<pts.Length;i++){
            if(!int.TryParse(coords[i*2],NumberStyles.AllowLeadingSign,CultureInfo.InvariantCulture,out int x)||
               !int.TryParse(coords[i*2+1],NumberStyles.AllowLeadingSign,CultureInfo.InvariantCulture,out int y)||
               Math.Abs((long)x)>100000||Math.Abs((long)y)>100000)return false;
            pts[i]=new Pt(x,y);
        }
        if(target==null)return true;
        var b=target.Sheet;
        if(f[0]=="P")return b.Items.Sum(m=>m.Points.Count)+pts.Length<=3200&&b.Draw(pts,size,color);
        b.Begin();foreach(var p in pts)b.Erase(p,size*.5,f[0]=="D");b.Finish();return true;
    }
}
}
