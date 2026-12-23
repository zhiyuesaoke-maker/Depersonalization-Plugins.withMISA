namespace MoonLink {
public enum NativeCommand { None,Pen,Erase,OwnDelete }
public static class BoardInput {
    public static bool Eligible(bool active,bool top,bool editing,bool busy,bool capture)=>
        active&&top&&!editing&&!busy&&!capture;
    public static NativeCommand Tool(bool focused,bool network,bool pen,bool erase){
        if(!focused||pen==erase)return NativeCommand.None;
        return pen?NativeCommand.Pen:network?NativeCommand.OwnDelete:NativeCommand.Erase;
    }
    public static bool Pan(bool middle,bool space,bool left)=>middle||(space&&left);
    public static bool MayPaste(bool enabled,bool focused,bool composing,bool ctrlV)=>enabled&&focused&&!composing&&ctrlV;
}
}
