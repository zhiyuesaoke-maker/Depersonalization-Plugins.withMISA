using MOD;
using System;
using System.Collections.Generic;
using UnityEngine;
namespace MoonLink {
public sealed partial class Panel {
    readonly List<History.Line> extra=new List<History.Line>();
    readonly Dictionary<string,Texture2D> art=new Dictionary<string,Texture2D>();
    readonly Queue<string> recentArt=new Queue<string>();
    readonly Dictionary<string,string> aliases=new Dictionary<string,string>();
    void Push(History.Line row){
        row.Arrival=Time.unscaledTime;extra.Add(row);
        if(extra.Count>150)extra.RemoveAt(0);
        dirty=inlineNew=true;
    }
    void ClearFlow(){
        foreach(var t in art.Values)if(t)Destroy(t);
        art.Clear();recentArt.Clear();aliases.Clear();extra.Clear();dirty=true;
    }
    void ShowArt(string id,bool own,string type,byte[] png){
        var tex=Decode(png);
        string key="portrait:"+id;
        if(type=="S"){
            key=Guid.NewGuid().ToString("N");recentArt.Enqueue(key);
            if(recentArt.Count>8){var old=recentArt.Dequeue();Destroy(art[old]);art.Remove(old);}
            Push(new History.Line{Id=id,Own=own,Name=own?"你":Who(id),Art=key,Text="[表情已从缓存释放]"});
        }
        if(art.TryGetValue(key,out var prev)&&prev)Destroy(prev);
        art[key]=tex;
    }
    bool DrawEmoji(string key){
        if(string.IsNullOrEmpty(key))return false;
        try{
            var s=Singleton<ResManager>.Instance.Data.NetworkEmojiResFactory.Find(key)?.GetEmojiSprite();
            if(!s||!s.texture){var cached=FallbackEmoji(key);if(!cached)return false;G.Label(cached,G.Width(52),G.Height(52));return true;}
            var r=s.rect;var t=s.texture;
            G.Label("",GUIStyle.none,G.Width(52),G.Height(52));
            if(Event.current.type==EventType.Repaint)GUI.DrawTextureWithTexCoords(GUILayoutUtility.GetLastRect(),t,new Rect(r.x/t.width,r.y/t.height,r.width/t.width,r.height/t.height),true);
            return true;
        }catch(Exception){return false;}
    }
    void FlowText(History.Line row,GUIStyle style,float width){
        if(row.Notice||string.IsNullOrEmpty(row.Name)){G.Label(row.Text,style);return;}
        ChatPortrait(row,28*P.Zoom/100);
        if(row.Last)VoiceSpan(row.Id);
        var tag=new GUIStyle(style){wordWrap=false,clipping=TextClipping.Clip,richText=false};
        var gray=new GUIStyle(tag);gray.normal.textColor=new Color(.73f,.73f,.73f);
        if(row.Direct)tag.normal.textColor=new Color(1,.32f,.88f);
        if(row.Outgoing)G.Label("你 ⇒",gray,G.Width(style.fontSize*3));
        var alias=row.Own?P.Alias:aliases.TryGetValue(row.Id,out var a)?a:"";
        var label="<"+(string.IsNullOrWhiteSpace(alias)?row.Name:"~"+alias)+">";
        var content=new GUIContent(label,row.Name+(row.Own?"":" · 点击私聊"));
        var span=G.Width(Math.Min(width*.37f,tag.CalcSize(content).x+4));
        G.Label("",tag,span,G.Height(style.fontSize+7));
        var rect=GUILayoutUtility.GetLastRect();
        if(detail&&!row.Own&&nativeInput){if(GUI.Button(rect,content,tag))Whisper(row.Id);}
        else GUI.Label(rect,content,tag);
        if(row.Direct&&!row.Outgoing)G.Label("⇒ 你",gray,G.Width(style.fontSize*3));
        if(DrawEmoji(row.Emoji)&&row.Text=="[原生表情]")return;
        if(row.Art!=null&&art.TryGetValue(row.Art,out var img)){
            float scale=104f/Math.Max(img.width,img.height);
            G.Label(img,G.Width(img.width*scale),G.Height(img.height*scale));
        }else {G.Label(row.Text,style);if(row.Outgoing&&row.Delivery!=null)G.Label(row.Delivery,gray,G.Width(style.fontSize*4));}
    }
}
}
