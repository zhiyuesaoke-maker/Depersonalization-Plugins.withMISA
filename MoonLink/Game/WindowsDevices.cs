using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
namespace MoonLink {
// WinMM capability queries only. No wave handles or audio buffers.
internal static class WindowsDevices {
    [DllImport("winmm.dll")] static extern uint waveInGetNumDevs();
    [DllImport("winmm.dll")] static extern uint waveOutGetNumDevs();
    [DllImport("winmm.dll",ExactSpelling=true)] static extern uint waveInGetDevCapsW(UIntPtr id,IntPtr caps,uint size);
    [DllImport("winmm.dll",ExactSpelling=true)] static extern uint waveOutGetDevCapsW(UIntPtr id,IntPtr caps,uint size);
    internal static string[] Names(){
        var list=new List<string>();
        var ptr=Marshal.AllocHGlobal(84);
        try{
            foreach(bool input in new[]{true,false}){
                var count=Math.Min(64u,input?waveInGetNumDevs():waveOutGetNumDevs());
                for(uint i=0;i<count;i++){
                    uint status=input?waveInGetDevCapsW((UIntPtr)i,ptr,80):waveOutGetDevCapsW((UIntPtr)i,ptr,84);
                    if(status!=0)continue;
                    string name=Marshal.PtrToStringUni(IntPtr.Add(ptr,8),32).Split('\0')[0];
                    list.Add((input?"输入 · ":"输出 · ")+name);
                }
            }
        }finally{Marshal.FreeHGlobal(ptr);}
        return list.ToArray();
    }
}
}
