using System;
using UnityEngine;
using UnityEngine.UI;
namespace MoonLink {
public sealed partial class Panel {
    GameObject shield;
    void Shield(bool enable){
        if(!enable){
            if(shield){shield.SetActive(false);Destroy(shield);shield=null;}
            return;
        }
        if(shield)return;
        shield=new GameObject("MoonLink.Modal",new Type[]{typeof(RectTransform),typeof(Canvas),typeof(GraphicRaycaster)});
        shield.transform.SetParent(transform,false);
        var canvas=shield.GetComponent<Canvas>();
        canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=32760;
        var layer=new GameObject("Pointer shield",new Type[]{typeof(RectTransform),typeof(Image)});
        layer.transform.SetParent(shield.transform,false);
        var rect=(RectTransform)layer.transform;
        rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;rect.offsetMin=rect.offsetMax=Vector2.zero;
        var image=layer.GetComponent<Image>();image.color=new Color(0,0,0,.001f);image.raycastTarget=true;
    }
}
}
