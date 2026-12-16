using UnityEngine;
using static UnityEngine.Mathf;

public partial class Yamate
{
    float tossAt=-10,travel,reach;
    bool airborne,waitRelease,landed;
    Vector3 startHat,landing;
    enum Souvenir { None, Pool, Lamp, Tower }
    Souvenir destination;

    void CancelBeret(bool reset){
        ready=false;reach=0;
        if(reset){airborne=waitRelease=landed=false;tossAt=-10;}
        if(!airborne)actor.beret.gameObject.SetActive(false);
    }
    bool WindingUp=>airborne&&clock-tossAt<.17f;
    void BeretInput(bool held,bool click){
        if(!held)waitRelease=false;
        if(activity!=""||airborne||waitRelease)return;
        if(held&&!ready){ready=true;pose=-1;}
        if(!ready||held&&!click)return;
        ready=false;waitRelease=held;airborne=true;landed=false;tossAt=clock;
        startHat=actor.wrist.position;
        var ray=new Ray(lens.position,lens.forward);
        float reachLimit=coast?36:22;
        float best=Physics.Raycast(ray,out var hit,reachLimit,1)?hit.distance:reachLimit;
        landing=ray.GetPoint(Min(14,best));
        destination=Souvenir.None;
        void Spot(Vector3 p,float radius,Souvenir id){
            var along=Vector3.Dot(p-ray.origin,ray.direction);
            if(along>0&&along-radius<=best&&(p-ray.GetPoint(along)).sqrMagnitude<radius*radius){
                destination=id;landing=p;best=along;
            }
        }
        if(coast)Spot(Tower+Vector3.up*15.6f,2.8f,Souvenir.Tower);
        else{
            Spot(Pool+Vector3.up*1.66f,2.1f,Souvenir.Pool);
            foreach(var l in lampPositions)Spot(l-Vector3.up*.55f,.96f,Souvenir.Lamp);
        }
        if(destination==Souvenir.None&&best>14&&ray.direction.y<.2f&&
            Physics.Raycast(landing+Vector3.up*.1f,Vector3.down,out var ground,6,1))landing=ground.point+Vector3.up*.07f;
        travel=Clamp(.38f+Vector3.Distance(pos,landing)*.041f,.48f,1.32f);
    }

    void UpdateBeret(float dt){
        float age=clock-tossAt;
        const float windup=.17f;
        float swing=airborne?SmoothStep(0,1,age/windup):0;
        reach=MoveTowards(reach,ready||airborne&&age<.23f?1:0,dt*9);
        actor.FollowThrough(speed+Vector3.up*(jumps==0?0:vy),clock,dt,reach,swing);
        var hat=actor.beret;
        hat.gameObject.SetActive(ready||airborne);
        if(!ready&&!airborne)return;
        if(ready||age<=windup){
            startHat=actor.wrist.position+actor.transform.TransformDirection(new Vector3(-.055f,.045f,-.096f));
            hat.SetPositionAndRotation(startHat,actor.transform.rotation*Quaternion.Euler(4,0,11-21*swing));
            return;
        }
        float u=Clamp01((age-windup)/travel);
        float arc=Clamp(travel*1.58f,.73f,2.1f);
        var position=Vector3.Lerp(startHat,landing,u)+Vector3.up*(4*arc*u*(1-u));
        if(u>=1&&!landed){
            landed=true;starGoal=landing;shotTime=clock;
            if(destination==Souvenir.Lamp||destination==Souvenir.Tower)Sky(!night);
            if(destination==Souvenir.Pool){show=Random.Range(0,pictures);showUntil=clock+8;}
        }
        if(landed){
            float t=Clamp01((age-windup-travel)/(.61f*travel+.19f));
            position=Vector3.Lerp(landing,actor.wrist.position,t)+Vector3.up*(4*arc*t*(1-t))+
                actor.transform.right*(Sin(t*PI)*.81f);
            if(t>=1){airborne=false;hat.gameObject.SetActive(false);return;}
        }
        hat.SetPositionAndRotation(position,Quaternion.Euler(8*Sin(age*9),age*615,17*Cos(age*6)));
    }
}
