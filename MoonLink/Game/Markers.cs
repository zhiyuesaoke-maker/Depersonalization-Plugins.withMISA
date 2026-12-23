using System;
using System.IO;
using UnityEngine;
namespace MoonLink {
internal sealed class Markers {
    readonly Preferences prefs;
    readonly string folder;
    readonly GameObject owner;
    readonly Pins pins=new Pins();
    AudioSource speaker;
    AudioClip sound;
    int loaded=-1;
    object room;
    string self;
    public string Notice="";
    public Markers(Store store,GameObject host){prefs=store.P;folder=store.Folder;owner=host;}
    public void Enter(object id,string player){
        if(!ReferenceEquals(room,id)||self!=player)Leave();
        room=id;self=player;pins.Tick(id,self,Time.unscaledTime);
    }
    public void Leave(){pins.Leave();room=null;self=null;if(speaker)speaker.Stop();}
    public void Dispose(){
        Leave();
        if(sound)UnityEngine.Object.Destroy(sound);
        if(speaker)UnityEngine.Object.Destroy(speaker);
        loaded=-1;
    }
    public void Import(string path){
        var bytes=Chime.Read(path);
        Chime.Save(folder,bytes);
        loaded=-1;prefs.PingSound=3;Notice="已导入本机提示音";
    }
    byte[] shared;
    public void SharedTone(byte[] data){
        if(shared==data)return;
        if(speaker)speaker.Stop();
        if(sound)UnityEngine.Object.Destroy(sound);
        shared=data;loaded=-1;
    }
    public void Play(byte[] audition=null){
        try{
            if(audition==null&&(prefs.PingSound==0||prefs.PingSound==2&&shared==null))return;
            if(!speaker){
                speaker=owner.AddComponent<AudioSource>();speaker.playOnAwake=false;speaker.loop=false;speaker.spatialBlend=0;
            }
            if(audition!=null||!sound||loaded!=prefs.PingSound){
                int hz=Chime.Rate;
                float[] samples=audition!=null?Chime.Decode(audition,out hz):shared!=null?Chime.Decode(shared,out hz):prefs.PingSound==1?Chime.Synthesize():Chime.Decode(Chime.Read(Path.Combine(folder,"marker.wav")),out hz);
                if(sound)UnityEngine.Object.Destroy(sound);
                sound=AudioClip.Create("MoonLink.Ping",samples.Length,1,hz,false);
                if(!(bool)typeof(AudioClip).GetMethod("SetData",new[]{typeof(float[]),typeof(int)}).Invoke(sound,new object[]{samples,0})){UnityEngine.Object.Destroy(sound);loaded=-1;return;}
                loaded=audition==null?prefs.PingSound:-1;
            }
            speaker.clip=sound;speaker.Play();
        }catch(Exception){Notice="音频不可用，已跳过播放";}
    }
    public bool Mark(PinKind kind,Vector3 point){
        if(room!=null&&pins.TryAdd(room,self,Time.unscaledTime,prefs.PingSeconds,kind,point.x,point.y,point.z)){Play();return true;}return false;
    }
    static void Box(float x,float y,float width,float height,Color c){
        var old=GUI.color;GUI.color=c;GUI.DrawTexture(new Rect(x,y,width,height),Texture2D.whiteTexture);GUI.color=old;
    }
    static void Disk(float x,float y,int radius,Color color){
        for(int i=-radius;i<radius;i++){
            float dx=Mathf.Sqrt(radius*radius-(i+.5f)*(i+.5f));
            Box(x-dx,y+i,2*dx,1,color);
        }
    }
    public static void Icon(float x,float y,PinKind kind,float alpha){
        var fill=new Color(.05f,.28f,.76f,alpha);
        var white=new Color(1,1,1,alpha);
        Disk(x,y,17,white);Disk(x,y,15,fill);
        switch(kind){
            case PinKind.Person: Disk(x,y-5,4,white);Box(x-7,y+1,14,7,white);break;
            case PinKind.Door: Box(x-7,y-9,14,18,white);Box(x-4,y-6,8,15,fill);Box(x+1,y+1,2,2,white);break;
            case PinKind.Interaction: Box(x-2,y-9,4,12,white);Disk(x,y+7,2,white);break;
            default: Disk(x,y,6,white);Disk(x,y,3,fill);break;
        }
    }
    public void Render(Camera cam,Pins remote=null){
        if(!cam||Event.current.type!=EventType.Repaint)return;
        var rect=cam.pixelRect;
        foreach(var p in (remote??pins).Active){
            var s=cam.WorldToScreenPoint(new Vector3((float)p.X,(float)p.Y,(float)p.Z));
            var delta=new Pt(s.x-rect.center.x,rect.center.y-s.y);
            if(s.z<0)delta=delta*(-1);
            var at=Pins.Edge(delta,rect.width*.5-30,rect.height*.5-30);
            bool off=s.z<=0||(at-delta).Length>.01;
            if(off&&!prefs.PingEdge)continue;
            float x=rect.center.x+(float)at.X,y=Screen.height-rect.center.y+(float)at.Y;
            float a=Mathf.Clamp01((float)(p.Expires-Time.unscaledTime)*3);
            Icon(x,y,p.Kind,a);
            if(off&&delta.Length>0){
                var u=delta*(1/delta.Length);
                for(int i=0;i<6;i++)Disk(x+(float)u.X*(18+i),y+(float)u.Y*(18+i),Math.Max(1,4-i/2),new Color(.08f,.38f,1,a));
            }
        }
    }
}
}
