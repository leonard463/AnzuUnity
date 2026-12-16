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
        if(reach<=0)return;
        void Guide(Transform joint,Transform child,Vector3 local){
            var delta=Quaternion.FromToRotation(child.position-joint.position,transform.TransformDirection(local));
            joint.rotation=Quaternion.Slerp(Quaternion.identity,delta,reach)*joint.rotation;
        }
        Guide(upper,elbow,Vector3.Lerp(new(-.7f,-.46f,-.32f),new(-.22f,.31f,-1),swing));
        Guide(elbow,wrist,Vector3.Lerp(new(-.24f,.81f,-.53f),new(.1f,.18f,-1),swing));
    }
}
