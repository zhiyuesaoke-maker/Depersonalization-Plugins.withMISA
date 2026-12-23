#if PAIR
using System;
using System.Runtime.InteropServices;
namespace MoonLink {
// No callbacks. WAVEHDR and PCM storage stay pinned in native memory until the driver returns them.
internal sealed class WinMic:IDisposable {
    [StructLayout(LayoutKind.Sequential,Pack=2)]
    struct Format {public ushort tag,channels;public uint rate,bytes;public ushort align,bits,extra;}
    [StructLayout(LayoutKind.Sequential)]
    struct Header {public IntPtr data;public uint length,used;public UIntPtr user;public uint flags,loops;public IntPtr next,reserved;}
    [DllImport("winmm.dll")]static extern uint waveInOpen(out IntPtr h,uint id,ref Format f,IntPtr cb,IntPtr user,uint flags);
    [DllImport("winmm.dll")]static extern uint waveInPrepareHeader(IntPtr h,IntPtr p,uint size);
    [DllImport("winmm.dll")]static extern uint waveInUnprepareHeader(IntPtr h,IntPtr p,uint size);
    [DllImport("winmm.dll")]static extern uint waveInAddBuffer(IntPtr h,IntPtr p,uint size);
    [DllImport("winmm.dll")]static extern uint waveInStart(IntPtr h);
    [DllImport("winmm.dll")]static extern uint waveInReset(IntPtr h);
    [DllImport("winmm.dll")]static extern uint waveInClose(IntPtr h);
    [DllImport("winmm.dll",ExactSpelling=true)]static extern uint waveInGetDevCapsW(UIntPtr id,IntPtr caps,uint size);
    internal static string Name(uint id){
        var p=Marshal.AllocHGlobal(80);
        try{return waveInGetDevCapsW((UIntPtr)id,p,80)==0?Marshal.PtrToStringUni(IntPtr.Add(p,8),32).Split('\0')[0]:"";}
        finally{Marshal.FreeHGlobal(p);}
    }
    IntPtr handle;
    readonly IntPtr[] buffers=new IntPtr[3];
    static readonly uint size=(uint)Marshal.SizeOf<Header>();
    const int bytes=Speech.Samples*2;
    int read;
    static void Check(uint result){if(result!=0)throw new InvalidOperationException();}
    internal WinMic(uint id,string approved,bool system,int mode){
        if(!CaptureSource.CanArm(approved,system,true,mode)||Name(id)!=approved)throw new InvalidOperationException();
        var format=new Format{tag=1,channels=1,rate=8000,bytes=16000,align=2,bits=16};
        Check(waveInOpen(out handle,id,ref format,IntPtr.Zero,IntPtr.Zero,0));
        try{
            for(int i=0;i<buffers.Length;i++){
                var p=buffers[i]=Marshal.AllocHGlobal((int)size+bytes);
                Marshal.StructureToPtr(new Header{data=IntPtr.Add(p,(int)size),length=bytes},p,false);
                Check(waveInPrepareHeader(handle,p,size));Check(waveInAddBuffer(handle,p,size));
            }
            Check(waveInStart(handle));
        }catch{Dispose();throw;}
    }
    internal string Poll(){
        var p=buffers[read];var h=Marshal.PtrToStructure<Header>(p);
        if((h.flags&1)==0)return null;
        if(h.used!=bytes)throw new InvalidOperationException();
        var raw=new byte[bytes];Marshal.Copy(h.data,raw,0,bytes);
        Check(waveInAddBuffer(handle,p,size));read=(read+1)%buffers.Length;
        return Speech.Encode(raw);
    }
    public void Dispose(){
        if(handle==IntPtr.Zero)return;
        waveInReset(handle);
        foreach(var p in buffers)if(p!=IntPtr.Zero&&waveInUnprepareHeader(handle,p,size)==0)Marshal.FreeHGlobal(p);
        waveInClose(handle);handle=IntPtr.Zero;
    }
}
}
#endif
