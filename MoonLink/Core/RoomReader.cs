using System;
namespace MoonLink {
// Only the typed game adapter may resolve a room, a participant or an input callback.
public static class Membership {
    public static bool Same(string active,string recorded,bool connected,bool visible){
        return connected&&visible&&!string.IsNullOrWhiteSpace(active)&&string.Equals(active,recorded,StringComparison.Ordinal);
    }
}
public sealed class ScopedKey<TSource,TCode> where TSource:class where TCode:struct {
    readonly Action<TSource,TCode> add,remove;
    TSource input;
    TCode code;
    public ScopedKey(Action<TSource,TCode> register,Action<TSource,TCode> unregister){add=register;remove=unregister;}
    public bool Matches(TSource source,TCode key)=>input!=null&&ReferenceEquals(source,input)&&code.Equals(key);
    public bool Bind(TSource source,TCode key){
        if(source==null){Clear();return false;}
        if(Matches(source,key))return true;
        Clear();add(source,key);input=source;code=key;return true;
    }
    public void Clear(){
        if(input==null)return;
        var old=input;input=null;remove(old,code);
    }
}
}
