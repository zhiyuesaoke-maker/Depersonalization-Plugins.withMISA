using System;
using System.Linq;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using MOD;
namespace MoonLink {
public sealed partial class Panel {
    TMP_InputField nativeInput,editor;
    AudioSource whisperPlayer;
    AudioClip whisperClip;
    void ReleaseTone(){
        if(whisperPlayer)Destroy(whisperPlayer);
        if(whisperClip)Destroy(whisperClip);
    }
    void PreviewTone(bool turn=false){
        if(!turn&&!P.WhisperTone)return;
        try{
            if(!whisperPlayer){
                whisperPlayer=gameObject.AddComponent<AudioSource>();
                whisperPlayer.playOnAwake=false;whisperPlayer.volume=.35f;
            }
            if(!whisperClip){
                var samples=Chime.Synthesize().Take(2400).ToArray();
                for(int i=0;i<samples.Length;i++)samples[i]*=1-i/(float)samples.Length;
                whisperClip=AudioClip.Create("MoonLink.Whisper",samples.Length,1,Chime.Rate,false);
                if(!(bool)typeof(AudioClip).GetMethod("SetData",new[]{typeof(float[]),typeof(int)}).Invoke(whisperClip,new object[]{samples,0})){
                    Destroy(whisperClip);return;
                }
            }
            whisperPlayer.clip=whisperClip;whisperPlayer.Play();
        }catch(Exception){Debug.LogWarning("[MoonLink] Preview audio unavailable");}
    }
    string nameSeed=null,lastName=null;
    int nameIndex;
    string feedback="",previousEdit="";
    string[] choices=Array.Empty<string>();
    int choice=-1,cursor;
    bool reroute;
    object roomScope;
    readonly List<string> recall=new List<string>();
    void ResetCommands(){
        if(nativeInput){
            nativeInput.onValueChanged.RemoveListener(RouteInput);
            nativeInput.onSubmit.RemoveListener(GuardSubmit);
        }
        CloseEditor();nameSeed=lastName=null;nativeInput=null;roomScope=null;recall.Clear();feedback="";
    }
    void CloseEditor(){
        if(editor){
            editor.onSubmit.RemoveListener(SubmitCommand);
            editor.SetTextWithoutNotify("");editor.gameObject.SetActive(false);Destroy(editor.gameObject);
            if(nativeInput)nativeInput.readOnly=false;
        }
        editor=null;reroute=false;previousEdit="";choices=Array.Empty<string>();choice=-1;
    }
    Member[] Candidates(){
        if(!manager||!GameStage)return Array.Empty<Member>();
        try{
            var ids=new HashSet<string>(manager.PlayerIds);
            return UINetPlayerListDataHelper.BuildPlayerSnapshot(CoreHelper.RoleInfos,CoreHelper.Players,CoreHelper.NpcRoleInfos)
                .Where(x=>ids.Contains(x.Key)&&x.Key!=CoreHelper.PlayerId&&x.Value?.Data!=null)
                .Select(x=>new Member(x.Key,x.Value.Data.Name??x.Key,"",false)).ToArray();
        }catch(Exception){return Array.Empty<Member>();}
    }
    void Whisper(string id){
        if(editor||nativeInput.text!=""){feedback="请先清空当前草稿";return;}
        var all=Candidates();
        if(all.Count(x=>x.Id==id)!=1){feedback="当前名单未确认该身份";return;}
        BeginEditor("/t "+Commands.Target(all.Single(x=>x.Id==id),all)+" ");
    }
    void GuardSubmit(string ignored){
        // Native send reads the field on a later frame. Clear reserved drafts
        // synchronously, also covering programmatic SetTextWithoutNotify.
        if(!nativeInput||!P.MC)return;
        if(editor){nativeInput.SetTextWithoutNotify("");return;}
        RouteInput(nativeInput.text);
    }
    void RouteInput(string text){
        if(!nativeInput||!P.MC||!ChatOpen||!chat.IsInDetailDisplayState)return;
        if(editor){if(text.Length!=0)nativeInput.SetTextWithoutNotify("");return;}
        if(nativeInput.readOnly)return;
        string routed=Commands.Route(text,P.ChineseSlash,Composing());
        if(routed==null)return;
        nativeInput.SetTextWithoutNotify("");
        BeginEditor(routed);
    }
    void BeginEditor(string value){
        if(!nativeInput||nativeInput.readOnly||editor)return;
        pendingFocus=false;cursor=recall.Count;feedback="命令不发公共频道 · 私聊需同室授权";
        var box=new GameObject("MoonLink.Command",new[]{typeof(RectTransform),typeof(Image)});
        box.SetActive(false);
        var rt=(RectTransform)box.transform;
        rt.SetParent(nativeInput.transform,false);
        rt.anchorMin=Vector2.zero;rt.anchorMax=Vector2.one;rt.offsetMin=rt.offsetMax=Vector2.zero;
        var bg=box.GetComponent<Image>();bg.color=new Color(.09f,.11f,.17f,1);
        var label=new GameObject("Draft",new[]{typeof(RectTransform)}).AddComponent<TextMeshProUGUI>();
        var lr=label.rectTransform;lr.SetParent(rt,false);lr.anchorMin=Vector2.zero;lr.anchorMax=Vector2.one;
        lr.offsetMin=new Vector2(7,0);lr.offsetMax=new Vector2(-7,0);
        label.font=nativeInput.textComponent.font;label.fontSize=nativeInput.textComponent.fontSize;
        label.alignment=TextAlignmentOptions.MidlineLeft;label.richText=false;label.raycastTarget=false;
        editor=box.AddComponent<TMP_InputField>();editor.targetGraphic=bg;editor.textViewport=rt;editor.textComponent=label;
        editor.richText=false;editor.characterLimit=512;editor.restoreOriginalTextOnEscape=false;editor.onFocusSelectAll=false;
        editor.onSubmit.AddListener(SubmitCommand);nativeInput.readOnly=true;
        box.SetActive(true);Put(value);reroute=true;
    }
    void Put(string value){
        editor.SetTextWithoutNotify(value);editor.ActivateInputField();editor.MoveTextEnd(false);
    }
    void SubmitCommand(string value){
        if(!editor||Composing())return;
        feedback=Commands.Run(value,Candidates(),out bool team);
        if(Commands.Whisper(value,Candidates(),lastPeer,out var to,out var body))feedback=SendWhisper(to,body);
        // Keep at most command syntax. Never retain message bodies in history.
        string verb=value.Split(' ')[0].ToLowerInvariant();
        if(value.StartsWith("/")&&value.Length<=512){
            string safe=new[]{"/help","/team","/tpa","/tpahere","/back","/givehost","/tpacancel"}.Contains(verb)?value:
                new[]{"/t","/msg","/tell","/reply","/r"}.Contains(verb)?verb+" ":"/";
            recall.Add(safe);if(recall.Count>32)recall.RemoveAt(0);
        }
        CloseEditor();pendingFocus=true;
        var requested=Commands.KickTarget(value,Candidates());
#if PAIR
        string invite=Commands.TeamTarget(value,Candidates(),"invite"),join=Commands.TeamTarget(value,Candidates(),"join");
        if(invite!=null)feedback=Invite(invite);
        if(join!=null)feedback=AcceptInvite(join);
#endif
        if(team||requested!=null){
            feedback="当前不能打开本人的原生队伍面板";
            if(GameStage&&CoreHelper.MapHero&&CoreHelper.ControlledRoleKey==CoreHelper.PlayerId&&
                (!PrefabSingleton<UIBattlePanel>.HasInstance||!PrefabSingleton<UIBattlePanel>.Instance.IsOpen)&&PrefabSingleton<UINetworkTeamPanel>.HasInstance){
                var panel=PrefabSingleton<UINetworkTeamPanel>.Instance;
                if(!panel.IsOpen&&CoreHelper.TryGetTeamRecord(CoreHelper.PlayerId,out var teamData)&&teamData!=null&&chat.TryExitDetailChatByShortcut())panel.Open();
                if(panel.IsOpen){
                    teamTarget=requested??"";focusUntil=Time.unscaledTime+1.5f;
                    feedback=requested==null?"请在原版面板确认离队":"仅队长可在原版成员菜单操作，尚未踢出";pendingFocus=false;
                }
            }
        }
        if(!string.IsNullOrEmpty(feedback)){Push(new History.Line{Notice=true,Text=feedback});feedback="";}
    }
 
