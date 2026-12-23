using System;
namespace MoonLink {
public static class Preview {
    public static bool Include(bool room,bool game,int current,int all,int channel,bool notice)=>
        room||game&&(notice||current==all||current==channel);
    public static int Position(float pointer,float screen,float size)=>
        (int)Math.Round(1000*Math.Max(0,Math.Min(1,(pointer-size/2)/Math.Max(1,screen-size))));
    public static bool Focus(bool detail,bool modal,bool otherInput,bool active)=>detail&&!modal&&!otherInput&&active;
}
public sealed class DevicePreview {
    public string[] Names {get;private set;}=Array.Empty<string>();
    public bool Granted {get;private set;}
    public void Refresh(bool agree,Func<string[]> read){
        Clear();
        if(!agree)return;
        Names=read()??Array.Empty<string>();Granted=true;
    }
    public void Clear(){Names=Array.Empty<string>();Granted=false;}
}
}
