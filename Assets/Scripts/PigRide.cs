using UnityEngine;
using static UnityEngine.Mathf;

public partial class Yamate
{
    public Transform pig;
    const float PigSize=1.14f;
    float mountPhase,gait,rideHeading,rideSpeed,pigPitch;
    bool gettingOff;
    Quaternion mountStart;
    bool Riding=>pig.gameObject.activeSelf;
    bool AtPool=>!coast&&Abs(Gap(Pool)-3.6f)<1.2f;

    bool Indoors(Vector3 p){
        if(coast)return Vector3.ProjectOnPlane(p-Tower,Vector3.up).sqrMagnitude<2.45f*2.45f;
        if(Abs(p.x+16.8f)<7.32f&&p.z< -54.36f&&p.z> -81.49f)return true;
        return Abs(p.z+42)<11.13f&&Abs(p.x+ParkRoadLength+135)<7.14f;
    }
    void CallPig(){
        if(Riding){gettingOff=true;return;}
        if(activity!=""||jumps>0||slide>0||coin.gameObject.activeSelf)return;
        if(Indoors(pos)){Say("到户外再呼唤小猪吧");return;}
        if(!Physics.Raycast(pos+Vector3.up*.32f,Vector3.down,.88f,1)
            ||Physics.CheckCapsule(pos+Vector3.up*.53f,pos+Vector3.up*1.718f,.397f,1)){
            Say("小猪需要一块空地");return;
        }
        pose=-1;CancelBeret(true);reach=0;speed=Vector3.zero;
        mountStart=actor.transform.rotation;
        rideHeading=yaw;rideSpeed=gait=mountPhase=pigPitch=0;gettingOff=false;
        motor.height=2.12f;motor.center=Vector3.up*1.06f;motor.radius=.444f;
        pig.SetPositionAndRotation(pos,Quaternion.Euler(0,rideHeading,0));
        pig.localScale=Vector3.zero;pig.gameObject.SetActive(true);
    }
    void ReleasePig(){
        if(!Riding)return;
        pig.gameObject.SetActive(false);
        motor.radius=.205f;motor.height=1.47f;motor.center=Vector3.up*.735f;
        actor.transform.SetPositionAndRotation(pos,Quaternion.Euler(0,rideHeading+180,0));
        speed=Vector3.zero;vy=-2;rideSpeed=0;mountPhase=0;gettingOff=false;
    }
    void Trot(float turn,float throttle,bool dash,bool brake,float dt){
        if(gettingOff||mountPhase<1){throttle=0;turn=0;}
        float target=throttle>0?(dash?13.4f:6.95f)*throttle:throttle*3.28f;
        rideSpeed=MoveTowards(rideSpeed,brake?0:target,(brake||gettingOff?25:target*rideSpeed<0?17:target==0?10:dash?11:8)*dt);
        if(!gettingOff||Abs(rideSpeed)<.21f)mountPhase=MoveTowards(mountPhase,gettingOff?0:1,dt/.72f);
        if(gettingOff&&mountPhase<=0){ReleasePig();return;}
        float steer=turn*Lerp(116,57,Abs(rideSpeed)/13.4f)*dt*(rideSpeed<0?-1:1);
        rideHeading+=steer;yaw+=steer;
        var ahead=Quaternion.Euler(0,rideHeading,0)*Vector3.forward;
        float distance=rideSpeed*dt;
        if(rideSpeed!=0){
            var dir=ahead*Sign(rideSpeed);
            if(Indoors(pos+dir*(.99f+Abs(distance)))||
                Physics.SphereCast(pos+Vector3.up*.748f,.373f,dir,out _,Abs(distance)+.633f,1))
                rideSpeed=0;
        }
        var start=pos;
        if(motor.isGrounded)vy=-2;
        vy-=dt*17;
        var hit=motor.Move((ahead*rideSpeed+Vector3.up*vy)*dt);
        if((hit&CollisionFlags.Below)!=0)vy=-2;
        if(pos.y< -39){Home(coast);return;}
        speed=Vector3.ProjectOnPlane(pos-start,Vector3.up)/dt;
        float stride=speed.magnitude;
        if(Abs(rideSpeed)>1&&stride<.05f)rideSpeed=0;
        float dashWeight=InverseLerp(6,13.4f,stride);
        float moving=Clamp01(stride/2);
        gait+=dt*2*PI*Lerp(.73f,3.92f,Sqrt(stride/13.4f));
        float Ground(float offset)=>Physics.Raycast(pos+ahead*offset+Vector3.up*.565f,Vector3.down,out var floor,1.25f,1)
            ?floor.point.y:pos.y;
        float tilt=Atan2(Ground(-.479f)-Ground(.479f),.958f)*Rad2Deg;
        pigPitch=Lerp(pigPitch,Clamp(tilt,-24,24),1-Exp(-16*dt));
        var road=Quaternion.Euler(0,rideHeading,0)*Quaternion.Euler(pigPitch,0,0);
        var side=road*Vector3.right;
        float board=Ease(mountPhase,.1f,.94f),arc=Sin(PI*board);
        float bounce=(.018f+.043f*dashWeight)*(.5f-.5f*Cos(gait*2))*moving;
        pig.localScale=Vector3.one*(PigSize*Ease(mountPhase,0,.725f));
        pig.SetPositionAndRotation(pos+side*(.51f*(1-board))+Vector3.up*bounce,road);
        var body=pig.GetChild(0);
        body.localPosition=Vector3.up*(.007f*Sin(gait)+.009f*Sin(gait*2)*moving);
        body.localRotation=Quaternion.Euler(2.2f*Sin(gait)*moving,0,-turn*moving*3.6f);
        pig.GetChild(1).localRotation=Quaternion.Euler(9*Sin(gait),24*Cos(gait*1.5f),0);
        for(int i=0;i<4;i++){
            var foot=pig.GetChild(i+2);
            float t=gait+((i==0||i==3)?0:PI)+(i<2?-.27f:.27f)*dashWeight;
            foot.localRotation=Quaternion.Euler(Sin(t)*moving*(26+16*dashWeight)*Sign(rideSpeed),0,0);
            foot.localPosition=new Vector3((i%2==0?-1:1)*.23f,.337f+Max(0,Cos(t))*.062f*moving-bounce/PigSize,i<2?.421f:-.438f);
        }
        var mount=pig.TransformPoint(0,1.058f+body.localPosition.y,-.187f)-pig.up*.747f;
        var riderPos=Vector3.Lerp(pos,mount,board)+Vector3.up*(.47f*arc)-side*(.138f*arc);
        actor.transform.SetPositionAndRotation(riderPos,Quaternion.Slerp(mountStart,road*Quaternion.Euler(0,180,0),board));
    }
    void RidePose(){
        float seat=Ease(mountPhase,.19f,.93f);
        actor.RestPose(seat,0,0,gettingOff);
        actor.Straddle(pig,seat,InverseLerp(6,13.4f,Abs(rideSpeed)));
    }
}

