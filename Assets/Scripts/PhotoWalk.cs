using System;
using System.IO;
using UnityEngine;

public partial class Yamate
{
    static readonly (Vector3 eye,Vector3 at,float fov)[] stations={
        (new(-12.3f,.744f,-26.1f),new(-17.9f,10.264f,-55.9f),49),
        (new(-15.7f,2.974f,-55.64f),new(-16.89f,4.854f,-80.17f),38),
        (new(-21.26f,.524f,-26.15f),new(-25.91f,1.294f,-31.95f),50),
        (new(-.01f,.955f,22.75f),new(.01f,11.2f,160),27),
        (new(-3.898f,2.969f,91),new(0,7.5f,160),37),
        (new(10.5f,8.21f,133.12f),new(0,14.74f,160),44)
    };
    Vector3 entry,entryAngles;
    float oldYaw,oldPitch;
    bool lookAtCamera=true;
    Quaternion gaze=Quaternion.identity,frozenHead;
    void ToggleGaze(){
        lookAtCamera=!lookAtCamera;
        Say(lookAtCamera?"看向镜头":"自然视线");
    }
    void AimHead(float dt){
        var head=actor.head;
        Vector3 local=head.InverseTransformDirection((lens.position-head.position).normalized);
        // The model looks along local -Z. Fade out behind the shoulders to avoid a left/right snap.
        float turn=Mathf.Atan2(-local.x,-local.z)*Mathf.Rad2Deg;
        float tilt=Mathf.Asin(Mathf.Clamp(local.y,-1,1))*Mathf.Rad2Deg;
        float weight=lookAtCamera?Mathf.SmoothStep(1,0,Mathf.InverseLerp(102,157,Mathf.Abs(turn))):0;
        var target=Quaternion.Euler(Mathf.Clamp(tilt,-29,32)*weight,Mathf.Clamp(turn,-62,62)*weight,0);
        gaze=Quaternion.Slerp(gaze,target,1-Mathf.Exp(-11*dt));
        head.localRotation*=gaze;
    }
    void RotateView(float horizontal,float vertical){
        yaw=Mathf.DeltaAngle(0,yaw+horizontal);
        pitch=Mathf.DeltaAngle(0,pitch+vertical);
    }
    // The extra orbit moves only the camera. Drive input always uses the underlying yaw.
    Vector2 rideOrbit;
    bool lookingAround;
    void LookInput(float horizontal,float vertical,bool rightHeld,float dt){
        if(!Riding||photo||scope){RotateView(horizontal,vertical);return;}
        lookingAround=rightHeld&&!gettingOff;
        if(lookingAround){
            rideOrbit.x=Mathf.DeltaAngle(0,rideOrbit.x+horizontal);
            rideOrbit.y=Mathf.DeltaAngle(0,rideOrbit.y+vertical);
        }else{
            rideOrbit*=Mathf.Exp(-15*dt);
            if(rideOrbit.sqrMagnitude<.001f)rideOrbit=Vector2.zero;
            RotateView(horizontal,vertical);
        }
    }
    void Orbit()
    {
        if(photo||scope)return;
        float h=slide>0||activity is "grass" or "push"||pose==7?.51f:Seated?.98f:.88f;
        if(activity=="bath")h=1.29f;
        Vector3 target=actor.transform.position+Vector3.up*h;
        target+=Quaternion.Euler(0,yaw,0)*new Vector3(.53f,.38f,0)*reach;
        var rotation=Quaternion.Euler(pitch+rideOrbit.y,yaw+rideOrbit.x,0);
        var dir=rotation*Vector3.back;
        float d=Mathf.Lerp(range,2.47f,reach)+(Riding?mountPhase*.971f:0);
        // Slide off the character's centreline when looking straight up.
        float sky=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.25f,.93f,-dir.y));
        var center=target;
        target+=rotation*Vector3.right*(sky*.94f);
        // Let the boom pass over the gallery rail when leaving the hatch.
        float lift=coast&&Gap(Tower)<3.3f&&!Seated?.68f*Mathf.SmoothStep(0,1,(pos.y-18.76f)/.86f):0;
        var pivot=target+Vector3.up*lift;
        if(Physics.SphereCast(pivot,.084f,dir,out var hit,d,1))d=Mathf.Max(.22f,hit.distance-.05f);
        Vector3 eye=pivot+d*dir;
        if(lift>0)rotation*=Quaternion.AngleAxis(Mathf.Atan2(lift*Mathf.Cos(pitch*Mathf.Deg2Rad),d+lift*dir.y)*Mathf.Rad2Deg,Vector3.right);
        eye.y=Mathf.Max(eye.y,actor.transform.position.y+(Seated?.84f:.44f));
        if(Riding&&(lookingAround||rideOrbit!=Vector2.zero))
            rotation=Quaternion.FromToRotation(rotation*Vector3.forward,center-eye)*rotation;
        lens.SetPositionAndRotation(eye,rotation);cameraRig.fieldOfView=42;
    }
    void TogglePhoto(){
        if(scope)EndLens();
        if(photo){EndLens();return;}
        photo=true;entry=lens.position;frozenHead=actor.head.localRotation;
        oldPitch=pitch;oldYaw=yaw;zoom=42;CancelBeret(false);Voice("photo");
        if(Riding)RotateView(rideOrbit.x,rideOrbit.y);
        entryAngles=new Vector3(pitch,yaw,0);
    }
    void EndLens(){
        if(photo&&heartDoll.activeSelf)dollExpiry=clock+10;
        if(frozen)actor.head.localRotation=frozenHead;
        gaze=Quaternion.identity;
        photo=scope=false;pitch=oldPitch;yaw=oldYaw;
        actor.gameObject.SetActive(true);Orbit();
    }
    void Reframe(Vector3 p,Vector3 angles){
        lens.position=p;yaw=angles.y;pitch=Mathf.DeltaAngle(0,angles.x);
        lens.rotation=Quaternion.Euler(pitch,yaw,0);cameraRig.fieldOfView=zoom;
    }
    public void Frame(int index)
    {
        if(!photo)TogglePhoto();
        var s=stations[index+(coast?3:0)];zoom=s.fov;
        Reframe(s.eye,Quaternion.LookRotation(s.at-s.eye).eulerAngles);
    }
    public void TestLens(Vector3 eye,Vector3 target,float fov){
        zoom=fov;Reframe(eye,Quaternion.LookRotation(target-eye).eulerAngles);
    }
    bool savePicture;
    void Fly(Vector3 wish,bool fast,float dt)
    {
        if(scope&&Down(KeyCode.J)){EndLens();return;}
        zoom=Mathf.Clamp(zoom-Input.mouseScrollDelta.y*2,5,95);
        lens.rotation=Quaternion.Euler(pitch,yaw,0);cameraRig.fieldOfView=zoom;
        if(Down(KeyCode.V))Birds();
        if(scope)return;
        var eye=lens.position+(wish+Vector3.up*((Held(KeyCode.Space)?1:0)-(Held(KeyCode.C)?1:0)))*(fast?12:3.1f)*dt;
        if(Physics.Raycast(eye+Vector3.up*.35f,Vector3.down,out var hit,.52f,1))
            eye.y=Mathf.Max(eye.y,hit.point.y+.09f);
        var delta=eye-actor.transform.position;
        if(delta.sqrMagnitude<9)eye.y=Mathf.Max(eye.y,actor.transform.position.y+(Seated?.85f:.57f));
        lens.position=eye;
        if(Down(KeyCode.X))grid=!grid;
        if(Down(KeyCode.L)){
            Reframe(eye,Quaternion.LookRotation(actor.transform.position+Vector3.up*.92f-eye).eulerAngles);
        }
        if(Down(KeyCode.R)){zoom=42;Reframe(entry,entryAngles);}
        if(Down(KeyCode.Return)||Input.GetKeyDown(KeyCode.KeypadEnter))Shutter();
    }
    // Free compositions count from the approach, the nave or the grove.
    int Landmark(){
        if(coast)return -1;
        for(int i=0;i<3;i++){
            var s=stations[i];
            var point=cameraRig.WorldToViewportPoint(s.at);
            if(Vector3.Distance(lens.position,s.eye)<9&&point.z>0&&point.x>0&&point.x<1&&point.y>0&&point.y<1)return i;
        }
        return -1;
    }
    void Shutter(){
        Note("拍下了一张纪念照。","photo");
        string path=Path.Combine(dataRoot,"Photos");Directory.CreateDirectory(path);
        var filename=DateTime.Now.ToString("yyyyMMdd-HHmmss-fff")+".png";
        savePicture=true;hud.gameObject.SetActive(false);ScreenCapture.CaptureScreenshot(Path.Combine(path,filename));
        int subject=Landmark();
        if(subject>=0){
            album|=1<<subject;PlayerPrefs.SetInt("YamateAlbum",album);PlayerPrefs.Save();
        }
        Invoke(nameof(ShowHud),.08f);
        Say(album==7?"纪念照已集齐 · 树下可读绘本":"照片已保存");
    }
    void ShowHud(){savePicture=false;RefreshHud(0);}
}
