using System;
using UnityEngine;
using UnityEngine.UI;

public partial class Yamate
{
    void Click(RectTransform r,Action action){
        var b=Hit(r,action);var bg=r.GetComponent<Image>();
        b.paint=state=>bg.color=state switch{
            1=>new Color(.73f,.83f,.21f,.17f),2=>new Color(.8f,.56f,.16f,.27f),_=>Color.clear
        };
    }
    Text Link(Transform p,string title,float x,float y,float w,Action action){
        var r=Box(p,title,x,y,w,36);
        var text=Label(r,title,0,0,w,36,17,Ink,TextAnchor.MiddleCenter);
        Click(r,action);return text;
    }
    void SwapTab(){secondTab=!secondTab;Panels(Menu);}
    void ExpressionMenu(){
        var outside=Box(overlay,"Outside",0,0,0,0);
        outside.anchorMin=Vector2.zero;outside.anchorMax=Vector2.one;
        outside.SetAsFirstSibling();Hit(outside,()=>Panels(Walk)).hover=null;
        window.anchorMin=window.anchorMax=window.pivot=new Vector2(1,.5f);
        window.anchoredPosition=new Vector2(-32,0);window.sizeDelta=new Vector2(214,416);
        Bar(window,3,5,214,416,new Color(.13f,.062f,.02f,.24f));
        Fill(window,new Color(1,.977f,.94f,.95f)).raycastTarget=true;
        Bar(window,0,0,4,416,Gold);
        Label(window,"Expression",25,12,176,35,22,Ink,TextAnchor.MiddleLeft,true);
        Label(window,"表情",26,45,135,20,13,Ink);
        Mark(window,153,20,39,false);
        Bar(window,22,76,170,1,Gold);
        (int id,string name)[] options={(0,"自然"),(4,"开心招手"),(5,"眨眼比 V"),(6,"害羞捧脸"),(7,"惊讶"),(8,"难过落泪"),(9,"开怀大笑")};
        for(int i=0;i<options.Length;i++){
            var (id,name)=options[i];
            var row=Box(window,"Mood"+id,15,85+i*45,185,43);
            if(mood==id){
                Bar(row,0,1,185,41,new Color(.69f,.78f,.26f,.17f));
                Mark(row,13,11,22,false);
            }
            Label(row,name,50,0,130,43,17,Ink);
            Click(row,()=>{mood=id;Panels(Walk);});
            row.GetComponent<CloverButton>().hover+=over=>actor.SampleFrozenFace(over?id:mood);
        }
    }
    void SideMenu(){
        window.anchorMin=window.anchorMax=window.pivot=new Vector2(1,0);
        window.anchoredPosition=Vector2.zero;window.localScale=Vector3.one*1.24f;
        var outside=Box(overlay,"Outside",0,0,0,0);outside.anchorMin=Vector2.zero;outside.anchorMax=Vector2.one;
        outside.SetAsFirstSibling();Hit(outside,()=>Panels(Walk)).hover=null;
        Layer("quickmenu_base").raycastTarget=true;
        Hit(Box(window,"Resume",1126,665,39,55),()=>Panels(Walk));
        void Row(string id,string sub,int y,Action action){
            var row=Box(window,id,1172,y,99,28);
            Label(row,id,0,5,88,17,13,Ink,TextAnchor.MiddleRight,true);
            Label(row,sub,0,20,88,9,7,new Color(.51f,.31f,.145f),TextAnchor.MiddleRight);
            Click(row,action);
        }
        if(secondTab){
            Row("Outfit",actor.uniform?"爱丽丝服":"换上校服",374,()=>{Outfit();Panels(Walk);});
            Row("Pose","切换姿势",403,()=>{Pose(pose==10?-1:pose+1);Panels(Walk);});
            Row("Photo",photo?"退出摄影":"进入摄影",433,()=>{TogglePhoto();Panels(Walk);});
            Row("Album","旅行相册",462,OpenAlbum);
        }else{
            ArtButton("quickmenu_q_save",()=>StoreSlot(0));
            var quick=ArtButton("quickmenu_q_load",()=>LoadSlot(0));
            if(HasSlot(0)){
                var popup=Layer("qlpopup_base").rectTransform;
                SlotText(popup,ReadSlot(0),true,3);
                popup.gameObject.SetActive(false);
                quick.hover+=popup.gameObject.SetActive;
            }else DisableButton(quick);
            ArtButton("quickmenu_save",()=>Panels(SavePage));
            ArtButton("quickmenu_load",()=>Panels(LoadPage));
        }
        ArtButton("quickmenu_backlog",()=>LogPage(0));
        Row("Help","操作说明",520,()=>Panels(Help));
        Row("Map","巡礼地图",549,()=>Panels(MapPage));
        ArtButton("quickmenu_config",()=>Panels(Config));
        ArtButton("quickmenu_title",()=>Confirm("保存当前位置并回到标题吗？",ToTitle));
        ArtButton("quickmenu_exit",AskExit);
        ArtButton("quickmenu_tab",SwapTab,secondTab);
        var other=Box(window,"Switch",1205,681,62,36);
        Label(other,secondTab?"存读档":"散步",0,8,55,25,12,Ink,TextAnchor.MiddleCenter);
        Click(other,SwapTab);
    }
    void PaperPanel(){
        FullPage("extra_bgm_bg",null);
        var outer=window;
        window=Box(outer,"Guide",219,19,702,556);window.localScale=Vector3.one*1.2f;
        Mark(window,21,16,46,false);
        Label(window,panel==MapPage?"巡礼地图":"操作说明",68,13,400,54,22,Ink);
        Label(window,panel==MapPage?"YAMATE   /   MAP":"YAMATE   /   GUIDE",390,16,277,48,13,Ink,TextAnchor.MiddleRight,true);
        Bar(window,34,71,634,1,Gold);
        if(panel==Help)HelpPage();else Atlas();
        window=outer;
    }
    void HelpPage(){
        string K(KeyCode k)=>Key(k).ToString();
        string[] left={
            "Esc 打开菜单，Tab 切换到散步页","方向键 / "+K(KeyCode.W)+K(KeyCode.A)+K(KeyCode.S)+K(KeyCode.D)+"   移动，滚轮拉近",
            K(KeyCode.LeftShift)+"   奔跑，"+K(KeyCode.Space)+"   跳跃 / 二段跳",K(KeyCode.C)+"   下蹲 / 滑铲，蹲跳可连跳",
            K(KeyCode.U)+"   互动、传送、宅内入座和泡澡",K(KeyCode.B)+" / "+K(KeyCode.Y)+"   坐下 / 躺下，移动起身",
            K(KeyCode.T)+" / "+K(KeyCode.G)+"   换装 / 鞋子",K(KeyCode.Q)+"   表情列表，移动恢复自然",
            K(KeyCode.F3)+" / "+K(KeyCode.P)+"   开合跳 / 俯卧撑",K(KeyCode.N)+"   户外骑猪或下地，池边投币",
            K(KeyCode.K)+" / "+K(KeyCode.V)+"   花雨 / 海鸥",K(KeyCode.R)+" / "+K(KeyCode.J)+"   复位 / 望远镜"};
        string[] right={
            "骑猪跟随镜头，按住右键环视",K(KeyCode.LeftShift)+" 冲刺，"+K(KeyCode.Space)+" 三段跳，"+K(KeyCode.C)+" 刹车",
            "按住右键取帽，松开抛向喷泉看纪念图","抛向路灯或灯塔可切换昼夜",
            K(KeyCode.F2)+"   摄影，"+K(KeyCode.Return)+"   保存照片",K(KeyCode.E)+"   切换看镜头，滚轮变焦",
            K(KeyCode.Space)+" / "+K(KeyCode.C)+"   升降，"+K(KeyCode.R)+"  恢复机位",
            K(KeyCode.L)+" / "+K(KeyCode.X)+"   对准人物 / 九宫格","拍教堂外景、祭坛和树，解锁绘本",
            K(KeyCode.M)+" / "+K(KeyCode.O)+"   地图 / 设置",K(KeyCode.H)+" / "+K(KeyCode.F)+"   隐藏提示 / 全屏",K(KeyCode.I)+"   操作说明，"+K(KeyCode.Z)+"   查看海报"};
        for(int i=0;i<left.Length;i++){
            Label(window,left[i],39,88+i*37,315,34,16,Ink);
            Label(window,right[i],363,88+i*37,315,34,16,Ink);
        }
    }
    void Atlas(){
        var area=Bar(window,38,99,626,366,new Color(.89f,.917f,.826f));
        Vector2 At(Vector3 v)=>coast?new Vector2(34+(v.z-18)*3.76f,153-v.x*6):
            new Vector2(54+(17-v.z)*4.83f,43-v.x*1.533f);
        void Pin(Vector3 p,string name,bool current=false){
            Vector2 a=At(p);
            var mark=Bar(area,a.x-5,a.y-5,10,10,current?new Color(.81f,.23f,.19f):new Color(.35f,.55f,.2f));
            mark.localRotation=Quaternion.Euler(0,0,45);
            Label(area,name,a.x-66,a.y+(current?-33:6),134,26,15,Ink,TextAnchor.MiddleCenter);
        }
        if(coast){
            Bar(area,42,152,502,2,Gold);
            Pin(Return,"回程门");Pin(new Vector3(0,0,30),"心形框");Pin(Tower,"爪木埼灯台");
        }else{
            Bar(area,114,69,341,2,Gold);Bar(area,215,69,2,49,Gold);
            Bar(area,83,115,134,2,Gold);Bar(area,82,115,2,136,Gold);
            Bar(area,83,249,256,2,Gold);Bar(area,338,249,2,50,Gold);
            Bar(area,34,134,146,2,Gold);Pin(new(-59.4f,0,11),"公园前路口");
            Label(area,"红砖楼后园路",163,115,142,24,14,Ink);
            Pin(Residential(-109,0,11),"石川町邮局");Pin(Residential(-128,0,-42),"鹰仓家");
            Label(area,"沿坡回公园",94,185,129,27,15,Ink);
            Pin(Pool,"樱花喷泉");Pin(Tree,"绘本树");Pin(Gate,"传送门");
            Pin(new Vector3(-1,0,4.4f),"展望台");Pin(new Vector3(-16.8f,0,-66),"山手教堂");
        }
        Pin(pos,"你在这里",true);
        Label(window,"公园纪念照   "+((album&1)+((album>>1)&1)+((album>>2)&1))+" / 3    "+(album==7?"绘本已解锁":""),42,475,600,55,17,Ink);
    }
    void Settings(){
        FullPage("extra_bgm_bg","config");
        Bar(window,488,125,138,68,new Color(.47f,.33f,.225f));
        Bar(window,654,125,138,68,new Color(.47f,.33f,.225f));
        ArtButton("config_tab_game",()=>{soundTab=false;Panels(Config);},!soundTab);
        ArtButton("config_tab_sound",()=>{soundTab=true;Panels(Config);},soundTab);
        Bar(window,196,202,888,1,Gold);
        if(soundTab){
            Track("背景音乐",271,musicVol,v=>{music.volume=musicVol=v;PlayerPrefs.SetFloat("music",v);});
            Track("角色语音",349,voiceVol,v=>{voice.volume=voiceVol=v;PlayerPrefs.SetFloat("voice",v);});
            Track("菜单音效",427,uiSound.volume,v=>{uiSound.volume=v;PlayerPrefs.SetFloat("menu",v);});
            return;
        }
        Link(window,"画质  "+qualities[quality],206,143,214,()=>{
            quality=(quality+1)%3;PlayerPrefs.SetInt("environmentTier",quality);Sky(night);Panels(Config);
        });
        Link(window,"天气  "+seasons[night?3:daylight],856,143,196,()=>{
            int next=night?0:daylight+1;daylight=next%3;Sky(next==3);Panels(Config);
        });
        for(int i=0;i<12&&i+page*12<keys.Length;i++){
            int k=i+page*12,x=223+i/6*456,y=237+i%6*49;
            Label(window,actions[k],x,y,160,36,17,Ink);
            var cell=Bar(window,x+170,y,194,36,new Color(1,1,1,.78f));
            Bar(cell,0,35,194,1,Gold);
            Text keyLabel=null;
            keyLabel=Link(window,actual[k].ToString(),x+170,y,194,()=>{rebinding=k;keyLabel.text="请按新键";});
        }
        Bar(window,196,553,888,1,Gold);
        Link(window,"恢复默认按键",208,578,160,()=>Confirm("恢复所有默认按键吗？",()=>{
            actual=(KeyCode[])keys.Clone();foreach(var k in keys)PlayerPrefs.DeleteKey("key"+k);Panels(Config);
        }));
        Link(window,"上一页",484,578,114,()=>{page=(page+2)%3;Panels(Config);});
        Label(window,(page+1)+" / 3",600,578,80,36,16,Ink,TextAnchor.MiddleCenter);
        Link(window,"下一页",682,578,114,()=>{page=(page+1)%3;Panels(Config);});
        Text mode=null;
        mode=Link(window,Screen.fullScreen?"切换为窗口":"切换为全屏",907,578,153,()=>{
            bool full=!Screen.fullScreen;Screen.fullScreen=full;mode.text=full?"切换为窗口":"切换为全屏";
        });
    }
    void Track(string label,int y,float value,Action<float> apply){
        Label(window,label,281,y,130,36,18,Ink);
        var r=Box(window,label,420,y,495,36);
        Fill(r,Color.clear).raycastTarget=true;
        Picture(r,"Rail",Art("config_slider_rail"),0,17,495,2);
        var track=Box(r,"Track",0,5,495,25);
        var knob=Picture(track,"Clover",Art("config_slider_normal"),0,0,25,0);
        knob.rectTransform.pivot=Vector2.one*.5f;knob.rectTransform.anchoredPosition=Vector2.zero;
        var slider=r.gameObject.AddComponent<Slider>();
        slider.handleRect=knob.rectTransform;slider.targetGraphic=knob;
        var number=Label(window,"",945,y,72,36,16,Ink,TextAnchor.MiddleRight);
        void Show(float v)=>number.text=Mathf.RoundToInt(v*100)+" %";
        slider.value=value;Show(value);
        slider.onValueChanged.AddListener(v=>{Show(v);apply(v);});
    }
}
