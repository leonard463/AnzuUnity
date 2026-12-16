using System;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Linq;
using UnityEngine;

public partial class Yamate
{
    AudioSource voice,music;
    float[] times=new float[2];
    int panel,page;
    Font font,latin;
    float voiceVol,musicVol;
    int rebinding=-1;
    readonly KeyCode[] keys={KeyCode.W,KeyCode.S,KeyCode.A,KeyCode.D,KeyCode.Space,KeyCode.LeftShift,KeyCode.C,
        KeyCode.U,KeyCode.B,KeyCode.Y,KeyCode.T,KeyCode.G,KeyCode.F2,KeyCode.Return,KeyCode.Q,KeyCode.E,
        KeyCode.F3,KeyCode.P,KeyCode.R,KeyCode.J,KeyCode.N,KeyCode.K,KeyCode.V,KeyCode.Z,KeyCode.L,KeyCode.X,KeyCode.M,KeyCode.H,KeyCode.I,KeyCode.O,KeyCode.F};
    readonly string[] actions={"前进","后退","左移","右移","跳跃 / 升高","跑步","滑铲 / 蹲下","互动","坐下","躺下","换装","鞋子","摄影","拍照","表情列表","摄影看镜头","开合跳","俯卧撑","复位","望远镜","投币","花雨","海鸥","海报","对准角色","网格","地图","隐藏","说明","设置","全屏"};
    KeyCode[] actual;
    KeyCode Key(KeyCode key)=>actual[Array.IndexOf(keys,key)];
    bool Held(KeyCode key)=>Input.GetKey(Key(key));
    bool Down(KeyCode key)=>Input.GetKeyDown(Key(key));
    void InitUI(){
        if(Silent)AudioListener.volume=0;
        font=Font.CreateDynamicFontFromOSFont(new[]{"Microsoft YaHei UI","Microsoft YaHei","Yu Gothic UI","Arial"},20);
        latin=Font.CreateDynamicFontFromOSFont(new[]{"Century Gothic","Georgia","Arial"},24);
        actual=keys.Select(k=>(KeyCode)PlayerPrefs.GetInt("key"+k,(int)k)).ToArray();
        voice=gameObject.AddComponent<AudioSource>();music=gameObject.AddComponent<AudioSource>();
        music.loop=true;voice.volume=voiceVol=PlayerPrefs.GetFloat("voice",.85f);
        music.volume=musicVol=PlayerPrefs.GetFloat("music",.48f);
        LoadSkin();CreateOverlay();
    }
    bool Silent=>Application.isBatchMode||Array.Exists(Environment.GetCommandLineArgs(),s=>s=="-anzu-check"||s=="-noaudio");
    void Theme(){
        if(Silent)return;
        var clip=Resources.Load<AudioClip>(coast?"Local/cape":"Local/park");
        if(music.clip==clip)return;
        if(music.clip)times[coast?0:1]=music.time;
        music.clip=clip;music.time=times[coast?1:0];music.Play();
    }
    void Voice(string id){if(Silent)return;voice.clip=Resources.Load<AudioClip>("Local/"+id);voice.Play();}
    const int Walk=0,MapPage=1,Help=2,Config=3,Menu=4,Title=5,SavePage=6,LoadPage=7,Gallery=8,PhotoView=9,History=10,Expressions=11;
    bool resumeLock,titleMode,secondTab,soundTab;
    int closedFrame=-1;
    RectTransform overlay,dialog;
    void Panels(int id){
        if(panel==Walk&&id!=Walk){resumeLock=locked;Mouse(false);CancelBeret(false);EndChange();}
        if(panel==Expressions)actor.SampleFrozenFace(mood);
        if(overlay){overlay.gameObject.SetActive(false);Destroy(overlay.gameObject);}
        foreach(var t in localImages)Destroy(t);
        localImages.Clear();
        dialog=null;panel=id;rebinding=-1;
        if(id==Walk){
            if(!checking)PlayerPrefs.Save();
            closedFrame=Time.frameCount;Mouse(resumeLock);RefreshHud(0);return;
        }
        hud.gameObject.SetActive(false);
        overlay=Box(canvas.transform,"Screen",0,0,0,0);overlay.anchorMin=Vector2.zero;overlay.anchorMax=Vector2.one;
        window=Box(overlay,"Panel",-640,-360,1280,720,.5f,.5f);
        switch(id){
            case Title:TitleScreen();break;
            case Expressions:ExpressionMenu();break;
            case Menu:SideMenu();break;
            case SavePage:case LoadPage:Slots();break;
            case Gallery:PhotoAlbum();break;
            case History:Backlog();break;
            case PhotoView:ViewPhoto();break;
            case Config:Settings();break;
            default:PaperPanel();break;
        }
    }
    void Back(){
        if(dialog){CloseDialog();return;}
        if(panel==Title){AskExit();return;}
        if(panel==PhotoView){Panels(Gallery);return;}
        if(panel is Menu or Expressions){Panels(Walk);return;}
        Panels(titleMode?Title:Menu);
    }
    bool PanelInput(){
        if(Time.frameCount==closedFrame)return true;
        bool esc=Input.GetKeyDown(KeyCode.Escape);
        if(dialog){if(esc||Input.GetMouseButtonDown(1))CloseDialog();return true;}
        if(rebinding>=0){
            if(esc)Panels(Config);
            else if(Input.anyKeyDown)foreach(KeyCode code in Enum.GetValues(typeof(KeyCode))){
                if(code==KeyCode.None||code>=KeyCode.Mouse0||!Input.GetKeyDown(code))continue;
                int old=Array.IndexOf(actual,code);
                if(old>=0)actual[old]=actual[rebinding];
                actual[rebinding]=code;
                for(int i=0;i<keys.Length;i++)PlayerPrefs.SetInt("key"+keys[i],(int)actual[i]);
                Panels(Config);break;
            }
            return true;
        }
        if(poster){
            if(esc||Down(KeyCode.Z)){poster=false;posterZoom=false;Mouse(true);}
            else if(Input.GetMouseButtonDown(0))posterZoom=!posterZoom;
            RefreshHud(Time.unscaledDeltaTime);return true;
        }
        if(esc||panel!=Walk&&Input.GetMouseButtonDown(1)){
            if(panel==Walk){secondTab=false;Panels(Menu);}else Back();
            return true;
        }
        if(panel==Expressions){
            if(Down(KeyCode.Q))Panels(Walk);
            return true;
        }
        if(panel==Title){
            TitleInput();return true;
        }
        if(panel==Menu&&Input.GetKeyDown(KeyCode.Tab)){SwapTab();return true;}
        if(panel==PhotoView){BrowsePhoto();return true;}
        if(panel==History){ScrollLog();return true;}
        if(titleMode||panel is SavePage or LoadPage or Gallery)return true;
        if(Down(KeyCode.M)){Panels(panel==MapPage?Walk:MapPage);return true;}
        if(Down(KeyCode.I)){Panels(panel==Help?Walk:Help);return true;}
        if(Down(KeyCode.O)){Panels(panel==Config?Walk:Config);return true;}
        return panel!=0;
    }

