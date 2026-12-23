using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using UnityEngine;
using MOD;
using ProjectX.Modding;
namespace MoonLink {
public sealed partial class Panel {
    void Rates(){
        P.Limit=Tick("传输限流",P.Limit);
        if(!P.Limit)return;
        P.Separate=Tick("额外按类型限流",P.Separate);
        if(P.Separate){
            P.ImageRate=Slider("图像 kb/s",P.ImageRate,1,8192);
            P.SoundRate=Slider("音频 kb/s",P.SoundRate,1,8192);
            P.TableRate=Slider("标签表 kb/s",P.TableRate,1,8192);
        }
    }
#if PAIR
    bool assets,bulk;
    AssetEntry chosenSound;int decodedPixels;readonly HashSet<string> blocked=new HashSet<string>();
    string revision=Guid.NewGuid().ToString("N"),receivedRevision="";
    float leaseUntil,advertiseAt,ownerAt;
    void CancelAssets(Seat peer){
        int left=peer.queue.Count;
        while(left-->0){var job=peer.queue.Dequeue();if(!IsAsset(job.Type))peer.queue.Enqueue(job);}
    }
    void RotateCatalog(){foreach(var peer in links.Values)CancelAssets(peer);revision=Guid.NewGuid().ToString("N");advertiseAt=0;}
    void CatalogLease(string value){
        if(receivedRevision!=value){CountEvent(LinkEvent.CatalogReset);ForgetCatalog();receivedRevision=value;}
        leaseUntil=Now+9;
    }
    void ForgetCatalog(){
        if(receivedRevision!="")CountEvent(LinkEvent.Revoked);
        if(chosenSound!=null){chosenSound=null;toolbox?.SharedTone(null);}
        ResetFallback();blocked.Clear();decodedPixels=0;offers.Clear();wanted.Clear();receivedRevision="";leaseUntil=0;
        foreach(var x in links.Values)x.inbox.ForgetAssets();
        foreach(var t in picturesCache.Values)if(t)Destroy(t);
        picturesCache.Clear();
    }
    readonly Dictionary<string,string> versions=new Dictionary<string,string>();
    bool VisibleMod(string id)=>!P.Hidden.Contains("code."+id)&&!P.HardHidden.Contains("code."+id);
    void VersionHints(){
        if(Network.IsServer){
            Text("可选版本提示 · 逐项发送，仅含标识和版本，不传程序。");
            foreach(var m in RuntimeModLoader.LoadedMods.Where(x=>!x.ClientOnly&&VisibleMod(x.Id)).Take(32)){
                string value=m.Id+"|"+m.Version;
                if(!Route.VersionHint(value))continue;
                if(G.Button("提示需要 "+value))foreach(var s in links.Values.Where(x=>(x.flags&64)!=0).ToArray())Send(s,'E',value);
            }
        }else foreach(var pair in versions){
            var local=RuntimeModLoader.LoadedMods.FirstOrDefault(m=>m.Id==pair.Key);
            Text("房主提示 "+pair.Key+" "+pair.Value+" · "+(string.IsNullOrEmpty(local.Id)?"未加载":local.Version.ToString()==pair.Value?"已匹配":"本机 "+local.Version));
            Text("仅从核实的作者渠道手动安装。退出游戏再操作，重启后重新匹配。");
        }
    }
    string assetNote="";
    float demandAt;
    readonly Dictionary<string,AssetEntry> published=new Dictionary<string,AssetEntry>(),offers=new Dictionary<string,AssetEntry>();
    readonly Dictionary<string,float> wanted=new Dictionary<string,float>();
    readonly Dictionary<string,Texture2D> picturesCache=new Dictionary<string,Texture2D>();
    readonly Dictionary<string,Budget> budgets=new Dictionary<string,Budget>();
    bool IsAsset(string type)=>type=="P"||type=="O"||type=="T";
    bool TakeBudget(bool up,string type,int n){
        int rate=up?(tempUp>0?tempUp:P.Up):(tempDown>0?tempDown:P.Down);
        if(P.Separate){
            int category=type=="O"||type=="W"?1:type=="T"?2:0;
            string id=(up?"u":"d")+category;
            if(!budgets.TryGetValue(id,out var pool))budgets[id]=pool=new Budget();
            if(P.Limit&&!pool.Take(n,category==0?P.ImageRate:category==1?P.SoundRate:P.TableRate,Now))return false;
        }
        return (up?upload:download).Take(n,P.Limit||tempUp>0?rate:8192,Now);
    }
    void ClearAssets(){
        ForgetCatalog();RotateCatalog();assets=bulk=false;versions.Clear();published.Clear();budgets.Clear();
        assetNote="";demandAt=0;
    }
    void AssetSettings(){
        if(realRoom==null){Text("先在联机页加入私人频道，再选择本次共享范围。");return;}
        bool enabled=Tick(Network.IsServer?"本次向频道发布自备静态资源目录":"本次允许接收房主静态资源目录",assets);
        if(!enabled){if(assets)ClearAssets();return;}
        assets=true;VersionHints();Text(assetNote);if(!Network.IsServer)Text("已获取目录 "+offers.Count+" · 已校验 "+offers.Values.Count(x=>x.Bytes!=null)+" · 当前原生补图 "+replacements.Count+" · 补名 "+labels.Count);if(tempPolicy.HasValue)Text("临时策略 "+tempPolicy+"，上下行 "+tempUp+"/"+tempDown);
        if(Network.IsServer){
            FactorySettings();
            Text("先在下方选择类型，再授权工坊来源并发布。可选 Share 目录支持 ugc.编号~ItemResFactory~物品ID.png。最多 32 项、共 4 MiB，超出时请缩小选择。");
            if(G.Button("核对工厂和自备目录并发布")){
                try{
                    RotateCatalog();var path=Path.Combine(folder,"Share");
                    Directory.CreateDirectory(path);
                    var owners=new HashSet<string>(catalog.Mods().Where(x=>x.enabled).Select(x=>x.id));
                    var index=AssetEntry.Scan(path,P,owners,new HashSet<string>(catalog.Factories())).ToArray();
                    published.Clear();
                    foreach(var item in index)published[item.Key]=item;
                    IndexFactories();
                    assetNote="目录已发布 "+published.Count+" 项";
                    foreach(var x in links.Values)x.index=0;
                }catch(Exception){published.Clear();assetNote="目录读取失败";}
            }
        }else if((tempPolicy??P.Strategy)==Policy.Bulk&&!bulk&&G.Button("确认一次性接收全部允许项（最多 4 MiB）"))bulk=true;
        foreach(var entry in (Network.IsServer?published:offers).Values.ToArray()){
            if(!entry.Allowed(P,true))continue;
            Text(entry.Owner+" · "+StaticMedia.Family(entry.Factory)+" · "+entry.Name+" · "+entry.Length+" B");
            if(entry.Bytes==null){
                if(G.Button(P.Hidden.Contains(entry.Owner)?"仅本次手动请求此排除项":"请求此资源"))RequestAsset(entry,true);
            }else if(entry.Kind==Media.Table)Text(System.Text.Encoding.UTF8.GetString(entry.Bytes));
            else if(entry.Kind==Media.Sound){if(G.Button("试听 · 仅本机"))toolbox?.Audition(entry.Bytes);if(G.Button(chosenSound==entry?"取消共享提示音":"本次用于标点提示音")){
                currentToneSeat=null;chosenSound=chosenSound==entry?null:entry;toolbox?.SharedTone(chosenSound?.Bytes);
            }}
            else if(picturesCache.TryGetValue(entry.Key,out var t))G.Label(t,G.Width(88),G.Height(88f*t.height/t.width));
        }
    }
    void AssetMessage(Seat sender,char op,string body){
        if(!assets||(sender.flags&64)==0)return;
        if(op=='E'&&!Network.IsServer&&sender.cid==0&&versions.Count<32){
            var bits=body.Split('|');if(VisibleMod(bits[0]))versions[bits[0]]=bits[1];return;
        }
        if(op=='O'&&!Network.IsServer&&sender.cid==0&&Now<leaseUntil){
            var e=AssetEntry.Read(body);
            if(e!=null&&!offers.ContainsKey(e.Key)&&offers.Count<32&&offers.Values.Sum(a=>a.Length)+e.Length<=4194304&&e.Allowed(P,true)&&catalog.Factories().Contains(e.Factory))offers[e.Key]=e;
        }
        if(op=='Q'&&Network.IsServer&&published.TryGetValue(body,out var item)&&item.Allowed(P)&&sender.queue.Count<4&&!sender.queue.Any(q=>q.Key==body))
            sender.queue.Enqueue(new Parcel(item.Wire,item.Bytes,body));
    }
    bool AcceptAsset(Seat sender,string token,string type,string frame)=>assets&&Now<leaseUntil&&!Network.IsServer&&sender.cid==0&&offers.TryGetValue(token,out var e)&&(wanted.ContainsKey(token)||e.Bytes!=null)&&e.MatchesFrame(frame)&&e.Allowed(P,true)&&e.Wire==type;
    bool StoreAsset(string id,byte[] data){
        if(!offers.TryGetValue(id,out var e)||!e.Accept(data)||!e.Allowed(P,true))return false;
        if(e.Bytes!=null)return true;
        if(e.Kind==Media.Picture){
            int count=(data[18]*256+data[19])*(data[22]*256+data[23]);
            if(decodedPixels+count>8388608){blocked.Add(id);wanted.Remove(id);assetNote="已达图像像素预算，缩小接收范围后重新开启目录";return false;}
            picturesCache[id]=Decode(data);decodedPixels+=count;
        }
        CountEvent(LinkEvent.AssetOK);e.Bytes=data;wanted.Remove(id);assetNote="已校验 "+e.Name;return true;
    }
    void RequestAsset(AssetEntry e,bool manual=false){
        if(!assets||blocked.Contains(e.Key)||e.Bytes!=null||!e.Allowed(P,manual)||wanted.TryGetValue(e.Key,out var last)&&Now-last<15||!links.TryGetValue(0,out var host)||!Ready(host))return;
        if(Send(host,'Q',e.Key))wanted[e.Key]=Now;
    }
    Texture2D FallbackEmoji(string key){
        if(!assets)return null;
        var db=Singleton<ResManager>.Instance.Data;
        var row=db.NetworkEmojiResFactory.Find(key);
        if(row==null||string.IsNullOrEmpty(row.SourceId)||!db.NetworkEmojiResFactory.UGC.Contains(row))return null;
        var hits=offers.Values.Where(x=>x.Factory=="NetworkEmojiResFactory"&&x.Name==key&&x.Owner=="ugc."+row.SourceId&&x.Kind==Media.Picture&&x.Allowed(P)).Take(2).ToArray();
        if(hits.Length!=1)return null;
        var e=hits[0];
        if(picturesCache.TryGetValue(e.Key,out var t))return t;
        RequestAsset(e);return null;
    }
    void AssetTick(){
        if(!assets)return;
        if(!Network.IsServer&&offers.Values.Any(x=>x.Bytes!=null&&!x.Allowed(P,true))){ForgetCatalog();assetNote="范围已缩小，等待重新接收允许目录";}
        if(chosenSound!=null&&!chosenSound.Allowed(P,true)){chosenSound=null;toolbox?.SharedTone(null);}
        if(Network.IsServer){
            if(published.Count!=0&&Now>=ownerAt){
                ownerAt=Now+2;
                var enabled=new HashSet<string>(catalog.Mods().Where(m=>m.enabled).Select(m=>m.id));
                var stale=published.Where(x=>!enabled.Contains(x.Value.Owner)).Select(x=>x.Key).ToArray();
                if(stale.Length!=0){foreach(var item in stale)published.Remove(item);RotateCatalog();}
            }
            if(published.Values.Any(x=>!x.Allowed(P))){
                foreach(var k in published.Where(x=>!x.Value.Allowed(P)).Select(x=>x.Key).ToArray())published.Remove(k);
                RotateCatalog();
            }
            if(Now>=advertiseAt){advertiseAt=Now+2;foreach(var peer in links.Values.Where(x=>Ready(x)&&(x.flags&64)!=0))Send(peer,'H',revision);}
        }else if(receivedRevision!=""&&Now>=leaseUntil){ForgetCatalog();assetNote="目录租期结束，已撤回补图和名称";}
        FillMissing();if(Now<demandAt)return;
        demandAt=Now+.6f;
        if(Network.IsServer){
            if(published.Count==0)return;
            foreach(var t in links.Values.Where(s=>Ready(s)&&(s.flags&64)!=0)){
                var item=published.Values.ElementAt(t.index++%published.Count);
                if(item.Allowed(P))Send(t,'O',item.Descriptor);
            }
            return;
        }
        if((tempPolicy??P.Strategy)==Policy.Bulk&&bulk){
            foreach(var e in offers.Values.Where(x=>x.Bytes==null&&!blocked.Contains(x.Key)&&x.Allowed(P)).OrderBy(x=>wanted.TryGetValue(x.Key,out float last)?last:-1).Take(2))RequestAsset(e);
        }else if((tempPolicy??P.Strategy)==Policy.Automatic&&CoreHelper.ControlledRoleKey==CoreHelper.PlayerId){
            var role=CoreHelper.ControlledRoleData;if(role==null)return;
            var ids=new HashSet<string>();
            if(!string.IsNullOrEmpty(role.Custom_HeadIcon))ids.Add("CharacterCreationDataResFactory/"+ScopeGate.Stamp(role.Custom_HeadIcon));
            if(role.Career!=null)ids.Add("CareerResFactory/"+role.Career.Id);
            if(role.RoleMythicalItemDatas!=null)foreach(var g in role.RoleMythicalItemDatas.Take(12))if(g!=null)ids.Add("MythicalItemResFactory/"+g.MythicalId);
            if(role.BattleSkills!=null)foreach(var skill in role.BattleSkills.Take(24))if(skill!=null&&skill.Id>0)ids.Add("CharacterBattleSkillFactory/"+skill.Id);
            if(role.BagItems!=null)foreach(var i in role.BagItems.Take(64))if(i?.Config!=null)ids.Add("ItemResFactory/"+i.Config.ItemId);
            if(role.BuffList!=null)foreach(var i in role.BuffList.Take(32))if(i!=null)ids.Add("BuffResFactory/"+i.Id);
            if(role.Traits!=null)foreach(var i in role.Traits.Take(32))if(i!=null)ids.Add("TraitResFactory/"+i.Id);
            ids=new HashSet<string>(Origin.Walk(ids,Dependencies));
            foreach(var e in offers.Values.Where(x=>x.Bytes==null&&!blocked.Contains(x.Key)&&x.Allowed(P)&&ids.Contains(StaticMedia.Root(x))).OrderBy(x=>wanted.TryGetValue(x.Key,out float last)?last:-1).Take(2))RequestAsset(e);
        }
    }
#else
    void AssetSettings()=>Text("多人版提供自备静态资源目录。");
    Texture2D FallbackEmoji(string key)=>null;
#endif
}
}
