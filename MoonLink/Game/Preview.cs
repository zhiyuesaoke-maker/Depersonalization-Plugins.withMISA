using UnityEngine;
using System;
namespace MoonLink {
public sealed partial class Panel {
    readonly DevicePreview devices=new DevicePreview();
    bool previewing,dragIcon;
    int previewScope;
    void ResetPreview(){
#if PAIR
        systemArmed=false;
#endif
        previewing=false;dragIcon=false;devices.Clear();}
    void OnApplicationFocus(bool active){if(!active){StopVoice();toolbox?.Leave();DetachNative();if(drop==null)ClearQuick();else dragSlot=-1;ResetPreview();CancelGesture();}}
    string deviceError="";
    void Devices(){
        if(deviceError!="")Text(deviceError);
        if(!devices.Granted){
            if(G.Button("同意仅列出输入和输出设备名称 · 不采集")){
                try{devices.Refresh(true,WindowsDevices.Names);}
                catch(Exception){devices.Clear();deviceError="Windows 设备查询不可用";}
            }
        }else{
            Text("设备清单 · 仅枚举，不自动启用输入");
            foreach(var name in devices.Names)Text(name);
            if(G.Button("撤销并清空设备列表")){StopVoice();devices.Clear();}
        }
    }
    void PreviewScreen(float w,float h){
        Fill(new Rect(0,0,w,h),new Color(.04f,.08f,.14f,.8f));
        GUI.Box(new Rect(w/2-180,16,360,32),"模拟音量 · 未采集 · 拖动图标可自定义位置");
        if(GUI.Button(new Rect(w-138,60,120,36),"返回设置")){previewing=false;dragIcon=false;}
        int size=Mathf.Clamp(previewScope==0?P.Size:previewScope==1?P.AreaSize:P.GlobalSize,12,80);
        float x=(w-size)*.5f,y=h-size-32;
        if(P.Position==1){x=24;y=90;}
        if(P.Position==2){x=52;y=170;GUI.Box(new Rect(18,110,106,52),"模拟头像");}
        if(P.Position==3){x=(w-size)*Mathf.Clamp01(P.IconX/1000f);y=(h-size)*Mathf.Clamp01(P.IconY/1000f);}
        if(previewScope==0){
            if(P.Icon==0)return;
            var e=Event.current;
            if(e.type==EventType.MouseDown&&new Rect(x,y,size,size).Contains(e.mousePosition)){dragIcon=true;e.Use();}
            if(e.type==EventType.MouseDrag&&dragIcon){
                P.Position=3;
                P.IconX=Preview.Position(e.mousePosition.x,w,size);
                P.IconY=Preview.Position(e.mousePosition.y,h,size);e.Use();
            }
            if(e.type==EventType.MouseUp)dragIcon=false;
            Meter(x,y,size,P.SelfEffect,P.Icon==1);
        }else{
            int target=previewScope==1?P.AreaTarget:P.GlobalTarget;
            int effect=previewScope==1?P.AreaEffect:P.GlobalEffect;
            if((target&1)!=0){
                Meter(w/2-size/2,h/2-size,size,effect,true);
                GUI.Box(new Rect(w/2-56,h/2,112,42),"模拟角色");
            }
            if((target&2)!=0){
                GUI.Box(new Rect(22,h-130,64,60),"头像");
                Meter(94,h-70-size,size,effect,true);
                GUI.Box(new Rect(102+size,h-110,162,40),"本地消息示例");
            }
        }
    }
    static void Meter(float x,float y,int size,int effect,bool mic,float level=-1){
        float v=level>=0?level:.5f+.5f*Mathf.Sin(Time.unscaledTime*4);
        float radius=size*.5f;
        if(effect==1)Fill(new Rect(x-4,y-4,size+8,size+8),new Color(.2f,1,.8f,.6f*v*(.65f+.35f*Mathf.Sin(Time.unscaledTime*9))));
        for(int i=0;i<size;i++){
            float dy=i+.5f-radius;
            float dx=Mathf.Sqrt(radius*radius-dy*dy);
            Fill(new Rect(x+radius-dx,y+i,dx*2,1),effect==0&&i<size*(1-v)?ink:new Color(.02f,.67f,.51f));
        }
        if(!mic)return;
        Fill(new Rect(x+.41f*size,y+.18f*size,.18f*size,.38f*size),Color.white);
        Fill(new Rect(x+.28f*size,y+.59f*size,.44f*size,.08f*size),Color.white);
        Fill(new Rect(x+.46f*size,y+.64f*size,.08f*size,.18f*size),Color.white);
    }
    Rect EmojiButton(Rect fallback){
        var field=chat.InputFieldPro_DetailChat;
        if(!field||!field.isActiveAndEnabled)return fallback;
        var rect=(RectTransform)field.transform;
        var canvas=field.GetComponentInParent<Canvas>();
        if(!canvas)return fallback;
        var pos=RectTransformUtility.WorldToScreenPoint(canvas.renderMode==RenderMode.ScreenSpaceOverlay?null:canvas.worldCamera,
            rect.TransformPoint(new Vector3(rect.rect.xMin,rect.rect.yMax,0)));
        return new Rect(Mathf.Clamp(pos.x,0,Screen.width-96),Mathf.Clamp(Screen.height-pos.y-34,0,Screen.height-30),96,30);
    }
}
}