    Canvas canvas;
    RectTransform hud,window,reticle,guide;
    CanvasGroup bubble;
    Text message;
    RawImage media;
    string picture;
    static readonly Color Ink=new(.31f,.159f,.059f),Gold=new(.74f,.55f,.235f,.87f);
    static RectTransform Box(Transform parent,string name,float x,float y,float w,float h,float ax=0,float ay=1){
        var r=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();
        r.SetParent(parent,false);r.pivot=new Vector2(0,1);
        r.anchorMin=r.anchorMax=new Vector2(ax,ay);r.sizeDelta=new Vector2(w,h);r.anchoredPosition=new Vector2(x,-y);
        return r;
    }
    static Image Fill(RectTransform r,Color c){
        var img=r.gameObject.AddComponent<Image>();img.color=c;img.raycastTarget=false;return img;
    }
    static RectTransform Bar(Transform p,float x,float y,float w,float h,Color c){
        var r=Box(p,"Tint",x,y,w,h);Fill(r,c);return r;
    }
    Text Label(Transform p,string title,float x,float y,float w,float h,int size,Color c,TextAnchor align=TextAnchor.MiddleLeft,bool eng=false){
        var t=Box(p,"Label",x,y,w,h).gameObject.AddComponent<Text>();
        t.text=title;t.font=eng?latin:font;
        if(eng)t.fontStyle=FontStyle.Bold;
        t.fontSize=size;t.alignment=align;t.color=c;
        t.raycastTarget=false;t.horizontalOverflow=HorizontalWrapMode.Overflow;t.verticalOverflow=VerticalWrapMode.Overflow;
        return t;
    }
    void CreateOverlay(){
        var root=new GameObject("Clover",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
        canvas=root.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;
        var scaler=root.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution=new Vector2(1280,720);scaler.screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;
        new GameObject("Menu input",typeof(EventSystem),typeof(StandaloneInputModule));
        hud=Box(root.transform,"Walk",0,0,0,0);hud.anchorMax=Vector2.one;hud.anchorMin=Vector2.zero;
        guide=Box(hud,"Thirds",0,0,0,0);guide.anchorMin=Vector2.zero;guide.anchorMax=Vector2.one;
        for(int i=1;i<=2;i++){
            var v=Bar(guide,0,0,1,0,new Color(1,1,1,.43f));v.anchorMin=new Vector2(i/3f,0);v.anchorMax=new Vector2(i/3f,1);
            var h=Bar(guide,0,0,0,1,new Color(1,1,1,.43f));h.anchorMin=new Vector2(0,i/3f);h.anchorMax=new Vector2(1,i/3f);
        }
        guide.gameObject.SetActive(false);
        reticle=Box(hud,"Beret",0,0,0,0,.5f,.5f);
        Mark(reticle,-12,-12,24,false);reticle.gameObject.SetActive(false);
        var tip=Box(hud,"Nearby",-147,-108,294,69,.5f,0);
        bubble=tip.gameObject.AddComponent<CanvasGroup>();bubble.blocksRaycasts=false;bubble.alpha=0;
        Picture(tip,"Window",Art("window_window_base"),0,0,294,69).color=new Color(1,1,1,.67f);
        message=Label(tip,"",12,0,250,64,18,new Color(.77f,1,.87f),TextAnchor.MiddleCenter);
        message.fontStyle=FontStyle.Bold;
        var shade=message.gameObject.AddComponent<Shadow>();shade.effectColor=new Color(0,0,0,.9f);shade.effectDistance=new Vector2(1.3f,-1.4f);
        Mark(tip,251,28,36,true);
        media=Box(hud,"Memory",0,0,0,0,.5f,.5f).gameObject.AddComponent<RawImage>();
        media.raycastTarget=false;media.gameObject.SetActive(false);
    }
    void RefreshHud(float dt){
        bool showHud=!savePicture&&panel==0;
        hud.gameObject.SetActive(showHud);
        if(!showHud)return;
        reticle.gameObject.SetActive(!hidden&&ready);
        guide.gameObject.SetActive(!hidden&&photo&&grid);
        bool fortune=wishUntil>clock;
        string image=poster?"poster":fortune?"wish"+(wishUntil-clock>2?(int)(clock*9)%wishes.Length:wish):null;
        media.gameObject.SetActive(image!=null);
        if(image!=null){
            if(picture!=image){picture=image;media.texture=Resources.Load<Texture2D>("Local/"+image);}
            var size=new Vector2(media.texture.width,media.texture.height);
            float scale=poster?(posterZoom?2:1)*Mathf.Min(1180/size.x,680/size.y):Mathf.Min(398/size.x,305/size.y);
            media.rectTransform.sizeDelta=size*scale;
            media.rectTransform.anchoredPosition=new Vector2(-size.x,size.y)*scale*.5f;
        }
        string text=iris.activeSelf||hidden||poster||image!=null||ready?"":clock<toastEnd?toast:Hint();
        if(text!="")message.text=text;
        if(text!="")pageLeaf.uvRect=new Rect(0,.96f-((int)(clock*20)%25)*.04f,1,.04f);
        bubble.alpha=Mathf.MoveTowards(bubble.alpha,text==""?0:1,dt*6);
    }
    string Hint(){
        if(photo||scope||activity!="")return "";
        string KeyHint(KeyCode key,string action)=>Key(key)+"   「"+action+"」";
        if(Gap(coast?Return:Gate)<3.12f)return KeyHint(KeyCode.U,coast?"返回山手":"前往海岬");
        if(coast){
            if(Gap(new Vector3(0,0,30))<2.15f)return KeyHint(KeyCode.U,"放上布偶");
            if(Gap(Tower)<4.8f&&pos.z<159&&pos.y<10&&!opened)return KeyHint(KeyCode.U,"打开塔门");
            if(Gap(Tower)<2.9f&&pos.z>159)return KeyHint(KeyCode.U,pos.y<15?"登上灯塔":"下梯子");
        }else{
            if(Gap(friend)<2.25f)return KeyHint(KeyCode.Z,"查看海报");
            if(Mathf.Abs(pos.x+16.8f)<4.6f&&pos.z< -70.83f&&pos.z> -81)return KeyHint(KeyCode.U,"合掌祈祷");
            if(Mathf.Abs(Gap(Pool)-3.6f)<1.2f)return KeyHint(KeyCode.N,"向喷泉许愿");
            if(Gap(Tree)<4.7f&&album==7)return KeyHint(KeyCode.U,"翻开绘本");
        }
        if(TryRest(false,false,true))return KeyHint(KeyCode.B,"坐下");
        if(!coast&&(Gap(Tree)<3.4f||Gap(new Vector3(-8,0,-19))<2.5f))return KeyHint(KeyCode.U,"草地阅读");
        if(!coast&&Gap(new Vector3(-.63f,0,4.21f))<1.6f&&pos.y>=-.1f&&pos.y<.38f)return KeyHint(KeyCode.J,"远眺海湾");
        return "";
    }
}
