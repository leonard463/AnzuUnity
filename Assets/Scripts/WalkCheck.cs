using System.Collections;
using System.IO;
using UnityEngine;

// Opt-in standalone smoke check. The player starts silent and exits by itself.
public partial class Yamate
{
    bool checking;
    IEnumerator CheckPlayer()
    {
        checking=true;Application.runInBackground=true;
        Time.captureDeltaTime=1f/45;
        var path=Path.GetDirectoryName(Application.consoleLogPath);
        var view=new RenderTexture(1440,810,24,RenderTextureFormat.ARGB32);
        cameraRig.targetTexture=view;
        canvas.worldCamera=cameraRig;canvas.planeDistance=.2f;
        canvas.renderMode=RenderMode.ScreenSpaceCamera;
        const float dt=1f/45;
        void Grab(string name){
            RenderTexture.active=view;
            var tex=new Texture2D(view.width,view.height,TextureFormat.RGB24,false);
            tex.ReadPixels(new Rect(0,0,view.width,view.height),0,0);tex.Apply();
            File.WriteAllBytes(Path.Combine(path,name+".png"),tex.EncodeToPNG());
            RenderTexture.active=null;Destroy(tex);
            Debug.Log("Anzu: "+name+" at "+pos);
        }
        int failures=0;
        void Verify(string label,bool ok){
            Debug.Log("Anzu: "+label+(ok?" PASS":" FAIL"));
            if(!ok)failures++;
        }
        Vector3 start=pos;
        for(int frame=0;frame<=694;frame++){
            yield return null;
            switch(frame){
                case 22:Verify("quiet arrival",panel==0&&bubble.alpha==0);Grab("player");Panels(4);break;
                case 34:
                    Grab("player-menu");window.Find("Help").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
                    Verify("menu to help",panel==2);break;
                case 43:Grab("player-help");Panels(3);break;
                case 51:Grab("player-settings");Panels(1);break;
                case 59:Grab("player-map");Panels(0);Pose(1);
                    Verify("Alice foundation",actor.pieces[^1].enabled&&actor.pieces[10].sharedMesh.triangles.Length>50000);break;
                case 78:Grab("player-alice");Outfit();break;
                case 99:Grab("player-pose");start=pos;break;
                case 118:Grab("player-hold");break;
                case 142:Grab("player-throw");Verify("hat stays on, spare in flight",actor.pieces[System.Array.IndexOf(actor.tags,24)].enabled&&airborne&&actor.beret.gameObject.activeSelf);break;
                case 161:Verify("moving during throw",Vector3.Distance(pos,start)>1&&actor.FabricMotion>.15f);break;
                case 205:Verify("beret returned",!airborne&&!ready&&!actor.beret.gameObject.activeSelf);Home(false);Outfit();RotateView(0,-88);break;
                case 220:Grab("player-sky");Verify("zenith",lens.forward.y>.999f);RotateView(370,-270);break;
                case 228:Verify("full pitch",Mathf.Abs(lens.forward.y)<.01f);Frame(0);break;
                case 247:Grab("player-church");TestLens(new Vector3(-4.77f,1.52f,-4.73f),new Vector3(-2.35f,1.51f,4.57f),62);break;
                case 270:Grab("player-deck");TestLens(new Vector3(.62f,1.64f,4),new Vector3(35,0,13),54);break;
                case 294:Grab("player-bay");Sky(true);break;
                case 317:Grab("player-bay-night");Sky(false);Home(false);Warp(new Vector3(-12.37f,-.846f,4.4f));break;
                case 336:Grab("player-hint");Verify("nearby prompt",bubble.alpha>.98f&&Hint().Contains("许愿"));Wish();break;
                case 366:Verify("wish",wishUntil>clock);Home(false);Frame(0);TestLens(pos+new Vector3(1.48f,1.438f,.03f),pos+Vector3.up*1.31f,28);break;
                case 387:Grab("player-portrait");Home(true);Frame(0);break;
                case 407:Grab("player-cape");Home(false);Outfit();Sky(true);break;
                case 425:Grab("player-night");Home(false);Sky(false);Outfit();break;
                case 439:TogglePhoto();break;
                case 452:Grab("player-air");TogglePhoto();Home(false);break;
                case 454:yaw=-75;pitch=-2;break;
                case 467:BeretInput(true,true);break;
                case 519:
                    Debug.Log($"Anzu: throw target={destination} travel={travel:F3} elapsed={clock-tossAt:F3} landed={landed}");
                    Verify("pool on impact",showUntil>clock&&destination==Souvenir.Pool);break;
                case 555:Verify("second return",!airborne&&!actor.beret.gameObject.activeSelf);Home(false);break;
                case 557:
                    var delta=lampPositions[0]-Vector3.up*.55f-pos-Vector3.up*1.26f;
                    yaw=Quaternion.LookRotation(delta).eulerAngles.y;pitch=Quaternion.LookRotation(delta).eulerAngles.x;break;
                case 640:
                    Debug.Log($"Anzu: lamp target={destination} travel={travel:F3} elapsed={clock-tossAt:F3} landed={landed}");
                    Verify("lamp on impact",night&&destination==Souvenir.Lamp);break;
                case 683:Verify("lamp return",!airborne);break;
            }
            if(panel==0){
                clock+=dt;
                bool crossing=frame>=100&&frame<161;
                if(!photo){
                    Step(crossing?Vector3.forward:Vector3.zero,false,false,frame==431,false,dt);
                    Orbit();
                    BeretInput(frame>=100&&frame<124||frame>=455&&frame<=467||frame>=558&&frame<570,false);
                }
                if(!frozen)AnimatePlayer(dt);else actor.SampleFrozenFace(mood);
                Effects(dt);Breeze(clock);RefreshHud(dt);
            }
            Canvas.ForceUpdateCanvases();cameraRig.Render();
        }
        Debug.Log("Anzu: Windows player check complete. Audio="+AudioListener.volume+" Failures="+failures);
#if UNITY_EDITOR
        UnityEditor.EditorApplication.Exit(failures);
#else
        Application.Quit(failures);
#endif
    }
}
