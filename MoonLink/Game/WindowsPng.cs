using System;
using System.Runtime.InteropServices;
namespace MoonLink {
internal static class WindowsPng {
    [DllImport("user32.dll",CharSet=CharSet.Unicode,ExactSpelling=true)] static extern uint RegisterClipboardFormatW(string name);
    [DllImport("user32.dll")] static extern bool IsClipboardFormatAvailable(uint format);
    [DllImport("user32.dll")] static extern bool OpenClipboard(IntPtr owner);
    [DllImport("user32.dll")] static extern bool CloseClipboard();
    [DllImport("user32.dll")] static extern IntPtr GetClipboardData(uint format);
    [DllImport("kernel32.dll")] static extern IntPtr GlobalLock(IntPtr handle);
    [DllImport("kernel32.dll")] static extern bool GlobalUnlock(IntPtr handle);
    [DllImport("kernel32.dll")] static extern UIntPtr GlobalSize(IntPtr handle);
    public static byte[] Read(){
        uint format=RegisterClipboardFormatW("PNG");
        if(format==0||!IsClipboardFormatAvailable(format)||!OpenClipboard(IntPtr.Zero))return null;
        try{
            var handle=GetClipboardData(format);
            if(handle==IntPtr.Zero)return null;
            ulong n=GlobalSize(handle).ToUInt64();
            if(n<45||n>=524288)return null;
            var ptr=GlobalLock(handle);
            if(ptr==IntPtr.Zero)return null;
            try{
                var b=new byte[(int)n];Marshal.Copy(ptr,b,0,b.Length);return b;
            }finally{GlobalUnlock(handle);}
        }finally{CloseClipboard();}
    }
}
}
