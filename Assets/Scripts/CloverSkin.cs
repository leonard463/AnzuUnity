using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public partial class Yamate
{
    const string SkinPath="Local/Clover/";
    [Serializable] class SheetRow { public string id,file; public int x,y,w,h; }
    [Serializable] class Layout { public SheetRow[] rows; }
    Dictionary<string,SheetRow> layout;
    readonly Dictionary<string,Texture2D> icons=new();
    AudioSource uiSound;
    RawImage pageLeaf;
    void LoadSkin(){
        layout=JsonUtility.FromJson<Layout>(Resources.Load<TextAsset>(SkinPath+"layout").text).rows.ToDictionary(r=>r.id);
        uiSound=gameObject.AddComponent<AudioSource>();
        uiSound.volume=PlayerPrefs.GetFloat("menu",.38f);
    }
    void Cue(string sound){
        if(!Silent&&uiSound.volume>0)uiSound.PlayOneShot(Resources.Load<AudioClip>(SkinPath+sound));
    }
    Texture2D Art(string id){
        string file=layout[id].file;
        if(!icons.TryGetValue(file,out var tex))icons[file]=tex=Resources.Load<Texture2D>(SkinPath+file);
        return tex;
    }
    static RawImage Picture(Transform parent,string name,Texture tex,float x,float y,float w,float h){
        var img=Box(parent,name,x,y,w,h).gameObject.AddComponent<RawImage>();
        img.raycastTarget=false;img.texture=tex;return img;
    }
    RectTransform Area(Transform parent,string key){
        var r=layout[key];
        return Box(parent,key,r.x,r.y,r.w,r.h);
    }
    RawImage Layer(string key){
        var r=layout[key];var a=layout[key+"_base"];
        return Picture(window,key,Art(a.id),r.x+a.x,r.y+a.y,a.w,a.h);
    }
    CloverButton Hit(RectTransform r,Action action,string sound="sub"){
        var bg=Fill(r,Color.clear);bg.raycastTarget=true;
        var b=r.gameObject.AddComponent<CloverButton>();
        b.targetGraphic=bg;b.transition=Selectable.Transition.None;
        b.navigation=new Navigation{mode=Navigation.Mode.None};
        b.onClick.AddListener(()=>{Cue(sound);action();});
        b.hover=over=>{if(over)Cue("over");};
        return b;
    }
    CloverButton ArtButton(string key,Action action,bool selected=false,RectTransform region=null){
        var r=region?region:Area(window,key);
        bool title=key.StartsWith("title_");
        if(title)r.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,60);
        var b=Hit(r,action,title?"main":key.StartsWith("dialog_")?"conf":"sub");
        if(title)b.navigation=new Navigation{mode=Navigation.Mode.Vertical};
        string[] states=key=="quickmenu_tab"?
            (selected?new[]{"on","over_on","off"}:new[]{"off","over_off","on"}):
            new[]{"normal","over","on"};
        var art=states.Select(s=>layout[key+"_"+s]).ToArray();
        var textures=art.Select(a=>Art(a.id)).ToArray();
        var img=Picture(r,"Art",null,0,0,0,0);
        string caption=key switch {
            "quickmenu_q_save"=>"快速保存","quickmenu_q_load"=>"快速读取",
            "quickmenu_save"=>"保存进度","quickmenu_load"=>"读取进度","quickmenu_backlog"=>"巡礼记录",
            "quickmenu_config"=>"环境设置","quickmenu_title"=>"返回标题","quickmenu_exit"=>"退出",
            _=>null
        };
        if(caption!=null){
            img.uvRect=new Rect(0,6/19f,1,13/19f);
            Label(r,caption,0,21,88,9,7,new Color(.49f,.3f,.145f),TextAnchor.MiddleRight);
        }
        b.paint=i=>{
            if(selected&&key!="quickmenu_tab")i=2;
            var a=art[i];img.texture=textures[i];
            img.rectTransform.anchoredPosition=new Vector2(a.x,-a.y);
            img.rectTransform.sizeDelta=new Vector2(a.w,caption==null?a.h:13);
        };
        b.paint(0);
        return b;
    }
    void Mark(Transform p,float x,float y,float size,bool animated){
        var img=Picture(p,"Clover",Art("leaf"),x,y,size,size);
        img.uvRect=new Rect(0,.48f,1,.04f);
        if(animated)pageLeaf=img;
    }
    RawImage Backdrop(string name,Texture2D texture){
        var img=Picture(overlay,name,texture,0,0,1280,720);
        img.rectTransform.pivot=Vector2.one*.5f;
        var fit=img.gameObject.AddComponent<AspectRatioFitter>();
        fit.aspectMode=AspectRatioFitter.AspectMode.EnvelopeParent;fit.aspectRatio=16f/9;
        img.transform.SetSiblingIndex(window.GetSiblingIndex());
        return img;
    }
    void FullPage(string bg,string heading){
        Backdrop("Paper",Art("extra_bgm_bg_base"));
        if(bg!="extra_bgm_bg")Layer(bg);
        if(heading!=null)Layer(heading+"_uframe");
        Layer("config_dframe");ArtButton("config_back",Back);
    }
}
