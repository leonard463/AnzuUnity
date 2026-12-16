using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections.Generic;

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
        bool movie=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-anzu-movie")>=0;
        if(movie)Directory.CreateDirectory(Path.Combine(path,"Change"));
        var tex=new Texture2D(view.width,view.height,TextureFormat.RGB24,false);
        void Grab(string name,bool video=false){
            RenderTexture.active=view;
            tex.ReadPixels(new Rect(0,0,view.width,view.height),0,0);tex.Apply();
            RenderTexture.active=null;
            if(video)File.WriteAllBytes(Path.Combine(path,"Change",name+".jpg"),tex.EncodeToJPG(97));
            else{
                File.WriteAllBytes(Path.Combine(path,name+".png"),tex.EncodeToPNG());
                Debug.Log("Anzu: "+name+" at "+pos);
            }
        }
        void DressForShot(bool school){actor.uniform=school;actor.Dress();}
        int failures=0;
        void Verify(string label,bool ok){
            Debug.Log("Anzu: "+label+(ok?" PASS":" FAIL"));
            if(!ok)failures++;
        }
        Vector3 start=pos,prior=pos;
        float ladderDelta=0;
        bool consumed=true,sawImpact=false;
        void ClickOn(string key){
            var root=dialog?dialog:window;
            root.Find(key).GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
        }
        void Tap(string key){
            Canvas.ForceUpdateCanvases();
            var root=dialog?dialog:window;
            var rect=(RectTransform)root.Find(key);
            var p=new PointerEventData(EventSystem.current){
                position=RectTransformUtility.WorldToScreenPoint(cameraRig,rect.TransformPoint(rect.rect.center))
            };
            var hits=new List<RaycastResult>();
            EventSystem.current.RaycastAll(p,hits);
            var target=hits.Count==0?null:ExecuteEvents.GetEventHandler<IPointerClickHandler>(hits[0].gameObject);
            Verify("pointer "+key,target==rect.gameObject);
            if(target==rect.gameObject){
                ExecuteEvents.Execute(target,p,ExecuteEvents.pointerEnterHandler);
                ExecuteEvents.Execute(target,p,ExecuteEvents.pointerDownHandler);
                ExecuteEvents.Execute(target,p,ExecuteEvents.pointerUpHandler);
                ExecuteEvents.Execute(target,p,ExecuteEvents.pointerClickHandler);
            }
            else ClickOn(key);
        }
        for(int frame=-163;frame<=2700;frame++){
            yield return null;
            switch(frame){
                case -154:
                    Grab("player-title");Verify("logo edition",window.Find("title_title_logo/Anzu Edition").GetComponent<UnityEngine.UI.Text>().text=="Anzu Edition");Verify("first launch",panel==Title&&!HasSlot(-1));
                    SetScene(1);break;
                case -148:Grab("player-sunset");SetScene(1);break;
                case -142:Grab("player-title-night");SetScene(1);break;
                case -136:Grab("player-dawn");SetScene(1);Tap("title_extra");break;
                case -130:Grab("player-album");Tap("extra_cg_item0");break;
                case -125:
                    Verify("postcards",panel==PhotoView);ChangePhoto(1);Back();Back();
                    ClickOn("title_config");ClickOn("config_tab_sound");break;
                case -117:Grab("player-sound");ClickOn("config_tab_game");ClickOn("config_back");ClickOn("title_exit");break;
                case -111:Grab("player-dialog");Tap("dialog_no");Verify("cancel exit",!dialog&&panel==Title);
                    ClickOn("title_start");break;
                case -103:Verify("start walk",panel==Walk&&!titleMode);Panels(Menu);ClickOn("quickmenu_q_save");break;
                case -97:
                    Verify("quick save",HasSlot(0)&&ReadSlot(0).thumb.Length>500);
                    Panels(Menu);window.Find("quickmenu_q_load").GetComponent<CloverButton>().hover(true);break;
                case -92:Grab("player-quick");ClickOn("quickmenu_q_load");ClickOn("dialog_yes");break;
                case -86:Verify("quick load",panel==Walk&&Vector3.Distance(pos,start)<.12f);
                    Outfit();Sky(true);Home(true);break;
                case -79:Panels(Menu);ClickOn("quickmenu_save");ClickOn("save_page10");ClickOn("save_data7");break;
                case -73:Grab("player-save");Tap("save_data7");Verify("confirm overwrite",dialog);
                    ClickOn("dialog_no");Back();ClickOn("quickmenu_title");ClickOn("dialog_yes");break;
                case -67:ClickOn("title_continue");Verify("continue",panel==Walk&&coast&&night&&actor.uniform);
                    Home(false);Outfit();Sky(false);break;
                case -60:Panels(Menu);ClickOn("quickmenu_load");break;
                case -54:Grab("player-load");ClickOn("save_data7");ClickOn("dialog_yes");
                    Verify("manual slot 80",coast&&actor.uniform&&night&&Vector3.Distance(pos,ReadSlot(80).position)<.05f);break;
                case -48:Panels(Menu);ClickOn("quickmenu_tab");break;
                case -42:Grab("player-tab");ClickOn("Album");Back();ClickOn("quickmenu_tab");
                    ClickOn("quickmenu_title");ClickOn("dialog_yes");ClickOn("title_load");ClickOn("save_data_q");
                    Verify("load from title",!coast&&!night&&!actor.uniform&&panel==Walk);break;
                case -37:
                    Pose(0);Outfit();Home(true,true);Note("沿海岸来到爪木埼。");Note("在海岬眺望灯塔。");
                    Panels(Menu);ClickOn("quickmenu_backlog");break;
                case -32:
                    Grab("player-log");ClickOn("backlog_pagedown");Verify("log pages",logPage==1);
                    ClickOn("backlog_pageup");ClickOn("Visit2");ClickOn("dialog_yes");
                    Verify("revisit",panel==Walk&&!coast&&actor.uniform);break;
                case -28:Panels(Menu);ClickOn("quickmenu_title");ClickOn("dialog_yes");break;
                case -20:Grab("player-resume");ClickOn("title_start");break;
                case 22:Verify("quiet arrival",panel==0&&bubble.alpha==0);Grab("player");Panels(4);break;
                case 34:
                    Grab("player-menu");Tap("Help");
                    Verify("menu to help",panel==2);break;
                case 43:Grab("player-help");Panels(3);break;
                case 51:Grab("player-settings");Panels(1);break;
                case 59:Grab("player-map");Panels(0);Pose(1);
                    Verify("Alice foundation",actor.pieces[^1].enabled&&actor.pieces[10].sharedMesh.triangles.Length>50000);break;
                case 78:Grab("player-alice");DressForShot(true);break;
                case 99:Grab("player-pose");start=pos;break;
                case 118:Grab("player-hold");break;
                case 137:
                    Grab("player-windup");
                    Verify("wrist behind shoulder",actor.transform.InverseTransformPoint(actor.wrist.position).z>.23f&&!released);
                    break;
                case 144:
                    Grab("player-release");
                    Verify("release from forward reach",released&&actor.transform.InverseTransformPoint(startHat).z<-.37f);
                    break;
                case 153:Grab("player-throw");Verify("hat stays on, spare in flight",actor.pieces[System.Array.IndexOf(actor.tags,24)].enabled&&airborne&&actor.beret.gameObject.activeSelf);break;
                case 161:Verify("moving during throw",Vector3.Distance(pos,start)>1&&actor.FabricMotion>.15f);break;
                case 205:Verify("no handward flight after impact",sawImpact&&consumed);Verify("no return after flight",!airborne&&!ready&&!actor.beret.gameObject.activeSelf);Home(false);DressForShot(false);RotateView(0,-88);break;
                case 220:Grab("player-sky");Verify("zenith",lens.forward.y>.999f);RotateView(370,-270);break;
                case 228:Verify("full pitch",Mathf.Abs(lens.forward.y)<.01f);Frame(0);break;
                case 247:Grab("player-church");TestLens(new Vector3(-4.77f,1.52f,-4.73f),new Vector3(-2.35f,1.51f,4.57f),62);break;
                case 270:Grab("player-deck");TestLens(new Vector3(.62f,1.64f,4),new Vector3(35,0,13),54);break;
                case 294:Grab("player-bay");Sky(true);break;
                case 317:Grab("player-bay-night");Sky(false);Home(false);Warp(new Vector3(-12.37f,-.846f,4.4f));break;
                case 336:Grab("player-hint");Verify("nearby prompt",bubble.alpha>.98f&&Hint().Contains("许愿"));Wish();break;
                case 366:Verify("coin released before draw",coinFree&&coin.gameObject.activeSelf&&wishUntil==0);Home(false);Frame(0);TestLens(pos+new Vector3(1.48f,1.438f,.03f),pos+Vector3.up*1.31f,28);break;
                case 387:Grab("player-portrait");Home(true);Frame(0);break;
                case 407:Grab("player-cape");Home(false);DressForShot(true);Sky(true);break;
                case 425:Grab("player-night");Home(false);Sky(false);DressForShot(false);break;
                case 439:TogglePhoto();break;
                case 452:Grab("player-air");TogglePhoto();Home(false);break;
                case 454:yaw=-75;pitch=-2;break;
                case 467:BeretInput(true,true);break;
                case 530:
                    Debug.Log($"Anzu: throw target={destination} travel={travel:F3} elapsed={clock-tossAt:F3} airborne={airborne}");
                    Verify("pool hit consumes spare",showUntil>clock&&destination==Souvenir.Pool&&!airborne&&!actor.beret.gameObject.activeSelf);break;
                case 532:
                    TogglePhoto();TestLens(Pool+new Vector3(9,2,-3),Pool+Vector3.up*3.2f,47);break;
                case 542:
                    Grab("player-fountain");prior=memory.transform.position;Warp(pos+Vector3.forward*4);
                    TestLens(Pool+new Vector3(-8,2,1),Pool+Vector3.up*3.8f,49);break;
                case 552:
                    Verify("CG anchored above spout",memory.gameObject.activeInHierarchy&&prior==memory.transform.position&&prior==Pool+Vector3.up*5.12f&&!media.gameObject.activeSelf);
                    Grab("player-memory");EndLens();break;
                case 555:Verify("spare stays hidden",!airborne&&!actor.beret.gameObject.activeSelf);Home(false);break;
                case 557:
                    var delta=lampPositions[0]-Vector3.up*.55f-pos-Vector3.up*1.26f;
                    yaw=Quaternion.LookRotation(delta).eulerAngles.y;pitch=Quaternion.LookRotation(delta).eulerAngles.x;break;
                case 640:
                    Debug.Log($"Anzu: lamp target={destination} travel={travel:F3} elapsed={clock-tossAt:F3} airborne={airborne}");
                    Verify("lamp on impact",night&&destination==Souvenir.Lamp);break;
                case 683:
                    Verify("lamp consumes spare",!airborne);
                    File.Copy(Path.Combine(path,"player-church.png"),Path.Combine(dataRoot,"Photos","test.png"));
                    OpenAlbum();break;
                case 687:Grab("player-photos");Tap("extra_cg_item0");break;
                case 691:Verify("local album",panel==PhotoView&&photos.Length==1&&localImages.Count==1);Back();break;
                case 692:Panels(Walk);Sky(false);Home(false);range=3.3f;break;
                case 718:Outfit();break;
                case 734:Grab("player-dress-start");Verify("before sweep",changing&&!actor.uniform);break;
                case 742:Verify("old outfit at 0.53s",!actor.uniform);break;
                case 743:Verify("new outfit at 0.55s",actor.uniform&&changing);break;
                case 747:Grab("player-dress-uniform");break;
                case 758:Grab("player-dress-trail");break;
                case 786:
                    Verify("clean finish",!changing&&actor.uniform&&actor.pieces[17].sharedMaterials.Length==1);
                    Pose(1);break;
                case 812:Outfit();break;
                case 842:Grab("player-dress-alice");Verify("return to Alice",!actor.uniform&&actor.pieces[^1].enabled);break;
                case 881:Verify("change keeps pose",!changing&&pose==1);break;
                case 904:Sky(true);Home(false);range=3.3f;break;
                case 907:secondTab=true;Panels(Menu);break;
                case 916:
                    start=pos;Tap("Outfit");
                    Verify("outfit from side menu",panel==Walk&&changing&&!actor.uniform);break;
                case 944:Grab("player-dress-night");Verify("walk during change",actor.uniform&&changing&&Vector3.Distance(pos,start)>.65f);break;
                case 985:Verify("trail expired",!changing&&actor.uniform);break;
                case 989:Outfit();Panels(Menu);Verify("pause settles change",!changing&&!actor.uniform);break;
                case 995:
                    Panels(Walk);DressForShot(true);Home(false);Sky(true);
                    Warp(Gate+new Vector3(0,.32f,2.16f));yaw=180;pitch=-7;range=3.08f;break;
                case 1015:Grab("player-gate");Visit();break;
                case 1030:Grab("player-portal");Verify("gate closes before swap",!coast&&crossingGate&&iris.activeSelf);break;
                case 1046:Grab("player-swap");Verify("night retained across crossing",night&&coast&&stars.activeInHierarchy);break;
                case 1061:Grab("player-arrival");break;
                case 1091:Grab("player-izunight");Verify("gate clears",!iris.activeSelf&&!crossingGate);Frame(0);break;
                case 1110:Grab("player-heartnight");TestLens(new Vector3(-1.8f,4.52f,130),new Vector3(8.2f,15,160),58);break;
                case 1132:Grab("player-galaxy");TestLens(new Vector3(-2.7f,5.62f,141),new Vector3(5.24f,15.3f,160),69);break;
                case 1153:Grab("player-beacon");Sky(false);break;
                case 1175:Grab("player-lighthouse");Verify("day hides galaxy",!stars.activeInHierarchy);Frame(1);break;
                case 1194:Grab("player-path");TestLens(new Vector3(2.27f,21.05f,160),new Vector3(53,5,145),64);break;
                case 1213:Grab("player-pacific");EndLens();Warp(new Vector3(0,6.55f,156.36f));yaw=0;pitch=-4;range=2.5f;Visit();break;
                case 1248:
                    Verify("tower door",opened&&Quaternion.Angle(door.localRotation,Quaternion.identity)>80);
                    Warp(new Vector3(0,6.52f,160.38f));Visit();prior=pos;break;
                case 1430:Grab("player-ladder");break;
                case 1566:Grab("player-grip");break;
                case 1576:Grab("player-stepup");break;
                case 1589:Grab("player-crest");break;
                case 1600:Grab("player-topstep");break;
                case 1626:
                    Grab("player-decktop");Verify("camera clears gallery railing",Vector3.Distance(lens.position,pos+Vector3.up) >1.55f);
                    Debug.Log($"Anzu: max ladder step={ladderDelta:F3}m deck={pos}");
                    Verify("continuous step onto deck",ladderDelta<.095f&&pos.y>19.82f&&pos.z>161.83f&&motor.enabled&&activity=="");
                    Visit();break;
                case 1638:Verify("reverse climb",activity=="ladder"&&!up);break;
                case 2027:
                    Verify("walk after descent",motor.enabled&&activity==""&&pos.y<7);
                    Warp(Return+Vector3.right*1.8f);Visit();break;
                case 2096:Verify("return gate",!coast&&!stars.activeInHierarchy&&!iris.activeSelf);
                    Home(false);Frame(1);break;
                case 2118:Grab("player-chapel");Home(true);Frame(0);TestLens(new Vector3(.92f,.87f,31),new Vector3(-.9f,.69f,39),62);break;
                case 2139:
                    Grab("player-verge");EndLens();
                    Warp(new Vector3(0,5.63f,141));
                    yaw=0;range=2.47f;pitch=-39;break;
                case 2155:
                    var aim=Quaternion.LookRotation(Tower+Vector3.up*15.6f-pos-Vector3.up*.88f);
                    yaw=aim.eulerAngles.y;pitch=aim.eulerAngles.x;break;
                case 2169:Verify("short press winds up",WindingUp&&actor.transform.InverseTransformPoint(actor.wrist.position).z>.2f);break;
                case 2243:Verify("tower hit brings back the Milky Way",destination==Souvenir.Tower&&night&&stars.activeInHierarchy&&!airborne);break;
                case 2244:
                    Home(false);Sky(false);DressForShot(true);
                    actor.transform.rotation=Quaternion.identity;Panels(Expressions);break;
                case 2249:Tap("Mood6");Verify("walk expression",mood==6&&!photo&&panel==Walk);break;
                case 2260:
                    MovementInput(true);Verify("walk movement clears expression",mood==0);
                    TogglePhoto();TestLens(pos+new Vector3(1.1f,1.49f,-1.36f),pos+Vector3.up*1.36f,27);break;
                case 2286:
                    Panels(Expressions);break;
                case 2292:
                    Grab("player-expressions");Tap("Mood5");
                    Verify("photo expression",mood==5&&photo&&panel==Walk);break;
                case 2320:
                    Grab("player-gaze");Verify("looks into camera",Vector3.Angle(-actor.head.forward,lens.position-actor.head.position)<6);
                    ToggleGaze();break;
                case 2348:
                    Grab("player-avert");Verify("gaze off",Quaternion.Angle(gaze,Quaternion.identity)<1&&mood==5);
                    MovementInput(true);Verify("camera motion clears expression",mood==0&&!lookAtCamera);
                    EndLens();jumps=1;TogglePhoto();ToggleGaze();
                    TestLens(pos+new Vector3(1.1f,1.49f,-1.36f),pos+Vector3.up*1.36f,27);Panels(Expressions);break;
                case 2352:Tap("Mood7");break;
                case 2375:
                    Verify("pose frozen, head follows",frozen&&mood==7&&Vector3.Angle(-actor.head.forward,lens.position-actor.head.position)<6);
                    Panels(Expressions);MovementInput(true);
                    Verify("movement dismisses list",mood==0&&panel==Walk);EndLens();Home(false);
                    for(int i=0;i<3;i++){
                        var s=stations[i];TogglePhoto();TestLens(s.eye+Vector3.right,s.at,48);
                        Verify("manual composition "+i,Landmark()==i);EndLens();
                    }
                    Home(true);Warp(new Vector3(.8f,.08f,28.9f));start=pos;Visit();
                    Verify("instant independent placement",heartDoll.activeInHierarchy&&activity==""&&pos==start&&!plush.activeSelf);
                    break;
                case 2394:
                    Verify("walk away from doll",Vector3.Distance(start,pos)>.32f&&heartDoll.activeSelf);
                    PlaceDoll(false);
                    TogglePhoto();TestLens(new Vector3(.28f,2.59f,26.75f),new Vector3(0,2.64f,30),31);break;
                case 2415:
                    Grab("player-perched");dollAt=clock-15;dollExpiry=clock-5;UpdateDoll();
                    Verify("stable past ten in photo",heartDoll.activeSelf&&heartDoll.transform.position==saddle);
                    EndLens();Verify("ten fresh seconds",Mathf.Abs(dollExpiry-clock-10)<.001f);
                    clock+=9.97f;UpdateDoll();Verify("stable until ten",heartDoll.activeSelf);
                    clock+=.04f;UpdateDoll();Verify("stable expiry",!heartDoll.activeSelf);
                    PlaceDoll(true);TogglePhoto();
                    TestLens(new Vector3(1.74f,1.33f,25.4f),new Vector3(0,1.41f,30),44);
                    break;
                case 2504:Verify("still perched before two",heartDoll.transform.position==saddle);break;
                case 2516:Verify("falls after two during photo",heartDoll.transform.position.y<saddle.y-.14f);break;
                case 2521:Grab("player-falling");break;
                case 2523:TestLens(new Vector3(.92f,.46f,27.56f),new Vector3(.15f,.22f,28.91f),34);break;
                case 2541:
                    Grab("player-fallen");Verify("fallen doll rests",heartDoll.activeSelf&&heartDoll.transform.position.y<.22f);
                    clock+=12;UpdateDoll();Verify("fallen retained in photo",heartDoll.activeSelf);
                    EndLens();clock+=10.02f;UpdateDoll();Verify("fallen expiry",!heartDoll.activeSelf);
                    PlaceDoll(true);clock+=10.01f;UpdateDoll();Verify("normal ten second expiry",!heartDoll.activeSelf);
                    TogglePhoto();TestLens(new Vector3(-3.6f,20.95f,159),new Vector3(-56,-11,115),64);break;
                case 2554:Grab("player-west");TestLens(new Vector3(-46,1,194),new Vector3(0,-2,153),57);break;
                case 2566:Grab("player-cliffs");Home(false);
                    Warp(new Vector3(-12.52f,-.84f,4.4f));DressForShot(true);yaw=-90;break;
                case 2587:
                    Wish();break;
                case 2598:
                    Grab("player-coinhand");
                    Verify("coin in palm",!coinFree&&Vector3.Distance(coin.position,actor.Grip)<.002f&&coin.gameObject.activeSelf);
                    break;
                case 2602:prior=actor.wrist.position;break;
                case 2610:
                    Grab("player-flick");Verify("hand flick",coinFree&&actor.wrist.position.y>prior.y+.3f);
                    break;
                case 2620:
                    Grab("player-coinair");
                    Verify("coin peaks above hand",coin.position.y>coinOrigin.y+.22f&&wishUntil==0);
                    break;
                case 2645:Verify("no slip before splash",wishUntil==0&&!media.gameObject.activeSelf);break;
                case 2648:Verify("draw after splash",wishUntil>clock&&!coin.gameObject.activeSelf&&!media.gameObject.activeSelf&&memory.gameObject.activeSelf&&ripple==coinLanding);break;
                case 2666:
                    Grab("player-fortune");
                    Verify("draw anchored above spout",memory.transform.position==Pool+Vector3.up*5.12f&&memory.transform.localScale.x==memory.transform.localScale.y);
                    ShowFountainPicture();
                    Verify("picture supersedes draw",wishUntil==0&&showUntil>clock&&memory.sharedMaterial.GetTexture("_Picture").name.StartsWith("cg"));
                    Wish();Verify("wish clears picture",!memory.gameObject.activeSelf&&coin.gameObject.activeSelf&&showUntil==0);
                    Home(true);
                    TogglePhoto();TestLens(new Vector3(-41,-6,127),new Vector3(-14,-13,132),51);break;
                case 2680:Grab("player-joints");TestLens(new Vector3(5,6,173),new Vector3(-2.5f,0,99),61);break;
                case 2699:Grab("player-landward");break;
            }
            if(panel==0){
                clock+=dt;
                if(frame>=700&&frame<904)yaw=-91.85f+12*Mathf.Sin((frame-700)*.03f);
                bool crossing=frame>=100&&frame<161||frame>=916&&frame<958;
                if(!photo){
                    Step(frame>=2375&&frame<2394?Vector3.right:crossing?Vector3.forward:Vector3.zero,false,false,frame==431,false,dt);
                    Orbit();
                    BeretInput(frame>=100&&frame<124||frame>=455&&frame<=467||frame>=558&&frame<570||frame==2155,false);
                }
                AnimatePlayer(dt);
                if(frame>=2587&&frame<2646){
                    TestLens(pos+new Vector3(-.96f,1.19f,2.84f),pos+new Vector3(-.75f,1.13f,0),42);
                }
                if(frame>=2646&&frame<2666)TestLens(Pool+new Vector3(7,2.31f,3),Pool+Vector3.up*3.16f,53);
                Effects(dt);Breeze(clock);RefreshHud(dt);
                if(frame>=128&&frame<=145){
                    var p=actor.transform;
                    lens.SetPositionAndRotation(p.TransformPoint(-2.19f,1.38f,.97f),
                        Quaternion.LookRotation(p.TransformPoint(0,1.08f,-.11f)-p.TransformPoint(-2.19f,1.38f,.97f)));
                }
                if(frame>=124&&frame<205&&shotTime>=tossAt){
                    sawImpact=true;
                    consumed&=!actor.beret.gameObject.activeSelf&&!airborne;
                }
                if(frame>=1248&&frame<=1626){ladderDelta=Mathf.Max(ladderDelta,Vector3.Distance(prior,pos));prior=pos;}
            }
            Canvas.ForceUpdateCanvases();cameraRig.Render();
            if(movie&&frame>=700&&frame<904)Grab((frame-700).ToString("D4"),true);
        }
        Destroy(tex);
        Debug.Log("Anzu: Windows player check complete. Audio="+AudioListener.volume+" Failures="+failures);
#if UNITY_EDITOR
        UnityEditor.EditorApplication.Exit(failures);
#else
        Application.Quit(failures);
#endif
    }
}
