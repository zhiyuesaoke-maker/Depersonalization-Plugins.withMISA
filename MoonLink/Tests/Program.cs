using System;
using System.IO;
using System.Linq;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Collections.Generic;
using MoonLink;
class Mock:ICatalog {
    public IEnumerable<(string,string,bool,bool,bool?)> Mods(){yield return ("ugc.1","mock",true,false,null);}
    public IEnumerable<string> Factories(){yield return "ItemResFactory";}
}
class Program {
    static int n;
    static void Ok(bool condition,string title){
        if(!condition)throw new Exception(title);
        Console.WriteLine("PASS "+ ++n+" "+title);
    }
    static void Main(string[] args){
        var folder=Directory.CreateTempSubdirectory();
        try{
            var file=Path.Combine(folder.FullName,"preferences.txt");
            File.WriteAllText(file,"1\nNickname=昵称\n");
            var store=new Store(folder.FullName);var p=store.P;
            Ok(p.Alias=="昵称","migration");
            p.Hidden.Add(new Mock().Mods().Single().Item1);
            Ok(store.Save()&&new Store(folder.FullName).P.Hidden.Contains("ugc.1"),"atomic roundtrip");
            Ok(File.Exists(file+".bak"),"backup");
            var host=new HostChoice();
            host.Apply(store,Decision.Temporary,Policy.Automatic);
            Ok(host.Session==Policy.Automatic&&p.Strategy==Policy.Demand,"temporary");
            host.Apply(store,Decision.Local,Policy.Bulk);
            Ok(!host.Session.HasValue&&p.Strategy==Policy.Demand,"local");
            host.Apply(store,Decision.Save,Policy.Bulk);
            Ok(new Store(folder.FullName).P.Strategy==Policy.Bulk,"explicit save");
            File.WriteAllText(file,"99");
            Ok(!new Store(folder.FullName).Save()&&File.ReadAllText(file)=="99","future version retained");
            Ok(Preferences.ValidAlias(new string('x',39))&&!Preferences.ValidAlias(new string('x',40))&&!Preferences.ValidAlias("<b>"),"alias");
            var h=new History();
            for(int i=0;i<9;i++)h.Add("a","A","msg",false,1);
            Ok(h.Rows.Count(x=>x.Last)==1&&h.Rows[0].Alpha(1,false)<h.Rows[2].Alpha(1,false),"stack");
            Ok(h.Rows[8].Alpha(10,false)==0&&h.Rows[0].Alpha(10,true)==1,"history");
            var header=new byte[45];
            Convert.FromHexString("89504E470D0A1A0A0000000D4948445200000001000000010806").CopyTo(header,0);
            Ok(Picture.Header(header),"PNG header");
            header[20]=1;Ok(!Picture.Header(header)&&!Picture.Header(new byte[524288]),"pixel and byte limits");
            var png=Convert.FromHexString("89504e470d0a1a0a0000000d4948445200000001000000010802000000907753de0000000c49444154789c63606060000000040001f61738550000000049454e44ae426082");
            Ok(Picture.Valid(png),"PNG structural check");
            Picture.Install(folder.FullName,0,png);
            Picture.Install(folder.FullName,0,png);
            Ok(Picture.ReadFile(Path.Combine(folder.FullName,"avatar.png")).SequenceEqual(png),"local slot replace");
            var bad=png.ToArray();bad[44]^=1;
            Ok(!Picture.Valid(bad)&&!Picture.Valid(png.Take(50).ToArray())&&!Picture.Valid(png.Append((byte)1).ToArray()),"CRC/truncation/trailing bytes");
            try{Picture.Install(folder.FullName,0,bad);throw new Exception();}catch(InvalidDataException){}
            Ok(File.ReadAllBytes(Path.Combine(folder.FullName,"avatar.png")).SequenceEqual(png),"reject without replacement");
            try{Picture.Slot(13);throw new Exception();}catch(ArgumentOutOfRangeException){}
            Ok(Picture.Slot(12)=="sticker12.png","bounded slots");
            Ok(Preview.Include(false,true,2,0,2,false)&&!Preview.Include(false,true,2,0,3,false),"channel");
            Ok(Preview.Include(true,false,2,0,3,false)&&!Preview.Include(false,false,0,0,0,false),"room and hall");
            Ok(Preview.Include(false,true,2,0,3,true)&&Preview.Include(false,true,0,0,3,false),"notice and all");
            Ok(Preview.Focus(true,false,false,true)&&!Preview.Focus(true,true,false,true)&&!Preview.Focus(true,false,true,true),"focus guard");
            Ok(Preview.Position(-1,640,32)==0&&Preview.Position(320,640,32)==500&&Preview.Position(700,640,32)==1000,"clamp");
            var preview=new DevicePreview();
            preview.Refresh(false,()=>throw new Exception());
            Ok(!preview.Granted,"no automatic enumeration");
            preview.Refresh(true,()=>new[]{"mock"});
            Ok(preview.Granted&&preview.Names.Length==1,"mock devices");
            preview.Clear();Ok(!preview.Granted&&preview.Names.Length==0,"reset consent");
            BoardCases.Run(Ok,png,folder.FullName);
            InputCases.Run(Ok);
            ToolCases.Run(Ok,folder.FullName);
            CommandCases.Run(Ok);
            ConsentCases.Run(Ok);
            PartyCases.Run(Ok);
            MeshCases.Run(Ok,png);
            RelayCases.Run(Ok);
            RecoveryCases.Run(Ok,folder.FullName,png);
            FactoryCases.Run(Ok,folder.FullName);
            InlineCases.Run(Ok);
            var s=new Simulation(p);
            Ok(!new Offline().Available&&!s.Begin("r",1,true,true,false,true)&&!s.Begin("r",1,true,true,true,false),"deny");
            Ok(s.Begin("r",1,true,true,true,true)&&s.Request("i")&&!s.Request("i"),"queue");
            var bytes=new byte[]{2};
            var m=new Simulation.Resource{Room="r",Owner="ugc.1",Id="i",Version=2,Length=1,Kind=Media.Table,Type="policy",Hash=Simulation.Digest(bytes)};
            bool Receive()=>s.Accept(m,"i","r",2,bytes,1);
            Ok(!Receive(),"default deny");
            p.Types.Add("Table");p.Types.Add("Table:*");
            Ok(!Receive(),"excluded");
            p.Hidden.Clear();
            Ok(!s.Accept(m,"i","other",2,bytes,1)&&!s.Accept(m,"i","r",3,bytes,1),"session/version");
            Ok(!s.Accept(m,"i","r",2,new byte[]{1},1),"hash");
            Ok(Receive()&&s.Count==1&&!Receive(),"cache/replay");
            s.Cancel();Ok(!Receive()&&s.Count==0,"cancel");
            var budget=new Budget();Ok(budget.Take(16000,128,1)&&!budget.Take(1,128,1),"128 kbps");
            Ok(Simulation.Walk(new[]{"a"},x=>new[]{x,x+"a"}).Count()==128,"cycle bound");
            var v=new VoiceGate();
            Ok(!v.Start(p,Scope.Area,true,false,true,false,false,false),"no consent");
            Ok(!v.Start(p,Scope.Global,true,true,true,true,false,false),"loopback");
            p.Mode=2;Ok(!v.Start(p,Scope.Global,true,true,true,false,false,false),"always on");
            Ok(v.Start(p,Scope.Area,true,true,true,false,false,true),"mock only");
            v.Stop();Ok(!v.Active,"stop");
            if(args.Length>1){
                using var plugin=new PEReader(File.OpenRead(Path.Combine(args[1],"MoonLink.dll")));
                using var doc=System.Text.Json.JsonDocument.Parse(File.ReadAllText(Path.Combine(args[1],"mod.json")));
                var root=doc.RootElement;
                var md=plugin.GetMetadataReader();
                NativeChecks.Plugin(Ok,plugin,md,!root.GetProperty("clientOnly").GetBoolean());
                var entry=md.TypeDefinitions.Select(md.GetTypeDefinition).Single(t=>md.GetString(t.Namespace)+"."+md.GetString(t.Name)==root.GetProperty("entryType").GetString());
                Ok(md.GetString(md.GetAssemblyDefinition().Name)+".dll"==root.GetProperty("entryAssembly").GetString(),"manifest");
                var methods=entry.GetMethods().Select(md.GetMethodDefinition).Select(m=>md.GetString(m.Name)).ToList();
                Ok(methods.Contains("OnLoad")&&methods.Contains("OnUnload"),"entry lifecycle metadata");
                Ok(Directory.GetFiles(args[1],"*.dll").Length==1,"no bundled refs");
            }
            if(args.Length>0){
                using var pe=new PEReader(File.OpenRead(args[0]));
                var md=pe.GetMetadataReader();
                var sigs=md.MethodDefinitions.Select(md.GetMethodDefinition).Where(x=>md.GetString(x.Name)=="LoadImage")
                    .Select(x=>Convert.ToHexString(md.GetBlobBytes(x.Signature))).ToArray();
                Console.WriteLine(string.Join(" ",sigs));
                var rootDir=Path.GetDirectoryName(args[0]);
                using var game=new PEReader(File.OpenRead(Path.Combine(rootDir,"热更新目录","Project.Scripts.Runtime.dll")));
                var gm=game.GetMetadataReader();
                NativeChecks.Run(Ok,game,rootDir);
                var panel=gm.TypeDefinitions.Select(gm.GetTypeDefinition).Single(t=>gm.GetString(t.Name)=="UINetChatPanel");
                var fields=panel.GetFields().Select(gm.GetFieldDefinition).Select(f=>gm.GetString(f.Name)).ToArray();
                Ok(new[]{"_currentChannel","Button_Expression","InputFieldPro_DetailChat","IsOpen"}.All(fields.Contains),"game panel metadata");
                using var browser=new PEReader(File.OpenRead(Path.Combine(rootDir,"StandaloneFileBrowser.dll")));
                var bm=browser.GetMetadataReader();
                Ok(bm.MethodDefinitions.Select(bm.GetMethodDefinition).Any(m=>bm.GetString(m.Name)=="OpenFilePanel"),"picker metadata");
                Ok(sigs.Any(sig=>sig.StartsWith("000202")&&sig.EndsWith("1D05")),"static byte[] signature");
            }
        }finally{folder.Delete(true);}
    }
}
