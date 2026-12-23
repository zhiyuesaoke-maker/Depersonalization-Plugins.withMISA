using System;
namespace MoonLink {
public static class Speech {
    public const int Samples=640;
    // 80 ms of signed 8-bit mono PCM at 8 kHz. No device information on the wire.
    public static bool Valid(string body){
        if(body==null||body.Length!=856)return false;
        try{return Convert.FromBase64String(body).Length==Samples;}catch(FormatException){return false;}
    }
    public static string Encode(byte[] pcm16){
        if(pcm16==null||pcm16.Length!=Samples*2)throw new ArgumentException();
        var b=new byte[Samples];for(int i=0;i<Samples;i++)b[i]=pcm16[i*2+1];
        return Convert.ToBase64String(b);
    }
    public static float[] Decode(string body,out float peak){
        if(!Valid(body))throw new ArgumentException();
        var b=Convert.FromBase64String(body);
        var result=new float[Samples];peak=0;
        for(int i=0;i<Samples;i++){result[i]=unchecked((sbyte)b[i])/128f;peak=Math.Max(peak,Math.Abs(result[i]));}
        return result;
    }
}
}
