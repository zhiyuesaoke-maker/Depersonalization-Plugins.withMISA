using System;
using UnityEngine;
namespace MoonLink {
public sealed partial class Panel {
    LocalCanvas local;
    bool boardOpen;
    byte[] chosenBoard;
    Texture2D PickBoardImage(){
        var paths=SFB.StandaloneFileBrowser.OpenFilePanel("选择画板 PNG","","png",false);
        return paths==null||paths.Length!=1||string.IsNullOrEmpty(paths[0])?null:Decode(chosenBoard=Picture.ReadFile(paths[0]));
    }
    void ClearBoard(){UnmountInk();ForgetPictures();local?.ClearBoard();ClearQuick();}
    void CloseBoard()=>local?.CloseBoard();
    void CancelGesture()=>local?.CancelGesture();
    void DrawBoard(float w,float h)=>local.DrawBoard(w,h);
    void BoardSettings(){
        P.BoardEnabled=Tick("开启原生线索板工具栏及本地画板",P.BoardEnabled);
        P.BoardImport=Tick("允许导入 PNG · 同室图片授权后共享",P.BoardImport);
        P.BoardImages=Tick("显示图片 · 关闭时保留白色占位",P.BoardImages);
        P.BrushRing=Tick("显示画笔和橡皮范围",P.BrushRing);
        Text("原生板彩色批注与在线同室成员共享，可在同区重开，联机页可选房主加速补齐。下方本机草稿另存于内存，不同步。");
        if(P.BoardEnabled&&G.Button("进入本地线索板",G.Height(42))){
            if(local==null)local=new LocalCanvas(store,PickBoardImage,t=>Destroy(t),b=>boardOpen=b,Composing);
            boardOpen=true;GUI.FocusControl(null);store.Save();
        }
    }
}
}
