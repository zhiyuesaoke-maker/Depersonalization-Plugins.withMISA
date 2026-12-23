using System;
namespace MoonLink {
public static class Quick {
    public static bool LocalPng(string path){
        if(path==null||path.Length<8||path.Length>259||path[1]!=':'||path[2]!='\\'||
           char.ToUpperInvariant(path[0])<'A'||char.ToUpperInvariant(path[0])>'Z'||
           !path.EndsWith(".png",StringComparison.OrdinalIgnoreCase))return false;
        foreach(var part in path.Substring(3).Split('\\')){
            if(part==""||part=="."||part==".."||part.EndsWith(" ")||part.EndsWith("."))return false;
            foreach(char c in part)if(char.IsControl(c)||":/*?\"<>|".Contains(c)||char.GetUnicodeCategory(c)==System.Globalization.UnicodeCategory.Format)return false;
        }
        return true;
    }
    public static byte[] Paste(bool optedIn,bool focused,bool paste,Func<byte[]> readPng){
        if(!optedIn||!focused||!paste)return null;
        var png=readPng();
        return Picture.Valid(png)?png:null;
    }
    public static byte[] Drop(bool optedIn,bool focused,bool inside,string[] paths){
        if(!optedIn||!focused||!inside||paths==null||paths.Length!=1)return null;
        return Picture.ReadFile(paths[0]);
    }
}
}
