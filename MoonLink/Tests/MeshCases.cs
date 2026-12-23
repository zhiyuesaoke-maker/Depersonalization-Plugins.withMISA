using System;
using System.Linq;
using MoonLink;
static class MeshCases {
    static byte[] Expand(byte[] png){
        var chunk=new byte[7100];
        System.Buffers.Binary.BinaryPrimitives.WriteInt32BigEndian(chunk,chunk.Length-12);
        "ruSt"u8.CopyTo(chunk.AsSpan(4));
        uint crc=uint.MaxValue;
        for(int i=4;i<chunk.Length-4;i++){
            crc^=chunk[i];for(int bit=0;bit<8;bit++)crc=(crc>>1)^((crc&1)==1?0xedb88320u:0u);
        }
        System.Buffers.Binary.BinaryPrimitives.WriteUInt32BigEndian(chunk.AsSpan(chunk.Length-4),~crc);
        return png.Take(33).Concat(chunk).Concat(png.Skip(33)).ToArray();
    }
    public static void Run(Action<bool,string> ok,byte[] png){
        Pair[] Connect(string id){
            var h=new Pair("gen/room","host",id,0);var c=new Pair("gen/room",id,"host",0);
            h.Read(id,c.Write('H',"",1),1,out _,out _);
            c.Read("host",h.Write('H',"",1),1,out _,out _);
            h.Read(id,c.Write('H',"",2),2,out _,out _);
            return new[]{h,c};
        }
        var a=Connect("Alice");var b=Connect("Bob");var c=Connect("C");
        var first=a[1].Write('R',Route.Pack(2,'M',"Hi,|同室"),3);
        ok(a[0].Read("Alice",first,3,out var op,out var env)&&op=='R',"client to host authenticated");
        ok(Route.Parse(env,out var dest,out var kind,out var msg)&&dest==2&&kind=='M',"direct envelope");
        var next=Route.Forward(1,dest,true,false,false,false,kind,msg);
        var bytes=b[0].Write('R',next,3);
        ok(!c[1].Read("host",bytes,3,out _,out _)&&b[1].Read("host",bytes,3,out _,out var got)&&Route.Parse(got,out var origin,out _,out var text)&&origin==1&&text=="Hi,|同室","only Bob authenticates relayed Alice");
        ok(!a[0].Read("Alice",first,4,out _,out _)&&!b[1].Read("host",bytes,4,out _,out _),"both legs deduplicate");
        ok(Route.Forward(1,2,false,true,true,true,'M',"x")==null&&Route.Forward(1,2,true,true,true,true,'C',"1")==null&&Route.Forward(1,2,true,true,true,true,'L',"1/1")==null,"no unapproved peer or client authority");
        var token=Guid.NewGuid().ToString("N");
        var request=Delivery.Pack("Alice","Bob",token,"测试 | only Bob");
        var aMail=new Delivery();var bMail=new Delivery();var cMail=new Delivery();
        var row=new History.Line{Arrival=4};aMail.Track(token,row);
        ok(!Delivery.Matches(request,"Alice","C")&&!Delivery.Matches(request,"C","Bob"),"reject reused destination and sender seats");
        ok(a[0].Read("Alice",a[1].Write('R',Route.Pack(2,'W',request),4),4,out _,out var incoming)&&incoming!=null,"W to authenticated host");
        Route.Parse(incoming,out var recipient,out var verb,out var payload);
        var routed=Route.Forward(1,recipient,true,false,false,false,verb,payload);
        ok(recipient==2&&verb=='W'&&Delivery.Matches(payload,"Alice","Bob")&&routed!=null,"host forwards only to bound seat");
        ok(b[1].Read("host",b[0].Write('R',routed,4),4,out _,out var delivered),"Bob accepts");
        Route.Parse(delivered,out var source,out _,out var envelope);
        ok(source==1&&Delivery.Matches(envelope,"Alice","Bob")&&bMail.First(token)&&!bMail.First(token),"recipient accepts once");
        ok(b[0].Read("Bob",b[1].Write('R',Route.Pack(source,'Z',token),5),5,out _,out var ackWire),"return receipt");
        Route.Parse(ackWire,out var back,out var z,out var receiptId);
        ok(a[1].Read("host",a[0].Write('R',Route.Forward(2,back,true,false,false,false,z,receiptId),5),5,out _,out var returned),"relay receipt");
        Route.Parse(returned,out var author,out _,out var receivedId);
        ok(author==2&&!cMail.Confirm(receivedId)&&aMail.Confirm(receivedId)&&!aMail.Confirm(receivedId)&&row.Delivery=="已送达","one pending seat only");
        aMail.Track(token,row);aMail.Expire(14);ok(row.Delivery=="未确认"&&!aMail.Confirm(token),"timeout never claims success");
        var old=a[0].Write('H',"",6);
        var fresh=new Pair("gen/room","Alice","host",20);
        ok(!fresh.Read("host",old,20,out _,out _),"prior echoed nonce invalid on rejoin");
        var asset=AssetEntry.Read("1|ugc.8|BuffResFactory|12|0|"+png.Length+"|"+Simulation.Digest(png));
        var assetJob=new Parcel("P",png,asset.Key);var sink=new Parcel.Inbox();
        string final=assetJob.Next(1);assetJob.Sent(1);
        ok(asset.MatchesFrame(final)&&!asset.MatchesFrame(final.Replace(":P:",":O:")),"asset type bound to descriptor");
        var lost=sink.Feed(final,1,out _,out var bytes1);
        ok(asset.Accept(bytes1)&&lost!=null&&sink.Feed(assetJob.Next(3),3,out _,out var bytes2)==lost&&bytes2==null&&assetJob.Ack(lost),"lost final asset ack without duplicate installation");
        var data=Expand(png);var job=new Parcel("S",data);var inbox=new Parcel.Inbox();
        var part=job.Next(0);job.Sent(0);
        ok(job.Next(1)==null&&job.Next(2)==part&&!job.Ack("wrong"),"retransmission deadline");
        ok(Route.Forward(1,2,true,true,false,false,'F',part)==null&&Route.Forward(1,2,true,true,true,false,'F',part)!=null,"image opt-in");
        var receipt=inbox.Feed(part,2,out _,out _);
        ok(receipt!=null&&inbox.Feed(part,3,out _,out var dup)==receipt&&dup==null&&job.Ack(receipt),"idempotent receipt");
        var second=job.Next(3);
        ok(new Parcel.Inbox().Feed(second,3,out _,out _)==null,"out of order refused");
        job.Sent(3);job.Ack(inbox.Feed(second,3,out _,out _));
        var end=job.Next(4);job.Sent(4);
        ok(job.Ack(inbox.Feed(end,4,out var type,out var result))&&job.Done&&type=="S"&&result.SequenceEqual(data),"three chunks reconstruct verified PNG");
        ok(inbox.Feed(end,5,out _,out var repeat)!=null&&repeat==null,"last ack retry no duplicate display");
        var wav=Convert.FromHexString("524946462600000057415645666D74201000000001000100401F0000803E00000200100064617461020000000000");
        var wavPart=new Parcel("W",wav).Next(0);
        ok(Parcel.Sound(wavPart)&&inbox.Feed(wavPart,5,out var fileType,out var wave)!=null&&fileType=="W"&&wave.SequenceEqual(wav),"canonical PCM chime transfer");
        var single=new Parcel("A",png).Next(0);
        ok(inbox.Feed(single.Replace(Simulation.Digest(png),new string('0',64)),6,out _,out _)==null,"invalid hash");
        var raw=new byte[1280];raw[1]=128;
        var audio=Speech.Encode(raw);
        ok(Speech.Decode(audio,out var peak)[0]==-1&&peak==1&&!Speech.Valid(audio+"a")&&Route.Forward(1,2,true,true,true,false,'V',audio)==null,"synthetic audio length and consent");
        var red=new Ink();var blue=new Ink();var pts=new[]{new Pt(1,0),new Pt(14,2)};
        Ink.Apply(Ink.Pack('P',2,0xff0000,pts),red);Ink.Apply(Ink.Pack('P',2,255,pts),blue);
        Ink.Apply("U",red);ok(red.Sheet.Items.Count==0&&blue.Sheet.Items.Single().Color==255,"red undo leaves blue");
        Ink.Apply("R",red);ok(red.Sheet.Items.Single().Color==0xff0000&&!Ink.Apply("P/10/1/NaN,2",blue),"redo RGB and invalid geometry");
        var key=Guid.NewGuid().ToString("N");
        ok(Route.Geometry(key+"/1/2/64/96",out _,out var rect)&&rect[3]==96&&!Route.Geometry(key+"/1/2/64/NaN",out _,out _),"white placeholder geometry");
        var h=new History();h.Add("a","A","Hello",false,1);
        var req=new RequestHistory();req.Observe("x","a","b","A",AskKind.Invite,2);
        h.Merge(req,new[]{new History.Line{Id="a",Name="A",Direct=true,Arrival=3}});
        ok(h.Rows.Count==3&&h.Rows[1].Request!=null&&h.Rows[2].Direct&&h.Rows[2].Last&&!h.Rows[0].Last,"one stream and last avatar");
    }
}
