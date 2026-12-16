using UnityEngine;
using static UnityEngine.Mathf;

public partial class Yamate
{
    Vector3 place, returnPoint;
    bool hug,playingToy,up,prayed,poster,posterZoom;
    Vector3 starGoal;
    Mesh confetti,splash;
    Vector3[] paper,foam;
    float lastRipple=-10,coinAt=-10;
    Vector3 ripple;
    float drawTime,playEnd,wishUntil,showUntil;
    int wish;
    bool Seated=>activity is "sit" or "lie" or "bath" or "wc";
    Vector3 Tower=>new Vector3(0,6.48f,160);
    Vector3 Tree=>new Vector3(-27.6f,-.8f,-33);
    bool OnGround=>activity is "grass" or "push";
    void Begin(string name){
        activity=name;actionTime=0;pose=-1;CancelBeret(false);speed=Vector3.zero;
        returnPoint=pos;place=pos;prayed=false;playingToy=false;drawTime=4;
    }
    void Leave(){
        if(Seated||OnGround){Rise();return;}
        activity="";actor.transform.position=pos;book.SetActive(false);plush.SetActive(false);
    }
    void Rest(Vector3 seatPoint,Vector3 facing,bool rail,bool lie)
    {
        Settle(seatPoint,facing,rail,lie);
    }
    static readonly Vector3[] benches={new(-23.23f,-.4f,-19.4f),new(-24.93f,-.4f,-27.7f)};
    bool TryRest(bool railOnly,bool lie,bool preview=false)
    {
        Vector3 center=coast?Tower:new Vector3(-33.08f,0,0);
        var radial=Vector3.ProjectOnPlane(pos-center,Vector3.up).normalized;
        float rad=coast?2.56f:34.57f;
        if(Abs(Gap(center)-rad)<.92f&&(coast?pos.y>19&&!(pos.x>1.55f&&Abs(pos.z-160)<.93f):Abs(pos.y)<.25f)){
            if(!preview)Rest(center+radial*rad+Vector3.up*(coast?14.49f:1.109f),-radial,true,false);return true;
        }
        if(coast||railOnly)return false;
        if(pos.x+ParkRoadLength< -116)return HomeSeat(!preview)!="";
        Vector3 normal=Vector3.ProjectOnPlane(pos-Pool,Vector3.up).normalized;
        if(Abs(Gap(Pool)-11.79f)<1.53f&&normal.x<.3f&&!(normal.z<-.9f&&Abs(pos.x+16.8f)<2.6f)){
            if(!preview)Rest(Pool+normal*11.79f+Vector3.up*.7435f,-normal,false,lie);return true;
        }
        foreach(var b in benches){
            if(Gap(b)<2){if(!preview)Rest(b,Vector3.right,false,lie);return true;}
        }
        for(int i=0;i<=8;i+=2){
            float a=(-6.79f+i*4.15f)/31;
            var b=center+new Vector3(Cos(a),0,Sin(a))*31;
            var dir=Vector3.ProjectOnPlane(pos-b,Vector3.up).normalized;
            if(Gap(b)<1.97f){if(!preview)Rest(b+dir*.7f+Vector3.up*.446f,dir,false,lie);return true;}
        }
        for(int i=0;i<10;i++)for(int side=-1;side<=1;side+=2){
            var b=new Vector3(-16.8f+side*2.64f,1.846f,-60.39f-i*1.36f);
            b.x+=Clamp(pos.x-b.x,-1.08f,1.08f);
            if(Gap(b)<1.13f){if(!preview)Rest(b,Vector3.back,false,false);return true;}
        }
        return false;
    }
    void Visit()
    {
        if(Seated&&!coast&&Mathf.Abs(pos.x+16.8f)<4.6f&&pos.z< -70.83f){
            Rise("pray");return;
        }
        if(activity!=""){Leave();return;}
        if(HomeSeat(true)!="")return;
        if(Gap(coast?Return:Gate)<3.12f){EnterGate();return;}
        if(coast){
            if(Gap(new Vector3(0,0,30))<2.15f){
                PlaceDoll(Random.value<.5f);Note("把布偶放在海边的心形框上。");return;
            }
            if(Gap(Tower)<4.8f&&pos.z<159&&pos.y<10){opened=true;Note("打开了灯塔的门。");Say("门已打开 · 走到梯子边按 U");return;}
            if(Gap(Tower)<2.9f&&pos.z>159){
                StartClimb();return;
            }
            return;
        }
        if(Abs(pos.x+16.8f)<4.6f&&pos.z< -70.83f&&pos.z> -81){
            Begin("pray");actor.transform.rotation=Quaternion.identity;Voice("pray");return;
        }
        if(Gap(Tree)<4.7f&&album==7){Begin("read");Note("在树下翻开了绘本。");return;}
        if(pos.z< -8&&pos.z> -50&&Abs(pos.x+16.8f)<16){Begin("grass");Note("在草地上读了一会儿书。");return;}

    }
    void Perform(float dt)
    {
        actionTime+=dt;
        float t=actionTime;
        if(OnGround&&rising){phase-=dt;if(phase<=0)FinishRise();return;}
        if(Seated){
            RestTravel(dt);if(rising||!Seated)return;
            if(activity=="sit"&&t>=drawTime){
                drawTime+=4;
                if(Random.value<.5f&&(!hug||t>4.78f)){playingToy=true;playEnd=t+9.6f;drawTime=float.PositiveInfinity;}
            }
            if(playingToy){
                float f=9.6f+t-playEnd;
                var p=actor.transform;
                plush.SetActive(true);plush.transform.localScale=Vector3.one*Clamp01(Min(f,9.6f-f)*2.6f);
                plush.transform.SetPositionAndRotation(p.TransformPoint(.04f*Sin(f*2.56f),1.109f+.017f*Sin(f*4.46f),-.312f),p.rotation);
                if(t>=playEnd){playingToy=false;plush.SetActive(false);}
            }
        }
        if(activity=="pray"&&t>=2&&!prayed){Sky(true);prayed=true;Note("在教堂合掌祈祷，港湾入夜。","pray");Say("港湾入夜");}
        if(activity is "grass" or "read"){
            bool sit=activity=="grass";var p=actor.transform;
            book.SetActive(true);book.transform.localScale=Vector3.one*(sit?.78f:1);
            book.transform.SetPositionAndRotation(p.TransformPoint(0,sit?.38f:1.116f,sit?-.349f:-.30f),p.rotation*Quaternion.Euler(sit?-44:12,0,0));
        }
        if(activity=="ladder")Climb(t,dt);
    }

