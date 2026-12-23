using System;
using System.IO;
using System.Text;
namespace MoonLink {
public static class Chime {
    public const int Rate=24000;
    public static float[] Synthesize(){
        var data=new float[Rate/4];
        for(int i=0;i<data.Length;i++){
            double t=(double)i/Rate;
            double Note(double start,double hz){
                double s=t-start;
                if(s<0||s>.14)return 0;
                return .22*Math.Sin(2*Math.PI*hz*s)*Math.Min(1,s/.008)*Math.Pow(1-s/.14,2);
            }
            data[i]=(float)(Note(0,740)+Note(.1,988));
        }
        return data;
    }
    public static byte[] Read(string source){
        if(!string.Equals(Path.GetExtension(source),".wav",StringComparison.OrdinalIgnoreCase))throw new InvalidDataException();
        using var f=File.OpenRead(source);
        if(f.Length>96044||f.Length<46)throw new InvalidDataException();
        return new BinaryReader(f).ReadBytes((int)f.Length);
    }
    // Canonical uncompressed PCM WAV only, one channel, 16 bit, no metadata or trailing chunks.
    public static float[] Decode(byte[] b,out int rate){
        rate=0;
        if(b==null||b.Length<46||b.Length>96044||b.Length%2!=0)throw new InvalidDataException();
        using var r=new BinaryReader(new MemoryStream(b,false));
        string Tag()=>Encoding.ASCII.GetString(r.ReadBytes(4));
        if(Tag()!="RIFF"||r.ReadInt32()!=b.Length-8||Tag()!="WAVE"||Tag()!="fmt "||r.ReadInt32()!=16||
           r.ReadInt16()!=1||r.ReadInt16()!=1)throw new InvalidDataException();
        rate=r.ReadInt32();
        if(rate<8000||rate>48000||r.ReadInt32()!=2*rate||r.ReadInt16()!=2||r.ReadInt16()!=16||
           Tag()!="data"||r.ReadInt32()!=b.Length-44||b.Length-44>2*rate)throw new InvalidDataException();
        var samples=new float[(b.Length-44)/2];
        for(int i=0;i<samples.Length;i++)samples[i]=r.ReadInt16()/131072f;
        return samples;
    }
    public static void Save(string folder,byte[] bytes){
        Decode(bytes,out _);
        Directory.CreateDirectory(folder);
        if((File.GetAttributes(folder)&FileAttributes.ReparsePoint)!=0)throw new IOException();
        string dest=Path.Combine(folder,"marker.wav"),temp=Path.Combine(folder,Guid.NewGuid().ToString("N")+".tmp");
        try{
            using(var f=new FileStream(temp,FileMode.CreateNew,FileAccess.Write))f.Write(bytes,0,bytes.Length);
            if(File.Exists(dest)){
                if((File.GetAttributes(dest)&FileAttributes.ReparsePoint)!=0)throw new IOException();
                File.Replace(temp,dest,null);
            }else File.Move(temp,dest);
        }finally{if(File.Exists(temp))File.Delete(temp);}
    }
}
}
