using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
namespace MoonLink {
public sealed class InkSurface:MaskableGraphic,ICanvasRaycastFilter,IPointerDownHandler,IDragHandler,IPointerUpHandler {
    public bool IsRaycastLocationValid(Vector2 position,Camera camera){
        var view=transform.parent?.parent?.parent as RectTransform;
        return view&&view.name=="Draw Viewport"&&RectTransformUtility.RectangleContainsScreenPoint(view,position,camera);
    }
    internal readonly Dictionary<string,Ink> authors=new Dictionary<string,Ink>();
    internal Action<string> Publish;
    internal char mode='P';
    internal int radius=4,rgb;
    readonly List<Pt> pending=new List<Pt>();
    int? pointer;
    public void Cancel(){pointer=null;pending.Clear();SetVerticesDirty();}
    internal void Receive(string owner,string body){
        if(!authors.TryGetValue(owner,out var layer)){
            if(authors.Count>=4)return;
            authors[owner]=layer=new Ink();
        }
        if(Ink.Apply(body,layer)){SetVerticesDirty();if(owner=="")Publish(body);}
    }
    public void OnPointerDown(PointerEventData e){
        if(pointer!=null||e.button!=PointerEventData.InputButton.Left||!raycastTarget)return;
        pointer=e.pointerId;e.useDragThreshold=false;OnDrag(e);
    }
    public void OnDrag(PointerEventData e){
        if(pointer!=e.pointerId||!raycastTarget||!RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform,e.position,e.pressEventCamera,out var v))return;
        var pt=new Pt(v.x,v.y);
        if(pending.Count>0&&(pt-pending[pending.Count-1]).Length<2)return;
        if(pending.Count==(mode=='P'?256:32)){
            var last=pending[pending.Count-1];Flush();pending.Add(last);
        }
        pending.Add(pt);SetVerticesDirty();
    }
    void Flush(){if(pending.Count>0)Receive("",Ink.Pack(mode,radius,rgb,pending.ToArray()));pending.Clear();}
    public void OnPointerUp(PointerEventData e){if(pointer==e.pointerId){if(raycastTarget)Flush();Cancel();}}
    protected override void OnPopulateMesh(VertexHelper mesh){
        mesh.Clear();
        foreach(var layer in authors.Values)
            foreach(var m in layer.Sheet.Items)Draw(mesh,m.Points,(float)m.Size,m.Color);
        Draw(mesh,pending,radius,mode=='P'?rgb:0x999999);
    }
    static void Draw(VertexHelper mesh,IReadOnlyList<Pt> pts,float size,int rgb){
        var c=new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);
        for(int i=0;i<pts.Count&&mesh.currentVertCount<64000;i++){
            var a=pts[Math.Max(i-1,0)];var b=pts[i];
            var u=new Vector3((float)a.X,(float)a.Y,0);var v=new Vector3((float)b.X,(float)b.Y,0);
            var d=(v-u).sqrMagnitude<.001f?Vector3.right:(v-u).normalized;
            var n=new Vector3(-d.y,d.x,0)*(.5f*size);u-=d*(size*.5f);v+=d*(size*.5f);
            int j=mesh.currentVertCount;
            mesh.AddVert(u-n,c,Vector2.zero);mesh.AddVert(u+n,c,Vector2.zero);
            mesh.AddVert(v+n,c,Vector2.zero);mesh.AddVert(v-n,c,Vector2.zero);
            mesh.AddTriangle(j,j+1,j+2);mesh.AddTriangle(j,j+2,j+3);
        }
    }
}
public sealed partial class Panel {
    InkSurface surface;
    bool annotate;
    RectTransform toolShield;
    void MountInk(UIDrawPanel draw){
        if(surface&&surface.transform.parent==draw.rawImage.transform)return;
        UnmountInk();
        var go=new GameObject("MoonLink.Annotations",new Type[]{typeof(RectTransform),typeof(CanvasRenderer)});
        go.layer=draw.rawImage.gameObject.layer;
        var rt=(RectTransform)go.transform;rt.SetParent(draw.rawImage.transform,false);
        rt.anchorMin=Vector2.zero;rt.anchorMax=Vector2.one;rt.sizeDelta=new Vector2(144000,144000);rt.anchoredPosition=Vector2.zero;
        surface=go.AddComponent<InkSurface>();surface.raycastTarget=false;
        surface.Publish=PublishInk;
    }
    void UnmountInk(){
        annotate=false;
        if(surface){surface.gameObject.SetActive(false);Destroy(surface.gameObject);}surface=null;
    }
    void AnnotationKeys(Event e){
        if(!annotate||!surface||Composing()||e.type!=EventType.KeyDown||!e.control||e.alt||e.shift)return;
        if(e.keyCode==KeyCode.Z||e.keyCode==KeyCode.Y){surface.Cancel();surface.Receive("",e.keyCode==KeyCode.Z?"U":"R");e.Use();}
    }
    void InkControls(float x,float step,bool net){
        if(!surface)return;
        if(GUI.Button(new Rect(x+4*step,5,step-4,34),annotate?"返回原笔":"彩色批注")){
            annotate=!annotate;if(!annotate)surface.rectTransform.anchoredPosition=Vector2.zero;surface.Cancel();editImages=false;showBrush=annotate;
        }
        if(GUI.Button(new Rect(x+5*step,5,step-4,34),annotate&&surface.mode=='D'?"整笔 · ?":"帮助 / RGB"))showBrush=!showBrush;
        surface.radius=Math.Max(1,Mathf.RoundToInt(nativeRadius*2));
        surface.rgb=(Mathf.RoundToInt(localInk.r*255)<<16)|(Mathf.RoundToInt(localInk.g*255)<<8)|Mathf.RoundToInt(localInk.b*255);
        if(toolShield)toolShield.sizeDelta=new Vector2(Math.Min(Screen.width,924),showBrush?168:44);
        if(annotate&&P.BrushRing&&Event.current.type==EventType.Repaint){
            var p=Event.current.mousePosition;float radius=surface.radius*.5f*Mathf.Abs(surface.rectTransform.lossyScale.x);
            for(int i=0;i<40;i++)Fill(new Rect(p.x+radius*Mathf.Cos(i*.15708f),p.y+radius*Mathf.Sin(i*.15708f),2,2),Color.gray);
        }
    }
}
}
