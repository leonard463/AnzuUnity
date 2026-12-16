using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

public partial class Yamate
{
    Material tideGate,veil;
    GameObject iris;
    float passageAt=-10;
    bool crossingGate;
    HDAdditionalCameraData gateCamera;
    HDAdditionalCameraData.AntialiasingMode regularAA;
    void PrepareGates(){
        gateCamera=cameraRig.GetComponent<HDAdditionalCameraData>();
        regularAA=gateCamera.antialiasing;
        tideGate=new Material(Resources.Load<Shader>("TideGate"));
        foreach(var area in new[]{park,cape})
            area.GetComponentsInChildren<MeshRenderer>(true).First(r=>r.name.EndsWith("-gate")).sharedMaterial=tideGate;
        iris=GameObject.CreatePrimitive(PrimitiveType.Quad);
        iris.name="Clover iris";
        Destroy(iris.GetComponent<Collider>());
        iris.transform.SetParent(lens,false);
        iris.transform.localPosition=Vector3.forward*.18f;
        veil=new Material(tideGate){renderQueue=3088};
        veil.SetFloat("_Screen",1);
        veil.SetFloat("_Test",(float)CompareFunction.Always);
        var r=iris.GetComponent<MeshRenderer>();r.sharedMaterial=veil;r.shadowCastingMode=ShadowCastingMode.Off;
        iris.SetActive(false);
    }
    void EnterGate(){
        if(iris.activeSelf)return;
        CancelBeret(true);
        passageAt=clock;crossingGate=true;
        // Avoid taking temporal samples across the discontinuous camera move.
        gateCamera.antialiasing=HDAdditionalCameraData.AntialiasingMode.FastApproximateAntialiasing;
        iris.SetActive(true);
    }
    void EndGate(){
        crossingGate=false;iris.SetActive(false);
        tideGate.SetFloat("_Passage",0);
        gateCamera.antialiasing=regularAA;
    }
    void GateFrame(){
        tideGate.SetFloat("_Clock",clock);
        if(!iris.activeSelf)return;
        float u=(clock-passageAt)/1.34f;
        if(crossingGate&&u>=.5f){
            crossingGate=false;
            Home(!coast,true);
            Note(coast?"沿海岸来到爪木埼。":"穿过传送门，回到山手公园。");
        }
        veil.SetFloat("_Clock",clock);
        veil.SetFloat("_Passage",u);
        tideGate.SetFloat("_Passage",crossingGate?2*u:0);
        if(u>=1)EndGate();
    }
}