    void UpdateCommands(){
        var field=P.MC&&ChatOpen?chat.InputFieldPro_DetailChat:null;
        object room=field&&GameStage&&CoreHelper.MapHero?CoreHelper.MapHero.Room:null;
        if(!ReferenceEquals(roomScope,room)||nativeInput!=field){
            ResetCommands();roomScope=room;nativeInput=field;
            if(field){
                field.onValueChanged.AddListener(RouteInput);
                field.onSubmit.AddListener(GuardSubmit);
            }
        }
        if(!field)return;
        if(!detail||visible||!Application.isFocused){
            if(editor)CloseEditor();feedback="";return;
        }
        if(Composing())return;
        if(!editor){
            if(field.isFocused){
                RouteInput(field.text);
                if(field.text!=lastName)nameSeed=null;
                if(!editor&&Input.GetKeyDown(KeyCode.Tab)&&field.caretPosition==field.text.Length){
                    if(nameSeed==null){nameSeed=field.text;nameIndex=0;}
                    var names=Commands.Complete(nameSeed,Candidates()).Where(x=>Commands.Route(x,true,false)==null).ToArray();
                    if(names.Length>0){lastName=names[nameIndex++%names.Length];field.SetTextWithoutNotify(lastName);field.MoveTextEnd(false);}
                }
            }
            return;
        }
        if(reroute){reroute=false;Put(editor.text);}
        if(Input.GetKeyDown(KeyCode.Escape)){CloseEditor();pendingFocus=detail;return;}
        if(!editor.isFocused)return;
        if(previousEdit!=editor.text){
            previousEdit=editor.text;choices=Commands.Complete(previousEdit,Candidates());choice=-1;
        }
        if(Input.GetKeyDown(KeyCode.Tab)&&choices.Length>0){
            choice=(choice+1)%choices.Length;previousEdit=choices[choice];Put(previousEdit);
        }
        int step=Input.GetKeyDown(KeyCode.UpArrow)?-1:Input.GetKeyDown(KeyCode.DownArrow)?1:0;
        if(step!=0){cursor=Mathf.Clamp(cursor+step,0,recall.Count);Put(cursor==recall.Count?"/":recall[cursor]);}
    }
    void CommandBar(float w,float h){
        float x=Mathf.Max(4,w-446),y=h-112;
        if(!editor){
            if(GUI.Button(new Rect(x,y,76,32),"/ 命令")&&nativeInput.text=="")BeginEditor("/");
        }else{
            if(GUI.Button(new Rect(x,y,76,32),"取消")){CloseEditor();pendingFocus=true;return;}
            for(int i=0;i<Math.Min(5,choices.Length);i++){
                int at=(Math.Max(0,choice)+i)%choices.Length;
                if(GUI.Button(new Rect(x,y-32*(i+1),430,30),choices[at]))Put(choices[at]);
            }
        }
        if(feedback!="")GUI.Box(new Rect(x+78,y,354,52),feedback);
    }
}
}
