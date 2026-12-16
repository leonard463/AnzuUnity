using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public partial class Yamate
{
    [Serializable] class VisitNote {
        public string at,text,voice;
        public Vector3 point;
        public float yaw,pitch,facing;
        public bool coast,night;
    }
    List<VisitNote> journal=new();
    int logPage;
    int LastLogPage=>(journal.Count-1)/4;
    void Note(string caption,string line=""){
        var s=Snapshot();
        journal.Insert(0,new VisitNote{
            at=DateTime.Now.ToString("HH:mm"),text=caption,voice=line,point=s.position,
            yaw=s.yaw,pitch=s.pitch,facing=s.facing,coast=s.coast,night=s.night
        });
        if(journal.Count>40)journal.RemoveAt(40);
    }
    void Revisit(VisitNote note){
        var s=Snapshot();
        s.position=note.point;s.coast=note.coast;s.night=note.night;
        s.facing=note.facing;s.yaw=note.yaw;s.pitch=note.pitch;
        BeginWalk(s);
    }
    void LogPage(int pageNumber){
        logPage=Mathf.Clamp(pageNumber,0,LastLogPage);
        Panels(History);
    }
    void ScrollLog(){
        if(Input.mouseScrollDelta.y>0||Input.GetKeyDown(KeyCode.PageUp))LogPage(logPage-1);
        if(Input.mouseScrollDelta.y<0||Input.GetKeyDown(KeyCode.PageDown))LogPage(logPage+1);
    }
    void Backlog(){
        Backdrop("Paper",Art("extra_bgm_bg_base"));
        var centre=Picture(window,"Log",Art("backlog_base_base"),206,83,846,527);
        centre.uvRect=new Rect(154/1280f,0,972/1280f,1);
        Layer("backlog_uframe");Layer("backlog_dframe");ArtButton("config_back",Back);
        var mint=new Color(.78f,1,.86f);var milk=new Color(1,.97f,.87f);
        for(int i=0;i<4&&logPage*4+i<journal.Count;i++){
            var note=journal[logPage*4+i];int y=98+i*132;
            if(note.voice!="")ArtButton("backlog_action",()=>Voice(note.voice),false,Box(window,"Listen"+i,86,y+18,33,49));
            ArtButton("backlog_jump",()=>Confirm("回到记录中的地点和时段吗？",()=>Revisit(note)),
                false,Box(window,"Visit"+i,143,y+18,33,49));
            string location=note.coast?"伊豆 · 爪木埼":"横滨 · 山手";
            Label(window,note.at+"     /     "+location+"    "+(note.night?"夜晚":"白天"),262,y,700,31,15,milk);
            Label(window,"「"+note.text+"」",251,y+34,738,43,20,mint);
            if(i<3)Bar(window,259,y+116,742,1,new Color(1,.87f,.62f,.27f));
        }
        var prev=ArtButton("backlog_pageup",()=>LogPage(logPage-1));
        var next=ArtButton("backlog_pagedown",()=>LogPage(logPage+1));
        if(logPage==0)DisableButton(prev);
        if(logPage==LastLogPage)DisableButton(next);
        var r=Area(window,"backlog_slider");Fill(r,Color.clear).raycastTarget=true;
        Picture(r,"Track",Art("backlog_slider_rail"),10,0,5,452);
        var track=Box(r,"Travel",11,20,3,412);
        var handle=Picture(track,"Position",Art("backlog_slider_normal"),0,0,0,40);
        handle.rectTransform.pivot=Vector2.one*.5f;
        var slider=r.gameObject.AddComponent<Slider>();
        slider.direction=Slider.Direction.TopToBottom;slider.handleRect=handle.rectTransform;
        slider.wholeNumbers=true;slider.maxValue=LastLogPage;slider.value=logPage;
        slider.onValueChanged.AddListener(v=>LogPage((int)v));
        Label(window,"巡礼记录     "+(logPage+1)+" / "+(LastLogPage+1),440,614,400,29,16,Ink,TextAnchor.MiddleCenter);
    }
}
