using System;
using System.Linq;
using System.Collections.Generic;
using ProjectX.Modding;
using UnityEngine;
using MOD;
namespace MoonLink {
public sealed partial class Panel {
    string lastPeer="",linkNote="";
    bool media=false;
#if PAIR
    bool soundShare,hostActions,assist;
    bool PocketPeer(string id)=>links.Values.Any(s=>s.id==id&&(s.flags&8)!=0&&Ready(s));
#else
    bool PocketPeer(string id)=>false;
#endif
    readonly Dictionary<string,string> peerTasks=new Dictionary<string,string>();
    string PeerTask(string id)=>peerTasks.TryGetValue(id,out string s)&&s!=""?" · "+s:"";
    void ShareTask(string id){
        if(!P.Tasks||!(id.StartsWith("T",StringComparison.Ordinal)||id.StartsWith("K",StringComparison.Ordinal)))return;
        var mark=party.Mark(id);
        All('T',id+":"+(mark=="我去处理"?"1":mark=="需要协助"?"2":"0"));
    }
    void IToolWorld.SharePoint(PinKind kind,Vector3 pos){
        if(P.Pings)All('P',FormattableString.Invariant($"{(int)kind},{pos.x:R},{pos.y:R},{pos.z:R}"));
    }
#if PAIR
    const string Channel="room130";
    internal IModNetworkChannel Network;
    sealed class Seat {
        internal string ticket="";internal ulong cid;internal readonly Delivery mail=new Delivery();
        internal BoardJournal book=new BoardJournal(); internal int cursor;internal float retry,askImage;internal WinSpeaker speaker;internal int index;
        internal string id;
        internal Pair pair;
        internal float seen,next,challengeAt,burstAt;
        internal int flags;
        internal bool images=>(flags&1)!=0;
        internal bool sounds=>(flags&4)!=0;
        internal byte[] sound;
        internal bool offered;internal readonly Playout jitter=new Playout();internal bool global;internal bool hears; internal AudioClip clip; internal AudioSource audio; internal float spoke=-10,peak;
        internal readonly Pins pins=new Pins();
        internal Parcel.Inbox inbox=new Parcel.Inbox();
        internal readonly Queue<Parcel> queue=new Queue<Parcel>();
    }
    readonly Dictionary<ulong,Seat> links=new Dictionary<ulong,Seat>();
    object realRoom;
    string roomKey,offer,sessionKey;
    int tempUp,tempDown;
    Policy? tempPolicy;
    string Proposal()=>P.Up+"/"+P.Down+"/"+(int)P.Strategy;
    float nextFile;int turn;
    float heartbeat,nextDirect,joinDeadline;bool joined;
    Budget upload=new Budget(),download=new Budget();
    float Now=>Time.unscaledTime;
    bool ContextOK(out object room,out string key){
        room=null;key=null;
        if(Network==null||Network.ModId!="org.paper.moonlink.pair"||!Network.IsConnected||!GameStage||!P.MC||
           manager.GameStageSystem.WorldGeneration<=0||
           !manager.ClientDynamicDatas.RoomData.IsPrivate)return false;
        var self=manager.NetworkPlayerId;
        var host=manager.ClientDynamicDatas.RoomData.HostPlayerId;
        if(!((IToolWorld)this).Context(out room,out string avatar,out key)){room=manager;key="";}
        else if(avatar!=self)return false;
        return (Network.IsServer==(host==self))&&manager.GetPlayerIdByClientId(0)==host&&manager.GetPlayerIdByClientId(Network.LocalClientId)==self;
    }
    string Session()=>manager.ClientDynamicDatas.RoomData.CreateAt+"/"+ScopeGate.Stamp(manager.ClientDynamicDatas.RoomData.HostPlayerId)+"/"+manager.GameStageSystem.WorldGeneration;
    string AreaOf(string id)=>CoreHelper.Units!=null&&CoreHelper.Units.TryGetValue(id,out var rec)?rec?.Loaction?.RoomKey:null;
    bool LocalTo(Seat x)=>x!=null&&!string.IsNullOrEmpty(roomKey)&&AreaOf(x.id)==roomKey&&AreaOf(manager.NetworkPlayerId)==roomKey;
    bool Live(){
        if(!ContextOK(out var r,out var k)||Session()!=sessionKey)return false;
        if(!ReferenceEquals(realRoom,r)||roomKey!=k){
            CountEvent(LinkEvent.AreaChange);realRoom=r;roomKey=k;
            StopVoice();ResetBoardState();ForgetPictures();UnmountInk();DetachNative();peerTasks.Clear();
            foreach(var t in links.Values){t.pins.Leave();t.queue.Clear();t.inbox=new Parcel.Inbox();}
        }
        return true;
    }
    string Player(ulong cid){
        if(cid==Network.LocalClientId||!Live())return null;
        var id=manager.GetPlayerIdByClientId(cid);
        if(string.IsNullOrEmpty(id)||!manager.ClientDynamicDatas.RoomPlayerData.PlayerDatas.Any(x=>x!=null&&x.PlayerId==id&&x.ClientId==cid&&x.ConnectionState==ENetworkRoomPlayerConnectionState.Connected)||
           !manager.PlayerIds.Contains(id))return null;
        return id;
    }
    bool Ready(Seat s)=>s!=null&&s.id==Player(s.cid)&&(s.pair!=null?s.pair.Ready(Now):Now-s.seen<6&&links.TryGetValue(0,out var server)&&Ready(server));
    void EndLink(){
        if(realRoom!=null)CountEvent(LinkEvent.ChannelEnd);
        if(realRoom!=null)try{Network.UnregisterHandler(Channel);}catch(Exception){}
        joined=false;joinDeadline=0;ReleaseRule();StopVoice();ResetBoardState();ClearAssets();realRoom=null;links.Clear();heartbeat=nextDirect=0;media=soundShare=hostActions=assist=false;pendingAction=null;currentToneSeat=null;toolbox?.SharedTone(null);lastPeer=linkNote="";offer=null;tempUp=tempDown=0;tempPolicy=null;nextFile=0;
        upload=new Budget();download=new Budget();peerTasks.Clear();ClearFlow();ForgetRemote();UnmountInk();DetachNative();
    }
    void LinkSettings(){
        try{
            Text("私人联机房间 · 开启 MC 后各自同意加入。房主可见转发内容，成员可定向私聊，分享已开启的标点、协作及原生板彩色批注。私聊与全局语音可跨区域，标点和画板限同区。");
            if(realRoom==null){
                if(ContextOK(out var r,out var key)&&G.Button(Network.IsServer?"授权当前及随后自愿加入的玩家":"同意加入房主的频道")){
                    realRoom=r;roomKey=key;sessionKey=Session();Network.RegisterHandler(Channel,Incoming);joinDeadline=Now+35;heartbeat=0;InstallRule();
                }
                return;
            }
            RuleSettings();
            assist=P.BoardEnabled&&Tick("本次同意房主用已收批注加速同区补齐 · 仅在线作者，不含图片字节",assist);
            if(Network.IsServer)hostActions=Tick("本次允许同区原生邀请和口袋交易 · 仍须对方确认",hostActions);
            else Text(HostAllows()?"房主允许同区原生邀请和口袋交易":"等待房主开放同区交互");
            Text("频道 0.13 · "+(Network.IsServer?"房主":"成员")+" · "+links.Values.Count(Ready)+" 人已握手 · "+links.Values.Count(x=>!Ready(x))+" 人等待 · 待传 "+links.Values.Sum(x=>x.queue.Count));
            Text(linkNote+" 已确认 "+string.Join("、",links.Values.Where(Ready).Select(x=>Who(x.id))));
            if(G.Button("退出并清空")){foreach(var x in links.Values.ToArray())Wire(x,'X',"");EndLink();return;}
            media=Tick("本次收发图片 · 粘贴/表情/画板导入将分享给已开启的成员",media);
            soundShare=Tick("本次收发 ≤1 秒提示音 · 收到后手动选择",soundShare);
            if(soundShare&&P.PingSound==3&&G.Button("分享本机自定义提示音")){
                try{QueueArt("W",Chime.Read(System.IO.Path.Combine(folder,"marker.wav")));}catch(Exception){linkNote="WAV 无效";}
            }
            foreach(var s in links.Values){
                if(!soundShare)s.sound=null;
                if(s.sound!=null&&G.Button("本次标点使用 "+Who(s.id)+" 的提示音")){chosenSound=null;currentToneSeat=s;toolbox?.SharedTone(s.sound);}
            }
            if(!soundShare&&chosenSound==null)toolbox?.SharedTone(null);
            if(media&&avatar&&G.Button("发送当前头像"))try{QueueArt("A",Picture.ReadFile(System.IO.Path.Combine(folder,Picture.Slot(0))));}catch(Exception){linkNote="头像读取失败";}
            if(G.Button("分享聊天别名（保留原名提示）"))All('A',P.Alias);
            if(Network.IsServer&&G.Button("向成员提议当前限速和策略"))All('L',Proposal());
            if(tempPolicy.HasValue&&G.Button("取消临时限速和策略 · 恢复本机")){tempUp=tempDown=0;tempPolicy=null;bulk=false;}
            if(offer!=null&&Route.Limits(offer,out int u,out int d)){
                Text("房主建议上下行 kb/s "+u+"/"+d+" · "+new[]{"按需","一次性","自动"}[Route.Strategy(offer)]);
                if(G.Button("使用本机")){tempUp=tempDown=0;tempPolicy=null;offer=null;}
                if(G.Button("使用主机 · 仅本次")){tempUp=u;tempDown=d;tempPolicy=(Policy)Route.Strategy(offer);bulk=false;offer=null;}
                if(G.Button("保存主机限速和策略为本机配置")){P.Up=u;P.Down=d;P.Strategy=(Policy)Route.Strategy(offer);bulk=false;tempUp=tempDown=0;tempPolicy=null;offer=null;store.Save();}
            }
        }catch(Exception){EndLink();}
    }
    bool Wire(Seat s,char op,string body){
        if(s.pair==null||Player(s.cid)!=s.id)return false;
        byte[] data=s.pair.Write(op,body,Now);
        bool reliable=!Pair.SpeechPacket(op,body);
        bool sent=data!=null&&(Network.IsServer?Network.SendToClient(s.cid,Channel,data,reliable):Network.SendToServer(Channel,data,reliable));
        CountEvent(sent?LinkEvent.WireSent:LinkEvent.WireFailed);return sent;
    }
    bool Send(Seat to,char op,string body){
        if(!Ready(to)||"NJYD".Contains(op)&&(to.flags&16)==0)return false;
        string prefix="";
        if(ScopeGate.Regional(op,body)){
            if(!LocalTo(to))return false;
            prefix="@"+ScopeGate.Stamp(roomKey);
        }
        return Network.IsServer?Wire(to,'R',prefix+Route.Pack(0,op,body)):Wire(links[0],'R',Relay.Frame(to.ticket,prefix+Route.Pack(to.cid,op,body)));
    }
    void All(char op,string body){
        foreach(var s in links.Values.ToArray())Send(s,op,body);
    }
    void LeaveSeat(Seat seat){
        CountEvent(LinkEvent.Left);
        if(Network.IsServer){
            timer.Reset();
            foreach(var peer in links.Values.Where(x=>x!=seat&&Ready(x)).ToArray())
                Wire(peer,'R',Relay.Frame(seat.ticket,Route.Pack(seat.cid,'X',"")));
        }
        seat.mail.Expire(double.PositiveInfinity);ResetAuthor(seat);DropAudio(seat);
        links.Remove(seat.cid);aliases.Remove(seat.id);peerTasks.Clear();
        if(lastPeer==seat.id)lastPeer="";
        var portrait="portrait:"+seat.id;
        if(art.TryGetValue(portrait,out var texture)){art.Remove(portrait);if(texture)Destroy(texture);}
        if(currentToneSeat==seat){currentToneSeat=null;toolbox?.SharedTone(null);}
    }
    Seat currentToneSeat;
    void TickLink(){
        if(realRoom==null)return;
        if(!Live()){EndLink();return;}
        if(!Network.IsServer&&!joined&&Now>=joinDeadline){EndLink();return;}
        if(!P.Tasks)peerTasks.Clear();
        foreach(var s in links.Values.ToArray()){
            s.mail.Expire(Now);
            if(Player(s.cid)!=s.id||!(s.pair?.Alive(Now)??(Now-s.seen<6))){
                if(s.cid==0&&s.pair!=null){
                    if(!joined&&Now<joinDeadline&&Player(0)==s.id){
                        links.Remove(0);heartbeat=0;continue;
                    }
                    EndLink();return;
                }
                LeaveSeat(s);continue;
            }
            if(P.Pings&&LocalTo(s))s.pins.Tick(realRoom,s.id,Now);else s.pins.Leave();
        }
        CheckRule();
        if(Now<heartbeat)return;
        heartbeat=Now+2;
        foreach(var p in manager.ClientDynamicDatas.RoomPlayerData.PlayerDatas){
            if(p==null||!Network.IsServer&&p.ClientId!=0||links.ContainsKey(p.ClientId)||links.Count>=3||Player(p.ClientId)!=p.PlayerId||string.IsNullOrEmpty(p.PlayerId))continue;
            links[p.ClientId]=new Seat{cid=p.ClientId,id=p.PlayerId,ticket=Network.IsServer?Relay.Issue(p.PlayerId):"",pair=new Pair(sessionKey,manager.NetworkPlayerId,p.PlayerId,Now)};
        }
        foreach(var s in links.Values.ToArray()){
            if(s.pair==null)continue;
            Wire(s,'H',"");
            if(!Ready(s))continue;
            Send(s,'C',Capabilities.ToString());
            RuleBeat(s);
            if(Network.IsServer&&!s.offered)s.offered=Send(s,'L',Proposal());
            if(Network.IsServer)foreach(var t in links.Values.Where(x=>x!=s&&Ready(x)).ToArray())Wire(s,'R',Relay.Frame(t.ticket,Route.Pack(t.cid,'C',t.flags.ToString())));
        }
    }
    bool QueueArt(string type,byte[] png,string id=null){
        if(type=="W"?!soundShare:!media||!Picture.Valid(png))return false;
        var recipients=links.Values.Where(x=>Ready(x)&&(type=="W"?x.sounds:x.images)&&x.queue.Count<4).ToArray();
        foreach(var s in recipients)s.queue.Enqueue(new Parcel(type,png,id));
        linkNote="已排队 "+recipients.Length+" 人 · 需双方授权";
        return recipients.Length>0;
    }
    void Pump(){
        if(realRoom==null)return;
        try{
            if(!Live()){EndLink();return;}
            try{AudioTick();}catch(Exception){StopVoice();audioNote="设备或按键不可用，语音已关闭";}
            BoardTick();try{AssetTick();}catch(Exception){assetNote="资源工厂暂不可用，已暂停本次读取";}
            if(Now<nextFile)return;
            var seats=links.Values.ToArray();
            for(int j=0;j<seats.Length;j++){
                int slot=(turn+j)%seats.Length;var s=seats[slot];
                if(s.queue.Count==0)continue;
                if(!Ready(s)){s.queue.Clear();continue;}
                var job=s.queue.Peek();
                if(job.Type=="B"&&(!P.BoardImages||!P.BoardEnabled||!Checkpoint.Pixels(s.flags)||!LocalTo(s)||!mine.Images.ContainsKey(job.Key))){s.queue.Dequeue();continue;}
                if(IsAsset(job.Type)?!assets||(s.flags&64)==0||!published.TryGetValue(job.Key,out var meta)||!meta.Allowed(P):job.Type=="W"?!soundShare||!s.sounds:!media||!s.images){s.queue.Dequeue();continue;}
                if(job.Failed(Now)){s.queue.Dequeue();CountEvent(LinkEvent.ParcelTimeout);linkNote="资源回执超时";continue;}
                string part=job.Next(Now);
                if(part==null||!TakeBudget(true,job.Type,part.Length+450))continue;
                turn=slot+1;job.Sent(Now);Send(s,'F',part);nextFile=Now+(mic!=null?.08f:.035f);break;
            }
        }catch(Exception){EndLink();}
    }
    void Incoming(ulong sender,byte[] data){
        try{
            if(data==null||data.Length>6000||!links.TryGetValue(sender,out var from)||from.pair==null||Player(sender)!=from.id||
               !from.pair.Read(from.id,data,Now,out char packet,out var payload)){CountEvent(LinkEvent.Rejected);return;}
            CountEvent(LinkEvent.Received);
            if(packet=='X'){if(!Network.IsServer)EndLink();else LeaveSeat(from);return;}
            if(packet=='H'){
                if(!Network.IsServer&&sender==0&&from.pair.Ready(Now))joined=true;
                // Both peers must echo the other's fresh nonce before any content.
                if(!from.pair.Ready(Now)&&Now>=from.challengeAt){from.challengeAt=Now+1;Wire(from,'H',"");}
                return;
            }
            if(packet!='R'||!Relay.Strip(ref payload,out var ticket)||!Route.Parse(payload,out var addr,out char op,out var body,out var stamp))return;
            if(addr==0&&ticket!="")return;
            if(Network.IsServer){
                if(op=='X'||op=='S'||op=='H'||op=='U'&&addr!=0||op=='C'&&(int.Parse(body)&128)!=0)return;
                if(op=='E'||op=='O'||op=='Q'&&addr!=0||op=='F'&&IsAsset(body.Substring(33,1))||op=='L'||op=='C'&&addr!=0||op=='F'&&!(Parcel.Sound(body)?from.sounds:from.images))return;
                if(addr!=0){
                    if(!links.TryGetValue(addr,out var dest)||!Relay.Accept(addr,dest.ticket,ticket)){CountEvent(LinkEvent.StaleSeat);return;}
                    if((op=='D'||op=='F'&&body[33]=='B')&&(!Checkpoint.Pixels(from.flags)||!Checkpoint.Pixels(dest.flags)))return;
                    if(op=='W'&&!Delivery.Matches(body,from.id,dest.id))return;
                    if("NJYD".Contains(op)&&((from.flags&dest.flags&16)==0))return;
                    if(!ScopeGate.Allow(op,body,stamp,AreaOf(from.id),AreaOf(dest.id)))return;
                    var forwarded=Route.Forward(sender,addr,Ready(dest),Parcel.Sound(body)?from.sounds:from.images,Parcel.Sound(body)?dest.sounds:dest.images,op=='G'?(dest.flags&32)!=0:dest.hears,op,body);
                    if(forwarded==null||!Wire(dest,'R',Relay.Frame(from.ticket,(stamp==""?"":"@"+stamp)+forwarded)))return;
                    CountEvent(LinkEvent.RelaySent);
                    if(op=='N'&&assist&&P.BoardEnabled&&Now>=dest.burstAt){
                        var tail=Checkpoint.Tail(from.book,body,from.flags,dest.flags,LocalTo(from)&&LocalTo(dest));
                        if(tail.Length!=0)dest.burstAt=Now+.3f;
                        foreach(var frame in tail)if(!Wire(dest,'R',Relay.Frame(from.ticket,"@"+stamp+Route.Pack(sender,'S',frame))))break;
                    }
                    return;
                }
            }else if(addr!=0){
                string id=Player(addr);
                if(sender!=0||id==null||op=='L'||!Relay.Bound(ticket,id))return;
                if(links.TryGetValue(addr,out from)&&!Relay.Accept(addr,from.ticket,ticket)){
                    if(op!='C'){CountEvent(LinkEvent.StaleSeat);return;}
                    LeaveSeat(from);from=null;
                }
                if(from==null){
                    if(op!='C'||links.Count>=3)return;
                    links[addr]=from=new Seat{cid=addr,id=id,ticket=ticket};
                }
                if(from.id!=id)return;
                if(op=='X'){LeaveSeat(from);return;}
                if(op=='C')from.seen=Now;
            }
            if(!Ready(from)||!ScopeGate.Allow(op,body,stamp,AreaOf(from.id),roomKey))return;
            if(op=='S'){
                if(!Network.IsServer&&sender==0&&addr!=0&&assist&&Checkpoint.Active(from.flags)&&Checkpoint.Next(from.book,body))UpdateBook(from,'N',body);
                return;
            }
            if(op=='H'){if(!Network.IsServer&&sender==0&&addr==0&&assets)CatalogLease(body);return;}
            if(op=='U'){RuleMessage(from,body);return;}
            if(op=='C'){if((from.flags&16)!=0&&(int.Parse(body)&16)==0)ResetAuthor(from);if((from.flags&64)!=0&&(int.Parse(body)&64)==0)CancelAssets(from);from.flags=int.Parse(body);from.hears=(from.flags&2)!=0;return;}
            if(op=='E'||op=='O'||op=='Q'){AssetMessage(from,op,body);return;}
            if(op=='F'){
                var token=body.Substring(0,32);var kindCode=body.Substring(33,1);
                if(kindCode=="B"&&(!Checkpoint.Pixels(Capabilities)||!Checkpoint.Pixels(from.flags)||!from.book.Images.ContainsKey(token)))return;
                if((IsAsset(kindCode)?!AcceptAsset(from,token,kindCode,body):Parcel.Sound(body)?!soundShare||!from.sounds:!media||!from.images)||!TakeBudget(false,kindCode,data.Length))return;
                var ack=from.inbox.Feed(body,Now,out var type,out var png);
                if(png!=null){
                    if(type=="W")from.sound=png;
                    else if(type=="B"){var id=body.Split(':')[0];if(from.book.Images.ContainsKey(id)){from.book.Pixels[id]=png;ReceiveBoard(from.id,id,png);}}
                    else if(IsAsset(type)){if(!StoreAsset(token,png))return;}
                    else ShowArt(from.id,false,type,png);
                }
                if(ack!=null&&(!IsAsset(kindCode)||!ack.EndsWith(":"+((offers[token].Length-1)/Parcel.Size),StringComparison.Ordinal)||offers[token].Bytes!=null))Send(from,'K',ack);
                return;
            }
            if(op=='K'){
                if(from.queue.Count>0&&from.queue.Peek().Ack(body)&&from.queue.Peek().Done){from.queue.Dequeue();linkNote="对方已校验图片数据";}
                return;
            }
            if(op=='V'||op=='G'){Playback(from,body,op=='G');return;}
            if("NJYD".Contains(op)){UpdateBook(from,op,body);return;}
            if(op=='Z'){from.mail.Confirm(body);return;}
            if(op=='W'){
                if(Now<from.next||!Delivery.Matches(body,from.id,manager.NetworkPlayerId))return;
                from.next=Now+.2f;
                string token=body.Substring(50,32);
                if(from.mail.First(token)){lastPeer=from.id;Direct(from.id,body.Substring(83),false);}
                Send(from,'Z',token);return;
            }
            if(op=='A')aliases[from.id]=body;
            if(op=='L'&&sender==0&&addr==0){offer=body;Push(new History.Line{Notice=true,Text="房主提供限速和资源策略，是否采用？联机设置可选择，本机默认不变"});}
            if(op=='T'&&P.Tasks){
                var f=body.Split(':');
                if(publicTasks.ContainsKey(f[0]))peerTasks[f[0]]=f[1]=="0"?"":Who(from.id)+(f[1]=="1"?" 我去处理":" 需要协助");
            }
            if(op=='P'&&P.Pings&&Pair.Point(body,out var kind,out var x,out var y,out var z)&&from.pins.TryAdd(realRoom,from.id,Now,P.PingSeconds,kind,x,y,z)&&Application.isFocused)toolbox?.PingSound();
        }catch(Exception){CountEvent(LinkEvent.Rejected);linkNote="已拒绝异常消息";}
    }
    History.Line Direct(string id,string body,bool outgoing){
        var line=new History.Line{Id=id,Name=Who(id),Direct=true,Outgoing=outgoing,Text=body};Push(line);
        if(Application.isFocused)PreviewTone();return line;
    }
    string SendWhisper(string to,string body){
        var dest=links.Values.FirstOrDefault(x=>x.id==to);
        var token=Guid.NewGuid().ToString("N");
        if(Now<nextDirect||!Send(dest,'W',Delivery.Pack(manager.NetworkPlayerId,to,token,body)))return "私聊未发送 · 检查联机授权、间隔与长度（160 字）";
        nextDirect=Now+.5f;dest.mail.Track(token,Direct(to,body,true));return "送达状态见私聊行末";
    }
    void PairOverlay(float w,float h){
        if(P.Pings&&ToolScope()&&!Editing())foreach(var x in links.Values)toolbox?.Remote(x.pins);
    }
#else
    void TickLink(){}
    void EndLink(){ClearFlow();}
    void Pump(){}
    void All(char op,string body){}
    bool QueueArt(string type,byte[] png,string id=null)=>false;
    void LinkSettings()=>Text("本地构建 · 不提供插件消息通道");
    void PairOverlay(float w,float h){}
    string SendWhisper(string to,string body)=>"未发送 · 本地构建无定向通道";
#endif
}
}
