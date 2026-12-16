using System;
using UnityEngine;
using static UnityEngine.Mathf;

public partial class AnzuRig
{
    // Extra rotations are relative to each freshly sampled pose, never fed back into the clip.
    Quaternion[] basePose;
    bool offsetPose;
    Vector3 drift,driftRate,previousSpeed;
    float heading,turn,turnRate;
    public Transform wrist {get;private set;}
    public const float LetGo=.40f;
    public Vector3 Grip=>Vector3.LerpUnclamped(wrist.position,joints[244].position,1.35f)+transform.up*.043f;
    Transform upper,elbow;
    public float FabricMotion=>drift.magnitude;
    void SetupMotion(){
        basePose=new Quaternion[joints.Length];
        upper=Array.Find(joints,b=>b.name=="右腕");
        elbow=Array.Find(joints,b=>b.name=="右ひじ");
        wrist=Array.Find(joints,b=>b.name=="右手首");
    }
    void RestorePose(bool snap){
        if(offsetPose)for(int i=0;i<joints.Length;i++)joints[i].localRotation=basePose[i];
        offsetPose=false;
        if(!snap)return;
        heading=transform.eulerAngles.y;turn=turnRate=0;
        previousSpeed=drift=driftRate=Vector3.zero;
    }
    public void FollowThrough(Vector3 velocity,float clock,float dt,float reach,float swing){
        for(int i=0;i<joints.Length;i++)basePose[i]=joints[i].localRotation;
        offsetPose=true;
        float yaw=transform.eulerAngles.y;
        float spin=Clamp(DeltaAngle(heading,yaw)/Max(.001f,dt),-380,380);
        heading=yaw;
        Vector3 breeze=new Vector3(Sin(clock*1.21f)+.37f*Sin(clock*3.4f),0,.56f*Cos(clock*.91f));
        Vector3 force=transform.InverseTransformDirection(breeze-velocity-2.25f*(velocity-previousSpeed));
        previousSpeed=velocity;
        drift=Vector3.SmoothDamp(drift,Vector3.ClampMagnitude(force,8),ref driftRate,.21f,80,dt);
        turn=SmoothDamp(turn,-spin*.023f,ref turnRate,.15f,145,dt);
        // Long hair chains trail the head. Successive links respond with a phase lag.
        for(int i=134;i<=187;i++){
            int link=(i-134)%6;
            float sway=Sin(2.9f*clock-link*.42f-i*.06f)*.34f;
            joints[i].localRotation*=Quaternion.Euler(-Max(-.8f,drift.z)*.33f+sway,
                turn*.18f,drift.x*.34f+sway);
        }
        for(int i=188;i<=194;i++)
            joints[i].localRotation*=Quaternion.Euler(-drift.z*.27f,turn*.23f,drift.x*.39f);
        // The pleated skirt and the apron have different attachment bones.
        float lift=Clamp(-drift.y,-2,2);
        for(int i=15;i<=124;i++){
            if(i<85&&!joints[i].name.StartsWith("裙",StringComparison.Ordinal))continue;
            if(i>=85&&uniform)continue;
            float k=i<85?.31f:.53f;
            float wave=Sin(3.8f*clock+i*.71f)*.43f;
            joints[i].localRotation*=Quaternion.Euler(-k*drift.z+wave+lift*.16f,turn*k*.55f,k*drift.x+wave);
        }
        if(reach>0||swing>0&&swing<.83f)ThrowPose(reach,swing);
    }

    public const float CoinRelease=.46f;
    public void TossCoin(float t){
        // Cup the coin near the waist, then flick up from the elbow and open the palm.
        float raise=SmoothStep(0,1,t/.19f);
        float draw=SmoothStep(0,1,InverseLerp(.16f,.32f,t));
        float flick=SmoothStep(0,1,InverseLerp(.31f,CoinRelease,t));
        float relax=SmoothStep(0,1,InverseLerp(.55f,.89f,t));
        float weight=raise*(1-relax);
        Vector3 Path(Vector3 hold,Vector3 low,Vector3 toss)=>Vector3.Slerp(Vector3.Slerp(hold,low,draw),toss,flick);
        TurnJoint(125,(-2+9*draw-11*flick)*weight,(12*draw-21*flick)*weight);
        AimJoint(upper,elbow,Path(new(-.21f,-.94f,-.31f),new(-.47f,-.88f,.24f),new(-.42f,-.31f,-.95f)),weight);
        AimJoint(elbow,wrist,Path(new(.46f,.72f,-.66f),new(.11f,-.58f,-.84f),new(.23f,.71f,-.78f)),weight);
        AimJoint(wrist,joints[244],Path(new(.23f,.37f,-.88f),new(.02f,-.55f,-.91f),new(.18f,.93f,-.32f)),weight);
    }

    // Character space is -Z forward and -X on her right.
    void ThrowPose(float reach,float t){
        float Phase(float from,float to)=>SmoothStep(0,1,InverseLerp(from,to,t));
        float load=Phase(0,.25f),lead=Phase(.255f,.345f),snap=Phase(.31f,LetGo);
        float finish=Phase(LetGo,.58f);
        float weight=t>0?Max(reach,load)*(1-Phase(.56f,.83f)):reach;
        float twist=(31*load-62*Phase(.24f,.428f))*weight;
        float lean=(8*load-23*Phase(.29f,.49f))*weight;
        TurnJoint(125,lean,twist);
        TurnJoint(127,-lean*.78f,-twist*.86f);

        Vector3 Path(Vector3 hold,Vector3 back,Vector3 high,Vector3 release,Vector3 cross){
            Vector3 pull=Vector3.Slerp(hold,back,load);
            Vector3 whip=Vector3.Slerp(Vector3.Slerp(pull,high,lead),release,snap);
            return Vector3.Slerp(whip,cross,finish);
        }
        AimJoint(upper,elbow,Path(new(-.7f,-.46f,-.32f),new(-.62f,.05f,.89f),
            new(-.7f,.47f,-.56f),new(-.21f,.35f,-1),new(.32f,-.57f,-.78f)),weight);
        AimJoint(elbow,wrist,Path(new(-.24f,.81f,-.53f),new(-.23f,.91f,.4f),
            new(-.19f,.98f,.08f),new(.18f,.18f,-1),new(.73f,-.57f,-.46f)),weight);
        AimJoint(wrist,joints[244],Path(new(-.32f,.17f,-1),new(-.47f,.36f,.82f),
            new(-.67f,.9f,.12f),new(.1f,.05f,-1),new(.73f,-.67f,-.21f)),weight);
        float brace=load*weight;
        AimJoint(joints[212],joints[214],Vector3.Slerp(new(.48f,-.35f,-1),new(.59f,-.59f,.61f),lead),brace);
        AimJoint(joints[214],joints[216],Vector3.Slerp(new(-.32f,.15f,-1),new(.23f,-1,-.34f),snap),brace);
    }
    void TurnJoint(int index,float bend,float twist){
        joints[index].rotation=Quaternion.AngleAxis(twist,transform.up)*
            Quaternion.AngleAxis(bend,transform.right)*joints[index].rotation;
    }
    void AimJoint(Transform joint,Transform child,Vector3 direction,float weight){
        var delta=Quaternion.FromToRotation(child.position-joint.position,transform.TransformDirection(direction));
        joint.rotation=Quaternion.Slerp(Quaternion.identity,delta,weight)*joint.rotation;
    }
}
