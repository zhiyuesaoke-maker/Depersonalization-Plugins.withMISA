using System;
using System.Linq;
using UnityEngine;
namespace MoonLink {
public sealed partial class Panel {
#if PAIR
    BoardJournal mine=new BoardJournal();
    InkSurface mounted;
    float nextBoard;
    void ResetBoardState(){
        mine=new BoardJournal();mounted=null;nextBoard=0;
        foreach(var s in links.Values)ResetAuthor(s);
    }
    void ResetAuthor(Seat s){
        s.inbox.Forget("B");s.book=new BoardJournal();s.cursor=0;s.retry=0;
        if(surface){surface.authors.Remove(s.id);surface.SetVerticesDirty();}
        foreach(var x in overlays.ToArray())if(x&&x.Owner==s.id){overlays.Remove(x);Destroy(x.gameObject);}
    }
    void PublishInk(string body){
        if(realRoom==null)return;
        if(!mine.Append("I"+body,true))imageInfo="已达 384 条同步记录，后续仅本地";
    }
    void RememberGeometry(LocalPicture item,string body){
        if(realRoom==null)return;
        if(!mine.Append("B"+body,false)){imageInfo="批注或图片数量已达上限";return;}
        if(chosenBoard!=null&&!mine.Pixels.ContainsKey(item.Key))mine.Pixels[item.Key]=chosenBoard;
    }
    void RestoreImages(string id,BoardJournal book,bool local){
        foreach(var pair in book.Images){
            var item=local?overlays.Find(x=>x&&!x.Remote&&x.Key==pair.Key):FindArt(id,pair.Key);
            if(!item){ReceiveGeometry(id,pair.Value);item=FindArt(id,pair.Key);}
            if(!item)continue;
            if(local){item.Remote=false;item.Moved=ShareGeometry;}
            if(!item.HasPicture&&book.Pixels.TryGetValue(pair.Key,out var png)&&(local||media&&P.BoardImages))
                item.Init(Decode(png));
            item.Display(P.BoardImages&&(local||media),local&&editImages);
        }
    }
    void BoardTick(){
        if(!P.BoardEnabled){if(mine.Count>0||links.Values.Any(t=>t.book.Count>0))ResetBoardState();return;}
        if(roomKey==""||Now<nextBoard)return;
        nextBoard=Now+.09f;
        if(surface&&mounted!=surface){
            mounted=surface;
            if(mine.Count==0&&surface.authors.TryGetValue("",out var before)&&before.Sheet.Items.Count!=0){
                imageInfo="入会前草稿不参与共享";surface.authors.Remove("");
            }
            surface.authors[""]=mine.Layer;surface.SetVerticesDirty();
            RestoreImages("",mine,true);
        }
        foreach(var t in links.Values.ToArray()){
            if(!Ready(t)||!LocalTo(t)){
                if(t.book.Count!=0||t.cursor!=0)ResetAuthor(t);
                continue;
            }
            if((t.flags&16)==0)continue;
            bool pixels=Checkpoint.Pixels(t.flags)&&Checkpoint.Pixels(Capabilities);
            if(!pixels){
                t.inbox.Forget("B");t.book.Pixels.Clear();
                foreach(var image in overlays)if(image&&image.Remote&&image.Owner==t.id&&image.HasPicture){image.Init(null);image.Display(false,false);}
            }
            if(surface&&!surface.authors.ContainsKey(t.id)){
                surface.authors[t.id]=t.book.Layer;surface.SetVerticesDirty();
            }
            if(surface)RestoreImages(t.id,t.book,false);
            if(Now>=t.retry){
                if(t.cursor<mine.Count)Send(t,'N',mine.Record(t.cursor));
                else Send(t,'J',mine.Cursor);
                t.retry=Now+(t.cursor<mine.Count?.65f:2f);
            }
            if(pixels&&Now>=t.askImage){
                var key=t.book.Images.Keys.FirstOrDefault(k=>!t.book.Pixels.ContainsKey(k));
                if(key!=null){Send(t,'D',key);t.askImage=Now+10;}
            }
        }
    }
    void UpdateBook(Seat t,char op,string body){
        if(!P.BoardEnabled||(t.flags&16)==0)return;
        if(op=='D'){
            if(Checkpoint.Pixels(Capabilities)&&Checkpoint.Pixels(t.flags)&&t.queue.Count<4&&mine.Pixels.TryGetValue(body,out var bytes)&&!t.queue.Any(x=>x.Key==body))
                t.queue.Enqueue(new Parcel("B",bytes,body));
            return;
        }
        if(!BoardJournal.Parse(body,op!='N',out var epoch,out var n,out var entry))return;
        if(op=='Y'){
            if(epoch==mine.Epoch&&n<=mine.Count&&t.cursor!=n){t.cursor=n;t.retry=0;}
            return;
        }
        if(t.book.Epoch!=epoch){
            if(n==0&&op=='J'){if(t.book.Count>0)ResetAuthor(t);return;}
            if(op=='N'&&n==0){ResetAuthor(t);}
            else {Send(t,'Y',epoch+":0");return;}
        }
        if(op=='N'&&t.book.Receive(body)){
            if(surface){
                surface.authors[t.id]=t.book.Layer;surface.SetVerticesDirty();
                if(entry[0]=='B')ReceiveGeometry(t.id,entry.Substring(1));
                if(entry[0]=='X'){
                    var x=FindArt(t.id,entry.Substring(1));
                    if(x){overlays.Remove(x);Destroy(x.gameObject);}
                }
            }
        }
        Send(t,'Y',t.book.Cursor);
    }
    void RemoveLast(){
        var item=overlays.LastOrDefault(x=>x&&!x.Remote);
        if(!item)return;
        if(item.Key!=null&&mine.Images.ContainsKey(item.Key)&&!mine.Append("X"+item.Key,false))return;
        overlays.Remove(item);Destroy(item.gameObject);
    }
#else
    void PublishInk(string body){}
    void RememberGeometry(LocalPicture item,string body){}
    void RemoveLast(){var item=overlays.LastOrDefault(x=>x);if(item){overlays.Remove(item);Destroy(item.gameObject);}}
#endif
}
}
