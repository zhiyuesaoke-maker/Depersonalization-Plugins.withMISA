using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
namespace MoonLink {
public sealed partial class Panel {
    readonly List<LocalPicture> overlays=new List<LocalPicture>();
    bool editImages;
    string imageInfo="";
    void ForgetPictures(){
        editImages=false;imageInfo="";
        foreach(var item in overlays)if(item){item.gameObject.SetActive(false);Destroy(item.gameObject);}
        overlays.Clear();
    }
    void UpdatePictures(UIDrawPanel draw,bool focused){
        if(!draw||!draw.IsOpen||!draw.rawImage){ForgetPictures();return;}
        if(!focused){editImages=false;imageInfo="";}
        if(overlays.Exists(item=>!item||!surface||item.transform.parent!=surface.transform)){ForgetPictures();return;}
        foreach(var item in overlays)if(item)item.Display(P.BoardImages&&(!item.Remote||media),!item.Remote&&focused&&editImages&&!spaceHeld);
    }
    void AddOverlay(){
        if(!P.BoardImport){imageInfo="请在设置中允许本机导入";return;}
        if(overlays.Count>=12){imageInfo="已达 12 张上限";return;}
        var target=nativeBoard;
        Texture2D tex=null;
        GameObject go=null;
        try{
            tex=PickBoardImage();if(!tex)return;
            if(!target||!target.IsOpen||!target.rawImage||!P.BoardImport){Destroy(tex);return;}
            var parent=target.rawImage.rectTransform;
            if(!(parent.parent?.parent is RectTransform view)||view.name!="Draw Viewport"){
                Destroy(tex);imageInfo="原生视口布局不匹配";return;
            }
            if(!surface){Destroy(tex);return;}parent=surface.rectTransform;
            go=new GameObject("MoonLink.LocalImage",new Type[]{typeof(RectTransform),typeof(RawImage)});
            go.layer=parent.gameObject.layer;
            var rt=(RectTransform)go.transform;
            rt.SetParent(parent,false);
            rt.anchorMin=rt.anchorMax=rt.pivot=new Vector2(.5f,.5f);
            var center=parent.InverseTransformPoint(view.TransformPoint(view.rect.center));
            rt.anchoredPosition=new Vector2(center.x,center.y);
            float scale=Mathf.Min(1f,320f/Math.Max(tex.width,tex.height));
            rt.sizeDelta=new Vector2(tex.width*scale,tex.height*scale);
            var item=go.AddComponent<LocalPicture>();
            item.Init(tex);tex=null;overlays.Add(item);editImages=true;
            item.Display(P.BoardImages,true);
            if(media){item.Key=Guid.NewGuid().ToString("N");item.Moved=ShareGeometry;ShareGeometry(item);}chosenBoard=null;
            if(panSurface)panSurface.transform.SetAsLastSibling();
            imageInfo="左移 · 右下角等比 · 右键自由缩放";
        }catch(Exception){
            if(go)Destroy(go);if(tex)Destroy(tex);imageInfo="导入失败 · 检查 PNG";
        }
    }
}
public sealed class LocalPicture:MonoBehaviour,IPointerDownHandler,IBeginDragHandler,IDragHandler,IEndDragHandler {
    internal bool Remote; internal string Key,Owner; internal Action<LocalPicture> Moved;
    RawImage image;
    Texture2D picture;
    internal bool HasPicture=>picture;
    Vector2 start,pos,size;
    int? pointer;
    bool resize,free;
    public void Init(Texture2D texture){if(picture)Destroy(picture);image=GetComponent<RawImage>();picture=texture;}
    public void Display(bool visible,bool edit){
        image.texture=visible&&picture?picture:Texture2D.whiteTexture;
        image.raycastTarget=edit;
        if(!edit)pointer=null;
    }
    public void OnPointerDown(PointerEventData data){data.useDragThreshold=false;}
    bool Local(PointerEventData data,out Vector2 p)=>RectTransformUtility.ScreenPointToLocalPointInRectangle(
        (RectTransform)transform.parent,data.position,data.pressEventCamera,out p);
    public void OnBeginDrag(PointerEventData data){
        if(!image.raycastTarget||data.button==PointerEventData.InputButton.Middle||!Local(data,out start))return;
        var corner=image.rectTransform.anchoredPosition+new Vector2(image.rectTransform.sizeDelta.x,-image.rectTransform.sizeDelta.y)*.5f;
        free=data.button==PointerEventData.InputButton.Right;resize=free||(start-corner).sqrMagnitude<324;
        pointer=data.pointerId;pos=image.rectTransform.anchoredPosition;size=image.rectTransform.sizeDelta;
    }
    public void OnDrag(PointerEventData data){
        if(pointer!=data.pointerId||!image.raycastTarget||!Local(data,out var current))return;
        var delta=current-start;
        if(!resize){image.rectTransform.anchoredPosition=pos+delta;return;}
        if(free)
            image.rectTransform.sizeDelta=new Vector2(Mathf.Clamp(size.x+delta.x,4,2048),Mathf.Clamp(size.y-delta.y,4,2048));
        else image.rectTransform.sizeDelta=size*Mathf.Clamp(1+(delta.x-delta.y)/(size.x+size.y),8/Mathf.Max(size.x,size.y),2048/Mathf.Max(size.x,size.y));
    }
    public void OnEndDrag(PointerEventData data){if(pointer==data.pointerId)Moved?.Invoke(this);pointer=null;}
    void OnDisable(){pointer=null;}
    void OnDestroy(){if(picture)Destroy(picture);}
}
}
