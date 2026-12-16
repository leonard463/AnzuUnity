using UnityEngine;
using static UnityEngine.Mathf;

public partial class Yamate
{
    Vector3 place, returnPoint;
    bool hug,playingToy,up,prayed,poster,posterZoom;
    bool fired;
    Vector3 starOrigin,starGoal;
    Mesh confetti,splash;
    Vector3[] paper,foam;
    float lastRipple=-10,coinAt=-10;
    Vector3 ripple,coinOrigin;
    float drawTime,playEnd,wishUntil,showUntil;
    int wish,show;
    bool Seated=>activity is "sit" or "lie";
    Vector3 Tower=>new Vector3(0,6.48f,160);
    Vector3 Tree=>new Vector3(-27.6f,-.8f,-33);
    void Begin(string name){
        activity=name;actionTime=0;pose=-1;aim=false;speed=Vector3.zero;
        returnPoint=pos;place=pos;prayed=false;playingToy=false;drawTime=4;
    }
    void Leave(){
        if(Seated)Warp(returnPoint);
        activity="";actor.transform.position=pos;book.SetActive(false);plush.SetActive(false);
    }
    void Rest(Vector3 seatPoint,Vector3 facing,bool rail,bool lie)
    {
        Begin(lie?"lie":"sit");hug=rail;
        place=seatPoint-Vector3.up*(lie?.67f:.74f);
        actor.transform.rotation=Quaternion.LookRotation(-facing)*Quaternion.Euler(0,lie?90:0,0);
        if(rail)Voice("rail");
    }
    bool TryRest(bool railOnly,bool lie)
    {
        Vector3 center=coast?Tower:new Vector3(-33.08f,0,0);
        var radial=Vector3.ProjectOnPlane(pos-center,Vector3.up).normalized;
        float rad=coast?2.56f:34.57f;
        if(Abs(Gap(center)-rad)<.92f&&(coast?pos.y>19&&!(pos.x>1.55f&&Abs(pos.z-160)<.93f):Abs(pos.y)<.25f)){
            Rest(center+radial*rad+Vector3.up*(coast?14.49f:1.109f),-radial,true,false);return true;
        }
        if(coast||railOnly)return false;
        Vector3 normal=Vector3.ProjectOnPlane(pos-Pool,Vector3.up).normalized;
        if(Abs(Gap(Pool)-11.79f)<1.53f&&normal.x<.3f&&!(normal.z<-.9f&&Abs(pos.x+16.8f)<2.6f)){
            Rest(Pool+normal*11.79f+Vector3.up*.7435f,-normal,false,lie);return true;
        }
        foreach(var b in new[]{new Vector3(-23.23f,-.4f,-19.4f),new Vector3(-24.93f,-.4f,-27.7f)}){
            if(Gap(b)<2){Rest(b,Vector3.right,false,lie);return true;}
        }
        for(int i=0;i<=8;i+=2){
            float a=(-6.79f+i*4.15f)/31;
            var b=center+new Vector3(Cos(a),0,Sin(a))*31;
            var dir=Vector3.ProjectOnPlane(pos-b,Vector3.up).normalized;
            if(Gap(b)<1.97f){Rest(b+dir*.7f+Vector3.up*.446f,dir,false,lie);return true;}
        }
        for(int i=0;i<10;i++)foreach(float side in new[]{-1f,1f}){
            var b=new Vector3(-16.8f+side*2.64f,1.846f,-60.39f-i*1.36f);
            b.x+=Clamp(pos.x-b.x,-1.08f,1.08f);
            if(Gap(b)<1.13f){Rest(b,Vector3.back,false,false);return true;}
        }
        return false;
    }
    void Visit()
    {
        if(Seated&&!coast&&Mathf.Abs(pos.x+16.8f)<4.6f&&pos.z< -70.83f){
            Leave();Begin("pray");actor.transform.rotation=Quaternion.identity;Voice("pray");return;
        }
        if(activity!=""){Leave();return;}
        if(Gap(coast?Return:Gate)<3.12f){Home(!coast,true);return;}
        if(coast){
            if(Gap(new Vector3(0,0,30))<2.15f){
                Begin("heart");actor.transform.rotation=Quaternion.Euler(0,180,0);return;
            }
            if(Gap(Tower)<4.8f&&pos.z<159&&pos.y<10){opened=true;Say("门已打开 · 走到梯子边按 U");return;}
            if(Gap(Tower)<2.9f&&pos.z>159){
                Begin("ladder");up=pos.y<15;actor.transform.rotation=Quaternion.Euler(0,180,0);
                motor.enabled=false;return;
            }
            Say("在心形装置、传送门、塔门或梯子旁互动");return;
        }
        if(Abs(pos.x+16.8f)<4.6f&&pos.z< -70.83f&&pos.z> -81){
            Begin("pray");actor.transform.rotation=Quaternion.identity;Voice("pray");return;
        }
        if(Gap(Tree)<4.7f&&album==7){Begin("read");return;}
        if(pos.z< -8&&pos.z> -50&&Abs(pos.x+16.8f)<16){Begin("grass");return;}
        Say("靠近蓝金传送门、草坪或教堂祭坛后按 U");
    }
    void Perform(float dt)
    {
        actionTime+=dt;
        float t=actionTime;
        if(Seated){
            actor.transform.position=Vector3.Lerp(returnPoint,place,SmoothStep(0,1,t*2.4f))+Vector3.up*(Sin(PI*Clamp01(t*2.4f))*.31f);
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
        if(activity=="pray"&&t>=2&&!prayed){Sky(true);prayed=true;Say("港湾入夜");}
        if(activity is "grass" or "read"){
            bool sit=activity=="grass";var p=actor.transform;
            book.SetActive(true);book.transform.localScale=Vector3.one*(sit?.78f:1);
            book.transform.SetPositionAndRotation(p.TransformPoint(0,sit?.38f:1.116f,sit?-.349f:-.30f),p.rotation*Quaternion.Euler(sit?-44:12,0,0));
        }
        if(activity=="ladder"){
            float h=Clamp01((t-.53f)/6.6f);
            var step=new Vector3(0,6.48f+13.426f*(up?h:1-h),161.13f);
            transform.position=Vector3.Lerp(returnPoint,step,Clamp01(t/.53f));actor.transform.position=pos;
            if(t>7.14f){
                Warp(new Vector3(0,up?19.98f:6.54f,up?162.09f:160.18f));activity="";yaw=up?57:180;
            }
        }
        if(activity=="heart"){
            float f=Clamp01((t-.4f)/.94f);
            actor.transform.position=Vector3.Lerp(pos,new Vector3(0,.03f,29.64f),Clamp01(t*3))+Vector3.up*(4*1.16f*f*(1-f));
            plush.SetActive(true);plush.transform.localScale=Vector3.one*1.51f;
            float fall=Clamp(t-2.88f,0,.72f);
            var perch=new Vector3(0,2.58f-4.73f*fall*fall,30+fall);
            plush.transform.SetPositionAndRotation(Vector3.Lerp(actor.transform.position+new Vector3(0,1.55f,.32f),perch,Clamp01((t-.65f)*4)),Quaternion.Euler(123*fall,0,0));
            if(t>4.5f)Leave();
        }
    }
    void Birds(){birds=clock;flight=Quaternion.Euler(0,yaw,0)*Vector3.forward;}
    void ContextKeys()
    {
        if(activity is "heart" or "ladder")return;
        if(Down(KeyCode.U))Visit();
        if(Down(KeyCode.P)){if(activity=="push")Leave();else{Begin("push");Voice("push");}}
        if(Down(KeyCode.B)||Down(KeyCode.Y)){
            if(Seated){bool change=(activity=="sit")==Down(KeyCode.Y);Leave();if(change)TryRest(false,Down(KeyCode.Y));}else if(!TryRest(false,Down(KeyCode.Y)))Say("靠近木椅、长椅、护墙或栏杆");
        }
        if(Down(KeyCode.K)){gust=clock;gustCenter=pos;}
        if(Down(KeyCode.V))Birds();
        if(Down(KeyCode.Z)&&!coast&&Gap(friend)<2.25f){poster=true;Mouse(false);}
        if(Down(KeyCode.N)&&!coast&&Abs(Gap(Pool)-3.6f)<1.2f){coinOrigin=actor.transform.position+Vector3.up;coinAt=clock;wish=Random.Range(0,wishes.Length);wishUntil=clock+4.5f;}
        if(Down(KeyCode.J)&&!coast&&pos.x> -9){
            scope=true;oldYaw=yaw;oldPitch=pitch;zoom=19;actor.gameObject.SetActive(false);
            Reframe(pos+Vector3.up*1.62f,new Vector3(0,75,0));
        }
        bool aiming=Input.GetMouseButton(1)&&activity==""&&!scope;
        if(aiming&&!aim)Voice("aim");
        aim=aiming;pop.SetActive(aim);
        if(aim&&Input.GetMouseButtonDown(0)&&clock>shotTime){
            if(!fired){Voice("fire");fired=true;}
            shotTime=clock+.42f;
            var ray=new Ray(lens.position,lens.forward);
            starOrigin=actor.transform.TransformPoint(-.26f,1.23f,-.62f);
            starGoal=Physics.Raycast(ray,out var hit,22,1)?hit.point:ray.GetPoint(15);
            float near(Vector3 p)=>Vector3.Cross(ray.direction,p-ray.origin).magnitude;
            if(coast&&near(Tower+Vector3.up*15.6f)<3&&Vector3.Dot(Tower-ray.origin,ray.direction)>0)Sky(!night);
            if(!coast){
                foreach(var l in lampPositions)if(near(l-Vector3.up)<1.65f&&Vector3.Dot(l-ray.origin,ray.direction)>0){Sky(!night);return;}
                if(near(Pool+Vector3.up*1.76f)<2.6f&&Vector3.Dot(Pool-ray.origin,ray.direction)>0){show=Random.Range(0,pictures);showUntil=clock+10;}
            }
        }
    }
    void Effects(float dt)
    {
        if(opened)door.localRotation=Quaternion.RotateTowards(door.localRotation,Quaternion.Euler(0,87.66f,0),135*dt);
        if(aim)pop.transform.SetPositionAndRotation(actor.transform.TransformPoint(-.29f,1.08f,-.46f),Quaternion.LookRotation(lens.forward)*Quaternion.Euler(-90,0,0));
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
        float burst=clock-shotTime,coin=clock-coinAt;
        if(burst>1.5f&&coin>.5f&&confetti.bounds.size.sqrMagnitude==0)return;
        for(int i=0;i<100;i++){
            float a=i*2.4f;
            var d=new Vector3(Cos(a),0,Sin(a));
            Vector3 point=Vector3.zero;
            float w=0;
            if(coin<.5f){
                float q=coin*2;
                point=Vector3.Lerp(coinOrigin,Pool+Vector3.up*.29f+(pos-Pool).normalized*2,q)+Vector3.up*(3*q*(1-q));
                w=.022f;
            }else if(burst<0){
                point=Vector3.Lerp(starOrigin,starGoal,1+burst/.42f)+d*(.08f+.04f*Cos(a*5));
                w=.035f;
            }else if(burst<1.5f){
                point=starGoal+burst*(d*(1.3f+Cos(i))+Vector3.up*(1.8f+2*Sin(i)-2.45f*burst));
                w=.041f*(1-burst/1.5f);
            }
            Quad(paper,i,point,w*(d+Vector3.up*Sin(clock*14+i)),w*lens.up);
        }
        confetti.vertices=paper;confetti.RecalculateBounds();
    }
}
