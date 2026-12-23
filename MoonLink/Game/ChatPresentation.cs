using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace MoonLink {
public sealed partial class Panel {
    readonly Dictionary<string,Sprite> portraits=new Dictionary<string,Sprite>();
    float portraitsDue;
    object portraitRoom;
    Font pixelFont;
    bool triedFont;
    CanvasGroup ownRows;
    void ReleaseRows(){
        if(ownRows){ownRows.alpha=1;ownRows.blocksRaycasts=true;Destroy(ownRows);}
        ownRows=null;
    }
    void ClearPresentation(){
        ReleaseRows();portraits.Clear();portraitRoom=null;portraitsDue=0;
    }
    void PresentChat(){
        if(!P.MC||!ChatOpen||visible||SettingsOpen||boardOpen||nativeBoard||!Application.isFocused){
            ClearPresentation();return;
        }
        try{
            Transform root=null;
            if(P.HideNativeRows&&history.Rows.Count>0&&source!=null){
                if(detail&&chat.ScrollView_DetailChat)root=chat.ScrollView_DetailChat.content;
                if(!detail&&chat.UINetSimpleChatListElement)root=chat.UINetSimpleChatListElement.transform;
            }
            if(ownRows&&(!root||ownRows.transform!=root||root.GetComponentInChildren<UnityEngine.UI.Selectable>(true)))ReleaseRows();
            if(root&&!ownRows&&!root.GetComponent<CanvasGroup>()&&
                !root.GetComponentInChildren<UnityEngine.UI.Selectable>(true)&&
                !root.GetComponentInChildren<TMPro.TMP_InputField>(true)){
                ownRows=root.gameObject.AddComponent<CanvasGroup>();
                ownRows.alpha=0;ownRows.blocksRaycasts=false;
            }
            if(P.Pixel&&!triedFont){
                triedFont=true;
                var installed=Font.GetOSInstalledFontNames();
                var face=new[]{"Fusion Pixel 12px Proportional SC","Zpix","Unifont","DotGothic16"}.FirstOrDefault(installed.Contains);
                if(face!=null)pixelFont=Font.CreateDynamicFontFromOSFont(face,16);
            }
            var world=(IToolWorld)this;
            if(!P.Avatar||!world.Context(out object room,out string self,out string key)){
                portraits.Clear();portraitRoom=null;return;
            }
            if(ReferenceEquals(room,portraitRoom)&&Time.unscaledTime<portraitsDue)return;
            portraits.Clear();portraitRoom=room;portraitsDue=Time.unscaledTime+.5f;
            foreach(var member in PocketList.Current(world.Members(key,self),key))
                if(member.Portrait is Sprite pic&&pic&&!pic.packed&&pic.texture)portraits[member.Id]=pic;
        }catch(Exception){ClearPresentation();}
    }
    void ChatPortrait(History.Line line,int width){
        if(!line.Last||!P.Avatar)return;
        Texture texture=null;Rect uv=new Rect(0,0,1,1);float ratio=1;
        if(line.Own&&avatar){texture=avatar;ratio=(float)avatar.height/avatar.width;}
        else if(art.TryGetValue("portrait:"+line.Id,out var remote)&&remote){texture=remote;ratio=(float)remote.height/remote.width;}
        else if(portraits.TryGetValue(line.Id,out var s)&&s&&s.texture){
            texture=s.texture;var r=s.rect;
            if(r.width<1||r.height<1)return;
            uv=new Rect(r.x/texture.width,r.y/texture.height,r.width/texture.width,r.height/texture.height);
            ratio=Mathf.Clamp(r.height/r.width,.16f,6);
        }
        if(!texture)return;
        G.BeginVertical(G.Width(width));G.FlexibleSpace();
        G.Label("",GUIStyle.none,G.Width(width),G.Height(width*ratio));var box=GUILayoutUtility.GetLastRect();
        if(Event.current.type==EventType.Repaint)GUI.DrawTextureWithTexCoords(box,texture,uv,true);
        G.EndVertical();
    }
}
}
