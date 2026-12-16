using UnityEngine;

public partial class Yamate : MonoBehaviour
{
    public Camera cameraRig;
    public AnzuRig actor;
    public GameObject park, cape, book, plush, bird;
    public Transform door;
    public Vector3[] lampPositions;
    public Vector3 friend;
    public int pictures;
    public int[] wishes;
    static readonly Vector3 Pool=new(-16.8f,-.866f,4.4f),Gate=new(-8.15f,.68f,-48.2f),Return=new(-4.35f,0,26);
    CharacterController motor;
    bool coast,photo,grid,scope,hidden,locked,ready,opened;
    float yaw,pitch,range,zoom=42,vy,wet,slide,flip,clock,actionTime,shotTime=-9,toastEnd;
    Vector3 speed;
    int jumps,pose=-1,mood,album;
    string activity="",toast="";
    static readonly string[] poses={"挥手问好","双手比 V","双手比心","伸懒腰","敬礼","兔耳朵","单脚猫爪","抱膝坐","双手托腮","歪头招手","开合跳"};
    Transform lens=>cameraRig.transform;
    Vector3 pos=>transform.position;
    bool frozen=>photo&&(jumps>0||slide>0||activity=="ladder");
    float Gap(Vector3 to)=>Vector3.ProjectOnPlane(pos-to,Vector3.up).magnitude;
    void Start()
    {
        motor=GetComponent<CharacterController>();
        motor.gameObject.layer=2;
        album=PlayerPrefs.GetInt("YamateAlbum");
        Application.targetFrameRate=90;
        heartDoll=Instantiate(plush,cape.transform);
        InitUI();LightScene();SetupFountain();Home(false);
        checking=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-anzu-check")>=0;
        string tour=System.Array.Find(System.Environment.GetCommandLineArgs(),a=>a.StartsWith("-anzu-view="));
        if(tour!=null){checking=true;StartCoroutine(Survey(tour.Substring(11)));return;}
        OpenJournal();
        if(!Application.isBatchMode||checking)Panels(Title);
        if(checking)StartCoroutine(CheckPlayer());
    }
    void Say(string message){toast=message;toastEnd=clock+1.85f;}
    void Mouse(bool grab){
        locked=grab;Cursor.visible=!grab;
        Cursor.lockState=grab?CursorLockMode.Locked:CursorLockMode.None;
    }
    void Warp(Vector3 p){
        motor.enabled=false;transform.position=p;motor.enabled=true;actor.transform.position=p;
    }
    public void Home(bool toCape,bool fromPortal=false)
    {
        if(!fromPortal&&iris.activeSelf)EndGate();
        ReleasePig();EndChange();
        coast=toCape;park.SetActive(!coast);cape.SetActive(coast);
        photo=scope=false;CancelBeret(true);pose=-1;mood=0;slide=flip=vy=wet=0;jumps=0;speed=Vector3.zero;
        PushIn();rising=false;phase=0;afterRest="";activity="";wishUntil=showUntil=toastEnd=0;shotTime=coinAt=-10;book.SetActive(false);plush.SetActive(false);
        memory.gameObject.SetActive(false);coin.gameObject.SetActive(false);
        heartDoll.SetActive(false);gaze=Quaternion.identity;
        actor.gameObject.SetActive(true);
        Warp(coast?new Vector3(2.53f,.12f,27.52f):fromPortal?new Vector3(-8.15f,1.08f,-47.8f):new Vector3(-8.16f,-.84f,2.04f));
        yaw=coast?(fromPortal&&night?-10:19.65f):fromPortal?180:-91.85f;
        pitch=coast&&night&&fromPortal?-11:-2;range=coast?7.52f:3.4f;
        actor.transform.rotation=Quaternion.Euler(0,coast?yaw+180:yaw,0);
        actor.Sample("idle",0,0,0,0,true);
        Sky(night);Theme();Orbit();
    }
    void Pose(int i){
        if(frozen)return;
        if(Riding||activity=="ladder")return;
        if(activity!=""&&!Seated)Leave();
        pose=i;
        if(i==0){Voice("wave");Note("向镜头挥手。","wave");}
    }
    bool MovementHeld()=>Held(KeyCode.W)||Held(KeyCode.A)||Held(KeyCode.S)||Held(KeyCode.D)||
        Input.GetKey(KeyCode.UpArrow)||Input.GetKey(KeyCode.LeftArrow)||Input.GetKey(KeyCode.DownArrow)||Input.GetKey(KeyCode.RightArrow);
    void MovementInput(bool pressed){
        if(!pressed||(mood==0&&panel!=Expressions))return;
        mood=0;
        if(panel==Expressions)Panels(Walk);
    }
    Vector3 Direction(){
        float x=(Held(KeyCode.D)||Input.GetKey(KeyCode.RightArrow)?1:0)-(Held(KeyCode.A)||Input.GetKey(KeyCode.LeftArrow)?1:0);
        float z=(Held(KeyCode.W)||Input.GetKey(KeyCode.UpArrow)?1:0)-(Held(KeyCode.S)||Input.GetKey(KeyCode.DownArrow)?1:0);
        return Quaternion.Euler(0,yaw,0)*Vector3.ClampMagnitude(new Vector3(x,0,z),1);
    }
    public void Step(Vector3 wish,bool run,bool crouch,bool jump,bool startSlide,float dt)
    {
        bool moving=wish.sqrMagnitude>.01f;
        if(activity=="ladder"){Perform(dt);return;}
        if(activity!=""&&(jump||moving)){Leave();jump=false;}
        if(moving||jump)pose=-1;
        if(activity!=""){Perform(dt);return;}
        bool ground=motor.isGrounded;
        if(ground&&vy<=0){jumps=0;vy=-2;flip=0;}
        if(startSlide&&run&&ground&&moving){slide=.85f;speed=wish*7.95f;}
        bool rabbit=crouch&&!run&&Held(KeyCode.Space);
        if(jump&&ground&&!crouch&&TryRest(true,false))return;
        if((jump||rabbit&&ground)&&jumps<2){
            if(coast&&pos.y>19&&pos.x>1.5f&&Mathf.Abs(pos.z-160)<.95f){speed=Vector3.right*5.8f;flip=.7f;}
            if(jumps==1){flip=.69f;Voice("double");}
            vy=slide>0?5.73f:rabbit?3.48f:5.24f;
            if(rabbit&&!voice.isPlaying)Voice("bunnyStart");
            jumps++;slide=0;
        }
        bool wading=!coast&&Gap(Pool)<3.38f&&pos.y<-.63f;
        wet=wading?1:Mathf.Max(0,wet-dt*.074f);
        if(slide>0){
            speed=Vector3.RotateTowards(speed,wish*speed.magnitude,1.44f*dt,0);
            speed=Vector3.MoveTowards(speed,Vector3.zero,4.85f*dt);slide-=dt;
        }else{
            var target=wish*(run?5.81f:crouch?.94f:1.78f)*(wading?.74f:1);
            speed=Vector3.Lerp(speed,target,1-Mathf.Exp(-(jumps>0?1.8f:14)*dt));
        }
        float height=slide>0?.62f:crouch?1.02f:1.47f;
        if(motor.height!=height){motor.height=height;motor.center=Vector3.up*(height*.5f);}
        vy-=12.9f*dt;
        var hit=motor.Move((speed+Vector3.up*vy)*dt);
        if((hit&CollisionFlags.Below)!=0){vy=-2;jumps=0;flip=0;}
        if((hit&CollisionFlags.Above)!=0)vy=Mathf.Min(vy,0);
        if(pos.y< -39){Home(coast);return;}
        actor.transform.position=pos;
        if(clock-coinAt<AnzuRig.CoinRelease&&!moving){
            var outwards=Vector3.ProjectOnPlane(pos-Pool,Vector3.up);
            actor.transform.rotation=Quaternion.Slerp(actor.transform.rotation,Quaternion.LookRotation(outwards),1-Mathf.Exp(-15*dt));
        }else if(ready||WindingUp||moving||slide>0){
            Vector3 dir=ready||WindingUp?Quaternion.Euler(0,yaw,0)*Vector3.forward:slide>0?speed:wish;
            actor.transform.rotation=Quaternion.Slerp(actor.transform.rotation,Quaternion.LookRotation(-dir),1-Mathf.Exp(-16*dt));
        }
        flip=Mathf.Max(0,flip-dt);
    }
    void AnimatePlayer(float dt)
    {
        if(frozen){
            actor.SampleFrozenFace(mood);
            actor.head.localRotation=frozenHead;
            AimHead(dt);
            return;
        }
        string action=activity is "bath" or "wc"?"sit":activity;
        if(action=="ladder"&&overRim>.3f)action="idle";
        if(action=="sit")action=hug&&actionTime<4.78f?"hug":playingToy?"plush":"sit";
        if(pose>=0&&activity=="")action="pose"+pose;
        bool crouch=Held(KeyCode.C)&&!photo;
        if(action==""){
            action=flip>0?"flip":jumps>0?crouch?"hop":"jump":slide>0?"slide":
                photo||speed.sqrMagnitude<.02f?crouch?"crouch":mood==0?"idle":"mood"+mood:
                crouch?"crawl":speed.magnitude>3?"run":"walk";
        }
        if(Riding)action="sit";
        actor.Sample(action,mood,dt,flip>0?360*Mathf.SmoothStep(0,1,flip/.69f):0,wet);
        if(Seated)RestMotion();
        if(OnGround&&rising)actor.StandFromGround(1-phase/.92f);
        if(Riding)RidePose();
        UpdateBeret(dt);
        if(clock-coinAt<.89f)actor.TossCoin(clock-coinAt);
        if(activity=="ladder"&&overRim>0)actor.ClimbOut(overRim);
        if(photo)AimHead(dt);
    }
    void Update()
    {
        if(checking)return;
        if(panel==Walk||panel==Expressions)MovementInput(MovementHeld());
        if(PanelInput())return;
        if(!locked&&(Input.GetMouseButtonDown(0)||Input.GetMouseButtonDown(1)))Mouse(true);
        if(Down(KeyCode.H))hidden=!hidden;
        if(Down(KeyCode.F))Screen.fullScreen=!Screen.fullScreen;
        if(Down(KeyCode.F2))TogglePhoto();
        if(Down(KeyCode.T))Outfit();
        if(Down(KeyCode.G)&&!photo){actor.barefoot=!actor.barefoot;actor.Dress();}
        if(!scope&&Down(KeyCode.Q)){Panels(Expressions);return;}
        if(photo&&Down(KeyCode.E))ToggleGaze();
        if(Input.GetKeyDown(KeyCode.Alpha0)||Input.GetKeyDown(KeyCode.Keypad0)){mood=0;Pose(-1);}
        if(Down(KeyCode.F3))Pose(pose==10?-1:10);
        float dt=Time.deltaTime;
        clock+=dt;
        if(locked){
            LookInput(Input.GetAxisRaw("Mouse X")*2.25f,-Input.GetAxisRaw("Mouse Y")*2.1f,Input.GetMouseButton(1),dt);
        }
        var wish=Direction();
        bool run=Held(KeyCode.LeftShift)||Input.GetKey(KeyCode.RightShift);
        if(photo||scope)Fly(wish,run,dt);
        else{
            range=Mathf.Clamp(range-Input.mouseScrollDelta.y*.37f,.82f,15);
            if(Down(KeyCode.R))Home(coast);
            ContextKeys();
            if(Riding){
                var drive=Quaternion.Euler(0,-yaw,0)*wish;
                Trot(Mathf.Abs(drive.x)<.1f?0:Mathf.Sign(drive.x),Mathf.Abs(drive.z)<.1f?0:Mathf.Sign(drive.z),
                    run,Held(KeyCode.C),dt,Down(KeyCode.Space));
            }else if(!scope)Step(wish,run,Held(KeyCode.C),Down(KeyCode.Space),Down(KeyCode.C),dt);
            if(!scope&&!Riding){
                Orbit();
                BeretInput(Input.GetMouseButton(1),Input.GetMouseButtonDown(0));
            }
        }
        AnimatePlayer(dt);
        if(Riding)Orbit();
        Effects(dt);Breeze(clock);RefreshHud(dt);
    }
}
