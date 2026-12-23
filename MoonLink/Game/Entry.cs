using System;
using System.Linq;
using System.Reflection;
using UnityEngine.EventSystems;
using System.IO;
using System.Collections.Generic;
using ProjectX.Modding;
using MultiplayerNetwork;
using MultiplayerNetwork.NetworkSystem;
using UnityEngine;
using MOD;
namespace MoonLink {
public sealed class Entry:IProjectXModWithContext {
    GameObject root;
    public void OnLoad(ModContext context){
        if(root!=null)return;
        root=new GameObject("MoonLink.Local");
        UnityEngine.Object.DontDestroyOnLoad(root);
        root.AddComponent<Panel>().Init(new Store(Path.Combine(context.Paths.PersistentDataDirectory,"MoonLink")),new Catalog());
#if PAIR
        root.GetComponent<Panel>().Network=context.Network;
#endif
#if PAIR
        Debug.Log("[MoonLink] 0.13.0 pair");
#else
        Debug.Log("[MoonLink] 0.13.0 local");
#endif
    }
    public void OnUnload(){if(root!=null){root.SetActive(false);UnityEngine.Object.Destroy(root);root=null;}}
}
public sealed class Catalog:ICatalog {
    public IEnumerable<(string,string,bool,bool,bool?)> Mods(){
        if(MonoSingleton<SteamRuntimeManager>.HasInstance)
            foreach(var m in MonoSingleton<SteamRuntimeManager>.Instance.SteamUGC_AllItems)
                if(m!=null)yield return ("ugc."+m.Id,m.Name,((int)m.ItemState&1)!=0,m.LocalData?.IsActive==true,null);
        foreach(var m in RuntimeModLoader.LoadedMods)
            yield return ("code."+m.Id,m.Name+" "+m.Version,false,true,m.ClientOnly);
    }
    public IEnumerable<string> Factories()=>typeof(UGCManager).Assembly.GetTypes()
        .Where(t=>!t.IsAbstract&&!t.ContainsGenericParameters&&t.BaseType!=null&&t.BaseType.IsGenericType&&t.BaseType.GetGenericTypeDefinition()==typeof(BaseFactory<>))
        .Select(t=>t.Name).Distinct().OrderBy(s=>s);
}
public sealed partial class Panel:MonoBehaviour {
    Store store;
    Preferences P=>store.P;
    ICatalog catalog;
    readonly History history=new History();
    NetworkChatSystem source;
    UINetChatPanel chat;
    UIGameSetPanel settings;
    bool detail,visible;
    bool SettingsOpen=>settings&&settings.IsOpen&&settings.isActiveAndEnabled;
    bool ChatOpen=>chat&&chat.IsOpen&&chat.isActiveAndEnabled;
    MultiplayerNetworkManager manager;
    void StageChanged(ENetworkCommonStageType stage){teamTarget=null;ClearParty();ResetCommands();toolbox?.Leave();DetachNative();ClearBoard();ResetHistory();ResetPreview();}
    void Watch(MultiplayerNetworkManager current){
        if(manager==current)return;ClearParty();ResetCommands();toolbox?.Leave();ClearBoard();
        ResetPreview();
        if(manager)manager.OnStageChange-=StageChanged;
        manager=current;
        if(manager)manager.OnStageChange+=StageChanged;
    }
    public void Init(Store s,ICatalog c){store=s;catalog=c;folder=s.Folder;LoadArt();CreateTools();}
    void OnDisable(){ClearParty();ClearPresentation();if(pixelFont)Destroy(pixelFont);triedFont=false;ReleaseTone();ResetCommands();toolbox?.Dispose();DetachNative();Shield(false);ClearBoard();Watch(null);Bind(null);ResetHistory();ResetPreview();if(visible||moved)store?.Save();visible=false;pendingFocus=false;}
    void Bind(NetworkChatSystem target){
        if(source==target)return;
        if(source!=null)source.OnReceiveChatMessage-=Receive;
        ResetHistory();ResetPreview();source=target;
        if(source!=null)source.OnReceiveChatMessage+=Receive;
    }
    static readonly FieldInfo channelField=typeof(UINetChatPanel).GetField("_currentChannel",BindingFlags.Instance|BindingFlags.NonPublic);
    readonly Dictionary<NetworkChatData,float> arrival=new Dictionary<NetworkChatData,float>();
    bool dirty=true,pendingFocus,readingOlder;
    int previousCount=-1;
    NetworkChatData last;
    ENetworkChatChannelType previous;
    void ResetHistory(){
        ClearPresentation();history.Clear();arrival.Clear();previousCount=-1;last=null;dirty=true;
    }
    void Receive(NetworkChatData data){
        if(data==null||!P.MC||!ChatOpen)return;
        if(arrival.Count>=1000)arrival.Clear();
        arrival[data]=Time.unscaledTime;dirty=true;
    }
    void RefreshHistory(){
        if(!P.MC||source==null||!manager||!ChatOpen){if(previousCount!=-1)ResetHistory();return;}
        bool room=manager.CurStage==ENetworkCommonStageType.InRoom;
        bool game=manager.CurStage==ENetworkCommonStageType.InGame;
        if(!room&&!game||game&&channelField==null){ResetHistory();return;}
        var channel=ENetworkChatChannelType.None;
        if(game){
            try{channel=(ENetworkChatChannelType)channelField.GetValue(chat);}
            catch(Exception){ResetHistory();return;}
        }
        var list=game?source.GameChatHistoryList:source.RoomChatHistoryList;
        if(list==null){ResetHistory();return;}
        var tail=list.Count>0?list[list.Count-1]:null;
        if(!dirty&&previous==channel&&list.Count==previousCount&&tail==last)return;
        bool follow=previousCount<0||previous!=channel||tail!=last&&tail!=null&&(!readingOlder||tail.IsSelfMessage);
        if(follow)readingOlder=false;
        previous=channel;previousCount=list.Count;last=tail;dirty=false;
        history.Clear();
        int start=Math.Max(0,list.Count-500);
        for(int i=start;i<list.Count;i++){
            var d=list[i];
            if(d==null||!Preview.Include(room,game,(int)channel,(int)ENetworkChatChannelType.None,(int)d.ChannelType,d is NetworkNoticeData))continue;
            var text=string.IsNullOrEmpty(d.Message)&&!string.IsNullOrEmpty(d.EmojiKey)?"[原生表情]":d.Message;
            history.Add(d.SenderId??"",d.SenderName,text,d.IsSelfMessage,arrival.TryGetValue(d,out float at)?at:-100,d.EmojiKey,d is NetworkNoticeData);
        }
        history.Merge(requests,extra);
        if(follow||!detail||inlineNew&&!readingOlder)scrollChat.y=100000;
        inlineNew=false;
    }
    void LateUpdate(){
#if PAIR
        if(store!=null)FollowFrames();
#endif
        if(store!=null)PresentChat();
        if(!pendingFocus||editor)return;
        pendingFocus=false;
        if(!(P.MC||P.QuickImages)||!ChatOpen)return;
        var field=chat.InputFieldPro_DetailChat;
        var current=EventSystem.current?EventSystem.current.currentSelectedGameObject:null;
        bool other=current&&field&&current!=field.gameObject&&
            (current.GetComponent<TMPro.TMP_InputField>()||current.GetComponent<UnityEngine.UI.InputField>());
        bool modal=visible||SettingsOpen||chat.QuickMsgInput||
            (chat.Trans_EmojiSelect&&chat.Trans_EmojiSelect.gameObject.activeInHierarchy)||
            (chat.Trans_QuickSendSelect&&chat.Trans_QuickSendSelect.gameObject.activeInHierarchy);
        if(Preview.Focus(detail,modal,other,field&&field.isActiveAndEnabled&&field.IsInteractable())){
            field.Select();field.ActivateInputField();
        }
    }
    void Update(){
        settings=PrefabSingleton<UIGameSetPanel>.HasInstance?PrefabSingleton<UIGameSetPanel>.Instance:null;
        chat=PrefabSingleton<UINetChatPanel>.HasInstance?PrefabSingleton<UINetChatPanel>.Instance:null;
        Watch(MonoSingleton<MultiplayerNetworkManager>.HasInstance?MonoSingleton<MultiplayerNetworkManager>.Instance:null);
        Bind(manager&&ChatOpen?manager.ChatSystem:null);
        bool open=ChatOpen&&!SettingsOpen&&chat.IsInDetailDisplayState;
        if(open&&!detail){pendingFocus=true;readingOlder=false;dirty=true;scrollChat.y=100000;}
        RefreshParty();FocusMember();RunChoice();
        Pump();
        SyncInline();
        RefreshHistory();
        if(detail&&!open)ClearQuick();
        if(detail&&!open&&moved){store.Save();moved=false;}
        detail=open;UpdateCommands();if(!detail||visible||editor||!P.QuickImages)StopDrop();Shield(visible);SyncNative();RefreshTools();
        if(visible&&!detail&&!SettingsOpen&&!LobbyOpen){CloseBoard();store.Save();visible=false;ResetPreview();}
    }
    Vector2 scrollChat;
}
}
