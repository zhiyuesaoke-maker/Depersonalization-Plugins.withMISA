using System;
using System.Text;
using System.Linq;
namespace MoonLink {
public static class StaticMedia {
    public static string Frame(string effect,int anim,int frame){
        if(string.IsNullOrEmpty(effect)||effect.Length>128||anim<0||anim>=4||frame<0||frame>=8)return null;
        return "anim-"+ScopeGate.Stamp(effect)+"-"+anim+"-"+frame;
    }
    public static string Family(string factory)=>factory switch {
        "CharacterBattleSkillFactory"=>"角色战斗技能","CommonBattleEffectShowFactory"=>"公共战斗音效","ItemResFactory"=>"道具","BuffResFactory"=>"状态效果","TraitResFactory"=>"特质",
        "CareerResFactory"=>"职业","MythicalItemResFactory"=>"神话物品","NetworkEmojiResFactory"=>"聊天表情",
        "ExtraAnimResFactory"=>"界面动画单帧","SkinAnimItemResFactory"=>"外观部件图标","CharacterCreationDataResFactory"=>"建角头像",
        "PartnerResFactory"=>"伙伴","RelationSkillResFactory"=>"关系技能",_=>factory+"（仅自备目录）"};
    public static byte[] Label(string title){
        if(string.IsNullOrWhiteSpace(title)||title.Length>40||title.Trim()!=title||
            !title.All(c=>char.IsLetterOrDigit(c)||" -_，。".Contains(c)))return null;
        return Encoding.UTF8.GetBytes("name="+title);
    }
    public static string ReadLabel(byte[] data){
        if(data==null||data.Length>165||!AssetEntry.Table(data))return null;
        var text=Encoding.UTF8.GetString(data);
        if(!text.StartsWith("name=",StringComparison.Ordinal))return null;
        string value=text.Substring(5);
        return Label(value)!=null?value:null;
    }
    public static string Root(AssetEntry item)=>item.Factory+"/"+(item.Factory=="BuffResFactory"&&item.Kind==Media.Sound&&item.Name.EndsWith("-end",StringComparison.Ordinal)?item.Name.Substring(0,item.Name.Length-4):item.Name);
}
}