public partial class AnzuRig
{
    public void Straddle(Transform pig,float weight,float dash){
        if(weight==0)return;
        var hip=(joints[5].position+joints[9].position)*.5f;
        var seat=pig.TransformPoint(0,1.068f+pig.GetChild(0).localPosition.y,-.169f);
        transform.position+=(seat-hip)*weight;
        float curl=weight*(24+14*dash);
        TurnJoint(125,-curl,0);TurnJoint(127,curl*.73f,0);
        for(int i=0;i<2;i++){
            int leg=i==0?5:9,arm=i==0?212:233;
            float side=i==0?-1:1;
            var knee=pig.TransformDirection(new Vector3(side,1.01f,1.619f));
            var elbow=pig.TransformDirection(new Vector3(side,-.68f,-.21f));
            PlaceLimb(leg,leg+1,leg+2,pig.TransformPoint(.473f*side,.708f,-.073f),knee,weight);
            PlaceLimb(arm,arm+2,arm+4,pig.TransformPoint(.184f*side,1.005f,.159f),elbow,weight);
            AimJoint(joints[leg+2],joints[leg+3],new Vector3(-side*.29f,-.55f,-1),weight);
            AimJoint(joints[arm+4],joints[arm+11],new Vector3(side*.22f,-.24f,-1),weight);
        }
    }
}
