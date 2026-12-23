using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MOD;
using Game;
using MultiplayerNetwork;
using MultiplayerNetwork.NetworkSystem;
using UnityEngine;
using UnityEngine.EventSystems;
namespace MoonLink {
public sealed partial class Panel : IToolWorld {
    Toolbox toolbox;
    ScopedKey<InputSystemManager,KeyCode> markerKey;
    Vector2 memberAnchor=new Vector2(18,148);
    int requestedFrame=-1;
    KeyCode requestedKey;
    Vector3 requestedMouse;
    Vector2 IToolWorld.Anchor=>memberAnchor;
    void CreateTools(){
        markerKey=new ScopedKey<InputSystemManager,KeyCode>(
            (input,key)=>input.RegisterKeyDownEvent(key,MarkerPressed),
            (input,key)=>{if(input)input.UnRegisterKeyDownEvent(key,MarkerPressed);});
        toolbox=new Toolbox(store,gameObject,this,()=>{
            var paths=SFB.StandaloneFileBrowser.OpenFilePanel("选择本机 WAV","","wav",false);
            return paths!=null&&paths.Length==1?paths[0]:null;
        });
    }
    bool GameStage=>manager&&manager.CurStage==ENetworkCommonStageType.InGame&&CoreHelper.IsInNetworkWorld;
    bool ToolScope(){
        if(!GameStage||visible||boardOpen||nativeBoard||detail||SettingsOpen||!PrefabSingleton<UIRoot>.HasInstance)return false;
        if(PrefabSingleton<UIDrawPanel>.HasInstance&&PrefabSingleton<UIDrawPanel>.Instance.IsOpen||
           PrefabSingleton<UINetVotePanel>.HasInstance&&PrefabSingleton<UINetVotePanel>.Instance.IsOpen||
           PrefabSingleton<UINetPollVotePanel>.HasInstance&&PrefabSingleton<UINetPollVotePanel>.Instance.IsOpen||
           PrefabSingleton<UIItemStoragePanel>.HasInstance&&PrefabSingleton<UIItemStoragePanel>.Instance.IsOpen||
           PrefabSingleton<UIBattlePanel>.HasInstance&&PrefabSingleton<UIBattlePanel>.Instance.IsOpen||
           PrefabSingleton<UIOptionOperationPanel>.HasInstance&&PrefabSingleton<UIOptionOperationPanel>.Instance.IsOpen)return false;
        var nav=PrefabSingleton<UIRoot>.Instance.Navigation;
        return nav!=null&&!nav.BlocksUnderlyingInput&&!nav.IsHudFocusActive&&!nav.IsCapturingInput&&
            !UIBusyIndicator.IsOpen&&!NetworkWaitRecovery.IsBlockingUIInput&&!NetworkWaitRecovery.IsBlockingLocalControl;
    }
    bool AllowPin(KeyCode key){
        if(!ToolScope()||ProjectUIInputModule.BlocksManualSceneInput||!EventSystem.current||!Application.isFocused||!CoreHelper.MapHero||!CoreHelper.MapHero.IsEnableControl)return false;
        var input=MonoSingleton<InputSystemManager>.Instance;
        if(key==input.TeamInfoKeyCode||(key==KeyCode.E||key==input.PutItemCode)&&(CoreHelper.MapHero.IsShowActionTip||CoreHelper.MapHero.IsTriggerElement||CoreHelper.MapHero.CurrentTriggerElement!=null))return false;
        if(!PrefabSingleton<UIRoot>.Instance.Navigation.AllowsLegacyShortcut(this))return false;
        return Pins.AcceptKey(Application.isFocused,GameStage,Editing()||Composing(),ChatOpen&&chat.InputMsging,
            EventSystem.current.IsPointerOverGameObject(),Input.GetKey(KeyCode.LeftControl)||Input.GetKey(KeyCode.RightControl)||
            Input.GetKey(KeyCode.LeftAlt)||Input.GetKey(KeyCode.RightAlt)||Input.GetKey(KeyCode.LeftShift)||Input.GetKey(KeyCode.RightShift));
    }
    Task MarkerPressed(KeyCode key){
        try{
            if(P.Pings&&MonoSingleton<InputSystemManager>.HasInstance&&markerKey.Matches(MonoSingleton<InputSystemManager>.Instance,key)&&AllowPin(key)){
                requestedFrame=Time.frameCount;requestedKey=key;requestedMouse=Input.mousePosition;
            }
        }catch(Exception){requestedFrame=-1;}
        return Task.CompletedTask;
    }
    bool IToolWorld.Bind(KeyCode key){
        if(!MonoSingleton<InputSystemManager>.HasInstance||!AllowPin(key)){((IToolWorld)this).Unbind();return false;}
        return markerKey.Bind(MonoSingleton<InputSystemManager>.Instance,key);
    }
    void IToolWorld.Unbind(){requestedFrame=-1;markerKey.Clear();}
    bool IToolWorld.Context(out object instance,out string id,out string key){
        instance=null;id=key=null;
        if(!GameStage||!MonoSingleton<InputSystemManager>.HasInstance||!CoreHelper.MapHero||CoreHelper.MapHero.CurrentRecordData?.Loaction==null)return false;
        var room=MonoSingleton<InputSystemManager>.Instance.CurRoom;
        if(room==null||!room.IsActive||!room.IsLogicActive||!room.RoomEntity||room.RoomEntity.Config==null)return false;
        id=CoreHelper.PlayerId;key=room.RoomEntity.Config.RoomKey;instance=room;
        return !string.IsNullOrEmpty(id)&&Membership.Same(key,CoreHelper.MapHero.CurrentRecordData.Loaction.RoomKey,true,true);
    }
    IEnumerable<Member> IToolWorld.Members(string key,string self){
        memberAnchor=new Vector2(18,148);
        var players=CoreHelper.Players;var records=CoreHelper.Units;
        if(players==null||records==null)yield break;
        var ids=new HashSet<string>(manager.PlayerIds);
        var portraits=new Dictionary<string,Sprite>();
        if(PrefabSingleton<UITeammateInfoPanel>.HasInstance){
            var panel=PrefabSingleton<UITeammateInfoPanel>.Instance;
            if(panel.IsOpen)foreach(var row in panel.GetComponentsInChildren<UITeammateInfoElement>(false)){
                if(row.Role==null||string.IsNullOrEmpty(row.Role.Key)||!row.Image_RoleIcon||!row.Image_RoleIcon.isActiveAndEnabled)continue;
                if(row.Image_RoleIcon.sprite)portraits[row.Role.Key]=row.Image_RoleIcon.sprite;
                if(row.Role.Key!=self)continue;
                var canvas=row.Image_RoleIcon.canvas;
                if(!canvas)continue;
                var rt=row.Image_RoleIcon.rectTransform;
                var p=RectTransformUtility.WorldToScreenPoint(canvas.renderMode==RenderMode.ScreenSpaceOverlay?null:canvas.worldCamera,
                    rt.TransformPoint(new Vector3(rt.rect.xMin,rt.rect.yMin,0)));
                memberAnchor=new Vector2(Mathf.Clamp(p.x,4,Screen.width-182),Mathf.Clamp(Screen.height-p.y+6,4,Screen.height-212));
            }
        }
        foreach(var pair in UINetPlayerListDataHelper.BuildPlayerSnapshot(CoreHelper.RoleInfos,players,CoreHelper.NpcRoleInfos)){
            if(!records.TryGetValue(pair.Key,out var record)||record?.Loaction==null||
               !Membership.Same(key,record.Loaction.RoomKey,ids.Contains(pair.Key),pair.Value?.Data!=null))continue;
            var data=pair.Value.Data;
            if(!portraits.TryGetValue(pair.Key,out var icon))icon=data.HeadIcon?.ResSprite;
            yield return new Member(pair.Key,data.Name??pair.Key,key,pair.Key==self||PocketPeer(pair.Key),icon);
        }
    }
    bool IToolWorld.Poll(out PinKind kind,out Vector3 point){
        kind=PinKind.Place;point=default;
        var frame=requestedFrame;requestedFrame=-1;
        if(frame<0||Time.frameCount-frame>1||!markerKey.Matches(MonoSingleton<InputSystemManager>.Instance,requestedKey)||!AllowPin(requestedKey))return false;
        var cam=Camera.main;if(!cam||!cam.pixelRect.Contains(requestedMouse))return false;
        var ray=cam.ScreenPointToRay(requestedMouse);
        if(Physics.Raycast(ray,out RaycastHit hit,cam.farClipPlane,cam.cullingMask,QueryTriggerInteraction.Ignore)){
            var unit=hit.collider.GetComponentInParent<MOD_Entity_BaseUnit>();
            if(!unit){point=hit.point;return true;}
            if(unit.isActiveAndEnabled&&unit.CurrentRecordData?.Loaction!=null&&unit.Room==CoreHelper.MapHero.Room){
                foreach(var renderer in unit.GetComponentsInChildren<Renderer>(false)){
                    if(!renderer.enabled||!renderer.isVisible||(cam.cullingMask&(1<<renderer.gameObject.layer))==0)continue;
                    if(unit is MOD_Entity_Door)kind=PinKind.Door;
                    else if(unit is MOD_Entity_Role)kind=PinKind.Person;
                    else if(unit is MOD_Entity_Node&&(unit.IsActionTipActive||unit.InteractHUD&&unit.InteractHUD.isActiveAndEnabled||unit.IsExitNormalOption))kind=PinKind.Interaction;
                    break;
                }
                if(kind!=PinKind.Place){point=hit.point;return true;}
            }
        }
        // The exploration plane is XY at the local hero's depth. Never use hidden entity coordinates.
        if(Mathf.Abs(ray.direction.z)<.001f)return false;
        var distance=(CoreHelper.MapHero.transform.position.z-ray.origin.z)/ray.direction.z;
        if(distance<=0||distance>cam.farClipPlane)return false;
        point=ray.GetPoint(distance);return true;
    }
    void RefreshTools()=>toolbox?.Refresh();
}
}
