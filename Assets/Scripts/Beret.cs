using UnityEngine;
using static UnityEngine.Mathf;

public partial class Yamate
{
    float tossAt=-10,travel,reach;
    bool airborne,waitRelease,released;
    Vector3 startHat,landing;
    enum Souvenir { None, Pool, Lamp, Tower }
    Souvenir destination;

    void CancelBeret(bool reset){
        ready=false;reach=0;
        if(reset){airborne=waitRelease=released=false;tossAt=-10;}
        if(!airborne)actor.beret.gameObject.SetActive(false);
    }
    bool WindingUp=>airborne&&!released;
    void BeretInput(bool held,bool click){
        if(!held)waitRelease=false;
        if(activity!=""||airborne||waitRelease)return;
        if(held&&!ready){ready=true;released=false;pose=-1;}
        if(!ready||held&&!click)return;
        ready=false;waitRelease=held;airborne=true;released=false;tossAt=clock;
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
        reach=MoveTowards(reach,ready||WindingUp?1:0,dt*(released?4:9));
        float swing=airborne?age:0;
        if(WindingUp)swing=Min(age,AnzuRig.LetGo);
        actor.FollowThrough(speed+Vector3.up*(jumps==0?0:vy),clock,dt,reach,swing);
        var hat=actor.beret;
        hat.gameObject.SetActive(ready||airborne);
        if(!ready&&!airborne)return;
        if(!released){
            // Capture the fully extended hand even if this tick crossed release.
            startHat=actor.Grip;
            hat.SetPositionAndRotation(startHat,actor.transform.rotation*Quaternion.Euler(
                -8*Sin(swing*8),0,11-34*Sin(swing*6)));
            if(ready||age<AnzuRig.LetGo)return;
            released=true;
        }
        float elapsed=age-AnzuRig.LetGo;
        float u=Clamp01(elapsed/travel);
        float arc=Clamp(travel*1.58f,.73f,2.1f);
        var position=Vector3.Lerp(startHat,landing,u)+Vector3.up*(4*arc*u*(1-u));
        hat.SetPositionAndRotation(position,Quaternion.Euler(8*Sin(elapsed*9),elapsed*685,-14*Cos(elapsed*6)));
        if(u<1)return;
        airborne=false;
        hat.gameObject.SetActive(false);
        starGoal=landing;shotTime=clock;
        if(destination==Souvenir.Lamp||destination==Souvenir.Tower)Sky(!night);
        if(destination==Souvenir.Pool){show=Random.Range(0,pictures);showUntil=clock+8;}
    }
}
