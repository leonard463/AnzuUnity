using System.Collections;
using System.IO;
using UnityEngine;

// Opt-in standalone smoke check. The player starts silent and exits by itself.
public partial class Yamate
{
    IEnumerator CheckPlayer()
    {
        Application.runInBackground=true;
        var path=Path.GetDirectoryName(Application.consoleLogPath);
        var view=new RenderTexture(1440,810,24,RenderTextureFormat.ARGB32);
        cameraRig.targetTexture=view;
        void Grab(string name){
            RenderTexture.active=view;
            var tex=new Texture2D(view.width,view.height,TextureFormat.RGB24,false);
            tex.ReadPixels(new Rect(0,0,view.width,view.height),0,0);tex.Apply();
            File.WriteAllBytes(Path.Combine(path,name+".png"),tex.EncodeToPNG());
            RenderTexture.active=null;Destroy(tex);
            Debug.Log("Anzu: "+name+" at "+pos);
        }
        for(int frame=0;frame<=256;frame++){
            yield return null;
            if(Application.isBatchMode)cameraRig.Render();
            switch(frame){
                case 42:Grab("player");break;
                case 54:Outfit();Pose(1);break;
                case 80:Grab("player-pose");break;
                case 89:Frame(0);break;
                case 114:Grab("player-church");break;
                case 121:Home(true);Frame(0);break;
                case 146:Grab("player-cape");break;
                case 153:Home(false);Pose(0);Sky(true);break;
                case 178:Grab("player-night");break;
                case 186:Home(false);Frame(0);TestLens(pos+new Vector3(1.48f,1.438f,.03f),pos+Vector3.up*1.31f,28);break;
                case 215:Grab("player-portrait");Home(false);break;
                case 220:Step(Vector3.left,true,false,true,false,.016f);break;
                case 228:TogglePhoto();break;
                case 241:Grab("player-air");TogglePhoto();break;
                case 256:Debug.Log("Anzu: Windows player check complete. Audio="+AudioListener.volume);Application.Quit();break;
            }
        }
    }
}
