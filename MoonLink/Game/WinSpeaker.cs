#if PAIR
using System;
using System.Runtime.InteropServices;
namespace MoonLink {
// No callbacks. WAVEHDR and PCM storage stay pinned in native memory until the driver returns them.
internal sealed class WinSpeaker:IDisposable {
    [StructLayout(LayoutKind.Sequential,Pack=2)]
    struct Format {public ushort tag,channels;public uint rate,bytes;public ushort align,bits,extra;}
    [StructLayout(LayoutKind.Sequential)]
    struct Header {public IntPtr data;public uint length,used;public UIntPtr user;public uint flags,loops;public IntPtr next,reserved;}
    [DllImport("winmm.dll")]static extern uint waveOutOpen(out IntPtr h,uint id,ref Format f,IntPtr cb,IntPtr user,uint flags);
    [DllImport("winmm.dll")]static extern uint waveOutPrepareHeader(IntPtr h,IntPtr p,uint size);
    [DllImport("winmm.dll")]static extern uint waveOutUnprepareHeader(IntPtr h,IntPtr p,uint size);
    [DllImport("winmm.dll")]static extern uint waveOutWrite(IntPtr h,IntPtr p,uint size);
    [DllImport("winmm.dll")]static extern uint waveOutReset(IntPtr h);
    [DllImport("winmm.dll")]static extern uint waveOutClose(IntPtr h);
    [DllImport("winmm.dll",ExactSpelling=true)]static extern uint waveOutGetDevCapsW(UIntPtr id,IntPtr caps,uint size);
    internal static string Name(uint id){
        var p=Marshal.AllocHGlobal(84);
        try{return waveOutGetDevCapsW((UIntPtr)id,p,84)==0?Marshal.PtrToStringUni(IntPtr.Add(p,8),32).Split('\0')[0]:"";}
        finally{Marshal.FreeHGlobal(p);}
    }
    IntPtr handle,buffer;
    static readonly uint size=(uint)Marshal.SizeOf<Header>();
    internal WinSpeaker(uint id,string expected){
        if(Name(id)!=expected||expected=="")throw new InvalidOperationException();
        var f=new Format{tag=1,channels=1,rate=8000,bytes=16000,align=2,bits=16};
        if(waveOutOpen(out handle,id,ref f,IntPtr.Zero,IntPtr.Zero,0)!=0)throw new InvalidOperationException();
    }
    internal bool Busy=>buffer!=IntPtr.Zero&&(Marshal.PtrToStructure<Header>(buffer).flags&1)==0;
    internal void Play(float[] samples){
        if(Busy)return;
        if(buffer==IntPtr.Zero){
            buffer=Marshal.AllocHGlobal((int)size+Speech.Samples*2);
            Marshal.StructureToPtr(new Header{data=IntPtr.Add(buffer,(int)size),length=Speech.Samples*2},buffer,false);
            if(waveOutPrepareHeader(handle,buffer,size)!=0)throw new InvalidOperationException();
        }
        for(int i=0;i<Speech.Samples;i++)Marshal.WriteInt16(buffer,(int)size+2*i,(short)(samples[i]*14000));
        if(waveOutWrite(handle,buffer,size)!=0)throw new InvalidOperationException();
    }
    public void Dispose(){
        if(handle==IntPtr.Zero)return;
        waveOutReset(handle);
        if(buffer!=IntPtr.Zero&&waveOutUnprepareHeader(handle,buffer,size)==0)Marshal.FreeHGlobal(buffer);
        waveOutClose(handle);handle=buffer=IntPtr.Zero;
    }
}
}
#endif
