#if PAIR
using UnityEngine.UI;
using System.Linq;
using System.Collections.Generic;
using MOD;
namespace MoonLink {
public sealed partial class Panel {
    readonly Dictionary<Text,string> labels=new Dictionary<Text,string>();
    void ClearLabels(){
        foreach(var pair in labels)if(pair.Key&&pair.Key.text==pair.Value)pair.Key.text="";
        labels.Clear();
    }
    void FillLabels(UIRoot root){
        var active=new HashSet<Text>();
        var db=Singleton<ResManager>.Instance.Data;
        void Bind(Text target,BaseSheetData row,string kind,int number){
            if(!target||!target.isActiveAndEnabled||row==null||number<=0||string.IsNullOrEmpty(row.SourceId))return;
            var entries=offers.Values.Where(x=>x.Kind==Media.Table&&x.Factory==kind&&x.Name==number.ToString()&&x.Owner=="ugc."+row.SourceId&&x.Allowed(P)).Take(2).ToArray();
            if(entries.Length!=1)return;
            var e=entries[0];
            if(!string.IsNullOrEmpty(target.text)&&(!labels.TryGetValue(target,out var old)||old!=target.text))return;
            if(e.Bytes==null){RequestAsset(e);return;}
            string value=StaticMedia.ReadLabel(e.Bytes);
            if(value==null)return;
            string shown="〔共享〕"+value;
            if(target.text!=shown)target.text=shown;
            labels[target]=shown;active.Add(target);
        }
        try{
            foreach(var ui in root.GetComponentsInChildren<UICharacterBaseTraitElement>(false).Take(64)){
                if(ui.Trait==null)continue;
                var row=db.TraitFactory.Find(ui.Trait.Id);
                if(row!=null&&db.TraitFactory.UGC.Contains(row))Bind(ui.Text_UnSelectedName,row,"TraitResFactory",row.Id);
            }
            foreach(var ui in root.GetComponentsInChildren<UICharacterTraitInfoElement>(false).Take(64)){
                if(ui.Trait==null)continue;
                var row=db.TraitFactory.Find(ui.Trait.Id);
                if(row!=null&&db.TraitFactory.UGC.Contains(row))Bind(ui.Text_UnSelectedName,row,"TraitResFactory",row.Id);
            }
            foreach(var ui in root.GetComponentsInChildren<UICareerSelectElement>(false).Take(48)){
                var row=ui.CareerData;
                if(row!=null&&db.CareerFactory.UGC.Contains(row)&&ReferenceEquals(row,db.CareerFactory.Find(row.Id)))Bind(ui.Text_ItemName,row,"CareerResFactory",row.Id);
            }
            foreach(var ui in root.GetComponentsInChildren<UICharacterMythicalItemInfoElement>(false).Take(48)){
                var row=ui.Data;
                if(row!=null&&db.MythicalFactory.UGC.Contains(row)&&ReferenceEquals(row,db.MythicalFactory.Find(row.ItemId)))Bind(ui.Text_Name,row,"MythicalItemResFactory",row.ItemId);
            }
        }finally{
            foreach(var key in labels.Keys.Where(x=>!active.Contains(x)).ToArray()){
                if(key&&key.text==labels[key])key.text="";
                labels.Remove(key);
            }
        }
    }
}
}
#endif
