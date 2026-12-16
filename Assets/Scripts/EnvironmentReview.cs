using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

// The preview rig is available from the command line only. It never changes a player's input bindings.
public partial class Yamate
{
    static readonly (string name,bool cape,Vector3 eye,Vector3 at,float fov,int light)[] surroundings={
        ("01-ocean",true,new(-7,67,182),new(-53,-12,112),64,0),
        ("02-coast",true,new(-46,1,194),new(0,-2,153),57,0),
        ("03-rock",true,new(-41,-6,127),new(-14,-13,132),51,0),
        ("04-ridge",true,new(2.27f,21.05f,160),new(53,5,145),64,0),
        ("05-district",false,new(-81,53,59),new(-43,0,-21),58,0),
        ("06-street",false,new(-54.8f,.87f,22),new(-55,1,-11),59,0),
        ("07-facade",false,new(-55.3f,1.16f,8),new(-60,1.67f,4),63,0),
        ("08-church",false,new(-12.3f,.744f,-26.1f),new(-17.9f,10.264f,-55.9f),49,0),
        ("09-garden",false,new(-21.26f,.524f,-26.15f),new(-25.91f,1.294f,-31.95f),55,0),
        ("10-plaza",false,new(-27,2.64f,6.54f),new(-9,1.04f,4.3f),53,0),
        ("11-sunset",true,new(-2.7f,5.62f,141),new(5.24f,15.3f,160),69,2),
        ("12-night",false,new(-54.2f,1.12f,18),new(-56.4f,1,-12),54,3),
        ("13-deck",false,new(-4.77f,1.52f,-4.73f),new(-2.35f,1.51f,4.57f),62,1),
        ("14-waterfront",false,new(33,-6.2f,20),new(38,-6.6f,-5),64,0),
        ("15-harbour",false,new(.62f,1.64f,4),new(35,0,13),54,0),
        ("16-tower",true,new(.2f,2.6f,26.75f),new(0,2.56f,30),31,1)
    };
    static readonly (string name,bool cape,Vector3 eye,Vector3 at,float fov,int light)[] rooms={
        ("01-gate",false,At(-2.92f,.21f,-18.27f),At(1.21f,.286f,-12.597f),42,0),
        ("02-street",false,Residential(-108.8f,-6.38f,-42),Residential(-109,-5.7f,-8),54,0),
        ("03-hill",false,Residential(-111.49f,-6.346f,11.69f),Residential(-83,-4.674f,7.99f),41,0),
        ("04-garden",false,At(7.381f,1.241f,14.229f),At(8.927f,1.237f,19.552f),55,0),
        ("05-foyer",false,At(1.08f,1.24f,.12f),At(-.61f,1.56f,4.49f),49,0),
        ("06-dining",false,At(-7.42f,1.453f,.364f),At(-7.17f,1.397f,6.94f),53,0),
        ("07-kitchen",false,At(-9.964f,1.439f,9.241f),At(-8.061f,1.376f,12.81f),56,0),
        ("08-wash",false,At(8.987f,1.413f,12.018f),At(10.474f,1.404f,13.322f),49,0),
        ("09-guest",false,At(5.46f,1.469f,1.14f),At(8.42f,1.309f,6.776f),52,0),
        ("10-childhood",false,At(6.98f,5.852f,1.91f),At(8.39f,5.762f,6.911f),51,0),
        ("11-twins",false,At(-8.888f,5.810f,.812f),At(-6.24f,5.640f,5.831f),55,0),
        ("12-yuto",false,At(-10.097f,5.844f,8.61f),At(-6.09f,5.614f,12.07f),54,0),
        ("13-manor",false,At(14.7f,2.88f,-20.19f),At(0,4.23f,1.19f),54,0),
        ("14-stairs",false,At(4.416f,5.906f,5.417f),At(-1.34f,2.917f,5.207f),68,0),
        ("15-stairwell",false,At(.194f,1.45f,.61f),At(.29f,2.81f,5.341f),70,0),
        ("16-night",false,At(-4.7f,.21f,-19.1f),At(1.1f,1.629f,-10.9f),53,3),
        ("17-bath",false,At(8.314f,1.558f,8.404f),At(9.888f,.953f,9.66f),65,0),
        ("18-wc",false,At(8.755f,1.444f,12.792f),At(10.435f,.967f,12.806f),68,0),
        ("19-bench",false,At(7.98f,1.005f,15.297f),At(6.796f,.327f,18.516f),39,0),
        ("20-lawn",false,At(4.21f,1.14f,14.457f),At(6.798f,1.228f,18.976f),82,0)
    };
    static readonly (string name,bool cape,Vector3 eye,Vector3 at,float fov,int light)[] rideViews={
        ("21-tariff",false,Residential(-99.9f,-6.19f,6.19f),Residential(-95.53f,-5.53f,5.63f),31,0),
        ("22-pig",false,default,default,35,0),
        ("23-sprint",false,default,default,38,0),
        ("24-crossing",false,new(-45.81f,1.073f,12.91f),new(-63,.742f,10.427f),55,0)
    };
    void PreviewRide(bool sprint){
        const float dt=1/60f;
        void Tick(int frames,float forward,bool fast){
            for(int i=0;i<frames&&Riding;i++){clock+=dt;Trot(0,forward,fast,false,dt);AnimatePlayer(dt);}
        }
        Warp(At(0,.05f,1.967f));CallPig();bool inside=!Riding;
        Warp(new(-16.8f,1.437f,-67.7f));CallPig();inside&=!Riding;
        Warp(Residential(-109,-7.892f,-39));yaw=0;actor.uniform=!sprint;actor.Dress();
        Physics.SyncTransforms();CallPig();Tick(52,0,false);
        Tick(79,1,false);float normal=rideSpeed;
        Tick(90,1,true);float fastSpeed=rideSpeed;
        CallPig();Tick(90,0,false);
        bool ok=inside&&normal>6.4f&&fastSpeed>12.5f&&pos.z> -17&&!Riding&&motor.radius<.22f;
        Debug.Log($"Anzu: ride indoors={inside} normal={normal:F2} sprint={fastSpeed:F2} dismounted={!Riding} {(ok?"PASS":"FAIL")}");
        Warp(Residential(-101,-7.487f,11));yaw=90;Physics.SyncTransforms();
        CallPig();Tick(333,1,true);
        bool climbed=pos.x> -78&&pos.y> -1.17f;
        for(int i=0;i<55;i++)Trot(-1,0,false,true,dt);
        bool halted=Mathf.Abs(rideSpeed)<.001f&&Mathf.Abs(rideHeading-90)>15;
        Tick(40,-1,false);bool backing=rideSpeed< -2;
        CallPig();Tick(80,0,false);
        Debug.Log("Anzu: ride uphill "+pos+" brake/turn/reverse "+(climbed&&halted&&backing&&!Riding?"PASS":"FAIL"));
        Warp(Residential(-109,-7.892f,-49));yaw=0;Physics.SyncTransforms();
        CallPig();Tick(55,0,false);
        if(sprint)Tick(82,1,true);
        string J(int i)=>pig.InverseTransformPoint(actor.joints[i].position).ToString("F3");
        Debug.Log($"Anzu: rider thigh {J(9)} knee {J(10)} foot {J(11)} toe {J(12)} wrist {J(237)}");
        var focus=pig.position+Vector3.up*1.036f;
        TestLens(focus+(sprint?new Vector3(-3.893f,.24f,1.136f):new Vector3(2.49f,.27f,3.55f)),focus,35);
    }
    void ReviewLight(int preset){
        daylight=preset%3;Sky(preset==3);
    }
    IEnumerator Survey(string pass){
        var views=pass.StartsWith("home")||pass.StartsWith("motion")?rooms:surroundings;
        if(pass.StartsWith("ride"))views=rideViews;
        if(pass.StartsWith("home"))views=System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Concat(rooms,rideViews));
        if(pass=="profile")views=new[]{surroundings[0],surroundings[3],rooms[0],rooms[2],rooms[3],rooms[4],rooms[10],surroundings[7],surroundings[9],rooms[15]};
        int rows=(views.Length+3)/4;
        if(pass.StartsWith("home")||pass=="road")HouseWalk();
        bool profileRun=pass=="profile";
        var dir=Path.Combine(Path.GetDirectoryName(Application.consoleLogPath),"Review",pass);
        Directory.CreateDirectory(dir);
        const int width=2560,height=1440,thumbW=432,thumbH=243;
        Application.targetFrameRate=-1;QualitySettings.vSyncCount=0;Application.runInBackground=true;
        hud.gameObject.SetActive(false);cameraRig.enabled=false;
        var output=new RenderTexture(width,height,24,RenderTextureFormat.ARGB32);
        cameraRig.targetTexture=output;
        var small=new RenderTexture(thumbW,thumbH,0,RenderTextureFormat.ARGB32);
        var sheet=new Texture2D(thumbW*4,thumbH*rows,TextureFormat.RGB24,false);
        var grab=new Texture2D(width,height,TextureFormat.RGB24,false);
        var pixel=new Texture2D(1,1,TextureFormat.RGB24,false);
        var results=new List<string>{"quality,view,width,height,frames,mean_ms,p95_ms,fps"};
        for(int tier=0;tier<(profileRun?3:1);tier++){
            int level=profileRun?tier:1;quality=level;
            for(int i=0;i<views.Length;i++){
                var s=views[i];bool animation=pass.StartsWith("motion");Home(!animation&&s.cape);ReviewLight(animation?0:s.light);
                if(pass.StartsWith("motion"))ReviewRest(i);
                else if(s.name is "22-pig" or "23-sprint")PreviewRide(s.name=="23-sprint");
                else{actor.gameObject.SetActive(profileRun);TestLens(s.eye,s.at,s.fov);}
                for(int j=0;j<(profileRun?30:16);j++){
                    Breeze(1.25f+j/60f);cameraRig.Render();yield return null;
                }
                RenderTexture.active=output;
                if(!profileRun){
                    grab.ReadPixels(new Rect(0,0,width,height),0,0);grab.Apply(false);
                    File.WriteAllBytes(Path.Combine(dir,(pass.StartsWith("motion")?"pose"+i.ToString("D2"):s.name)+".jpg"),grab.EncodeToJPG(96));
                    Graphics.Blit(output,small);RenderTexture.active=small;
                    sheet.ReadPixels(new Rect(0,0,thumbW,thumbH),i%4*thumbW,(rows-1-i/4)*thumbH);
                    RenderTexture.active=null;Debug.Log("Anzu: view "+pass+" "+s.name);continue;
                }
                pixel.ReadPixels(new Rect(0,0,1,1),0,0);RenderTexture.active=null;
                var times=new List<double>();double start=Time.realtimeSinceStartupAsDouble,prev=start;
                const int n=120;
                for(int j=0;j<n;j++){
                    Breeze(1.75f+j/60f);cameraRig.Render();yield return null;
                    if(j==n-1){RenderTexture.active=output;pixel.ReadPixels(new Rect(0,0,1,1),0,0);RenderTexture.active=null;}
                    double now=Time.realtimeSinceStartupAsDouble;times.Add((now-prev)*1000);prev=now;
                }
                times.Sort();double mean=(prev-start)*1000/n;
                string row=string.Format(CultureInfo.InvariantCulture,"{0},{1},{2},{3},{4},{5:F2},{6:F2},{7:F1}",
                    new[]{"High","Ultra","Cinematic"}[level],s.name,width,height,n,mean,times[(int)(n*.95f)-1],1000/mean);
                Debug.Log("Anzu: sample "+row);results.Add(row);
            }
        }
        if(profileRun)File.WriteAllLines(Path.Combine(dir,"frames.csv"),results);
        else{sheet.Apply(false);File.WriteAllBytes(Path.Combine(dir,"sheet.jpg"),sheet.EncodeToJPG(93));}
        cameraRig.targetTexture=null;output.Release();small.Release();Destroy(sheet);Destroy(grab);Destroy(pixel);
        Debug.Log("Anzu: survey complete "+pass+" "+SystemInfo.graphicsDeviceName+" audio="+AudioListener.volume);
#if UNITY_EDITOR
        UnityEditor.EditorApplication.Exit(0);
#else
        Application.Quit(0);
#endif
    }
}
