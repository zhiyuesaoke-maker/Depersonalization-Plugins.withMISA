using System;
using System.Linq;
using System.Globalization;
namespace MoonLink {
// A relay ticket is scoped to one seat incarnation. It is not a credential:
// authentication always comes from the host's native sender ID and Pair.
public static class Relay {
    public static string Issue(string player)=>ScopeGate.Stamp(player)+Guid.NewGuid().ToString("N").Substring(0,24);
    public static bool Bound(string ticket,string player)=>ticket!=null&&ticket.Length==48&&!string.IsNullOrEmpty(player)&&ticket.StartsWith(ScopeGate.Stamp(player),StringComparison.Ordinal);
    public static string Frame(string ticket,string frame)=>string.IsNullOrEmpty(ticket)?frame:"~"+ticket+frame;
    public static bool Strip(ref string frame,out string ticket){
        ticket="";
        if(string.IsNullOrEmpty(frame))return false;
        if(frame[0]!='~')return true;
        if(frame.Length<53)return false;
        ticket=frame.Substring(1,48);frame=frame.Substring(49);
        return ticket.All(Uri.IsHexDigit);
    }
    public static bool Accept(ulong address,string expected,string ticket)=>address==0?ticket=="":ticket.Length==48&&ticket==expected;
}
public enum LinkEvent { WireSent, WireFailed, Received, Rejected, RelaySent, StaleSeat, Left, AreaChange, Revoked, CatalogReset, AssetOK, ParcelTimeout, VoiceStop, ChannelEnd }
public sealed class LinkReport {
    readonly int[] counts=new int[Enum.GetNames(typeof(LinkEvent)).Length];
    public void Add(LinkEvent e){int i=(int)e;if(counts[i]<int.MaxValue)counts[i]++;}
    public void Clear()=>Array.Clear(counts,0,counts.Length);
    public string Export()=>string.Join(",",Enum.GetNames(typeof(LinkEvent)))+"\n"+string.Join(",",counts.Select(i=>i.ToString(CultureInfo.InvariantCulture)))+"\n";
}
}
