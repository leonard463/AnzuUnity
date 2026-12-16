using UnityEngine;
using static UnityEngine.Mathf;

public partial class Yamate
{
    float overRim,turnToDeck,tiltToDeck;
    Quaternion approach;
    const float Approach=.52f,Ascent=6.29f,Clamber=1.16f;
    void StartClimb(){
        Begin("ladder");up=pos.y<15;motor.enabled=false;
        approach=actor.transform.rotation;
        turnToDeck=DeltaAngle(yaw,up?131:4);
        tiltToDeck=DeltaAngle(pitch,up?19:-5);
        overRim=up?0:1;
    }
    void Climb(float t,float dt){
        // Top hatch spans z=160.86..161.60, with the handrails at ±.36.
        float travel=Clamp(t-Approach,0,Ascent+Clamber);
        float height=up?travel:Ascent+Clamber-travel;
        float h=Clamp01(height/Ascent);
        overRim=Clamp01((height-Ascent)/Clamber);
        float u=overRim;
        float lift=SmoothStep(0,1,u/.66f);
        float forward=SmoothStep(0,1,InverseLerp(.23f,.98f,u));
        var step=new Vector3(.075f*Sin(2*PI*u),6.48f+12.79f*h+.654f*lift,
                             161.13f+.12f*lift+.81f*forward);
        float enter=SmoothStep(0,1,t/Approach);
        actor.transform.rotation=Quaternion.Slerp(approach,Quaternion.Euler(0,180,0),enter);
        float pan=up?Approach+Ascent-.43f:Approach+.63f;
        float Ease(float time)=>SmoothStep(0,1,(time-pan)/.86f);
        float delta=Ease(t)-Ease(t-dt);
        yaw+=turnToDeck*delta;pitch+=tiltToDeck*delta;
        transform.position=Vector3.Lerp(returnPoint,step,enter);
        if(!up)transform.position=Vector3.Lerp(pos,new Vector3(0,6.5f,160.18f),
            SmoothStep(0,1,(t-Approach-Ascent-Clamber)/.53f));
        actor.transform.position=pos;
        if(t<Approach+Ascent+Clamber+(up?0:.53f))return;
        motor.enabled=true;vy=-2;jumps=0;activity="";
        Note(up?"登上灯塔，远眺海岸。":"回到了灯塔下。");
    }
}

public partial class AnzuRig
{
    // Two-bone reach, using the animated bone lengths and a preferred bend direction.
    void PlaceLimb(int root,int mid,int tip,Vector3 target,Vector3 pole,float weight){
        var a=joints[root];var b=joints[mid];var c=joints[tip];
        float l=Vector3.Distance(a.position,b.position),m=Vector3.Distance(b.position,c.position);
        Vector3 axis=(target-a.position).normalized;
        float d=Clamp(Vector3.Distance(a.position,target),Abs(l-m)+.001f,l+m-.001f);
        float x=(d*d+l*l-m*m)/(2*d);
        Vector3 normal=Vector3.ProjectOnPlane(pole,axis).normalized;
        var bend=a.position+axis*x+normal*Sqrt(Max(0,l*l-x*x));
        void Direct(Transform joint,Transform child,Vector3 point){
            var turn=Quaternion.FromToRotation(child.position-joint.position,point-joint.position);
            joint.rotation=Quaternion.Slerp(Quaternion.identity,turn,weight)*joint.rotation;
        }
        Direct(a,b,bend);Direct(b,c,a.position+axis*d);
    }
    public void ClimbOut(float u){
        float Ease(float a,float b)=>SmoothStep(0,1,InverseLerp(a,b,u));
        float brace=Ease(0,.23f)*(1-Ease(.58f,.92f));
        TurnJoint(125,-31*brace,-9*Sin(PI*u));
        TurnJoint(127,18*brace,0);
        for(int side=-1;side<=1;side+=2){
            bool right=side>0;
            int arm=right?233:212,leg=right?9:5;
            float hand=Ease(0,.19f)*(1-Ease(right?.415f:.52f,right?.63f:.74f));
            PlaceLimb(arm,arm+2,arm+4,new Vector3(side*.314f,20.737f,161.43f),
                new Vector3(side,-.7f,-.48f),hand);
            AimJoint(joints[arm+4],joints[arm+11],new Vector3(-side*.55f,-.35f,-.75f),hand);
            float stride=right?Ease(.05f,.5f):Ease(.43f,.93f);
            float y=(right?19.58f:19.39f)+stride*(right?.445f:.635f)+Sin(PI*stride)*.24f;
            float z=Lerp(161.3f,right?161.84f:162.12f,stride);
            float weight=Ease(0,.15f)*(1-Ease(right?.74f:.89f,1));
            PlaceLimb(leg,leg+1,leg+2,new Vector3(side*.113f,y,z),
                new Vector3(side*.29f,0,1),weight);
            AimJoint(joints[leg+2],joints[leg+3],new Vector3(0,-.44f,-1),weight*stride);
        }
    }
}
