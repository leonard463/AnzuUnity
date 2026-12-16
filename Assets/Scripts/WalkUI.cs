using System;
using System.IO;
using System.Linq;
using UnityEngine;

public partial class Yamate
{
    AudioSource voice,music;
    float[] times=new float[2];
    bool help,map,options;
    Font font;
    float voiceVol,musicVol;
    int rebinding=-1;
    Vector2 scroll;
    readonly KeyCode[] keys={KeyCode.W,KeyCode.S,KeyCode.A,KeyCode.D,KeyCode.Space,KeyCode.LeftShift,KeyCode.C,
        KeyCode.U,KeyCode.B,KeyCode.Y,KeyCode.T,KeyCode.G,KeyCode.F2,KeyCode.Return,KeyCode.Q,KeyCode.E,
        KeyCode.F3,KeyCode.P,KeyCode.R,KeyCode.J,KeyCode.N,KeyCode.K,KeyCode.V,KeyCode.Z,KeyCode.L,KeyCode.X,KeyCode.M,KeyCode.H,KeyCode.I,KeyCode.O,KeyCode.F};
    readonly string[] actions={"前进","后退","左移","右移","跳跃 / 升高","跑步","滑铲 / 蹲下","互动","坐下","躺下","换装","鞋子","摄影","拍照","上一姿势","下一姿势","开合跳","俯卧撑","复位","望远镜","投币","花雨","海鸥","海报","对准角色","网格","地图","隐藏","说明","设置","全屏"};
    KeyCode[] actual;
    KeyCode Key(KeyCode key)=>actual[Array.IndexOf(keys,key)];
    bool Held(KeyCode key)=>Input.GetKey(Key(key));
    bool Down(KeyCode key)=>Input.GetKeyDown(Key(key));
    bool Number(int n)=>Input.GetKeyDown(KeyCode.Alpha0+n)||Input.GetKeyDown(KeyCode.Keypad0+n);
    void InitUI(){
        if(Silent)AudioListener.volume=0;
        font=Font.CreateDynamicFontFromOSFont(new[]{"Microsoft YaHei UI","Microsoft YaHei","Yu Gothic UI","Arial"},20);
        actual=keys.Select(k=>(KeyCode)PlayerPrefs.GetInt("key"+k,(int)k)).ToArray();
        voice=gameObject.AddComponent<AudioSource>();music=gameObject.AddComponent<AudioSource>();
        music.loop=true;voice.volume=voiceVol=PlayerPrefs.GetFloat("voice",.85f);
        music.volume=musicVol=PlayerPrefs.GetFloat("music",.48f);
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
    void Panels(int id){
        map=id==1&&!map;help=id==2&&!help;options=id==3&&!options;rebinding=-1;
        Mouse(false);PlayerPrefs.Save();
    }
    bool PanelInput(){
        if(rebinding>=0)return true;
        if(poster){
            if(Input.GetKeyDown(KeyCode.Escape)||Down(KeyCode.Z))poster=false;
            if(Input.GetMouseButtonDown(0))posterZoom=!posterZoom;
            return true;
        }
        if(Down(KeyCode.M))Panels(1);
        if(Down(KeyCode.I))Panels(2);
        if(Down(KeyCode.O))Panels(3);
        if((options||map||help)&&Input.GetKeyDown(KeyCode.Escape))Panels(0);
        return options||map||help;
    }
    static readonly Color Navy=new(.035f,.09f,.145f,.88f),Mint=new(.42f,.92f,.79f);
    static void RectFill(float x,float y,float w,float h,Color c){
        GUI.color=c;GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);GUI.color=Color.white;
    }
    void TextAt(float x,float y,string label,int size=18,int width=620){
        var style=new GUIStyle(GUI.skin.label){font=font,fontSize=size,alignment=TextAnchor.MiddleLeft,wordWrap=false};
        style.normal.textColor=Color.white;
        GUI.Label(new Rect(x,y,width,size+15),label,style);
    }
    bool Button(float x,float y,string label,int width=94){
        RectFill(x,y,width,38,Navy);
        var style=new GUIStyle(GUI.skin.label){font=font,fontSize=16,alignment=TextAnchor.MiddleCenter};
        style.normal.textColor=Color.white;
        return GUI.Button(new Rect(x,y,width,38),label,style);
    }
    void Atlas(){
        float x=coast?635:606;
        RectFill(430,154,420,418,new Color(.16f,.32f,.29f));
        void Mark(float a,float b,string title,bool player=false){
            float u=x+(coast?a*4:-(b-4.4f)*3.3f);
            float v=coast?602-b*2.47f:343+(a+16.8f)*8.5f;
            RectFill(u-5,v-5,11,11,player?Color.yellow:Mint);
            TextAt(u+10,v-14,title,15,240);
        }
        if(coast){
            for(int i=26;i<=160;i+=2){
                float a=i<36?0:i<66?-9*Mathf.InverseLerp(36,66,i):Mathf.Lerp(-9,0,Mathf.InverseLerp(66,126,i));
                RectFill(x+a*4,602-i*2.47f,3,5,Color.white);
            }
            Mark(0,160,"爪木埼灯台");Mark(0,30,"心形装置");Mark(-4,22,"回程门");
        }else{
            RectFill(604,342,200,3,Color.white);RectFill(604,342,3,147,Color.white);
            Mark(-16.8f,4.4f,"樱花喷泉");Mark(-1,5,"展望台");Mark(-16.8f,-60,"教堂");Mark(-27.6f,-33,"绘本树");Mark(-8.15f,-48.2f,"传送门");
        }
        Mark(pos.x,pos.z,"你",true);
        TextAt(436,577,"纪念照    "+((album&1)+((album>>1)&1)+((album>>2)&1))+" / 3    ·    "+(album==7?"绘本已解锁":"F2 进入摄影模式"));
    }
    void Settings(){
        TextAt(352,156,"音乐",17);TextAt(352,204,"语音",17);
        music.volume=musicVol=GUI.HorizontalSlider(new Rect(430,170,430,20),musicVol,0,1);
        voice.volume=voiceVol=GUI.HorizontalSlider(new Rect(430,218,430,20),voiceVol,0,1);
        PlayerPrefs.SetFloat("music",musicVol);PlayerPrefs.SetFloat("voice",voiceVol);
        scroll=GUI.BeginScrollView(new Rect(350,252,580,310),scroll,new Rect(0,0,540,keys.Length*43));
        for(int i=0;i<keys.Length;i++){
            TextAt(15,i*43,actions[i],16,280);
            if(Button(320,i*43,rebinding==i?"请按新键":actual[i].ToString(),186))rebinding=i;
        }
        GUI.EndScrollView();
        if(Button(350,579,"恢复默认键位",162)){
            actual=keys.ToArray();foreach(var k in keys)PlayerPrefs.DeleteKey("key"+k);rebinding=-1;
        }
        var e=Event.current;
        if(rebinding>=0&&e.type==EventType.KeyDown&&e.keyCode!=KeyCode.None){
            if(e.keyCode!=KeyCode.Escape){
                int j=Array.IndexOf(actual,e.keyCode);
                if(j>=0)actual[j]=actual[rebinding];
                actual[rebinding]=e.keyCode;
                for(int i=0;i<keys.Length;i++)PlayerPrefs.SetInt("key"+keys[i],(int)actual[i]);
            }
            rebinding=-1;e.Use();
        }
    }
    void OnGUI()
    {
        if(savePicture)return;
        GUI.matrix=Matrix4x4.Scale(new Vector3(Screen.width/1280f,Screen.height/720f,1));
        if(map||options||help){
            RectFill(310,78,660,564,Navy);RectFill(310,78,660,3,Mint);
            TextAt(348,99,options?"设置  /  音量与按键":map?coast?"海岬路线":"山手地图   ↑ 北":"横滨散步  /  操作说明",24);
            if(Button(893,96,"×",50))Panels(0);
            if(map)Atlas();else if(options)Settings();else{
                string[] lines={
                    "单击场景锁定鼠标，Esc 释放。滚轮调整距离。",
                    "WASD 移动  ·  Shift 奔跑  ·  C 蹲下或滑铲  ·  空格二段跳",
                    "C + 空格 兔子跳  ·  F3 开合跳  ·  P 俯卧撑  ·  G 鞋子",
                    "Q / E 姿势  ·  4 到 9 表情  ·  0 恢复  ·  B / Y 坐下或躺下",
                    "喷泉旁 N 许愿  ·  K 花雨  ·  J 远眺  ·  V 海鸥  ·  Z 海报",
                    "右键瞄准，左键撒彩纸。击中路灯切换昼夜，喷泉展示 CG。",
                    "U 读书、祈祷、通过传送门、互动心形框、开门与爬梯。",
                    "F2 拍照  ·  1 / 2 / 3 机位  ·  Enter 保存  ·  X 网格",
                    "相机空格上升、C 下降、滚轮变焦、L 对准角色、R 复位。",
                    "拍齐公园三张照片解锁绘本。M 地图  ·  H 隐藏  ·  F 全屏"
                };
                for(int i=0;i<lines.Length;i++)TextAt(348,158+i*45,lines[i],17,605);
            }
            return;
        }
        void Image(string file,Rect rect)=>GUI.DrawTexture(rect,Resources.Load<Texture2D>("Local/"+file),ScaleMode.ScaleToFit);
        if(poster){RectFill(0,0,1280,720,Navy);Image("poster",posterZoom?new Rect(0,-218,1280,1150):new Rect(0,20,1280,680));return;}
        if(showUntil>clock)Image("cg"+show,new Rect(35,95,372,222));
        if(wishUntil>clock&&clock-coinAt>.5f)Image("wish"+(wishUntil-clock>2?(int)(clock*9)%wishes.Length:wish),new Rect(488,102,304,290));
        if(hidden)return;
        if(grid&&photo)for(int i=1;i<=2;i++){
            RectFill(i*1280/3,0,1,720,Color.white*.6f);RectFill(0,i*240,1280,1,Color.white*.6f);
        }
        if(aim)TextAt(633,342,"+",22);
        RectFill(26,25,206,46,Navy);RectFill(26,25,4,46,Mint);
        TextAt(42,30,coast?"爪木埼  /  海岬":pos.z< -50?"山手  /  教堂":pos.x> -5?"横滨  /  展望台":"横滨  /  山手公园",18);
        if(Button(755,26,"地图 M"))Panels(1);
        if(Button(855,26,"换装 T"))Outfit();
        if(Button(955,26,photo?"返回 F2":"拍照 F2"))TogglePhoto();
        if(Button(1055,26,"设置 O"))Panels(3);
        if(Button(1155,26,"帮助 I"))Panels(2);
        RectFill(26,648,photo?672:634,43,Navy);
        TextAt(42,653,photo?"1 / 2 / 3   机位      X   网格      R   人物机位      Enter   保存     "+zoom.ToString("0")+"°":
            scope?"J   结束远眺      滚轮   变焦      V   海鸥":"WASD   移动      Shift   跑      空格   跳      U   互动      R   复位      H   隐藏",16,665);
        if(photo&&Button(720,650,"保存照片",122))Shutter();
        if(Button(982,650,"Q",45))Pose(pose<1?10:pose-1);
        RectFill(1027,650,174,38,Navy);TextAt(1052,652,pose<0?"切换姿势":poses[pose],17,155);
        if(Button(1201,650,"E",45))Pose((pose+1)%11);
        string hint=Time.unscaledTime<toastEnd?toast:Hint();
        if(hint!=""){RectFill(432,575,416,42,Navy);TextAt(453,579,hint,16,398);}
    }
    string Hint(){
        if(photo||scope)return "";
        if(Gap(coast?Return:Gate)<3.12f)return coast?"U    返回山手":"U    前往爪木埼灯台";
        if(coast)return Gap(Tower)<4.7f?"U    开门 / 攀梯":Gap(new Vector3(0,0,30))<2.15f?"U    把布偶放上心形框":"";
        if(Gap(friend)<2.25f)return "Z    查看布偶海报";
        if(pos.z< -70.83f)return "U    合掌祈祷";
        if(Gap(Pool)<4.8f)return "N    许愿    ·    空格    越过池沿";
        if(Gap(Tree)<4.7f)return "U    树下读书";
        return "";
    }
}
