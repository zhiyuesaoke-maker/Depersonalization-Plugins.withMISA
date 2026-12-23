using System;
using MOD;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
namespace MoonLink {
// This adapter selects tools only. The original panel owns pointer strokes,
// author identity, submission, replication, validation and cleanup.
public sealed partial class Panel {
    UIDrawPanel nativeBoard;
    PanSurface panSurface;
    GameObject nativeStrip;
    bool spaceHeld,bHeld,eHeld;
    float nativeRadius=2;
    static bool Editing(){
        if(MonoSingleton<InputSystemManager>.HasInstance&&MonoSingleton<InputSystemManager>.Instance.IsEntryInput)return true;
        var go=EventSystem.current?EventSystem.current.currentSelectedGameObject:null;
        if(go&&(go.GetComponentInParent<InputField>()||go.GetComponentInParent<TMPro.TMP_InputField>()))return true;
        return PrefabSingleton<UIVirtualKeyboardPanel>.HasInstance&&PrefabSingleton<UIVirtualKeyboardPanel>.Instance.IsOpen;
    }
    bool NativeFocus(UIDrawPanel draw){
        if(!draw||!draw.IsOpen||!draw.isActiveAndEnabled||!draw.rawImage||!PrefabSingleton<UIRoot>.HasInstance)return false;
        var nav=PrefabSingleton<UIRoot>.Instance.Navigation;
        return BoardInput.Eligible(Application.isFocused&&!visible&&!detail&&!SettingsOpen&&P.BoardEnabled,
            nav!=null&&nav.IsReady&&nav.CurrentPanel==draw.gameObject,Editing(),
            UIBusyIndicator.IsOpen||NetworkWaitRecovery.IsBlockingUIInput||draw.IsToolMenuOpen,
            nav==null||nav.IsCapturingInput);
    }
    void DetachNative(){
        spaceHeld=bHeld=eHeld=editImages=showBrush=false;
        if(surface){surface.Cancel();surface.raycastTarget=false;}
        foreach(var item in overlays)if(item)item.Display(P.BoardImages,false);
        if(panSurface){panSurface.Stop();panSurface.gameObject.SetActive(false);Destroy(panSurface.gameObject);}
        if(nativeStrip){nativeStrip.SetActive(false);Destroy(nativeStrip);}
        nativeStrip=null;panSurface=null;nativeBoard=null;
    }
    void SyncNative(){
        var draw=P.BoardEnabled&&PrefabSingleton<UIDrawPanel>.HasInstance?PrefabSingleton<UIDrawPanel>.Instance:null;
        bool eligible=NativeFocus(draw);
        UpdatePictures(draw,eligible);
        if(!draw||!draw.IsOpen||!draw.rawImage)UnmountInk();
        if(surface&&(!eligible||spaceHeld||editImages||!annotate)&&surface.raycastTarget)surface.Cancel();
        if(surface)surface.raycastTarget=eligible&&annotate&&!spaceHeld&&!editImages;
        if(!eligible){if(nativeStrip||panSurface||nativeBoard)DetachNative();return;}
        if(nativeBoard==draw&&nativeStrip&&panSurface)return;
        DetachNative();nativeBoard=draw;
        nativeStrip=new GameObject("MoonLink.ToolScope",new Type[]{typeof(RectTransform),typeof(Canvas),typeof(GraphicRaycaster)});
        nativeStrip.transform.SetParent(transform,false);
        var canvas=nativeStrip.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=32755;
        var bar=InputArea(nativeStrip.transform,"MoonLink.ToolHit",false);
        bar.anchorMin=new Vector2(.5f,1);bar.anchorMax=bar.anchorMin;bar.pivot=new Vector2(.5f,1);
        bar.sizeDelta=new Vector2(Math.Min(Screen.width,924),44);bar.anchoredPosition=Vector2.zero;
        toolShield=bar;MountInk(draw);
        var area=InputArea(draw.rawImage.transform,"MoonLink.Hand",true);
        panSurface=area.gameObject.AddComponent<PanSurface>();panSurface.Panel=draw;panSurface.Overlay=()=>annotate&&surface?surface.rectTransform:null;
        area.gameObject.SetActive(false);
    }
    static RectTransform InputArea(Transform parent,string title,bool stretch){
        var go=new GameObject(title,new Type[]{typeof(RectTransform),typeof(Image)});
        go.layer=parent.gameObject.layer;
        var rt=(RectTransform)go.transform;rt.SetParent(parent,false);
        if(stretch){rt.anchorMin=Vector2.zero;rt.anchorMax=Vector2.one;rt.offsetMin=rt.offsetMax=Vector2.zero;}
        var image=go.GetComponent<Image>();image.color=new Color(0,0,0,.001f);image.raycastTarget=true;
        return rt;
    }
    static bool Enabled(Button b)=>b&&b.isActiveAndEnabled&&b.IsInteractable();
    void SelectNative(NativeCommand tool){
        if(!NativeFocus(nativeBoard))return;
        editImages=false;var d=nativeBoard;
        if(annotate&&surface){surface.Cancel();surface.mode=tool==NativeCommand.Pen?'P':surface.mode=='E'?'D':'E';return;}
        if(tool==NativeCommand.Pen&&Enabled(d.Button_Pen)){d.SetPenMode();d.SetBrushRadius(nativeRadius);}
        if(tool==NativeCommand.Erase&&!CoreHelper.IsInNetworkWorld&&Enabled(d.Button_Eraser)){
            d.SetEraserMode();d.SetBrushRadius(nativeRadius);
        }
        if(tool==NativeCommand.OwnDelete&&Enabled(d.Button_DeleteStroke))d.SetDeleteStrokeMode();
    }
    Color localInk=Color.black;
    bool showBrush;
    void NativeTools(float width){
        if(!NativeFocus(nativeBoard)||!panSurface)return;
        var e=Event.current;
        bool net=CoreHelper.IsInNetworkWorld;
        AnnotationKeys(e);
        if(e.type==EventType.KeyUp){
            if(e.keyCode==KeyCode.Space&&spaceHeld){spaceHeld=false;panSurface.Stop();panSurface.gameObject.SetActive(false);e.Use();}
            else if(e.keyCode==KeyCode.B&&bHeld){bHeld=false;e.Use();}
            else if(e.keyCode==KeyCode.E&&eHeld){eHeld=false;e.Use();}
        }
        if(e.type==EventType.KeyDown&&!e.control&&!e.alt&&!e.command&&!e.shift&&!Composing()){
            if(e.keyCode==KeyCode.Space){
                spaceHeld=true;panSurface.gameObject.SetActive(true);e.Use();
            }else if(e.keyCode==KeyCode.B||e.keyCode==KeyCode.E){
                bool pen=e.keyCode==KeyCode.B;
                if(!(pen?bHeld:eHeld)&&!spaceHeld)SelectNative(BoardInput.Tool(true,net,pen,!pen));
                if(pen)bHeld=true;else eHeld=true;
                e.Use();
            }
        }
        float w=Math.Min(width,924),x=(width-w)/2,step=w/9;
        if(e.type==EventType.MouseDown&&e.button==1&&new Rect(x,0,step*2,44).Contains(e.mousePosition)){showBrush=!showBrush;e.Use();}
        if(showBrush){
            GUI.Box(new Rect(x,46,280,120),annotate?"空格平移批注 · E 擦除 · Ctrl Z/Y":net?"原版玩家色 · B / E / 空格":"本机 RGB · B / E / 空格");
            if(!net||annotate){
                var c=localInk;
                c.r=GUI.HorizontalSlider(new Rect(x+14,76,245,18),c.r,0,1);
                c.g=GUI.HorizontalSlider(new Rect(x+14,98,245,18),c.g,0,1);
                c.b=GUI.HorizontalSlider(new Rect(x+14,120,245,18),c.b,0,1);
                if(c!=localInk){localInk=c;if(!net&&!annotate)nativeBoard.SetBrushColor(c);}
                Fill(new Rect(x+14,142,245,12),c);
            }
        }
        Fill(new Rect(x,0,w,44),Color.white);
        if(GUI.Button(new Rect(x+3,5,step-6,34),"画笔 B"))SelectNative(NativeCommand.Pen);
        if(GUI.Button(new Rect(x+step,5,step-4,34),annotate?(surface.mode=='D'?"整笔 E":"分段 E"):net?"删本人笔 E":"橡皮 E"))SelectNative(BoardInput.Tool(true,net,false,true));
        if(GUI.Button(new Rect(x+2*step,5,step-4,34),"回到中心")){
            if(surface)surface.rectTransform.anchoredPosition=Vector2.zero;
            nativeBoard.ResetCanvasView();
        }
        var value=GUI.HorizontalSlider(new Rect(x+3*step+4,15,step-10,20),nativeRadius,.5f,24f);
        if(value!=nativeRadius&&Enabled(nativeBoard.Button_Pen)){nativeRadius=value;if(!annotate)nativeBoard.SetBrushRadius(value);}
        if(GUI.Button(new Rect(x+6*step,5,step-4,34),"导入 PNG"))AddOverlay();
        if(GUI.Button(new Rect(x+7*step,5,step-4,34),editImages?"结束编辑":"编辑本机图")){
            editImages=!editImages;
            imageInfo=editImages?"左移 · 右下角等比 · 右键自由缩放":"";
        }
        if(GUI.Button(new Rect(x+8*step,5,step-4,34),P.BoardImages?"图片转白块":"显示图片")){
            P.BoardImages=!P.BoardImages;store.Save();
        }
        if(editImages&&GUI.Button(new Rect(x,48,154,26),"删除本人末图"))RemoveLast();
        if(imageInfo!="")GUI.Box(new Rect(width/2-165,46,330,26),imageInfo);
        InkControls(x,step,net);
    }
}
// A child of the actual canvas handles only physical drags while Space is held.
// A separate local pointer keeps the real input event unmodified.
public sealed class PanSurface:MonoBehaviour,IPointerDownHandler,IBeginDragHandler,IDragHandler,IEndDragHandler,IPointerUpHandler {
    internal UIDrawPanel Panel;
    internal Func<RectTransform> Overlay;
    RectTransform moving;
    PointerEventData pan;
    public void OnPointerDown(PointerEventData data){data.useDragThreshold=false;}
    public void OnBeginDrag(PointerEventData data){
        if(!Panel||!Panel.IsOpen||pan!=null||data.button==PointerEventData.InputButton.Right)return;
        pan=new PointerEventData(EventSystem.current){
            button=PointerEventData.InputButton.Middle,pointerId=data.pointerId,
            pointerPressRaycast=data.pointerPressRaycast,pointerCurrentRaycast=data.pointerCurrentRaycast,
            pressPosition=data.pressPosition,position=data.position
        };
        moving=Overlay?.Invoke();
        if(!moving)Panel.OnBeginDrag(pan);
    }
    public void OnDrag(PointerEventData data){
        if(pan==null||pan.pointerId!=data.pointerId||!Panel)return;
        pan.position=data.position;pan.delta=data.delta;pan.pointerCurrentRaycast=data.pointerCurrentRaycast;
        if(moving){
            var parent=(RectTransform)moving.parent;
            if(RectTransformUtility.ScreenPointToLocalPointInRectangle(parent,data.position,data.pressEventCamera,out var to)&&
               RectTransformUtility.ScreenPointToLocalPointInRectangle(parent,data.position-data.delta,data.pressEventCamera,out var from)){
                var next=moving.anchoredPosition+to-from;
                moving.anchoredPosition=new Vector2(Mathf.Clamp(next.x,-64000,64000),Mathf.Clamp(next.y,-64000,64000));
            }
        }else Panel.OnDrag(pan);
    }
    public void OnPointerUp(PointerEventData data){if(pan?.pointerId==data.pointerId)Stop();}
    public void OnEndDrag(PointerEventData data){if(pan?.pointerId==data.pointerId)Stop();}
    public void Stop(){var prior=pan;pan=null;if(prior!=null&&Panel&&!moving)Panel.OnEndDrag(prior);moving=null;}
    void OnDisable()=>Stop();
}
}
