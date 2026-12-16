using UnityEngine;
using static UnityEngine.Mathf;

public partial class Yamate
{
    // Distance added between the original edge of the park and the brow of the hill.
    public const float ParkRoadLength=26;
    static Vector3 Residential(float x,float h,float z)=>new(x-ParkRoadLength,h,z);
    static Vector3 At(float x,float h,float z)=>Residential(-128-z,h-6.45f,x-42);
    bool rising;
    Transform lid;
    float Opening=>Ease(phase,.67f,1.24f);
    float Sitting=>Ease(phase,1.65f,2.29f);
    void OpenSeat(){
        Settle(At(10.321f,.46f,12.34f),Vector3.back,false,false);
        activity="wc";
        lid=park.transform.Find("Yamate streets/Takakura/BGLid");
    }
    void ToiletTravel(){
        var edge=At(9.802f,.028f,12.34f);
        var root=Vector3.Lerp(returnPoint,edge,Ease(phase,0,.55f));
        var approach=Quaternion.Slerp(restApproach,Quaternion.LookRotation(Vector3.back),Ease(phase,0,.48f));
        var turn=Quaternion.Slerp(approach,seatAngle,Ease(phase,1.19f,1.767f));
        actor.transform.SetPositionAndRotation(Vector3.Lerp(root,place,Sitting),turn);
        lid.localRotation=Quaternion.Euler(91*Opening,90,0);
    }
    Transform pulledChair;
    Vector3 chairHome;
    void PushIn(){
        if(lid){lid.localRotation=Quaternion.Euler(0,90,0);lid=null;}
        if(!pulledChair)return;
        pulledChair.position=chairHome;pulledChair.GetComponent<Collider>().enabled=true;pulledChair=null;
    }
    float phase;
    string afterRest;
    Quaternion restApproach,seatAngle,bedAngle;
    Vector3 restEdge;
    float RestTime=>activity switch{"wc"=>2.34f,"lie"=>1.72f,"bath"=>2.18f,_=>.89f};
    const float WaterLevel=-6.45f+.74f;
    static float Ease(float x,float a,float b)=>SmoothStep(0,1,InverseLerp(a,b,x));
    // All seat points describe the top of the supporting surface. Keep the capsule on dry ground.
    void Settle(Vector3 point,Vector3 facing,bool rail,bool lie,bool soak=false){
        Begin(soak?"bath":lie?"lie":"sit");hug=rail;rising=false;phase=0;afterRest="";
        restApproach=actor.transform.rotation;
        seatAngle=Quaternion.LookRotation(-facing);
        bedAngle=seatAngle*Quaternion.Euler(0,90,0);
        place=point-Vector3.up*(lie?.67f:.74f);
        restEdge=place;
        if(lie){
            float side=Vector3.Dot(returnPoint-point,facing)<0?-1:1;
            seatAngle=Quaternion.LookRotation(-side*facing);
            restEdge=place+side*facing*(pos.x+ParkRoadLength< -115?.52f:.159f)-Vector3.up*.078f;
        }
        if(soak){
            restEdge=At(9.91f,.066f,9.82f);
            place=At(9.91f,-.49f,9.944f);seatAngle=Quaternion.LookRotation(Vector3.left);
        }
        if(rail)Voice("rail");
    }
    void Rise(string next=""){
        if(rising)return;
        if(OnGround)phase=.92f;
        rising=true;afterRest=next;playingToy=false;plush.SetActive(false);book.SetActive(false);
    }
    void FinishRise(){
        PushIn();
        var next=afterRest;afterRest="";rising=false;activity="";phase=0;
        actor.transform.position=pos;
        if(next=="pray"){Begin("pray");actor.transform.rotation=Quaternion.identity;Voice("pray");}
        if(next=="lie"||next=="sit")TryRest(false,next=="lie");
        if(next=="push"){Begin("push");Voice("push");}
    }
    void RestTravel(float dt){
        phase=MoveTowards(phase,rising?0:RestTime,dt);
        if(phase<=0&&rising){FinishRise();return;}
        if(activity=="wc"){ToiletTravel();return;}
        if(activity=="bath"){
            // Reverse the same path on exit, starting with the hands braced on the rim.
            var outside=At(8.812f,0,9.681f);
            Vector3 p=Vector3.Lerp(returnPoint,outside,Ease(phase,0,.49f));
            float cross=Ease(phase,.49f,1.47f);
            p=Vector3.Lerp(p,restEdge,cross)+Vector3.up*(.31f*Sin(PI*cross));
            actor.transform.position=Vector3.Lerp(p,place,Ease(phase,1.47f,2.18f));
            actor.transform.rotation=Quaternion.Slerp(restApproach,seatAngle,Ease(phase,.14f,1.27f));
            return;
        }
        float u=Ease(phase,.083f,.86f),fold=Ease(phase,.827f,1.69f);
        var root=Vector3.Lerp(returnPoint,restEdge,u)+Vector3.up*(Sin(u*PI)*(hug?.31f:.069f));
        if(pulledChair){
            float slide=Ease(phase,0,.28f)*(1-Ease(phase,.6f,.88f));
            var away=seatAngle*Vector3.forward;
            pulledChair.position=chairHome+away*(.525f*slide);
            var lateral=seatAngle*Vector3.right;
            float side=Vector3.Dot(returnPoint-place,lateral)<0?-1:1;
            root+=side*lateral*(.441f*Sin(PI*u))+away*(.304f*slide);
        }
        var rot=Quaternion.Slerp(restApproach,seatAngle,Ease(phase,0,.523f));
        if(activity=="lie"){
            root=Vector3.Lerp(root,place,fold);
            rot=Quaternion.Slerp(rot,bedAngle,Ease(phase,.868f,1.44f));
        }
        actor.transform.SetPositionAndRotation(root,rot);
    }
    void RestMotion(){
        if(activity=="wc"){
            actor.RestPose(Sitting,0,0,rising);
            float reach=Ease(phase,.385f,.667f)*(1-Ease(phase,1.157f,1.42f));
            float angle=91*Opening*Deg2Rad;
            actor.LiftLid(At(10.57f-.351f*Cos(angle),.499f+.351f*Sin(angle),12.194f),reach,Opening);
            return;
        }
        bool bath=activity=="bath";
        float fold=activity=="lie"?Ease(phase,.921f,1.708f):0;
        float sit=bath?Ease(phase,1.471f,2.117f):Ease(phase,.292f,.867f);
        if(bath||rising||phase<RestTime)actor.RestPose(sit,fold,bath?phase:0,rising);
        if(bath){
            float neck=actor.joints[127].position.y;
            actor.transform.position+=Vector3.up*((WaterLevel+.017f-neck)*Ease(phase,1.855f,2.18f));
        }
    }
    string HomeSeat(bool enter){
        if(coast||pos.x+ParkRoadLength> -118)return "";
        // Test both storey and range so a bed upstairs never activates downstairs.
        if(Abs(pos.y+2.13f)<.94f){
            foreach(float z in new[]{3.696f,6.215f}){
                var mattress=At(-4.74f,4.999f,z);
                if(Gap(mattress)>1.96f||pos.z< -48.696f||pos.z> -45.51f)continue;
                if(enter)Settle(mattress,Vector3.right,false,true);
                return "躺下";
            }
        }
        if(Abs(pos.y+6.45f)<.94f){
            if(pos.x+ParkRoadLength< -139.93f&&pos.z> -33.12f&&Gap(At(10.321f,0,12.34f))<1.53f){
                if(enter)OpenSeat();
                return "开盖坐下";
            }
            if(pos.x+ParkRoadLength> -139.64f&&Gap(At(9.91f,0,9.681f))<1.906f&&pos.z> -33.742f){
                if(enter)Settle(At(9.91f,.74f,9.73f),Vector3.right,false,false,true);
                return "泡澡";
            }
            float dist=1.436f;Vector3 chair=default,look=default;int row=0,direction=0;
            for(int i=0;i<4;i++)for(int side=-1;side<=1;side+=2){
                Vector3 seat=At(-7.19f+side*1.116f,.583f,2.437f+.989f*i);
                if(Gap(seat)>=dist)continue;
                dist=Gap(seat);chair=seat;look=Vector3.back*side;row=i;direction=side;
            }
            if(look!=Vector3.zero){
                if(enter){
                    Settle(chair,look,false,false);
                    pulledChair=park.transform.Find($"Yamate streets/Takakura/Seat {row} {direction}");
                    chairHome=pulledChair.position;
                    pulledChair.GetComponent<Collider>().enabled=false;
                }
                return "入座";
            }
            if(Gap(At(6.91f,0,18.34f))<1.825f){
                if(enter)Settle(At(6.91f,.086f,18.31f),Vector3.right,false,false);
                return "坐下";
            }
        }
        return "";
    }
}

