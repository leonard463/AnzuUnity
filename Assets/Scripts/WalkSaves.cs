using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;

public partial class Yamate
{
    [Serializable] class WalkSave {
        public Vector3 position;
        public float facing,yaw,pitch,range;
        public bool coast,night,uniform,barefoot,opened;
        public int pose,mood;
        public string stamp,thumb;
        public List<VisitNote> visits;
    }
    readonly List<Texture2D> localImages=new();
    int slotPage;
    string dataRoot;
    void OpenJournal(){
        dataRoot=Application.persistentDataPath;
        var old=Path.Combine(Path.GetDirectoryName(dataRoot),"Anzu Yokohama");
        if(Directory.Exists(Path.Combine(old,"Walks"))||Directory.Exists(Path.Combine(old,"Photos")))dataRoot=old;
        if(checking)dataRoot=Path.Combine(Path.GetDirectoryName(Application.consoleLogPath),"CheckSaves",DateTime.Now.ToString("yyyyMMdd-HHmmss-fff"));
        Directory.CreateDirectory(Path.Combine(dataRoot,"Walks"));
    }
    string SavePath(int slot)=>Path.Combine(dataRoot,"Walks",slot switch {-1=>"continue",0=>"quick",_=>slot.ToString("00")}+".json");
    bool HasSlot(int slot)=>File.Exists(SavePath(slot));
    WalkSave ReadSlot(int slot)=>JsonUtility.FromJson<WalkSave>(File.ReadAllText(SavePath(slot)));
    WalkSave Snapshot()=>new(){
        position=activity=="ladder"?returnPoint:pos,facing=actor.transform.eulerAngles.y,
        yaw=photo||scope?oldYaw:yaw,pitch=photo||scope?oldPitch:pitch,range=range,
        coast=coast,night=night,uniform=actor.uniform,barefoot=actor.barefoot,opened=opened,
        visits=journal,pose=pose,mood=mood,stamp=DateTime.Now.ToString("yyyy.MM.dd   HH:mm")
    };
    void Remember()=>File.WriteAllText(SavePath(-1),JsonUtility.ToJson(Snapshot()));
    void OnApplicationQuit(){
        if(!titleMode&&!Application.isBatchMode)Remember();
    }
    void BeginWalk(WalkSave data){
        if(titleMode)resumeLock=!checking;
        titleMode=false;hidden=grid=false;
        voice.Stop();night=data?.night??false;opened=data?.opened??false;
        door.localRotation=Quaternion.Euler(0,opened?87.66f:0,0);
        actor.uniform=data?.uniform??false;actor.barefoot=data?.barefoot??false;actor.Dress();
        Home(data?.coast??false);
        if(data!=null){
            Warp(data.position);actor.transform.rotation=Quaternion.Euler(0,data.facing,0);
            yaw=data.yaw;pitch=data.pitch;range=data.range;mood=data.mood;pose=data.pose;
            Orbit();
        }
        journal=data?.visits??new List<VisitNote>();
        if(data==null)Note("从山手公园的樱花喷泉出发。");
        bubble.alpha=0;Panels(Walk);
    }
    Texture2D LoadImage(byte[] bytes){
        var t=new Texture2D(2,2,TextureFormat.RGB24,false);
        t.LoadImage(bytes,true);localImages.Add(t);return t;
    }
    string Thumbnail(){
        var target=RenderTexture.GetTemporary(384,216,24,RenderTextureFormat.ARGB32);
        var previous=cameraRig.targetTexture;var active=RenderTexture.active;
        canvas.enabled=false;
        cameraRig.targetTexture=target;cameraRig.Render();
        RenderTexture.active=target;
        var tex=new Texture2D(384,216,TextureFormat.RGB24,false);
        tex.ReadPixels(new Rect(0,0,384,216),0,0);tex.Apply();
        cameraRig.targetTexture=previous;RenderTexture.active=active;
        RenderTexture.ReleaseTemporary(target);canvas.enabled=true;
        string result=Convert.ToBase64String(tex.EncodeToJPG(91));Destroy(tex);return result;
    }
    void StoreSlot(int slot){
        void Write(){
            var data=Snapshot();data.thumb=Thumbnail();
            File.WriteAllText(SavePath(slot),JsonUtility.ToJson(data));Remember();
            if(panel==Menu){Say("已快速保存");Panels(Walk);}else Panels(SavePage);
        }
        if(HasSlot(slot)&&panel!=Menu)Confirm("要覆盖这份散步记录吗？",Write);
        else Write();
    }
    void LoadSlot(int slot){
        var data=ReadSlot(slot);
        if(titleMode)BeginWalk(data);
        else Confirm("要读取这份散步记录吗？",()=>BeginWalk(data));
    }
    void SlotText(RectTransform r,WalkSave data,bool quick,int offset=0){
        int x=(quick?11:208)+offset,y=quick?130:14;
        Picture(r,"Thumbnail",LoadImage(Convert.FromBase64String(data.thumb)),9+offset,12+offset,192,108);
        Label(r,data.stamp,x,y,185,17,13,Ink);
        Label(r,data.coast?"伊豆  ·  爪木埼灯台":"横滨  ·  山手公园",x,y+21,190,21,16,Ink);
        Label(r,(data.night?"夜晚":"白天")+"     /     "+(data.uniform?"校服":"爱丽丝服"),x,y+48,187,21,14,Ink);
    }
    void Slots(){
        bool saving=panel==SavePage;
        string group=saving?"save":"load";
        FullPage(group+"_bg",group);
        for(int i=0;i<10;i++){
            int n=i;
            ArtButton("save_page"+(n+1).ToString("00"),()=>{slotPage=n;Panels(panel);},n==slotPage);
        }
        for(int i=0;i<=8;i++){
            bool quick=i==8;
            int slot=quick?0:slotPage*8+i+1;
            string key=quick?"save_data_q":"save_data0";
            var r=Area(window,quick?key:"save_data"+i);
            Picture(r,"Card",Art(key+"_normal"),0,0,r.sizeDelta.x,r.sizeDelta.y);
            bool used=HasSlot(slot);
            if(used)SlotText(r,ReadSlot(slot),quick);
            if(!quick)Label(r,slot.ToString("00"),359,10,36,20,12,Gold,TextAnchor.MiddleRight,true);
            if(saving||used)ArtButton(key+"_waku",()=>{
                if(saving)StoreSlot(slot);else LoadSlot(slot);
            },false,r);
        }
    }
}
