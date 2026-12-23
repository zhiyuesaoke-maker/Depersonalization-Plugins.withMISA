using System;
using UnityEngine;
using UnityEngine.UI;
namespace MoonLink {
public sealed partial class Panel {
    void ShareGeometry(LocalPicture item){
        if(!media||!item||item.Remote)return;
        var rect=(RectTransform)item.transform;
        var p=rect.anchoredPosition;var d=rect.sizeDelta;
        RememberGeometry(item,FormattableString.Invariant($"{item.Key}/{p.x:R}/{p.y:R}/{d.x:R}/{d.y:R}"));
    }
    void ForgetRemote(){
        foreach(var x in overlays.ToArray())if(x&&x.Remote){overlays.Remove(x);x.gameObject.SetActive(false);Destroy(x.gameObject);}
    }
    LocalPicture FindArt(string sender,string id)=>overlays.Find(x=>x&&x.Remote&&x.Owner==sender&&x.Key==id);
    void ReceiveGeometry(string sender,string body){
        if(!P.BoardEnabled||!nativeBoard||!nativeBoard.IsOpen||!nativeBoard.rawImage||!Route.Geometry(body,out var key,out var rect))return;
        var item=FindArt(sender,key);
        if(!item){
            if(overlays.Count>=12||overlays.FindAll(x=>x&&x.Owner==sender).Count>=4)return;
            if(!surface)return;var parent=surface.rectTransform;
            var obj=new GameObject("MoonLink.Shared",new Type[]{typeof(RectTransform),typeof(RawImage)});
            obj.layer=parent.gameObject.layer;
            var rt=(RectTransform)obj.transform;rt.SetParent(parent,false);
            rt.anchorMin=rt.anchorMax=rt.pivot=new Vector2(.5f,.5f);
            item=obj.AddComponent<LocalPicture>();item.Owner=sender;item.Key=key;item.Remote=true;
            item.Init(null);item.Display(false,false);overlays.Add(item);
        }
        var r=(RectTransform)item.transform;
        r.anchoredPosition=new Vector2(rect[0],rect[1]);r.sizeDelta=new Vector2(rect[2],rect[3]);
    }
    void ReceiveBoard(string sender,string id,byte[] png){
        var item=FindArt(sender,id);
        if(!item||!P.BoardEnabled||!P.BoardImages||!media)return;
        item.Init(Decode(png));item.Display(true,false);
    }
}
}
