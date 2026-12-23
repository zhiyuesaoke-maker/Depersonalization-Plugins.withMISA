using MOD;
using System;
using System.Runtime.InteropServices;
using UnityEngine;
namespace MoonLink {
public sealed partial class Panel {
    int dragSlot=-1;
    bool tray;
    int firstRow;
    Texture2D quickTexture;
    void Tray(Event e,Rect button,bool focused){
        if(!tray)return;
        var area=new Rect(Mathf.Clamp(button.x,0,Math.Max(0,Screen.width-266)),Mathf.Max(0,button.y-160),264,154);
        GUI.Box(area,"点击或拖入 · 按授权共享");
        if(e.type==EventType.ScrollWheel&&area.Contains(e.mousePosition)){
            firstRow=Mathf.Clamp(firstRow+(e.delta.y>0?1:-1),0,2);dragSlot=-1;e.Use();
        }
        Rect Cell(int i)=>new Rect(area.x+6+62*(i%3),area.y+26+61*(i/3-firstRow),58,56);
        if(GUI.Button(new Rect(area.x+200,area.y+28,54,46),"↑"))firstRow=Math.Max(0,firstRow-1);
        if(GUI.Button(new Rect(area.x+200,area.y+86,54,46),"↓"))firstRow=Math.Min(2,firstRow+1);
        for(int i=firstRow*3;i<Math.Min(cards.Length,firstRow*3+6);i++){
            if(!cards[i])continue;
            var cell=Cell(i);
            GUI.DrawTexture(cell,cards[i],ScaleMode.ScaleToFit);
            if(e.type==EventType.MouseDown&&e.button==0&&cell.Contains(e.mousePosition)){
                dragSlot=i;e.Use();
            }
        }
        if(dragSlot<0)return;
        if(e.type==EventType.MouseDrag)e.Use();
        GUI.DrawTexture(new Rect(e.mousePosition.x-18,e.mousePosition.y-18,36,36),cards[dragSlot],ScaleMode.ScaleToFit);
        if(e.type!=EventType.MouseUp)return;
        int slot=dragSlot;dragSlot=-1;
        var rect=(RectTransform)chat.InputFieldPro_DetailChat.transform;
        var canvas=rect.GetComponentInParent<Canvas>();
        if(!canvas)return;
        var point=new Vector2(e.mousePosition.x,Screen.height-e.mousePosition.y);
        bool clicked=Cell(slot).Contains(e.mousePosition);
        bool inside=RectTransformUtility.RectangleContainsScreenPoint(rect,point,canvas.renderMode==RenderMode.ScreenSpaceOverlay?null:canvas.worldCamera);
        e.Use();
        var path=System.IO.Path.Combine(folder,Picture.Slot(slot+1));
        if(clicked||inside)ShowQuick(Picture.ReadFile(path));
    }
    string quickStatus="";
    WindowsDrop drop;
    void StopDrop(){drop?.Cancel();drop=null;}
    void DropControl(Rect r){
        if(drop==null){
            if(GUI.Button(r,"拖入 PNG")){drop=new WindowsDrop();drop.Start((int)r.x-175,(int)r.y-90);}
            return;
        }
        if(!drop.Done){if(GUI.Button(r,"取消拖入"))StopDrop();return;}
        string path=drop.Path;
        if(path==null){StopDrop();quickStatus="已超时或不是单张本机 PNG";return;}
        var review=new Rect(Mathf.Clamp(r.x,0,Mathf.Max(0,Screen.width-420)),Mathf.Max(0,r.y-150),416,144);
        GUI.Box(review,path,new GUIStyle(GUI.skin.box){richText=false,wordWrap=true});
        if(GUI.Button(new Rect(review.x+6,review.y+106,192,32),"确认读取并按授权共享")){
            StopDrop();
            if(new System.IO.DriveInfo(path.Substring(0,3)).DriveType!=System.IO.DriveType.Fixed)throw new System.IO.IOException();
            for(string part=path;!string.IsNullOrEmpty(part);part=System.IO.Path.GetDirectoryName(part))
                if((System.IO.File.GetAttributes(part)&System.IO.FileAttributes.ReparsePoint)!=0)throw new System.IO.IOException();
            ShowQuick(Quick.Drop(true,true,true,new[]{path}));
        }
        if(GUI.Button(new Rect(review.x+210,review.y+106,192,32),"放弃"))StopDrop();
    }
    void ClearQuick(){StopDrop();dragSlot=-1;tray=false;if(quickTexture)Destroy(quickTexture);quickTexture=null;quickStatus="";}
    void ShowQuick(byte[] png){
        if(png==null)return;
        if(QueueArt("S",png)){ClearQuick();ShowArt(manager.NetworkPlayerId,true,"S",png);Push(new History.Line{Notice=true,Text=linkNote});return;}
        var t=Decode(png);ClearQuick();quickTexture=t;quickStatus="仅本机预览 · 未发送";
    }
    static bool Composing(){try{return !string.IsNullOrEmpty(Input.compositionString)||(MonoSingleton<InputSystemManager>.HasInstance&&MonoSingleton<InputSystemManager>.Instance.IsImeSubmitBlocked);}catch(Exception){return true;}}
    void QuickArt(float w,float h){
        if(!Application.isFocused||Composing()){dragSlot=-1;return;}
        if(!ChatOpen||SettingsOpen||!chat.InputFieldPro_DetailChat)return;
        var e=Event.current;
        var field=chat.InputFieldPro_DetailChat;
        bool focused=field.isFocused&&field.isActiveAndEnabled&&field.IsInteractable();
        try{
            if(e.type==EventType.KeyDown&&BoardInput.MayPaste(P.QuickImages,focused,Composing(),e.control&&!e.alt&&!e.shift&&e.keyCode==KeyCode.V)){
                var png=Quick.Paste(P.QuickImages,focused,true,WindowsPng.Read);
                if(png!=null){ShowQuick(png);e.Use();}
            }
            var r=EmojiButton(new Rect(16,h-80,96,30));r.x=Math.Min(w-106,r.xMax+6);
            var slotButton=new Rect(Math.Min(w-94,r.xMax+4),r.y,90,30);
            if(GUI.Button(slotButton,"快捷表情")){tray=!tray;dragSlot=-1;pendingFocus=true;}
            Tray(e,slotButton,focused);
            DropControl(new Rect(Mathf.Clamp(slotButton.xMax+4,0,w-94),slotButton.y,90,30));
            if(GUI.Button(r,"选择图片")){
                var paths=SFB.StandaloneFileBrowser.OpenFilePanel("选择 PNG · 按授权共享","","png",false);
                if(paths!=null&&paths.Length==1&&!string.IsNullOrEmpty(paths[0]))ShowQuick(Picture.ReadFile(paths[0]));
                pendingFocus=true;
            }
        }catch(Exception){quickStatus="请使用有效的小型 PNG";}
        if(quickStatus!=""){
            GUI.Box(new Rect(w-236,h-236,226,222),quickStatus);
            if(quickTexture)GUI.DrawTexture(new Rect(w-220,h-206,196,144),quickTexture,ScaleMode.ScaleToFit);
            if(GUI.Button(new Rect(w-212,h-54,176,32),"关闭预览"))ClearQuick();
        }
    }
}
}
