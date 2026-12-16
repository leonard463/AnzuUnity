using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using System.IO;

[InitializeOnLoad]
static class WalkPreview
{
    static int ticks;
    static RenderTexture view;
    static Yamate play;
    static WalkPreview(){
        if(SessionState.GetBool("Anzu.Preview",false)) EditorApplication.update+=Next;
    }
    public static void BakeAndRun(){ YamateImport.Generate();Run(); }
    public static void BakeTest(){ YamateImport.Generate();Test(); }
    public static void Test(){
        EditorSceneManager.OpenScene("Assets/Generated/Yamate.unity");
        EditorApplication.EnterPlaymode();
    }
    public static void Run(){
        EditorSceneManager.OpenScene("Assets/Generated/Yamate.unity");
        SessionState.SetBool("Anzu.Preview",true);
        EditorApplication.EnterPlaymode();
    }
    static void Save(string id){
        RenderTexture.active=view;
        var tex=new Texture2D(view.width,view.height,TextureFormat.RGB24,false);
        tex.ReadPixels(new Rect(0,0,view.width,view.height),0,0);tex.Apply();
        File.WriteAllBytes("Logs/"+id+".png",tex.EncodeToPNG());
        RenderTexture.active=null;Object.Destroy(tex);
        Debug.Log("Anzu: "+id+" "+play.transform.position);
    }
    static void Next(){
        if(!EditorApplication.isPlaying||EditorApplication.isCompiling)return;
        if(!play){
            play=Object.FindFirstObjectByType<Yamate>();
            if(!play)return;
            view=new RenderTexture(1152,648,24,RenderTextureFormat.ARGB32);
            play.cameraRig.targetTexture=view;
        }
        if(!play.cameraRig||Time.frameCount<4)return;
        ticks++;
        if(ticks==35){Save("start");play.actor.uniform=true;play.actor.Dress();}
        if(ticks==58){Save("school");play.Frame(0);}
        if(ticks==78){Save("chapel");play.Frame(1);}
        if(ticks==99){Save("aisle");play.Frame(2);}
        if(ticks==119){Save("grove");play.Home(true);play.Frame(0);}
        if(ticks==143){Save("cape");play.Frame(2);}
        if(ticks==161){Save("tower");play.Home(false);play.Sky(true);}
        if(ticks==190){Save("night");play.Sky(false);}
        if(ticks>=191&&ticks<300)play.Step(new Vector3(1,0,.032f),true,false,false,false,.016f);
        if(ticks==309){
            play.cameraRig.transform.rotation=Quaternion.Euler(5,75,0);
            Save("deck");play.Frame(0);
        }
        if(ticks==310)play.TestLens(new Vector3(.62f,1.64f,4),new Vector3(35,0,13),54);
        if(ticks==340){Save("harbor");play.Home(false);play.Frame(0);}
        if(ticks==341){
            var p=play.actor.transform.position;
            play.TestLens(p+new Vector3(1.48f,1.438f,.03f),p+Vector3.up*1.31f,28);
        }
        if(ticks==371){Save("portrait");SessionState.SetBool("Anzu.Preview",false);
            EditorApplication.update-=Next;
            EditorApplication.Exit(0);
        }
    }
}
