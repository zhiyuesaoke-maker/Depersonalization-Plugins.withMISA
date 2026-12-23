using System;
using System.Threading;
using System.Text;
using System.Runtime.InteropServices;
using System.Diagnostics;
namespace MoonLink {
// One short-lived, opt-in STATIC window on its own thread. No game window mutation,
// hooks, subclassing or clipboard access. File bytes are read only after review.
internal sealed class WindowsDrop {
    [StructLayout(LayoutKind.Sequential)] struct Msg {
        public IntPtr hwnd;public uint message;public IntPtr w,l;public uint time;public int x,y;public uint reserved;
    }
    [DllImport("user32.dll",ExactSpelling=true,CharSet=CharSet.Unicode)]static extern IntPtr CreateWindowExW(uint ex,string type,string title,uint style,int x,int y,int w,int h,IntPtr parent,IntPtr menu,IntPtr module,IntPtr data);
    [DllImport("user32.dll")]static extern bool DestroyWindow(IntPtr hwnd);
    [DllImport("user32.dll")]static extern bool IsWindow(IntPtr hwnd);
    [DllImport("user32.dll",ExactSpelling=true)]static extern bool PeekMessageW(out Msg msg,IntPtr hwnd,uint lo,uint hi,uint flags);
    [DllImport("user32.dll",ExactSpelling=true)]static extern IntPtr DispatchMessageW(ref Msg msg);
    [DllImport("shell32.dll")]static extern void DragAcceptFiles(IntPtr hwnd,bool value);
    [DllImport("shell32.dll",ExactSpelling=true,CharSet=CharSet.Unicode)]static extern uint DragQueryFileW(IntPtr drop,uint index,StringBuilder path,uint size);
    [DllImport("shell32.dll")]static extern void DragFinish(IntPtr drop);
    volatile bool stop;
    internal volatile bool Done;
    internal string Path;
    internal void Cancel(){stop=true;}
    [StructLayout(LayoutKind.Sequential)] struct Point {public int x,y;}
    [DllImport("user32.dll")]static extern IntPtr GetActiveWindow();
    [DllImport("user32.dll")]static extern bool ClientToScreen(IntPtr hwnd,ref Point point);
    Point location;
    internal void Start(int x,int y){
        location=new Point{x=Math.Max(0,x),y=Math.Max(0,y)};
        var hwnd=GetActiveWindow();
        if(hwnd==IntPtr.Zero||!ClientToScreen(hwnd,ref location))location=new Point{x=80,y=80};
        new Thread(Pump){IsBackground=true}.Start();
    }
    void Pump(){
        var window=IntPtr.Zero;
        try{
            window=CreateWindowExW(0x08000088,"STATIC","月联 · 拖入一张 PNG（30 秒）\r\n回游戏确认后按授权共享",0x90800001,location.x,location.y,368,94,IntPtr.Zero,IntPtr.Zero,IntPtr.Zero,IntPtr.Zero);
            if(window==IntPtr.Zero)return;
            DragAcceptFiles(window,true);
            var timer=Stopwatch.StartNew();
            while(!stop&&timer.ElapsedMilliseconds<30000&&IsWindow(window)){
                if(!PeekMessageW(out Msg m,window,0,0,1)){Thread.Sleep(16);continue;}
                if(m.message==0x12||m.message==0x10)return;
                if(m.message!=0x233){DispatchMessageW(ref m);continue;}
                try{
                    if(DragQueryFileW(m.w,uint.MaxValue,null,0)!=1)return;
                    uint n=DragQueryFileW(m.w,0,null,0);if(n==0||n>259)return;
                    var b=new StringBuilder((int)n+1);
                    if(DragQueryFileW(m.w,0,b,n+1)==n&&Quick.LocalPng(b.ToString()))Path=b.ToString();
                }finally{DragFinish(m.w);}
                return;
            }
        }catch(Exception){Path=null;}
        finally{
            if(window!=IntPtr.Zero&&IsWindow(window)){DragAcceptFiles(window,false);DestroyWindow(window);}
            Done=true;
        }
    }
}
}
