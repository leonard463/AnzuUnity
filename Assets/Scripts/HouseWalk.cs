using UnityEngine;

public partial class Yamate
{
    // Exercise the real capsule in both directions. Nothing here runs in normal play.
    void HouseWalk(){
        Home(false);Physics.SyncTransforms();
        const float dt=1f/60;
        var path=new (string label,Vector3 p)[]{
            ("fountain",new(-16.8f,-.84f,-2)),("garden",new(-16.8f,-.84f,-10)),
            ("church walk",new(-17.05f,-.81f,-16.45f)),("behind hall",new(-42.98f,-.73f,-16.45f)),
            ("curve",new(-46.09f,-.73f,-15.16f)),("avenue",new(-47.38f,-.73f,-12.05f)),
            ("entry",new(-47.38f,-.73f,6.89f)),("posts",new(-54.3f,-.74f,6.89f)),
            ("crosswalk",new(-59.4f,-.8f,6.89f)),("junction",new(-59.4f,-.8f,11)),
            ("north arm",new(-59.4f,-.8f,28)),("south arm",new(-59.4f,-.8f,-3)),
            ("intersection",new(-59.4f,-.8f,11)),("downhill",Residential(-49,-.8f,11)),
            ("post office",Residential(-109,-7.92f,11)),("gate",Residential(-109,-7.92f,-42)),
            ("paving",At(0,-1.32f,-12.12f)),("steps",At(0,-.33f,-9)),("porch",At(0,0,-1.22f)),
            ("foyer",At(0,0,1.93f)),("dining",At(-5.04f,0,1.93f)),
            ("kitchen",At(-5.04f,0,10.73f)),("passage",At(0,0,10.73f)),
            ("wash",At(7.03f,0,10.32f)),("bath door",At(7.14f,0,9.648f)),("bath",At(8.72f,0,9.648f)),
            ("out of bath",At(7.14f,0,9.648f)),("wc door",At(7.14f,0,12.708f)),("wc",At(9.08f,0,12.46f)),
            ("out of wc",At(7.14f,0,12.708f)),("wash",At(7.03f,0,10.32f)),("passage",At(.517f,0,10.31f)),
            ("garden",At(-1.32f,-.34f,16)),("lawn",At(5.81f,-.34f,17.15f)),
            ("garden door",At(-1.32f,-.34f,15.25f)),("corridor",At(-1.32f,0,10.35f)),
            ("back hall",At(4.2f,0,7.59f)),("east",At(4.2f,0,2.04f)),("guest",At(7.58f,0,2.04f)),
            ("bottom",At(-1.972f,0,2.03f)),("landing",At(-1.972f,.72f,5.33f)),
            ("upstairs",At(4.21f,4.32f,5.33f)),("gallery",At(4.21f,4.32f,2.04f)),
            ("childhood",At(7.57f,4.32f,2.04f)),("twins",At(-6.54f,4.32f,2.04f)),
            ("gallery",At(4.21f,4.32f,2.04f)),("library",At(4.21f,4.32f,10.7f)),
            ("study",At(-6.91f,4.32f,10.7f))
        };
        Warp(path[0].p);
        int hits=0,miss=0;
        for(int i=1;i<path.Length*2-1;i++){
            var (label,p)=path[i<path.Length?i:path.Length*2-2-i];
            int count=120+(int)(Gap(p)*40);int stop=0;
            for(int j=0;j<count&&Gap(p)>.095f;j++){
                var previous=pos;
                Step(Vector3.ProjectOnPlane(p-pos,Vector3.up).normalized,true,false,false,false,dt);
                if((pos-previous).sqrMagnitude<.000001f)stop++;else stop=0;
                if(stop>14||pos.y< -12)break;
            }
            speed=Vector3.zero;
            for(int j=0;j<18;j++)Step(Vector3.zero,false,false,false,false,dt);
            if(Gap(p)>.24f||Mathf.Abs(p.y-pos.y)>.275f){
                var source=Physics.SphereCast(pos+Vector3.up*.52f,.2f,(p-pos).normalized,out var hit,1.18f,1)?hit.collider.name:"surface";
                Debug.Log($"Anzu: walk FAIL {label} at {pos} expected {p} obstruction {source}");miss++;
                Warp(p+Vector3.up*.1f);vy=0;
            }else hits++;
        }
        Debug.Log($"Anzu: walk {hits} reached, {miss} missed");
        Home(false);Warp(path[0].p);Physics.SyncTransforms();CallPig();
        int gates=0;
        for(int i=0;i<45&&Riding;i++)Trot(0,0,false,false,dt);
        for(int i=1;i<=9&&Riding;i++){
            var p=path[i].p;
            for(int j=0;j<340&&Gap(p)>.15f;j++){
                var dir=p-pos;
                yaw=Mathf.Atan2(dir.x,dir.z)*Mathf.Rad2Deg;
                Trot(0,1,false,false,dt);
            }
            if(Gap(p)>.15f){Debug.Log("Anzu: ride blocked at "+pos+" toward "+path[i].label);break;}
            gates++;
        }
        Debug.Log($"Anzu: ride entry waypoints {gates}/9 "+(gates==9?"PASS":"FAIL"));
        ReleasePig();
        Warp(At(9.43f,.041f,12.51f));Visit();
        for(int i=0;i<57;i++)Step(Vector3.zero,false,false,false,false,dt);
        var cover=lid;bool partial=Opening>.05f&&Opening<.95f&&cover;
        Visit();
        for(int i=0;i<67;i++)Step(Vector3.zero,false,false,false,false,dt);
        bool shut=partial&&activity==""&&Quaternion.Angle(cover.localRotation,Quaternion.Euler(0,90,0))<.1f;
        Debug.Log("Anzu: interrupted lid "+(shut?"PASS":"FAIL"));
    }

