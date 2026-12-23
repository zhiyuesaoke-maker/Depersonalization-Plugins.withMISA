using MultiplayerNetwork;
using System;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using MOD;
namespace MoonLink {
public sealed partial class Panel {
    bool LobbyOpen=>manager&&manager.CurStage==ENetworkCommonStageType.InRoom&&PrefabSingleton<UINetGameRoomPanel>.HasInstance&&PrefabSingleton<UINetGameRoomPanel>.Instance.IsOpen;
    bool expandMods=true;
    string filterMods="";
    Rect Gear(float w,float h){
        var rect=new Rect(18,18,124,36);
        var anchor=detail?chat.Trans_DetailedChatRoot:SettingsOpen?settings.Trans_Menu:LobbyOpen?PrefabSingleton<UINetGameRoomPanel>.Instance.Trans_NameBox:null;
        if(anchor is RectTransform rt&&rt.gameObject.activeInHierarchy){
            var c=rt.GetComponentInParent<Canvas>();
            if(c){
                var corners=new Vector3[4];rt.GetWorldCorners(corners);
                var p=RectTransformUtility.WorldToScreenPoint(c.renderMode==RenderMode.ScreenSpaceOverlay?null:c.worldCamera,corners[detail?1:2]);
                rect.x=Mathf.Clamp(p.x+(detail?0:10),6,w-130);rect.y=Mathf.Clamp(h-p.y-(detail?40:0),6,h-42);
            }
        }
        return rect;
    }
    void MenuTabs(){
        var style=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,fontSize=15,wordWrap=false};
        G.BeginHorizontal();
        for(int i=0;i<pages.Length;i++){
            style.normal.textColor=i==page?blue:ink;
            if(G.Button(pages[i],style,G.Height(36))&&i!=page){page=i;ResetPreview();scroll=Vector2.zero;}
            var r=GUILayoutUtility.GetLastRect();
            if(Event.current.type==EventType.Repaint){
                if(r.Contains(Event.current.mousePosition))Fill(r,new Color(.05f,.4f,.92f,.09f));
                if(i==page)Fill(new Rect(r.x,r.yMax-3,r.width,3),blue);
            }
        }
        G.EndHorizontal();
    }
    string teamTarget;
    float focusUntil;
    void FocusMember(){
        if(teamTarget==null)return;
        if(Time.unscaledTime>focusUntil||!GameStage||!Application.isFocused||!PrefabSingleton<UINetworkTeamPanel>.HasInstance||
           CoreHelper.ControlledRoleKey!=CoreHelper.PlayerId||!CoreHelper.TryGetTeamRecord(CoreHelper.PlayerId,out var record)||record==null){
            teamTarget=null;return;
        }
        var ui=PrefabSingleton<UINetworkTeamPanel>.Instance;
        if(!ui.IsOpen){teamTarget=null;return;}
        Button button=null;
        if(teamTarget=="")button=ui.Button_LeaveTeam;
        else if(record.Captain==CoreHelper.PlayerId&&record.AllPlayers.Contains(teamTarget)){
            var rows=ui.Elements.Where(x=>x&&x.PlayerId==teamTarget).ToArray();
            if(rows.Length==1)button=rows[0].Button_Interaction;
        }
        if(!Enabled(button)||!EventSystem.current)return;
        EventSystem.current.SetSelectedGameObject(button.gameObject);
        teamTarget=null;
    }
}
}