public partial class AnzuRig
{
    public void StandFromGround(float progress){
        float[] idle=clips["idle"].values;
        float f=SmoothStep(0,1,progress);
        pivot.localRotation=Quaternion.Slerp(pivot.localRotation,Read(idle,1),f);
        pivot.localPosition=Vector3.Lerp(pivot.localPosition,Vector3.up*(.82f+idle[0]-(barefoot?.035f:0)),f);
        groove.localPosition=Vector3.Lerp(groove.localPosition,new(idle[5],idle[6],idle[7]),f);
        for(int i=0;i<joints.Length;i++)
            joints[i].localRotation=Quaternion.Slerp(joints[i].localRotation,Read(idle,8+i*4),f);
        TurnJoint(125,-25*Sin(PI*f),0);
    }
    public void LiftLid(Vector3 target,float reach,float amount){
        float lean=reach*(1-.71f*amount);
        TurnJoint(125,41*lean,0);
        TurnJoint(127,8*lean,0);
        PlaceLimb(233,235,237,target,Vector3.right+Vector3.down,reach);
    }
    // Blend the original authored skeletons at the hip and at every joint, including the lying pivot.
    public void RestPose(float seated,float recline,float bath,bool rising){
        float[] idle=clips["idle"].values,sit=clips["sit"].values,lie=clips["lie"].values;
        Quaternion Blend(int i)=>Quaternion.Slerp(Quaternion.Slerp(Read(idle,i),Read(sit,i),seated),Read(lie,i),recline);
        for(int i=0;i<joints.Length;i++)joints[i].localRotation=Blend(8+4*i);
        pivot.localRotation=Blend(1);
        float lean=Sin(PI*seated)*(rising?1:.79f);
        TurnJoint(125,-24*lean-9*Sin(PI*recline),0);
        TurnJoint(127,14*lean+12*Sin(PI*recline),0);
        if(bath<=0)return;
        float Ease(float a,float b)=>SmoothStep(0,1,InverseLerp(a,b,bath));
        float support=Ease(.69f,1.35f)*(1-Ease(1.86f,2.174f));
        Vector3 rim=new(-137.68f-Yamate.ParkRoadLength,-5.636f,-32.09f);
        for(int i=0;i<2;i++){
            int leg=i==0?5:9,arm=i==0?212:233;
            float side=i==0?-1:1;
            float u=Ease(.415f+.481f*i,.993f+.48f*i);
            var step=new Vector3(-137.69f-Yamate.ParkRoadLength+.125f*side,-6.346f+1.029f*Sin(PI*u)+.09f*u,-33.281f+1.155f*u+.126f*side);
            PlaceLimb(leg,leg+1,leg+2,step,Vector3.right, Ease(.36f,.556f)*(1-Ease(1.414f,1.646f)));
            PlaceLimb(arm,arm+2,arm+4,rim+Vector3.forward*(side*.644f)+Vector3.right*.051f,
                new Vector3(-1,.27f,side),support);
        }
    }
}
