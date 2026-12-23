using System;
using System.IO;
using UnityEngine;
namespace MoonLink {
public sealed partial class Panel {
    Texture2D avatar;
    readonly Texture2D[] cards=new Texture2D[12];
    int selected=0;
    string folder,notice="";
    Texture2D Decode(byte[] b){
        var t=new Texture2D(2,2);
        try{
            var method=typeof(ImageConversion).GetMethod("LoadImage",new[]{typeof(Texture2D),typeof(byte[])});
            if(method!=null&&(bool)method.Invoke(null,new object[]{t,b})&&t.width==b[18]*256+b[19]&&t.height==b[22]*256+b[23])return t;
        }catch(Exception){Destroy(t);throw;}
        Destroy(t);throw new InvalidDataException();
    }
    void Import(int slot){
        Texture2D t=null;
        try{
            var paths=SFB.StandaloneFileBrowser.OpenFilePanel("选择本地 PNG","","png",false);
            if(paths==null||paths.Length!=1||string.IsNullOrEmpty(paths[0])){notice="已取消";return;}
            var bytes=Picture.ReadFile(paths[0]);
            t=Decode(bytes);
            Picture.Install(folder,slot,bytes);
            Replace(slot,t);notice="已保存至本机 "+Picture.Slot(slot);
        }catch(Exception e){
            if(t)Destroy(t);
            notice="导入失败，原图保留。请检查 PNG 格式和文件选择器。"+e.GetType().Name;
        }
    }
    void Replace(int slot,Texture2D t){
        var old=slot==0?avatar:cards[slot-1];
        if(old)Destroy(old);
        if(slot==0)avatar=t;else cards[slot-1]=t;
    }
    void OnDestroy(){for(int i=0;i<=12;i++)Replace(i,null);}
    void LoadArt(){
        for(int i=0;i<=12;i++){
            var path=Path.Combine(folder,Picture.Slot(i));
            if(!File.Exists(path)){Replace(i,null);continue;}
            try{Replace(i,Decode(Picture.ReadFile(path)));}
            catch(Exception){Replace(i,null);notice="已跳过无效图片 "+Picture.Slot(i);}
        }
    }
    void ArtCards(){
        Text("本机库 · 静态 RGB/RGBA PNG < 512 KiB · 边长 ≤ 1024 · 高度 ≤ 6 倍宽度");
        if(G.Button("选择并替换头像"))Import(0);
        if(avatar)G.Label(avatar,G.Width(56),G.Height(56f*avatar.height/avatar.width));
        Text("表情预览 · 点击选择槽位");
        for(int i=0;i<cards.Length;i++){
            if(i%4==0)G.BeginHorizontal();
            if(cards[i]?G.Button(cards[i],G.Width(82),G.Height(72)):G.Button("+ "+(i+1),G.Width(82),G.Height(72)))selected=i;
            if(i%4==3)G.EndHorizontal();
        }
        if(G.Button("选择并替换表情 "+(selected+1)))Import(selected+1);
        Text(notice);
        if(cards[selected])G.Label(cards[selected],G.Width(120),G.Height(120f*cards[selected].height/cards[selected].width));
    }
}
}
