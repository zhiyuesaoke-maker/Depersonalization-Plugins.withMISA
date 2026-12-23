#if PAIR
using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
namespace MoonLink {
public sealed partial class Panel {
    RTECustomAnimConfig[] animations=Array.Empty<RTECustomAnimConfig>();
    readonly Dictionary<Image,Sprite> frames=new Dictionary<Image,Sprite>();
    readonly HashSet<Image> activeFrames=new HashSet<Image>();
    void ClearFrames(){
        foreach(var f in frames)if(f.Key&&f.Key.sprite==f.Value)f.Key.sprite=null;
        animations=Array.Empty<RTECustomAnimConfig>();frames.Clear();activeFrames.Clear();
    }
    Sprite SharedSprite(AssetEntry e){
        if(!picturesCache.TryGetValue(e.Key,out var tex)){RequestAsset(e);return null;}
        if(!fallbackSprites.TryGetValue(e.Key,out var sprite))
            fallbackSprites[e.Key]=sprite=Sprite.Create(tex,new Rect(0,0,tex.width,tex.height),new Vector2(.5f,.5f),100);
        return sprite;
    }
    // Only consume the already selected frame. Never drive the animator or load a remote definition.
    void FollowFrames(){
        if(animations.Length==0&&frames.Count==0)return;
        activeFrames.Clear();
        try{
            if(realRoom==null||!assets||Now>=leaseUntil||!P.Types.Contains("Picture"))return;
            foreach(var a in animations){
                if(!a||!a.isActiveAndEnabled||a.IsEditorMode||a.CurRender||!a.CurUIRender||!a.CurUIRender.isActiveAndEnabled||
                   a.ConfigData==null||string.IsNullOrEmpty(a.ConfigData.SourceId)||a.CurPlayData==null||a.CurSpriteConfig==null||
                   a.CurSpriteConfig.IsInternal||a.CurSpriteConfig.UseAtals||string.IsNullOrEmpty(a.CurPlayAnim))continue;
                var image=a.CurUIRender;
                if(image.overrideSprite&&image.overrideSprite!=image.sprite||image.sprite&&(!frames.TryGetValue(image,out var prev)||prev!=image.sprite))continue;
                int anim=a.ConfigData.AnimationList?.IndexOf(a.CurPlayData)??-1;
                int index=a.CurPlayData.ExtraAnims?.IndexOf(a.CurSpriteConfig)??-1;
                var name=StaticMedia.Frame(a.ConfigData.EffectName,anim,index);
                if(name==null)continue;
                AssetEntry match=null;
                foreach(var e in offers.Values){
                    if(e.Factory!="ExtraAnimResFactory"||e.Kind!=Media.Picture||e.Name!=name||e.Owner!="ugc."+a.ConfigData.SourceId||!e.Allowed(P))continue;
                    if(match!=null){match=null;break;}match=e;
                }
                if(match==null)continue;
                var sprite=SharedSprite(match);
                if(sprite){image.sprite=sprite;frames[image]=sprite;activeFrames.Add(image);}
            }
        }catch(Exception){assetNote="动画显示暂不可用";}
        finally{
            if(frames.Count!=activeFrames.Count)foreach(var image in frames.Keys.Where(i=>!activeFrames.Contains(i)).ToArray()){
                if(image&&image.sprite==frames[image])image.sprite=null;
                frames.Remove(image);
            }
        }
    }
}
}
#endif
