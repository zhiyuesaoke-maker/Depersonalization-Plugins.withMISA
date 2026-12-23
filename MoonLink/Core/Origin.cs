using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
namespace MoonLink {
public static class Origin {
    public static bool Below(string root,string path){
        if(string.IsNullOrWhiteSpace(root)||string.IsNullOrWhiteSpace(path)||!Path.IsPathRooted(root)||root.StartsWith(@"\\")||path.StartsWith(@"\\")||path.Split('/','\\').Contains(".."))return false;
        root=Path.GetFullPath(root).TrimEnd(Path.DirectorySeparatorChar,Path.AltDirectorySeparatorChar);
        var candidate=Path.GetFullPath(Path.Combine(root,path));
        if(root.Length<3||!candidate.StartsWith(root+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase)||!File.Exists(candidate))return false;
        if(candidate.Substring(root.Length).Contains(":"))return false;
        for(string part=candidate;!string.IsNullOrEmpty(part);part=Path.GetDirectoryName(part))
            if((File.GetAttributes(part)&FileAttributes.ReparsePoint)!=0)return false;
        return true;
    }
    public static bool Match(string owner,string source,string root,string cache){
        if(string.IsNullOrEmpty(owner)||owner=="0"||!owner.All(char.IsDigit))return false;
        if(!string.IsNullOrEmpty(source))return source==owner;
        return Path.IsPathRooted(cache??"")&&Below(root,cache);
    }
    public static IEnumerable<string> Walk(IEnumerable<string> roots,Func<string,IEnumerable<string>> children){
        var seen=new HashSet<string>();var queue=new Queue<(string key,int depth)>();
        void Add(string key,int d){if(seen.Count<192&&seen.Add(key))queue.Enqueue((key,d));}
        foreach(var r in roots.Take(128))Add(r,0);
        while(queue.Count!=0){
            var node=queue.Dequeue();yield return node.key;
            if(node.depth<5)foreach(var child in children(node.key).Take(16))Add(child,node.depth+1);
        }
    }
}
}
