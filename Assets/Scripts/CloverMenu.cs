using System;
using UnityEngine;
using UnityEngine.UI;

public partial class Yamate
{
    static void Click(RectTransform r,Action action){
        var img=Fill(r,new Color(1,1,1,.001f));img.raycastTarget=true;
        var button=r.gameObject.AddComponent<Button>();button.targetGraphic=img;
        var colors=button.colors;colors.normalColor=Color.clear;colors.highlightedColor=new Color(.73f,.83f,.21f,.17f);
        colors.pressedColor=new Color(.8f,.56f,.16f,.27f);colors.selectedColor=Color.clear;colors.fadeDuration=.08f;
        img.color=Color.white;button.colors=colors;button.navigation=new Navigation{mode=Navigation.Mode.None};
        button.onClick.AddListener(()=>action());
    }
    Text Link(Transform p,string title,float x,float y,float w,Action action){
        var r=Box(p,title,x,y,w,36);
        var text=Label(r,title,0,0,w,36,17,Ink,TextAnchor.MiddleCenter);
        Click(r,action);return text;
    }
    void Sheet(float w,float h,float x,float y,float ax,float ay){
        window=Box(canvas.transform,"Paper",x,y,w,h,ax,ay);
        Bar(window,-7,7,w+12,h+6,new Color(.1f,.055f,.01f,.18f));
        Bar(window,-6,-6,w+12,h+12,new Color(.26f,.125f,.025f,.95f));
        Bar(window,-1,-1,w+2,h+2,Gold);
        Bar(window,0,0,w,h,Ivory);
        Bar(window,6,6,w-12,1,new Color(.74f,.55f,.24f,.29f));
    }
    void Vine(float x,float y){
        for(int i=0;i<20;i++){
            float a=.30f*Mathf.Cos(.3f*i);
            Bar(window,x+i*5,y+5*Mathf.Sin(i*.3f),5.5f,1,Gold).localRotation=Quaternion.Euler(0,0,-a*57);
        }
        Clover(window,x-10,y-8,18);Clover(window,x+9,y-2,11);
    }
    void SideMenu(){
        Sheet(191,614,-213,24,1,1);
        Label(window,"系统",0,17,191,30,16,Ink,TextAnchor.MiddleCenter);Vine(47,52);
        int n=0;
        void Item(string title,string sub,Action action){
            var row=Box(window,title,12,69+57*n++,167,51);
            Label(row,title,0,0,144,29,20,Ink,TextAnchor.MiddleRight,true);
            Label(row,sub,0,27,144,17,11,new Color(.49f,.32f,.18f),TextAnchor.MiddleRight);
            Click(row,action);
        }
        Item("Resume","返回散步",()=>Panels(0));
        Item("Map","巡礼地图",()=>Panels(1));
        Item("Outfit",actor.uniform?"换上爱丽丝服":"换上校服",()=>{Outfit();Panels(0);});
        Item("Pose","切换姿势",()=>{Pose((pose+1)%11);Panels(0);});
        Item("Photo",photo?"退出摄影":"进入摄影",()=>{TogglePhoto();Panels(0);});
        Item("Config","环境设置",()=>Panels(3));
        Item("Help","操作说明",()=>Panels(2));
        Item("Reset","返回起点",()=>{Home(coast);Panels(0);});
        Item("Exit","退出游戏",()=>Panels(5));
        Clover(window,87,580,21);
    }
    void PaperPanel(){
        if(panel==5){
            Sheet(394,169,-197,-84,.5f,.5f);
            Label(window,"结束这次散步吗？",0,24,394,48,21,Ink,TextAnchor.MiddleCenter);
            Link(window,"继续散步",42,98,140,()=>Panels(0));Link(window,"退出游戏",214,98,140,()=>Application.Quit());return;
        }
        Sheet(702,556,-351,-278,.5f,.5f);
        Clover(window,33,29,28);
        Label(window,panel==1?"巡礼地图":panel==2?"操作说明":"环境设置",68,15,400,54,24,Ink);
        Link(window,"返回",594,23,82,()=>Panels(4));Bar(window,34,75,634,1,Gold);
        if(panel==2)HelpPage();else if(panel==1)Atlas();else Settings();
    }
    void HelpPage(){
        string K(KeyCode k)=>Key(k).ToString();
        string[] left={
            "鼠标单击捕获视角，Esc 菜单","方向键 / "+K(KeyCode.W)+K(KeyCode.A)+K(KeyCode.S)+K(KeyCode.D)+"   移动，滚轮拉近",
            K(KeyCode.LeftShift)+"   奔跑，"+K(KeyCode.Space)+"   跳跃 / 二段跳",K(KeyCode.C)+"   下蹲 / 滑铲，蹲跳可连跳",
            K(KeyCode.U)+"   互动、读书、祈祷、传送",K(KeyCode.B)+" / "+K(KeyCode.Y)+"   坐下 / 躺下，移动起身",
            K(KeyCode.T)+" / "+K(KeyCode.G)+"   换装 / 鞋子",K(KeyCode.Q)+" / "+K(KeyCode.E)+"   姿势，4 – 9 表情，0 恢复",
            K(KeyCode.F3)+" / "+K(KeyCode.P)+"   开合跳 / 俯卧撑",K(KeyCode.N)+" / "+K(KeyCode.Z)+"   许愿 / 查看海报",
            K(KeyCode.K)+" / "+K(KeyCode.V)+"   花雨 / 海鸥",K(KeyCode.R)+" / "+K(KeyCode.J)+"   复位 / 望远镜"};
        string[] right={
            "按住右键取帽，松开抛出","按住右键时也可以单击左键","抛向路灯或灯塔可切换昼夜","抛向喷泉可看纪念图",
            K(KeyCode.F2)+"   摄影，"+K(KeyCode.Return)+"   保存照片","1 / 2 / 3   景点机位，滚轮变焦",
            K(KeyCode.Space)+" / "+K(KeyCode.C)+"   升降，"+K(KeyCode.R)+"  恢复机位",
            K(KeyCode.L)+" / "+K(KeyCode.X)+"   对准人物 / 九宫格","拍齐公园三景可在大树下读绘本",
            K(KeyCode.M)+" / "+K(KeyCode.O)+"   地图 / 设置",K(KeyCode.H)+" / "+K(KeyCode.F)+"   隐藏提示 / 全屏",K(KeyCode.I)+"   打开或关闭操作说明"};
        for(int i=0;i<left.Length;i++){
            Label(window,left[i],39,88+i*37,315,34,16,Ink);
            Label(window,right[i],363,88+i*37,315,34,16,Ink);
        }
    }
    void Atlas(){
        var area=Bar(window,38,99,626,366,new Color(.89f,.917f,.826f));
        Vector2 At(Vector3 v)=>coast?new Vector2(34+(v.z-18)*3.76f,153-v.x*6):
            new Vector2(125+(-v.z+4.4f)*5.65f,178+(v.x+16.8f)*8.3f);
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
            Bar(area,125,177,383,2,Gold);Bar(area,124,178,2,132,Gold);
            Pin(Pool,"樱花喷泉");Pin(Tree,"绘本树");Pin(Gate,"传送门");
            Pin(new Vector3(-1,0,4.4f),"展望台");Pin(new Vector3(-16.8f,0,-66),"山手教堂");
        }
        Pin(pos,"你在这里",true);
        Label(window,"公园纪念照   "+((album&1)+((album>>1)&1)+((album>>2)&1))+" / 3    "+(album==7?"绘本已解锁":""),42,475,600,55,17,Ink);
    }
    void Settings(){
        void Track(string label,int y,float value,Action<float> apply){
            Label(window,label,38,y,98,34,17,Ink);
            var r=Box(window,label,142,y,494,34);
            var bg=Bar(r,0,14,494,6,new Color(.78f,.68f,.51f));bg.GetComponent<Image>().raycastTarget=true;
            var track=Box(r,"Handle",0,6,494,22);
            var knob=Bar(track,0,0,12,0,Ink);knob.pivot=Vector2.one*.5f;knob.anchorMin=knob.anchorMax=Vector2.one*.5f;
            knob.anchoredPosition=Vector2.zero;knob.GetComponent<Image>().raycastTarget=true;
            var slider=r.gameObject.AddComponent<Slider>();slider.handleRect=knob;slider.targetGraphic=knob.GetComponent<Image>();
            slider.value=value;slider.onValueChanged.AddListener(v=>apply(v));
        }
        Track("音乐",95,musicVol,v=>{music.volume=musicVol=v;PlayerPrefs.SetFloat("music",v);});
        Track("语音",141,voiceVol,v=>{voice.volume=voiceVol=v;PlayerPrefs.SetFloat("voice",v);});
        for(int i=0;i<12&&i+page*12<keys.Length;i++){
            int k=i+page*12,x=38+i/6*323,y=191+i%6*46;
            Label(window,actions[k],x,y,160,36,16,Ink);Bar(window,x+142,y,154,36,new Color(.91f,.875f,.789f));
            Text keyLabel=null;
            keyLabel=Link(window,actual[k].ToString(),x+142,y,154,()=>{rebinding=k;keyLabel.text="请按新键";});
        }
        Link(window,"恢复默认按键",34,489,175,()=>{actual=(KeyCode[])keys.Clone();foreach(var k in keys)PlayerPrefs.DeleteKey("key"+k);Panels(3);});
        Link(window,"上一页",344,489,114,()=>{page=(page+2)%3;Panels(3);});
        Label(window,(page+1)+" / 3",460,489,80,36,16,Ink,TextAnchor.MiddleCenter);
        Link(window,"下一页",552,489,114,()=>{page=(page+1)%3;Panels(3);});
    }
}
