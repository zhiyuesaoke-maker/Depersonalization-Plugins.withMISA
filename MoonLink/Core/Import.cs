using System;
using System.IO;
namespace MoonLink {
public static partial class Picture {
    public static string Slot(int index){
        if(index<0||index>12)throw new ArgumentOutOfRangeException();
        return index==0?"avatar.png":"sticker"+index+".png";
    }
    public static bool Valid(byte[] b){
        if(!Header(b)||b[26]!=0||b[27]!=0||b[28]>1)return false;
        bool data=false;
        for(int i=8;i<=b.Length-12;){
            int n=Read(b,i),tag=Read(b,i+4);
            if(n<0||n>b.Length-i-12)return false;
            uint crc=uint.MaxValue;
            for(int j=i+4;j<i+8+n;j++){
                crc^=b[j];
                for(int bit=0;bit<8;bit++)crc=(crc>>1)^((crc&1)==1?0xedb88320u:0u);
            }
            if(~crc!=unchecked((uint)Read(b,i+n+8)))return false;
            if(tag==0x49484452&&i!=8||tag==0x6163544c||tag==0x69434350||tag==0x7a545874||tag==0x69545874)return false;
            if(tag==0x49444154&&n>0)data=true;
            i+=n+12;
            if(tag==0x49454e44)return data&&n==0&&i==b.Length;
        }
        return false;
    }
    public static byte[] ReadFile(string path){
        if(!string.Equals(Path.GetExtension(path),".png",StringComparison.OrdinalIgnoreCase))throw new InvalidDataException();
        using(var file=File.OpenRead(path)){
            if(file.Length>=524288)throw new InvalidDataException();
            var bytes=new BinaryReader(file).ReadBytes((int)file.Length);
            if(!Valid(bytes))throw new InvalidDataException();
            return bytes;
        }
    }
    public static void Install(string folder,int index,byte[] bytes){
        if(!Valid(bytes))throw new InvalidDataException();
        string dest=Path.Combine(folder,Slot(index));
        Directory.CreateDirectory(folder);
        if((File.GetAttributes(folder)&FileAttributes.ReparsePoint)!=0)throw new IOException();
        var tmp=Path.Combine(folder,Guid.NewGuid().ToString("N")+".tmp");
        using(var f=new FileStream(tmp,FileMode.CreateNew,FileAccess.Write))f.Write(bytes,0,bytes.Length);
        try{
            if(File.Exists(dest)){
                if((File.GetAttributes(dest)&FileAttributes.ReparsePoint)!=0)throw new IOException();
                File.Replace(tmp,dest,null);
            }else File.Move(tmp,dest);
        }finally{if(File.Exists(tmp))File.Delete(tmp);}
    }
}
}
