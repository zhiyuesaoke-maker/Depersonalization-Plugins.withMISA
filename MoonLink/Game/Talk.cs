using System;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using MOD;
using Game;
namespace MoonLink {
public sealed partial class Panel {
#if PAIR
    WinMic mic;
    uint deviceIndex,outputIndex;
    string outputName="";
    float checkOutput,anchorDue;
    void SelectOutput(string name,uint index){
        foreach(var s in links.Values)DropAudio(s);
        muted=false;outputName=name;outputIndex=index;
    }
    string approvedMic="",audioNote="";
    bool listen,hearGlobal,held,wide,systemArmed,systemInput;
    float cutoff,nextDeviceCheck,lastFrame,level;
    int mode;
    ScopedKey<InputSystemManager,KeyCode> areaKey,worldKey;
    bool muted;
    int binding;
    static bool Candidate(KeyCode k)=>(int)k>=(int)KeyCode.A&&(int)k<=(int)KeyCode.Z||(int)k>=(int)KeyCode.F1&&(int)k<=(int)KeyCode.F12||k==KeyCode.Mouse3||k==KeyCode.Mouse4;
    static KeyCode ParseKey(string s,KeyCode fallback)=>Enum.TryParse<KeyCode>(s,out var k)&&Candidate(k)?k:fallback;
    KeyCode Regional=>ParseKey(P.LocalKey,KeyCode.Q);
    KeyCode GlobalButton=>ParseKey(P.GlobalKey,KeyCode.V);
    bool Overlap(KeyCode k){
        if(!MonoSingleton<InputSystemManager>.HasInstance)return true;
        var m=MonoSingleton<InputSystemManager>.Instance;
        return k==m.TeamInfoKeyCode||k==m.RoleInfoKeyCode||k==m.SavePointKeyCode||k==m.UpCode||k==m.DownCode||k==m.LeftCode||k==m.RightCode||
            k==m.SwitchCode||k==m.RepeatCode||k==m.CancelCode||k==m.PutItemCode||
            P.Pings&&k==new[]{KeyCode.E,KeyCode.G,KeyCode.H,KeyCode.J,KeyCode.K,KeyCode.P}[P.PingKey];
    }
    bool VoiceAllowed(KeyCode k){
        if(!AllowPin(k)||Overlap(k))return false;
        return k!=MonoSingleton<InputSystemManager>.Instance.GetItemCode||
            !(CoreHelper.MapHero.IsShowActionTip||CoreHelper.MapHero.IsTriggerElement||CoreHelper.MapHero.CurrentTriggerElement!=null);
    }
    void Rebind(){
        G.BeginHorizontal();
        if(G.Button("区域 · "+Regional))binding=1;
        if(G.Button("全局 · "+GlobalButton))binding=2;
        if(G.Button("恢复 Q / V")){P.LocalKey="Q";P.GlobalKey="V";binding=0;}
        G.EndHorizontal();
        if(binding!=0){
            Text("按 A–Z、F1–F12 或鼠标侧键，Esc 取消。Q 遇原生取物提示暂停。");
            var e=Event.current;
            if(e.type==EventType.KeyDown||e.type==EventType.MouseDown&&(e.button==3||e.button==4)){
                var key=e.type==EventType.KeyDown?e.keyCode:e.button==3?KeyCode.Mouse3:KeyCode.Mouse4;
                if(key==KeyCode.Escape)binding=0;
                else if(Candidate(key)&&!Overlap(key)&&key!=(binding==1?GlobalButton:Regional)){
                    if(binding==1)P.LocalKey=key.ToString();else P.GlobalKey=key.ToString();
                    binding=0;audioNote="";
                }else audioNote="按键与原生操作、标点或另一个频道冲突";
                e.Use();
            }
        }
        if(Overlap(Regional)||Overlap(GlobalButton))Text("当前冲突键停用，请重新指定");
    }
    KeyCode TalkButton=>wide?GlobalButton:Regional;
    int Capabilities=>(media?1:0)+(!muted&&listen&&P.Area&&P.Voice?2:0)+(soundShare?4:0)+(P.Pocket?8:0)+(P.BoardEnabled?16:0)+(!muted&&hearGlobal&&P.Global&&P.Voice?32:0)+(assets?64:0)+(Network.IsServer&&hostActions?128:0)+(assist&&P.BoardEnabled?Checkpoint.Permit:0)+(P.BoardEnabled&&P.BoardImages&&media?512:0);
    void VoiceSettings(){
        Text("私人房间 · 全局跨区域，房主可听见转发内容。请戴耳机。与游戏绑定冲突时请改键。");
        if(!P.Voice||realRoom==null){Text("请开启语音并在联机页加入频道");return;}
        Text(audioNote);
        listen=P.Area&&Tick("本次允许接收区域语音",listen);
        hearGlobal=P.Global&&Tick("本次允许接收全局语音",hearGlobal);
        Text("输出 · "+(muted?"无":outputName==""?"游戏默认":outputName));
        if(G.Button("输出无 · 立即停止接收")){SelectOutput("",0);muted=true;}
        if(G.Button("使用游戏默认扬声器"))SelectOutput("",0);
        if(devices.Granted){

            foreach(string line in devices.Names.Where(x=>x.StartsWith("输出 · "))){
                if(!G.Button(line))continue;
                string name=line.Substring("输出 · ".Length);
                var ids=Enumerable.Range(0,64).Where(i=>WinSpeaker.Name((uint)i)==name).ToArray();
                if(ids.Length==1)SelectOutput(name,(uint)ids[0]);else audioNote="输出设备无法唯一确认";
            }
        }
        if(approvedMic!=""){
            Text((systemInput?"已授权系统声音 · ":"已授权麦克风 · ")+approvedMic+" · "+(mode==2?(wide?"全局常开":"区域常开"):Regional+" 区域 / "+GlobalButton+" 全局"));
            if(G.Button("撤销语音授权并静音"))StopVoice();
            return;
        }
        Rebind();if(binding!=0)return;
        if(P.Mic=="无"||!devices.Granted){Text("请选择麦克风并同意枚举设备。");return;}
        if(P.Mode==2)wide=Select(wide?1:0,"区域常开","全局常开")==1;
        systemArmed=P.Mode==0&&devices.Names.Any(n=>n.StartsWith("输入 · ")&&CaptureSource.SystemAudio(n.Substring("输入 · ".Length)))&&Tick("允许选择系统声音 · 仅按住发送，可能包含通话、通知和队友声音",systemArmed);
        foreach(var row in devices.Names.Where(n=>n.StartsWith("输入 · "))){
            string name=row.Substring("输入 · ".Length);
            bool system=CaptureSource.SystemAudio(name);
            if(!CaptureSource.CanArm(name,system,!system||systemArmed,P.Mode))continue;
            if(G.Button((system?"确认分享系统声音 · ":"确认实体麦克风 ")+name+" · "+(P.Mode==2?(wide?"同意全局常开":"同意区域常开")+"，返回探索即发言":P.Mode==1?"授权单击切换":"授权按住发送"))){
                var ids=Enumerable.Range(0,64).Where(i=>WinMic.Name((uint)i)==name).ToArray();
                if(ids.Length!=1){audioNote="设备身份不唯一";return;}
                systemInput=system;deviceIndex=(uint)ids[0];approvedMic=name;audioNote="";mode=P.Mode;held=mode==2;
            }
        }
    }
    Task PressTalk(KeyCode key){
        if(mode==2||approvedMic==""||!MonoSingleton<InputSystemManager>.HasInstance)return Task.CompletedTask;
        var source=MonoSingleton<InputSystemManager>.Instance;
        if((areaKey?.Matches(source,key)==true||worldKey?.Matches(source,key)==true)&&VoiceAllowed(key)){
            bool same=key==TalkButton&&held;
            if(!same)Silence();
            wide=key==GlobalButton;held=mode==0||!same;
        }
        return Task.CompletedTask;
    }
    void Silence(){mic?.Dispose();mic=null;held=false;}
    void StopVoice(){
        if(approvedMic!="")CountEvent(LinkEvent.VoiceStop);
        Silence();systemInput=systemArmed=false;binding=0;approvedMic="";outputName="";listen=hearGlobal=false;areaKey?.Clear();worldKey?.Clear();
        foreach(var s in links.Values)DropAudio(s);
    }
    ScopedKey<InputSystemManager,KeyCode> NewTalkKey()=>new ScopedKey<InputSystemManager,KeyCode>((m,k)=>m.RegisterKeyDownEvent(k,PressTalk),(m,k)=>{if(m)m.UnRegisterKeyDownEvent(k,PressTalk);});
    bool Receiver(Seat s)=>Ready(s)&&(wide?(s.flags&32)!=0:s.hears&&LocalTo(s));
    bool Listening(bool global)=>!muted&&P.Voice&&Application.isFocused&&(global?P.Global&&hearGlobal:P.Area&&listen);
    void AudioTick(){
        if(!P.Voice||!Application.isFocused){StopVoice();return;}
        if(outputName!=""&&Now>=checkOutput){
            checkOutput=Now+.5f;if(WinSpeaker.Name(outputIndex)!=outputName){StopVoice();audioNote="输出设备已变更，已撤权";return;}
        }
        foreach(var s in links.Values){
            if(!Listening(s.global)||!Ready(s)||!s.global&&!LocalTo(s)||Now-s.spoke>1){if(s.audio||s.spoke>=0)DropAudio(s);continue;}
            if(s.speaker?.Busy==true||s.audio&&s.audio.isPlaying)continue;
            var frame=s.jitter.Take(Now);if(frame!=null)PlayFrame(s,frame);
        }
        if(approvedMic=="")return;
        if(P.Mic=="无"||P.Mode!=mode||!MonoSingleton<InputSystemManager>.HasInstance){StopVoice();return;}
        if(Now>=nextDeviceCheck){
            nextDeviceCheck=Now+.5f;
            if(WinMic.Name(deviceIndex)!=approvedMic||!CaptureSource.CanArm(approvedMic,systemInput,true,mode)){StopVoice();return;}
        }
        if(!ToolScope()||Editing()||Composing()){
            if(mic!=null||!visible&&mode==2&&!SettingsOpen)StopVoice();
            else if(mode!=2)Silence();
            areaKey?.Clear();worldKey?.Clear();return;
        }
        var input=MonoSingleton<InputSystemManager>.Instance;
        if(mode!=2){
            areaKey??=NewTalkKey();worldKey??=NewTalkKey();
            if(VoiceAllowed(Regional))areaKey.Bind(input,Regional);else areaKey.Clear();
            if(VoiceAllowed(GlobalButton))worldKey.Bind(input,GlobalButton);else worldKey.Clear();
        }
        if(!held||mode==0&&!Input.GetKey(TalkButton)){Silence();return;}
        if(!(mode==2?AllowPin(TalkButton):VoiceAllowed(TalkButton))||!links.Values.Any(Receiver)){
            if(mode==2&&mic!=null){StopVoice();return;}
            if(mic!=null||mode!=2)Silence();
            return;
        }
        if(mic==null){mic=new WinMic(deviceIndex,approvedMic,systemInput,mode);cutoff=Now+30;lastFrame=Now;}
        if(mode!=2&&Now>=cutoff||Now-lastFrame>1){StopVoice();return;}
        var block=mic.Poll();
        if(block==null)return;
        lastFrame=Now;Speech.Decode(block,out level);
        foreach(var s in links.Values.Where(Receiver).ToArray())Send(s,wide?'G':'V',block);
    }
    void DropAudio(Seat s){
        if(s.audio){s.audio.Stop();Destroy(s.audio);}
        if(s.clip)Destroy(s.clip);
        s.speaker?.Dispose();s.speaker=null;s.audio=null;s.clip=null;s.spoke=-10;s.jitter.Reset();
    }
    void Playback(Seat s,string body,bool global){
        if(!Listening(global)||Now-s.spoke<.035f)return;
        if(s.global!=global)DropAudio(s);
        s.global=global;s.spoke=Now;s.jitter.Add(body,Now);
    }
    void PlayFrame(Seat s,string body){
        if(outputName!=""){
            s.speaker??=new WinSpeaker(outputIndex,outputName);
            s.speaker.Play(Speech.Decode(body,out s.peak));return;
        }
        if(!s.audio){
            s.audio=gameObject.AddComponent<AudioSource>();s.audio.playOnAwake=false;s.audio.volume=.5f;
            s.clip=AudioClip.Create("MoonLink.Voice",Speech.Samples,1,8000,false);s.audio.clip=s.clip;
        }
        var samples=Speech.Decode(body,out s.peak);
        if((bool)typeof(AudioClip).GetMethod("SetData",new[]{typeof(float[]),typeof(int)}).Invoke(s.clip,new object[]{samples,0}))s.audio.Play();
    }
    int IconTarget(Seat s)=>s.global?P.GlobalTarget:P.AreaTarget;
    int IconSize(Seat s)=>Mathf.Clamp(s.global?P.GlobalSize:P.AreaSize,12,80);
    void VoiceSpan(string id){
        var s=links.Values.FirstOrDefault(t=>t.id==id&&Now-t.spoke<.35f&&(IconTarget(t)&2)!=0);
        if(s==null)return;
        int size=IconSize(s);
        G.Label("",GUIStyle.none,G.Width(size),G.Height(size));var r=GUILayoutUtility.GetLastRect();
        Meter(r.x,r.y,size,s.global?P.GlobalEffect:P.AreaEffect,true,s.peak);
    }
    void SpeakingRows(){
        foreach(var s in links.Values)if(Now-s.spoke<.35f&&(IconTarget(s)&2)!=0&&!history.Rows.Any(r=>r.Last&&r.Id==s.id&&r.Alpha(Now,detail)>0)){
            G.BeginHorizontal();ChatPortrait(new History.Line{Last=true,Id=s.id},28);VoiceSpan(s.id);
            var style=Label();style.normal.textColor=Color.white;
            G.Label(Who(s.id)+(s.global?" · 全局":" · 区域"),style);G.EndHorizontal();
        }
    }
    void ShowVoice(float w,float h){
        if(mic!=null){
            if(GUI.Button(new Rect(w/2-165,4,330,32),(wide?"全局":"区域")+(systemInput?"系统声音":"麦克风")+"正在发送 · 点击停止并撤权")){StopVoice();return;}
            int size=Mathf.Clamp(P.Size,12,80);
            if(P.Icon!=0){
                if(P.Position==2&&Now>=anchorDue&&((IToolWorld)this).Context(out _,out var id,out var room)){anchorDue=Now+.4f;((IToolWorld)this).Members(room,id).ToArray();}
                Meter(P.Position==3?(w-size)*P.IconX/1000:P.Position==0?(w-size)/2:P.Position==2?memberAnchor.x:32,
                    P.Position==3?(h-size)*P.IconY/1000:P.Position==0?h-size-30:P.Position==1?80:memberAnchor.y+(P.Pocket?34:0),size,P.SelfEffect,P.Icon==1,level);
            }
        }
        foreach(var s in links.Values)if(Now-s.spoke<.35f&&(IconTarget(s)&1)!=0&&LocalTo(s)&&Camera.main){
            var role=CoreHelper.GetTarRoleEntity(s.id);
            if(role==null||!role.gameObject.activeInHierarchy||!role.GetComponentsInChildren<Renderer>(false).Any(r=>r&&r.isVisible))continue;
            var pos=Camera.main.WorldToScreenPoint(role.transform.position+Vector3.up*2);
            int size=IconSize(s);
            if(pos.z>0)Meter(pos.x-size/2,h-pos.y-size,size,s.global?P.GlobalEffect:P.AreaEffect,true,s.peak);
        }
    }
#else
    void StopVoice(){}
    void VoiceSpan(string id){}
    void SpeakingRows(){}
    void ShowVoice(float w,float h){}
    void VoiceSettings()=>Text("本地构建无语音收发");
#endif
}
}