    GameObject heartDoll;
    bool dollFalls;
    float dollAt,dollExpiry;
    static readonly Vector3 saddle=new(0,2.716f,30);
    void PlaceDoll(bool fall){
        dollFalls=fall;dollAt=clock;dollExpiry=clock+10;
        heartDoll.transform.localScale=Vector3.one*1.51f;
        heartDoll.transform.SetPositionAndRotation(saddle,Quaternion.identity);
        heartDoll.SetActive(true);
    }
    void UpdateDoll(){
        if(!heartDoll.activeSelf)return;
        if(!photo&&clock>=dollExpiry){heartDoll.SetActive(false);return;}
        float t=clock-dollAt-2;
        if(!dollFalls||t<=0)return;
        // Tumble toward the camera side of the frame and settle on the path.
        t=Min(t,.96f);
        float bounce=Clamp01((t-.72f)/.24f);
        float height=Max(.16f,saddle.y-4.91f*t*t)+.069f*Sin(PI*bounce);
        heartDoll.transform.SetPositionAndRotation(new Vector3(.29f*t,height,30-1.27f*t),
            Quaternion.Euler(90*Clamp01(t/.72f)-7*Sin(PI*bounce),-19*t,0));
    }
    void Birds(){birds=clock;flight=Quaternion.Euler(0,yaw,0)*Vector3.forward;}
    void ContextKeys()
    {
        if(activity=="ladder"||rising)return;
        if(Down(KeyCode.N)){
            if(!Riding&&AtPool)Wish();else CallPig();
            return;
        }
        if(Riding)return;
        if(Down(KeyCode.U)){Visit();return;}
        if(Down(KeyCode.P)){if(Seated||activity=="grass"){Rise("push");return;}if(activity=="push")Leave();else{Begin("push");Voice("push");}}
        if(Down(KeyCode.B)||Down(KeyCode.Y)){
            if(OnGround){Rise(Down(KeyCode.Y)?"lie":"sit");return;}
            if(Seated){
                bool change=pos.x+ParkRoadLength> -116&&activity==(Down(KeyCode.Y)?"sit":"lie");
                Rise(change?(Down(KeyCode.Y)?"lie":"sit"):"");
            }else TryRest(false,Down(KeyCode.Y));
        }
        if(Down(KeyCode.K)){gust=clock;gustCenter=pos;}
        if(Down(KeyCode.V))Birds();
        if(Down(KeyCode.Z)&&!coast&&Gap(friend)<2.25f){poster=true;Mouse(false);CancelBeret(false);}
        if(Down(KeyCode.J)&&!coast&&pos.x> -9&&activity=="")LookOut();
    }
    void LookOut(){
        Note("透过望远镜看横滨港。");
        CancelBeret(false);scope=true;oldYaw=yaw;oldPitch=pitch;zoom=19;actor.gameObject.SetActive(false);
        Reframe(pos+Vector3.up*1.62f,new Vector3(0,75,0));
    }
    void Effects(float dt)
    {
        GateFrame();ChangeFrame();UpdateDoll();FountainEffects();
        if(opened)door.localRotation=Quaternion.RotateTowards(door.localRotation,Quaternion.Euler(0,87.66f,0),135*dt);
        if(!confetti){
            var fx=new GameObject("Petals and ripples").transform;
            confetti=Stream("Confetti",fx,100,new Color(1,.64f,.12f),out paper);
            splash=Stream("Ripples",park.transform,72,new Color(.51f,.84f,1),out foam);
        }
        if(!coast&&Gap(Pool)<3.36f&&pos.y<-.62f&&speed.sqrMagnitude>.01f&&clock-lastRipple>.43f){
            lastRipple=clock;ripple=new Vector3(pos.x,Pool.y+.29f,pos.z);
        }
        float age=clock-lastRipple;
        if(age<1.2f||splash.bounds.size.sqrMagnitude>0){
            for(int i=0;i<foam.Length/4;i++){
                float a=i*2.4f;
                var d=new Vector3(Cos(a),0,Sin(a));
                var p=ripple+d*(.16f+age*(i%2==0?.6f:.34f));
                float lift=Max(0,age*(1.15f+Sin(i)*.47f)-4*age*age);
                Quad(foam,i,p+Vector3.up*lift,Vector3.Cross(d,Vector3.up)*.05f,d*.01f+Vector3.up*lift*.3f);
            }
            if(age>1.2f)System.Array.Clear(foam,0,foam.Length);
            splash.vertices=foam;splash.RecalculateBounds();
        }
        float burst=clock-shotTime;
        if(burst>1.5f&&confetti.bounds.size.sqrMagnitude==0)return;
        for(int i=0;i<100;i++){
            float a=i*2.4f;
            var d=new Vector3(Cos(a),0,Sin(a));
            Vector3 point=Vector3.zero;
            float w=0;
            if(burst>=0&&burst<1.5f){
                point=starGoal+burst*(d*(1.3f+Cos(i))+Vector3.up*(1.8f+2*Sin(i)-2.45f*burst));
                w=.041f*(1-burst/1.5f);
            }
            Quad(paper,i,point,w*(d+Vector3.up*Sin(clock*14+i)),w*lens.up);
        }
        confetti.vertices=paper;confetti.RecalculateBounds();
    }
}
