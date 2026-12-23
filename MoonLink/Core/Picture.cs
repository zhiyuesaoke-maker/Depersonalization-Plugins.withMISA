namespace MoonLink {
public static partial class Picture {
    static int Read(byte[] b,int i)=>(b[i]<<24)|(b[i+1]<<16)|(b[i+2]<<8)|b[i+3];
    public static bool Header(byte[] b){
        if(b==null||b.Length<45||b.Length>=524288||Read(b,0)!=unchecked((int)0x89504E47)||
           Read(b,4)!=0x0D0A1A0A||Read(b,8)!=13||Read(b,12)!=0x49484452)return false;
        int w=Read(b,16),h=Read(b,20);
        return w>0&&w<=1024&&h>0&&h<=1024&&h<=w*6&&b[24]==8&&(b[25]==2||b[25]==6);
    }
}
}
