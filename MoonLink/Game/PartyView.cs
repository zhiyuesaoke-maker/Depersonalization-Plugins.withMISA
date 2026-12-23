using System;
using System.Linq;
using System.IO;
using UnityEngine;
using MOD;
using Game;
using MultiplayerNetwork;
namespace MoonLink {
public sealed partial class Panel {
    readonly LinkReport report=new LinkReport();
    void CountEvent(LinkEvent e){if(P.Diagnostics)report.Add(e);}
    Vector2 partyScroll;
    bool collapsed;
    void PartySettings(){
        Text("只读原版已显示的记录 · 离房清空 · 独立开关");
        P.TeamStatus=Tick("队友状态 · 房主、连接、等待与加载",P.TeamStatus);
        P.Navigation=Tick("队友导航 · 打开原生大地图查看方向，点击追踪",P.Navigation);
        P.DiceLog=Tick("公开掷骰 · 最近 100 条界面结果",P.DiceLog);
        if(P.DiceLog){Text("筛选公开记录（只在本次会话）");query=G.TextField(query,32);}
        P.Tasks=Tick("任务与线索 · 点击切换本机标记",P.Tasks);
        P.BattleHud=Tick("战斗辅助 · 本机行动与准备",P.BattleHud);
        if(P.BattleHud)P.TurnTone=Tick("可选行动时短音",P.TurnTone);
        P.Diagnostics=Tick("联机诊断 · 最近 120 次数字摘要",P.Diagnostics);
        if(!P.Diagnostics)report.Clear();
        if(P.Diagnostics){
            Text("不记录报文、姓名、房号或聊天。丢包和重传未知。");
            if(G.Button("导出 session-summary.csv 和 link-counts.csv",G.Height(30))){
                try{
                    Directory.CreateDirectory(folder);
                    var path=Path.Combine(folder,"session-summary.csv");
                    if((File.GetAttributes(folder)&FileAttributes.ReparsePoint)!=0||File.Exists(path)&&(File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)throw new IOException();
                    var counters=Path.Combine(folder,"link-counts.csv");
                    if(File.Exists(counters)&&(File.GetAttributes(counters)&FileAttributes.ReparsePoint)!=0)throw new IOException();
                    File.WriteAllText(path,party.Export());File.WriteAllText(counters,report.Export());exportNote="已保存 · 计数仅本次诊断开启期间，关闭后清零";
                }catch(Exception){exportNote="导出失败";}
            }
            Text(exportNote);
        }
        Text("MC 聊天内显示组队请求，展开后可点红叉或绿勾，受原版权限限制。");
        LinkSettings();
    }
    void DrawParty(float w,float h){
        if(scopeId==""||SettingsOpen||!Application.isFocused)return;
        PairOverlay(w,h);
        if(!(P.TeamStatus||P.Navigation||P.DiceLog||P.Tasks||P.BattleHud||P.Diagnostics))return;
        var r=new Rect(Mathf.Max(4,w-308),64,300,collapsed?36:Mathf.Min(390,h-146));
        if(r.height<36)return;
        Fill(r,new Color(.98f,.99f,1,.94f));Fill(new Rect(r.x,r.y,4,r.height),blue);
        if(GUI.Button(new Rect(r.xMax-42,r.y+3,38,28),collapsed?"+":"−"))collapsed=!collapsed;
        GUI.Label(new Rect(r.x+12,r.y+4,244,30),"月联   /   联机",Label(17));
        if(collapsed)return;
        G.BeginArea(new Rect(r.x+10,r.y+34,r.width-18,r.height-40));
        partyScroll=G.BeginScrollView(partyScroll);
        void Row(string s)=>G.Label(s,Label(14));
        if(P.TeamStatus||P.Diagnostics)Row(diag);
        if(P.TeamStatus)foreach(var line in status)Row(line);
        if(P.BattleHud&&fight!="")Row("战斗  "+fight);
        if(P.Navigation){
            Row(tracked==""?"导航 · 原生地图内可追踪":"追踪  "+Who(tracked));
            foreach(var pair in areas)if(G.Button((tracked==pair.Key?"★ ":"")+Who(pair.Key)+" "+pair.Value,Label(15)))tracked=tracked==pair.Key?"":pair.Key;
            foreach(var signal in signals)Row(signal);
        }
        if(P.Tasks){
            Row("本人标记 · 点击切换，配对时尝试同步");
            foreach(var pair in publicTasks)if(G.Button("["+party.Mark(pair.Key)+"] "+pair.Value+PeerTask(pair.Key),Label(14))){party.Cycle(pair.Key);ShareTask(pair.Key);}
        }
        if(P.DiceLog){
            Row("可见骰点  "+party.Count+"   /   设置中筛选 "+query);
            foreach(var text in party.Find(query))Row(text);
        }
        G.EndScrollView();G.EndArea();
    }
}
}
