#if PAIR
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using MOD;
namespace MoonLink {
public sealed partial class Panel {
    readonly HashSet<string> authorizedSources=new HashSet<string>();
    readonly Dictionary<Image,(Sprite sprite,string key)> replacements=new Dictionary<Image,(Sprite,string)>();
    readonly Dictionary<string,Sprite> fallbackSprites=new Dictionary<string,Sprite>();
    bool showUGC;
    float iconDue;
    void FactorySettings(){
        if(G.Button(showUGC?"收起工坊授权":"展开工坊授权 · 仅本次"))showUGC=!showUGC;
        if(!showUGC)return;
        Text("仅勾选本人创作或已获作者许可的来源。发布读取已加载工厂对应的 PNG、短 WAV 和白名单名称。排除项优先。");
        foreach(var m in catalog.Mods().Where(m=>m.enabled&&m.id.StartsWith("ugc.")&&!P.Hidden.Contains(m.id)&&!P.HardHidden.Contains(m.id)).Take(64)){
            bool allowed=Tick("确认有权共享 · "+m.name,authorizedSources.Contains(m.id));
            if(allowed)authorizedSources.Add(m.id);
            else if(authorizedSources.Remove(m.id)){
                RotateCatalog();
                foreach(var k in published.Where(q=>q.Value.Owner==m.id).Select(q=>q.Key).ToArray())published.Remove(k);
            }
        }
    }
    void IndexFactories(){
        if(!MonoSingleton<SteamRuntimeManager>.HasInstance||!MonoSingleton<UGCManager>.HasInstance||authorizedSources.Count==0)return;
        var db=Singleton<ResManager>.Instance.Data;
        int budget=256;
        foreach(var m in MonoSingleton<SteamRuntimeManager>.Instance.SteamUGC_AllItems){
            if(m==null||((int)m.ItemState&4)==0||((int)m.ItemState&56)!=0||m.LocalData?.IsActive!=true||P.Hidden.Contains("ugc."+m.Id)||P.HardHidden.Contains("ugc."+m.Id)||!authorizedSources.Contains("ugc."+m.Id)||string.IsNullOrEmpty(m.SaveFolderPath))continue;
            if(!MonoSingleton<UGCManager>.Instance.IsSteamModActive(m.Id))continue;
            string root=m.SaveFolderPath,owner=m.Id.ToString();
            if(!Path.IsPathRooted(root)||root.StartsWith(@"\\")||!Directory.Exists(root))continue;
            bool Source(BaseSheetData row)=>row!=null&&Origin.Match(owner,row.SourceId,root,row.CachePath);
            void Publish(string kind,string id,Media media,byte[] bytes){
                if(bytes==null||published.Count>=32)return;
                var meta=AssetEntry.Read("1|ugc."+owner+"|"+kind+"|"+id+"|"+(int)media+"|"+bytes.Length+"|"+Simulation.Digest(bytes));
                if(meta==null||!meta.Allowed(P)||!meta.Accept(bytes)||published.Values.Sum(x=>x.Length)+bytes.Length>4194304)return;
                meta.Bytes=bytes;published[meta.Key]=meta;
            }
            bool Enabled(string kind,Media media)=>P.Types.Contains(media.ToString())&&(P.Types.Contains(media+":*")||P.Types.Contains(media+":"+kind));
            void Name(string kind,int id,string value){
                if(id>0&&Enabled(kind,Media.Table))Publish(kind,id.ToString(),Media.Table,StaticMedia.Label(value));
            }
            void Add(string kind,object token,Media media,params string[] refs){
                var id=token?.ToString();
                if(!Enabled(kind,media)||!AssetEntry.Slug(id)||id=="0"||published.Count>=32||--budget<0)return;
                foreach(string reference in refs){
                    if(string.IsNullOrWhiteSpace(reference))continue;
                    string ext=media==Media.Picture?".png":".wav";
                    string name=Path.HasExtension(reference)?reference:reference+ext;
                    if(!name.EndsWith(ext,StringComparison.OrdinalIgnoreCase))continue;
                    if(!Origin.Below(root,name)){
                        if(Path.IsPathRooted(name))continue;
                        name=Path.Combine("Project_Depersonal",name);
                        if(!Origin.Below(root,name))continue;
                    }
                    string path=Path.GetFullPath(Path.Combine(root,name));
                    byte[] bytes=media==Media.Picture?Picture.ReadFile(path):Chime.Read(path);
                    Publish(kind,id,media,bytes);return;
                }
            }
            foreach(var e in db.NetworkEmojiResFactory.UGC.Take(512)){
                try{if(Source(e)&&!string.IsNullOrEmpty(e.EmojiPngFilePath)&&ReferenceEquals(db.NetworkEmojiResFactory.Find(e.Key),e)&&AssetEntry.Slug(e.Key))
                    Add("NetworkEmojiResFactory",e.Key,Media.Picture,"Emojis/"+e.EmojiPngFilePath,e.EmojiPngFilePath);}
                catch(Exception){continue;}
            }
            foreach(var mth in db.MythicalFactory.UGC.Take(512)){
                try{if(Source(mth)&&mth.ItemId>0&&ReferenceEquals(db.MythicalFactory.Find(mth.ItemId),mth)){
                    Add("MythicalItemResFactory",mth.ItemId,Media.Picture,mth.IconReference?.Key);
                    Name("MythicalItemResFactory",mth.ItemId,mth.Localization_Name?.InputText);
                }}catch(Exception){continue;}
            }
            foreach(var i in db.ItemFactory.UGC.Take(2048)){
                if(published.Count>=32)return;
                try{
                    if(Source(i)&&ReferenceEquals(db.ItemFactory.TryFindQuiet(i.ItemId),i))
                        Add("ItemResFactory",i.ItemId,Media.Picture,i.IconPathReference?.Key,i.IconPath);
                }catch(Exception){continue;}
            }
            foreach(var b in db.BuffFactory.UGC.Take(2048)){
                if(published.Count>=32)return;
                try{
                    if(!Source(b)||!ReferenceEquals(db.BuffFactory.Find(b.Id),b))continue;
                    Add("BuffResFactory",b.Id,Media.Picture,b.IconPathReference?.Key,b.IconPath);
                    Add("BuffResFactory",b.Id,Media.Sound,b.EffectClip?.AudioReference?.Key,b.EffectClip?.AudioRes);
                    Add("BuffResFactory",b.Id+"-end",Media.Sound,b.EndClip?.AudioReference?.Key,b.EndClip?.AudioRes);
                }catch(Exception){continue;}
            }
            foreach(var skill in db.CharacterBattleSkillData.UGC.Take(512)){
                try{if(Source(skill)&&skill.UseCustomIcon&&ReferenceEquals(db.CharacterBattleSkillData.Find(skill.Id),skill))
                    Add("CharacterBattleSkillFactory",skill.Id,Media.Picture,skill.BattleSkillIconReference?.Key,skill.BattleSkillIcon);
                }catch(Exception){continue;}
            }
            foreach(var effect in db.CommonBattleEffectShowList.UGC.Take(256)){
                try{
                    if(!Source(effect)||!ReferenceEquals(effect,db.CommonBattleEffectShowList.Find(effect.Id))||effect.EffectShow?.EffectShows==null)continue;
                    int slot=0;
                    foreach(var sound in effect.EffectShow.EffectShows.Take(16).OfType<PlaySoundData>().Take(3)){
                        slot++;
                        if(!sound.IsLoop)Add("CommonBattleEffectShowFactory",effect.Id+"-"+slot,Media.Sound,sound.AudioClip?.AudioReference?.Key,sound.AudioClip?.AudioRes);
                    }
                }catch(Exception){continue;}
            }
            if(Enabled("SkinAnimItemResFactory",Media.Picture))foreach(var part in db.SkinAnimItemResFactory.UGC.Take(256)){
                try{if(Source(part)&&AssetEntry.Slug(part.Key)&&ReferenceEquals(part,db.SkinAnimItemResFactory.Find(part.Key)))
                    Add("SkinAnimItemResFactory",ScopeGate.Stamp(part.Key),Media.Picture,part.IconPath);
                }catch(Exception){continue;}
            }
            if(Enabled("CharacterCreationDataResFactory",Media.Picture))foreach(var model in db.CreationFactory.UGC.Take(256)){
                try{if(Source(model)&&model.FormUGC&&!string.IsNullOrWhiteSpace(model.HeadIcon)&&ReferenceEquals(model,db.CreationFactory.Find(model.HeadIcon)))
                    Add("CharacterCreationDataResFactory",ScopeGate.Stamp(model.HeadIcon),Media.Picture,model.HeadIconReferenece?.Key,model.HeadIcon);
                }catch(Exception){continue;}
            }
            if(Enabled("ExtraAnimResFactory",Media.Picture))foreach(var effect in db.ExtraAnimFactory.UGC.Take(128)){
                try{
                    if(!Source(effect)||effect.AnimationList==null||!ReferenceEquals(effect,db.ExtraAnimFactory.Find(effect.GetConfigName())))continue;
                    for(int a=0;a<Math.Min(effect.AnimationList.Count,4);a++){
                        var list=effect.AnimationList[a]?.ExtraAnims;
                        if(list==null)continue;
                        for(int i=0;i<Math.Min(list.Count,8);i++){
                            var frame=list[i];
                            if(frame==null||frame.UseAtals||frame.IsInternal)continue;
                            Add("ExtraAnimResFactory",StaticMedia.Frame(effect.EffectName,a,i),Media.Picture,frame.AnimSprite?.Key);
                        }
                    }
                }catch(Exception){continue;}
            }
            foreach(var trait in db.TraitFactory.UGC.Take(512)){
                try{if(Source(trait)&&ReferenceEquals(trait,db.TraitFactory.Find(trait.Id)))Name("TraitResFactory",trait.Id,trait.Localization_Name?.InputText);}catch(Exception){continue;}
            }
            foreach(var career in db.CareerFactory.UGC.Take(256)){
                try{if(Source(career)&&ReferenceEquals(career,db.CareerFactory.Find(career.Id)))Name("CareerResFactory",career.Id,career.Name?.InputText);}catch(Exception){continue;}
            }
            foreach(var skill in db.RelationFactory.UGC.Take(256)){
                try{if(Source(skill)&&ReferenceEquals(skill,db.RelationFactory.Find(skill.Id)))Add("RelationSkillResFactory",skill.Id,Media.Picture,skill.RelationSprite?.Key);}catch(Exception){continue;}
            }
            foreach(var partner in db.PartnerFactory.UGC.Take(256)){
                try{if(Source(partner)&&ReferenceEquals(partner,db.PartnerFactory.Find(partner.PartnerId)))Add("PartnerResFactory",partner.PartnerId,Media.Picture,partner.HeadCoverIcon?.Key);}catch(Exception){continue;}
            }
        }
    }
    static IEnumerable<string> Dependencies(string name){
        var f=name.Split('/');
        if(f.Length!=2||!int.TryParse(f[1],out int id)||id<=0)yield break;
        var db=Singleton<ResManager>.Instance.Data;
        if(f[0]=="BuffResFactory"){
            var events=db.BuffFactory.Find(id)?.Events;
            if(events!=null)foreach(var e in events.Take(12)){
                if(e?.Funcs==null)continue;
                foreach(var change in e.Funcs.Take(16).OfType<Buff_ChangeItemOption>())
                    if(change.ItemIds!=null)foreach(int item in change.ItemIds.Take(12))yield return "ItemResFactory/"+item;
            }
        }else if(f[0]=="CharacterBattleSkillFactory"){
            var linked=db.CharacterBattleSkillData.Find(id)?.BuffsLink;
            if(linked!=null)foreach(int buff in linked.Take(16))yield return "BuffResFactory/"+buff;
        }else if(f[0]=="ItemResFactory"||f[0]=="TraitResFactory"){
            var ids=f[0]=="ItemResFactory"?db.ItemFactory.TryFindQuiet(id)?.BuffsLink:db.TraitFactory.Find(id)?.BuffsLink;
            if(ids!=null)foreach(int buff in ids.Take(16))yield return "BuffResFactory/"+buff;
        }
    }
    void ResetFallback(){
        ClearFrames();ClearLabels();
        foreach(var pair in replacements)if(pair.Key&&pair.Key.sprite==pair.Value.sprite)pair.Key.sprite=null;
        replacements.Clear();
        foreach(var sprite in fallbackSprites.Values)if(sprite)Destroy(sprite);
        fallbackSprites.Clear();authorizedSources.Clear();showUGC=false;
    }
    void FillMissing(){
        if(Now<iconDue||Network.IsServer||!assets||!PrefabSingleton<UIRoot>.HasInstance)return;
        iconDue=Now+.65f;
        var active=new HashSet<Image>();
        void Bind(Image image,BaseSheetData row,string factory,int number,string alternate=null){
            if(!image||!image.isActiveAndEnabled||image.overrideSprite&&image.overrideSprite!=image.sprite||row==null||number<=0||string.IsNullOrWhiteSpace(row.SourceId))return;
            var hits=offers.Values.Where(x=>x.Kind==Media.Picture&&x.Factory==factory&&x.Name==(alternate??number.ToString())&&x.Allowed(P)&&x.Owner=="ugc."+row.SourceId).Take(2).ToArray();
            if(hits.Length!=1)return;
            var e=hits[0];
            if(replacements.TryGetValue(image,out var previous)&&previous.sprite==image.sprite&&previous.key!=e.Key)image.sprite=null;
            if(image.sprite){if(previous.sprite==image.sprite)active.Add(image);return;}
            var sprite=SharedSprite(e);
            if(!sprite)return;
            image.sprite=sprite;replacements[image]=(sprite,e.Key);active.Add(image);
        }
        var root=PrefabSingleton<UIRoot>.Instance;
        var db=Singleton<ResManager>.Instance.Data;
        foreach(var ui in root.GetComponentsInChildren<UIItemElement>(false).Take(96)){
            var item=ui.ItemData;if(item==null||ui.Masked)continue;
            var row=db.ItemFactory.TryFindQuiet(item.Id);
            if(row!=null&&!row.ItemIcon&&db.ItemFactory.UGC.Contains(row))Bind(ui.Image_Icon,row,"ItemResFactory",row.ItemId);
        }
        foreach(var ui in root.GetComponentsInChildren<UIItemManagementBuffElement>(false).Take(64)){
            if(ui.Buff==null)continue;
            var row=db.BuffFactory.Find(ui.Buff.Id);
            if(row!=null&&!row.Icon&&db.BuffFactory.UGC.Contains(row))Bind(ui.Image_BuffIcon,row,"BuffResFactory",row.Id);
        }
        foreach(var ui in root.GetComponentsInChildren<HUDBuffElement>(false).Take(64)){
            if(ui.Buff==null)continue;
            var row=db.BuffFactory.Find(ui.Buff.Id);
            if(row!=null&&!row.Icon&&db.BuffFactory.UGC.Contains(row))Bind(ui.Image_BuffIcon,row,"BuffResFactory",row.Id);
        }
        foreach(var ui in root.GetComponentsInChildren<UICharacterMythicalItemInfoElement>(false).Take(48)){
            var row=ui.Data;
            if(row!=null&&db.MythicalFactory.UGC.Contains(row)&&ReferenceEquals(db.MythicalFactory.Find(row.ItemId),row))
                Bind(ui.Image_Item,row,"MythicalItemResFactory",row.ItemId);
        }
        foreach(var ui in root.GetComponentsInChildren<UIMythicalItemElement>(false).Take(48)){
            var row=ui.Data;
            if(row!=null&&db.MythicalFactory.UGC.Contains(row)&&ReferenceEquals(db.MythicalFactory.Find(row.ItemId),row))
                Bind(ui.Image_Item,row,"MythicalItemResFactory",row.ItemId);
        }
        foreach(var ui in root.GetComponentsInChildren<UIDeckCardElement>(false).Take(64)){
            var row=ui.Data?.Config;
            if(row!=null&&row.UseCustomIcon&&!row.SkillIcon&&db.CharacterBattleSkillData.UGC.Contains(row)&&ReferenceEquals(db.CharacterBattleSkillData.Find(row.Id),row))
                Bind(ui.Image_Icon,row,"CharacterBattleSkillFactory",row.Id);
        }
        foreach(var ui in root.GetComponentsInChildren<UICharacterSpecailSkillInfoElement>(false).Take(48)){
            var row=ui.Data?.Config;
            if(row!=null&&row.UseCustomIcon&&!row.SkillIcon&&db.CharacterBattleSkillData.UGC.Contains(row)&&ReferenceEquals(db.CharacterBattleSkillData.Find(row.Id),row))
                Bind(ui.Image_Icon,row,"CharacterBattleSkillFactory",row.Id);
        }
        foreach(var ui in root.GetComponentsInChildren<UIAppearanceLibraryPartElement>(false).Take(64)){
            var row=ui.Data;
            if(row!=null&&AssetEntry.Slug(row.Key)&&db.SkinAnimItemResFactory.UGC.Contains(row)&&ReferenceEquals(row,db.SkinAnimItemResFactory.Find(row.Key)))
                Bind(ui.Image_Icon,row,"SkinAnimItemResFactory",1,ScopeGate.Stamp(row.Key));
        }
        void Head(Image image,CharacterCreationData row){
            if(row!=null&&row.FormUGC&&!string.IsNullOrEmpty(row.HeadIcon)&&db.CreationFactory.UGC.Contains(row)&&ReferenceEquals(row,db.CreationFactory.Find(row.HeadIcon)))
                Bind(image,row,"CharacterCreationDataResFactory",1,ScopeGate.Stamp(row.HeadIcon));
        }
        foreach(var ui in root.GetComponentsInChildren<UICharGenModelElement>(false).Take(48))Head(ui.Image_Head,ui.Data);
        foreach(var ui in root.GetComponentsInChildren<UIChooseRoleModelElement>(false).Take(48))Head(ui.Image_HeadIcon,ui.Data);
        animations=offers.Values.Any(e=>e.Factory=="ExtraAnimResFactory"&&e.Allowed(P))?
            root.GetComponentsInChildren<RTECustomAnimConfig>(false).Where(a=>a&&a.ConfigData!=null&&db.ExtraAnimFactory.UGC.Contains(a.ConfigData)&&
                ReferenceEquals(a.ConfigData,db.ExtraAnimFactory.Find(a.ConfigData.GetConfigName()))).Take(16).ToArray():Array.Empty<RTECustomAnimConfig>();
        foreach(var image in replacements.Keys.Where(x=>!active.Contains(x)).ToArray()){
            if(image&&image.sprite==replacements[image].sprite)image.sprite=null;
            replacements.Remove(image);
        }
        FillLabels(root);
    }
}
}
#endif