    void ReviewRest(int index){
        int scene=index/4,frame=index%4;
        Vector3[] origin={At(-5.77f,4.346f,2.506f),At(8.68f,.029f,9.677f),At(-5.13f,.036f,3.43f),At(6.92f,-.32f,17.39f),At(9.467f,.036f,12.611f)};
        Vector3[] eye={At(-7.73f,5.914f,1.718f),At(8.321f,1.761f,8.422f),At(-5.016f,1.68f,1.452f),At(8.802f,1.17f,16.532f),At(8.101f,1.435f,12.903f)};
        Vector3[] centre={At(-5.137f,5.246f,3.46f),At(9.512f,.856f,9.68f),At(-6.06f,1.076f,3.51f),At(6.91f,.599f,18.1f),At(10.229f,.889f,12.34f)};
        string[] target={"lie","bath","sit","sit","wc"};
        Warp(origin[scene]);Physics.SyncTransforms();Visit();
        bool valid=activity==target[scene];
        void Tick(Vector3 dir){
            Step(dir,false,false,false,false,1/60f);AnimatePlayer(1/60f);
        }
        for(int j=0;j<154;j++)Tick(Vector3.zero);
        float neck=actor.joints[127].position.y-WaterLevel;
        if(scene==1)valid&=Mathf.Abs(neck-.017f)<.01f;
        float duration=RestTime;
        float f=(scene==0?new[]{0,.39f,.62f,1}:new[]{0,.322f,.631f,1})[frame];
        float delta=0;
        for(int j=0;j<Mathf.CeilToInt(duration*60*f)+ (frame==3?2:0);j++){
            Vector3 prev=actor.transform.position;Tick(Vector3.left);delta=Mathf.Max(delta,Vector3.Distance(prev,actor.transform.position));
        }
        valid&=delta<.113f&&(frame==0?Seated:frame==3?activity=="":rising);
        if(scene==4)valid&=frame==0?Opening>.99f:frame<3||!lid;
        Debug.Log($"Anzu: motion {scene} at {f} jump {delta:F3} neck {neck:F2} {(valid?"PASS":"FAIL")}");
        TestLens(eye[scene],centre[scene],scene is 4 or 1?58:48);
    }
}
