using System;
using System.Collections.Generic;
namespace MoonLink {
// Single native draw document, partitioned by world, room, authenticated author and epoch.
public sealed class BoardJournal {
    readonly List<string> ops=new List<string>();
    public int Count=>ops.Count;
    public string Epoch {get;private set;}=Guid.NewGuid().ToString("N");
    public readonly Ink Layer=new Ink();
    public readonly Dictionary<string,string> Images=new Dictionary<string,string>();
    public readonly Dictionary<string,byte[]> Pixels=new Dictionary<string,byte[]>();
    public string Record(int index)=>Epoch+":"+index+":"+ops[index];
    public string Cursor=>Epoch+":"+Count;
    public static bool Parse(string msg,bool cursor,out string epoch,out int index,out string body){
        var f=msg.Split(new[]{':'},3);epoch=f[0];index=-1;body="";
        if(f.Length!=(cursor?2:3)||!Guid.TryParseExact(epoch,"N",out _)||!int.TryParse(f[1],out index)||index<0||index>384)return false;
        if(cursor)return true;
        body=f[2];
        if(body.Length<2)return false;
        var op=body.Substring(1);
        return body[0]=='I'?Ink.Apply(op,null):body[0]=='B'?Route.Geometry(op,out _,out _):body[0]=='X'&&Guid.TryParseExact(op,"N",out _);
    }
    public bool Receive(string msg){
        if(!Parse(msg,false,out var epoch,out var index,out var body)||index!=Count||Count!=0&&epoch!=Epoch)return false;
        if(!Append(body,false))return false;
        Epoch=epoch;return true;
    }
    public bool Append(string body,bool applied){
        if(Count>=384)return false;
        var value=body.Substring(1);
        if(body[0]=='B'){
            if(!Route.Geometry(value,out var key,out _)||!Images.ContainsKey(key)&&Images.Count>=4)return false;
            Images[key]=value;
        }else if(body[0]=='X'){
            if(!Images.Remove(value))return false;Pixels.Remove(value);
        }else if(body[0]!='I'||!applied&&!Ink.Apply(value,Layer))return false;
        ops.Add(body);return true;
    }
}
}
