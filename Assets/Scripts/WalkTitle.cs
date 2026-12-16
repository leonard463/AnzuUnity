using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public partial class Yamate
{
    RawImage landscape,dissolve;
    Text subtitle,edition;
    int season;
    float sceneTime;
    Texture2D Scenery(int index)=>Art("title_bg_"+(1+index)+"_base");
    void TitleScreen(){
        titleMode=true;sceneTime=0;
        landscape=Backdrop("Harbour",Scenery(season));
        dissolve=Backdrop("Evening",Scenery((season+1)%4));dissolve.color=Color.clear;
        Layer("title_title_logo");
        subtitle=Label(window,"杏 铃   ・   横 滨 散 步",440,262,400,28,16,Ink,TextAnchor.MiddleCenter);
        ArtButton("title_start",()=>BeginWalk(null));
        var resume=ArtButton("title_continue",()=>BeginWalk(ReadSlot(-1)));
        if(!HasSlot(-1))DisableButton(resume);
        ArtButton("title_load",()=>Panels(LoadPage));
        ArtButton("title_extra",OpenAlbum);
        ArtButton("title_config",()=>Panels(Config));
        ArtButton("title_exit",AskExit);
        edition=Label(window,"YAMATE  WALKS     /     "+Application.version,400,689,480,20,10,Ink,TextAnchor.MiddleCenter,true);
        Lettering(0);
    }
    void Lettering(float blend){
        Color At(int scene)=>scene==2?new Color(1,.978f,.90f):Ink;
        subtitle.color=edition.color=Color.Lerp(At(season),At((season+1)%4),blend);
    }
    static void DisableButton(CloverButton b){
        b.interactable=false;b.hover=null;
        b.gameObject.AddComponent<CanvasGroup>().alpha=.42f;
    }
    void SetScene(int step){
        season=(season+step+4)%4;sceneTime=0;
        landscape.texture=Scenery(season);dissolve.texture=Scenery((season+1)%4);
        dissolve.color=Color.clear;Lettering(0);
    }
    void TitleInput(){
        sceneTime+=Time.unscaledDeltaTime;
        float a=Mathf.SmoothStep(0,1,Mathf.InverseLerp(10,12,sceneTime));
        dissolve.color=new Color(1,1,1,a);Lettering(a);
        if(Input.GetKeyDown(KeyCode.LeftArrow))SetScene(-1);
        else if(sceneTime>=12||Input.GetKeyDown(KeyCode.RightArrow))SetScene(1);
        if(!EventSystem.current.currentSelectedGameObject){
            if(Input.GetKeyDown(KeyCode.DownArrow)||Input.GetKeyDown(KeyCode.UpArrow))
                window.Find("title_start").GetComponent<CloverButton>().Select();
            else if(Input.GetKeyDown(KeyCode.Return))BeginWalk(null);
        }
    }
    void AskExit()=>Confirm(titleMode?"要关闭游戏吗？":"保存当前位置并退出游戏吗？",()=>Application.Quit());
    void ToTitle(){
        Remember();voice.Stop();
        if(coast)Home(false);
        Panels(Title);
    }
    void Confirm(string question,Action confirm){
        EventSystem.current.SetSelectedGameObject(null);
        var below=window;
        dialog=Box(overlay,"Question",-640,-360,1280,720,.5f,.5f);
        var shade=Box(overlay,"Shade",0,0,0,0);shade.anchorMin=Vector2.zero;shade.anchorMax=Vector2.one;
        Fill(shade,new Color(.14f,.075f,.03f,.36f)).raycastTarget=true;
        dialog.SetAsLastSibling();
        window=dialog;
        Layer("dialog_window");
        Label(dialog,question,437,300,407,36,18,Ink,TextAnchor.MiddleCenter);
        ArtButton("dialog_yes",()=>{CloseDialog();confirm();});
        ArtButton("dialog_no",CloseDialog);
        window=below;
    }
    void CloseDialog(){
        Destroy(overlay.Find("Shade").gameObject);
        dialog.gameObject.SetActive(false);Destroy(dialog.gameObject);dialog=null;
    }
}
