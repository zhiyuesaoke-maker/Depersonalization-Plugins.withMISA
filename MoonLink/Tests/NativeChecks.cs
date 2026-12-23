using System;
using System.Linq;
using System.IO;
using System.Reflection;
using System.Reflection.Emit;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;
using System.Collections.Generic;
using MoonLink;
// Metadata and call targets only. Never load assemblies from the game.
static class NativeChecks {
    static readonly Dictionary<ushort,OpCode> ops=typeof(OpCodes).GetFields(BindingFlags.Public|BindingFlags.Static)
        .Select(f=>(OpCode)f.GetValue(null)).ToDictionary(o=>unchecked((ushort)o.Value));
    static IEnumerable<string> Calls(PEReader pe,MetadataReader md,MethodDefinition method){
        if(method.RelativeVirtualAddress==0)yield break;
        var body=pe.GetMethodBody(method.RelativeVirtualAddress).GetILBytes();
        for(int i=0;i<body.Length;){
            int code=body[i++];if(code==254)code=0xfe00|body[i++];
            var op=ops[(ushort)code];
            if(op.OperandType==OperandType.InlineMethod||op.OperandType==OperandType.InlineField){
                EntityHandle h=MetadataTokens.EntityHandle(BitConverter.ToInt32(body,i));
                if(h.Kind==HandleKind.MethodSpecification)h=md.GetMethodSpecification((MethodSpecificationHandle)h).Method;
                if(h.Kind==HandleKind.MethodDefinition)yield return md.GetString(md.GetMethodDefinition((MethodDefinitionHandle)h).Name);
                if(h.Kind==HandleKind.MemberReference)yield return md.GetString(md.GetMemberReference((MemberReferenceHandle)h).Name);
            }
            i+=op.OperandType switch{
                OperandType.InlineNone=>0,
                OperandType.ShortInlineBrTarget or OperandType.ShortInlineI or OperandType.ShortInlineVar=>1,
                OperandType.InlineVar=>2,
                OperandType.InlineI8 or OperandType.InlineR=>8,
                OperandType.InlineSwitch=>4+4*BitConverter.ToInt32(body,i),
                _=>4
            };
        }
    }
    public static void Run(Action<bool,string> ok,PEReader pe,string root){
        var md=pe.GetMetadataReader();
        using var audio=new PEReader(File.OpenRead(Path.Combine(root,"UnityEngine.AudioModule.dll")));
        var am=audio.GetMetadataReader();
        ok(am.TypeDefinitions.Select(am.GetTypeDefinition).Single(t=>am.GetString(t.Name)=="AudioClip").GetMethods().Select(am.GetMethodDefinition).Any(m=>am.GetString(m.Name)=="SetData"&&Convert.ToHexString(am.GetBlobBytes(m.Signature))=="2002021D0C08"),"AudioClip.SetData(float[],int)");
        var types=md.TypeDefinitions.Select(md.GetTypeDefinition).ToArray();
        var names12=types.Select(t=>md.GetString(t.Name)).ToHashSet();
        ok(new[]{"CharacterBattleSkillFactory","CommonBattleEffectShowFactory","PartnerResFactory","MythicalItemResFactory","CareerResFactory","NetworkEmojiResFactory","TraitResFactory","BuffResFactory","ItemResFactory","RelationSkillResFactory"}.All(names12.Contains),"ten concrete publication factory types in target PE");
        ok(new[]{"UIDeckCardElement","UICharacterSpecailSkillInfoElement","UICharacterTraitInfoElement","UICharacterBaseTraitElement","UICharacterMythicalItemInfoElement","UIMythicalItemElement","UICareerSelectElement","PlaySoundData"}.All(names12.Contains),"native consumer and static sound types");
        var index=types.Single(t=>md.GetString(t.Name)=="__ModHookKeys");
        var payload=index.GetMethods().Select(md.GetMethodDefinition).Single(m=>md.GetString(m.Name)=="GetGzipBase64Payload");
        var il=pe.GetMethodBody(payload.RelativeVirtualAddress).GetILBytes();
        int load=Array.IndexOf(il,(byte)0x72);
        var text=md.GetUserString(MetadataTokens.UserStringHandle(BitConverter.ToInt32(il,load+1)&0xffffff));
        using var zip=new System.IO.Compression.GZipStream(new MemoryStream(Convert.FromBase64String(text)),System.IO.Compression.CompressionMode.Decompress);
        var table=new StreamReader(zip).ReadToEnd();
        ok(table.Contains("MOD_Entity_MultipleAreaNode::UpdateAreaState(GamePlayTag.EMultipleAreaCheckType,System.String,System.Int32,System.Int32,System.Single)"),"exact woven room hook in game registry");
        var node=types.Single(t=>md.GetString(t.Name)=="MOD_Entity_MultipleAreaNode");
        var area=node.GetMethods().Select(md.GetMethodDefinition).Single(m=>md.GetString(m.Name)=="UpdateAreaState"&&m.GetParameters().Count==5);
        var flow=Calls(pe,md,area).ToList();
        ok(flow.IndexOf("InvokePrefix")>=0&&flow.IndexOf("CheckPlayerCount")>flow.IndexOf("InvokePrefix")&&flow.IndexOf("_StartCountdown")>flow.IndexOf("CheckPlayerCount"),"game checks participants after prefix before countdown");
        var ns=types.Single(t=>md.GetString(t.Name)=="NetworkRequestSystem");
        var requestMethods=ns.GetMethods().Select(md.GetMethodDefinition).Select(m=>md.GetString(m.Name)).ToArray();
        ok(new[]{"IsClientRequestClosed","TryGetClientRequestElapsed","RecordClientRequestElapsed"}.All(requestMethods.Contains),"native request clock and closure metadata");
        var request=types.Single(x=>md.GetString(x.Name)=="UIRequestElement");
        var machine=request.GetNestedTypes().Select(md.GetTypeDefinition).Single(t=>md.GetString(t.Name).StartsWith("<OnButtonClick>"));
        var decision=machine.GetMethods().Select(md.GetMethodDefinition).Single(m=>md.GetString(m.Name)=="MoveNext");
        var requestCalls=Calls(pe,md,decision).Distinct().ToArray();
        Console.WriteLine("REQUEST IL "+string.Join(",",requestCalls));
        ok(new[]{"GetLocalRequestRoleKey","CanExploreForRequest","set_interactable","NetworkSyncMethod"}.All(requestCalls.Contains),"native request context, action gate and response");
        var player=types.Single(t=>md.GetString(t.Name)=="BattlePlayerRole");
        var actions=player.GetNestedTypes().Select(md.GetTypeDefinition).SelectMany(t=>t.GetNestedTypes()).Select(md.GetTypeDefinition)
            .Where(t=>md.GetString(t.Name).StartsWith("<<GetOptions>")).SelectMany(t=>t.GetMethods()).Select(md.GetMethodDefinition)
            .Where(m=>md.GetString(m.Name)=="MoveNext").SelectMany(m=>Calls(pe,md,m)).Distinct().ToArray();
        Console.WriteLine("OPTION "+string.Join(",",actions));
        ok(new[]{"PlayerRequestItem","PlayerGiveItem","RequestJoinTeam"}.All(actions.Contains),"real player option callbacks to trade and team");
        foreach(var t in types.Where(t=>new[]{"NetworkTeamSystem","NetworkTradeSystem","MOD_Entity_PlayerRole","UIItemElement","HUDBuffElement","UIItemManagementBuffElement","UINetVotePanel"}.Contains(md.GetString(t.Name)))){
            foreach(var inner in t.GetNestedTypes().Select(md.GetTypeDefinition)){
                var name=md.GetString(inner.Name);
                if(!new[]{"<UpdateBuffShow>","<UpdateItem","<PlayerGiveItem>","<PlayerRequestItem>","<RequestJoinTeam>","<TrySyncVoteAsync>","<ActionElementOption>"}.Any(prefix=>name.StartsWith(prefix)))continue;
                var move=inner.GetMethods().Select(md.GetMethodDefinition).FirstOrDefault(m=>md.GetString(m.Name)=="MoveNext");
                if(move.Equals(default(MethodDefinition)))continue;
                Console.WriteLine("AUTH "+md.GetString(t.Name)+"."+name+" "+string.Join(",",Calls(pe,md,move).Distinct()));
            }
        }
        foreach(string scope in new[]{"UIDrawPanel","DrawMgr"}){
            var t=types.Single(x=>md.GetString(x.Name)==scope);
            foreach(var inner in t.GetNestedTypes().Select(md.GetTypeDefinition)){
                var name=md.GetString(inner.Name);
                if(!name.StartsWith("<SendCompletedStrokeToClientsAsync>")&&!name.StartsWith("<ServerAddStroke>")&&!name.StartsWith("<InvokeServerAddStroke>"))continue;
                var move=inner.GetMethods().Select(md.GetMethodDefinition).Single(m=>md.GetString(m.Name)=="MoveNext");
                var targets=Calls(pe,md,move).Distinct().ToArray();
                Console.WriteLine("STATIC "+scope+"."+name+" "+string.Join(",",targets.Where(s=>s.Contains("Stroke")||s.Contains("PlayerId")||s.Contains("Host")||s.Contains("Server")||s.Contains("Network"))));
            }
        }
        foreach(string name in new[]{"System.IO.Compression","System.Net.Http"}){
            var file=Path.Combine(root,name+".dll");
            if(!File.Exists(file))continue;
            using var stream=File.OpenRead(file);
            using var meta=new PEReader(stream,PEStreamOptions.LeaveOpen);
            var asm=meta.GetMetadataReader().GetAssemblyDefinition();
            stream.Position=0;
            Console.WriteLine("GAME COPY "+name+" "+asm.Version+" SHA256 "+Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(stream)));
        }
        foreach(var r in md.AssemblyReferences.Select(md.GetAssemblyReference)){
            var name=md.GetString(r.Name);
            if(name=="System.IO.Compression"||name=="System.Net.Http")Console.WriteLine("GAME REQUIRES "+name+" "+r.Version);
        }
        var panel=types.Single(t=>md.GetString(t.Name)=="UIDrawPanel");
        var methods=panel.GetMethods().Select(md.GetMethodDefinition).Where(m=>(m.Attributes&MethodAttributes.MemberAccessMask)==MethodAttributes.Public)
            .Select(m=>md.GetString(m.Name)).ToArray();
        ok(new[]{"SetPenMode","SetEraserMode","SetDeleteStrokeMode","OnBeginDrag","OnDrag","OnEndDrag","SetBrushRadius","ResetCanvasView"}.All(methods.Contains),"native draw public API");
    }
    public static void Plugin(Action<bool,string> ok,PEReader pe,MetadataReader md,bool pair){
        var panel=md.TypeDefinitions.Select(md.GetTypeDefinition).Single(t=>md.GetString(t.Name)=="Panel"&&md.GetString(t.Namespace)=="MoonLink");
        string[] Invokes(string name)=>Calls(pe,md,panel.GetMethods().Select(md.GetMethodDefinition).Single(m=>md.GetString(m.Name)==name)).ToArray();
        ok(Invokes("DrawChat").Contains("FlowText")&&Invokes("SubmitCommand").Contains("Push")&&Invokes("Update").Contains("Pump"),"single chat stream and update pump");
        ok(Invokes("OnGUI").Contains("Gear")&&Invokes("Update").Contains("FocusMember")&&Invokes("OnGUI").Contains("MenuTabs"),"native settings anchors and team focus");
        if(pair){
            ok(Invokes("AssetSettings").Contains("IndexFactories")&&Invokes("IndexFactories").Contains("TryFindQuiet")&&Invokes("AssetTick").Contains("FillMissing")&&Invokes("AssetTick").Contains("Walk"),"real factories and display fallback");
            ok(Invokes("SendWhisper").Contains("Track")&&Invokes("Incoming").Contains("Matches")&&Invokes("Incoming").Contains("Confirm")&&Invokes("TickLink").Contains("Expire"),"private seat binding and receipt lifecycle");
            ok(Invokes("AcceptAsset").Contains("MatchesFrame")&&Invokes("Incoming").Contains("StoreAsset")&&Invokes("FillMissing").Contains("Masked"),"factory descriptor, cache and mask guard");
            ok(new[]{"GetOptions","CheckLock","UnitOccupancyBussy","Invoke","HostAllows","LocalTo"}.All(Invokes("RunChoice").Contains)&&Invokes("AcceptInvite").Contains("Decide"),"native unguided options, participant gates and invitation response");
            ok(Invokes("Incoming").Contains("Tail")&&Invokes("Incoming").Contains("Next")&&Invokes("BoardTick").Contains("Pixels"),"checkpoint and board media consent in runtime");
            ok(Invokes("AssetTick").Contains("ForgetCatalog")&&Invokes("Incoming").Contains("CatalogLease")&&Invokes("FillMissing").Contains("FillLabels"),"catalog lease, labels and cache cleanup");
            ok(Invokes("VoiceSettings").Contains("CanArm")&&Invokes("AudioTick").Contains("CanArm"),"input source consent at UI and runtime");
            ok(new[]{"CharacterBattleSkillData","CommonBattleEffectShowList","EffectShows","AudioClip","RelationFactory","PartnerFactory","NetworkEmojiResFactory","MythicalFactory","CareerFactory","TraitFactory"}.All(Invokes("IndexFactories").Contains),"compiled UGC field reads for skill, audio, emoji and labels");
            ok(Invokes("FillMissing").Contains("Image_Item")&&Invokes("FillLabels").Contains("Text_UnSelectedName")&&Invokes("AssetSettings").Contains("Audition"),"native item / trait UI and opted-in playback");
            ok(Invokes("Incoming").Contains("Accept")&&Invokes("Incoming").Contains("Bound")&&Invokes("Incoming").Contains("LeaveSeat")&&Invokes("TickLink").Contains("Issue"),"seat binding in native callback");
            ok(Invokes("LateUpdate").Contains("FollowFrames")&&Invokes("FollowFrames").Contains("CurSpriteConfig"),"native animation frame consumption");
            ok(Invokes("InstallRule").Contains("Register")&&Invokes("BeforeArea").Contains("RuleReady")&&Invokes("ReleaseRule").Contains("UnregisterOwner"),"host hook and cleanup");
        }
        if(pair)ok(Invokes("Pump").Contains("BoardTick")&&Invokes("Pump").Contains("AssetTick")&&Invokes("Incoming").Contains("UpdateBook")&&Invokes("Incoming").Contains("AssetMessage")&&Invokes("AudioTick").Contains("Poll"),"entry pump to room journal, assets and microphone");
        if(pair)ok(Invokes("Incoming").Contains("Forward")&&Invokes("Incoming").Contains("Playback")&&Invokes("Incoming").Contains("ReceiveBoard")&&Invokes("Pump").Contains("AudioTick"),"runtime routing / audio / board bindings");
        ok(Invokes("Update").Contains("SyncInline")&&Invokes("Update").Contains("RefreshHistory")&&Invokes("RefreshHistory").Contains("Merge"),"Update merges real requests into history");
        ok(Invokes("OnGUI").Contains("DrawChat")&&Invokes("DrawChat").Contains("InlineText")&&Invokes("DrawChat").Contains("Alpha"),"OnGUI -> DrawChat -> InlineText with fade");
        ok(Invokes("Decide").Contains("Resolve")&&Invokes("Decide").Contains("Claim")&&Invokes("Decide").Contains("Invoke"),"recheck, claim and native click");
        
        var refs=md.AssemblyReferences.Select(md.GetAssemblyReference).Select(r=>md.GetString(r.Name)+"@"+r.Version).ToArray();
        Console.WriteLine("PLUGIN REFS "+string.Join(" ",refs));
        ok(!refs.Any(n=>n.StartsWith("System.IO.Compression@")||n.StartsWith("System.Net.Http@")),"no direct dependency on conflicted assemblies");
        var methods=md.MemberReferences.Select(md.GetMemberReference).Select(m=>md.GetString(m.Name)).ToArray();
        ok(new[]{"RegisterHandler","UnregisterHandler","SendToClient","SendToServer"}.All(name=>methods.Contains(name)==pair)&&!methods.Contains("BroadcastToClients"),"manifest and directed channel");
        var defs=md.MethodDefinitions.Select(md.GetMethodDefinition).Select(m=>md.GetString(m.Name)).ToArray();
        ok(!defs.Contains("DrawCard")&&new[]{"InlineText","SyncInline","Merge","Decide"}.All(defs.Contains),"inline request build, no separate card");
        ok(!methods.Contains("RespondToRequest")&&!methods.Contains("RecordTransportPacket")&&!methods.Contains("StartTimerAsync"),"no direct response or capture");
        ok(new[]{"Button_Agree","Button_Refuse","Text_CheckResult","Text_Latency","PlayerDatas","TaskChainElementList","CanPlayerControlBattleRole"}.All(methods.Contains),"native HUD bindings");
        ok(new[]{"SetPenMode","SetDeleteStrokeMode","SetBrushRadius","ResetCanvasView","OnBeginDrag","OnEndDrag"}.All(methods.Contains),"plugin wired to native tool calls");
        ok(new[]{"add_onValueChanged","get_onValueChanged"}.Any(methods.Contains)&&methods.Contains("get_onSubmit")&&methods.Contains("SetTextWithoutNotify")&&methods.Contains("TryExitDetailChatByShortcut"),"command field and team UI references");
        ok(new[]{"get_UINetSimpleChatListElement","get_content","set_alpha","GetOSInstalledFontNames","CreateDynamicFontFromOSFont"}.All(methods.Contains),"native list and system font references");
        ok(!new[]{"ServerRequestJoinTeam","RequestJoinTeam","ServerLeaveTeam","LeaveTeam","RequestTeamCaptain","ServerSetCaptain","ClientToServerCommonEventTriggerRpc"}.Any(methods.Contains),"no direct team mutation or RPC");
        ok(md.MemberReferences.Select(md.GetMemberReference).Where(m=>md.GetString(m.Name)=="set_position").All(m=>m.Parent.Kind==HandleKind.TypeReference&&md.GetString(md.GetTypeReference((TypeReferenceHandle)m.Parent).Name)=="PointerEventData"),"position setter only on pointer event data");
        ok(new[]{"RegisterKeyDownEvent","UnRegisterKeyDownEvent","BuildPlayerSnapshot","get_CurRoom","get_PlayerIds","Raycast"}.All(methods.Contains),"native input, room, roster and physics");
        ok(!new[]{"InvokeSetAbandoned","PlayerGiveItem","PlayerRequestItem","ServerSubmitPollSelection","ServerReceivePlayerEnterExitArea","ServerReceivePlayerEnterExitTemporaryMultipleArea"}.Any(methods.Contains),"no direct vote, trade or area requests");
        ok(!new[]{"SetVectorStrokeAuthorId","ServerAddStroke","InvokeServerAddStroke","ClientAddStroke","DeserializeVectorStrokeRecords","SendChatMessageInGame","SendChatMessageInRoom"}.Any(methods.Contains),"no direct author, document or message injection");
    }
}
