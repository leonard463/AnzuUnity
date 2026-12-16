using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using static UnityEngine.Mathf;

public partial class Yamate
{
    MeshRenderer memory;
    Transform coin;
    Vector3 coinOrigin,coinLanding;
    bool coinFree;
    const float CoinFlight=.84f;
    void SetupFountain(){
        var frame=GameObject.CreatePrimitive(PrimitiveType.Quad);
        frame.name="Fountain keepsake";frame.transform.SetParent(park.transform,false);
        Destroy(frame.GetComponent<Collider>());
        frame.transform.position=Pool+Vector3.up*5.12f;
        frame.transform.localScale=new Vector3(3.84f,2.16f,1);
        memory=frame.GetComponent<MeshRenderer>();
        memory.shadowCastingMode=ShadowCastingMode.Off;
        memory.sharedMaterial=new Material(Resources.Load<Shader>("FountainFrame"));

        coin=GameObject.CreatePrimitive(PrimitiveType.Cylinder).transform;
        coin.name="Lucky coin";coin.SetParent(park.transform,false);
        Destroy(coin.GetComponent<Collider>());
        coin.localScale=new Vector3(.057f,.0036f,.057f);
        var gold=new Material(Shader.Find("HDRP/Lit"));
        gold.SetColor("_BaseColor",new Color(1,.7f,.18f));
        gold.SetColor("_EmissiveColor",new Color(6500,3070,240));
        gold.SetFloat("_Metallic",.76f);gold.SetFloat("_Smoothness",.78f);
        HDMaterial.ValidateMaterial(gold);
        coin.GetComponent<MeshRenderer>().sharedMaterial=gold;
    }
    void ShowFountainPicture(){
        showUntil=clock+8;
        var mat=memory.sharedMaterial;
        mat.SetTexture("_Picture",Resources.Load<Texture2D>("Local/cg"+Random.Range(0,pictures)));
        memory.gameObject.SetActive(true);
    }
    void Wish(){
        if(coin.gameObject.activeSelf||airborne)return;
        CancelBeret(false);pose=-1;
        coinAt=clock;wishUntil=0;coinFree=false;
        coinLanding=Pool+Vector3.up*.283f+Vector3.ProjectOnPlane(pos-Pool,Vector3.up).normalized*1.87f;
        coin.gameObject.SetActive(true);
    }
    void FountainEffects(){
        if(memory.gameObject.activeSelf){
            float left=showUntil-clock;
            if(left<=0)memory.gameObject.SetActive(false);
            else{
                var t=memory.transform;
                t.rotation=Quaternion.LookRotation(Vector3.ProjectOnPlane(t.position-lens.position,Vector3.up));
                memory.sharedMaterial.SetFloat("_Opacity",SmoothStep(0,1,Min(left,8-left)*3.6f));
            }
        }
        if(!coin.gameObject.activeSelf)return;
        float tFlight=clock-coinAt-AnzuRig.CoinRelease;
        if(!coinFree){
            coinOrigin=actor.Grip;
            coin.SetPositionAndRotation(coinOrigin,actor.wrist.rotation*Quaternion.Euler(0,0,46));
            if(tFlight<0)return;
            coinFree=true;
        }
        float progress=Clamp01(tFlight/CoinFlight);
        coin.position=Vector3.Lerp(coinOrigin,coinLanding,progress)+Vector3.up*(4.905f*tFlight*(CoinFlight-tFlight));
        coin.rotation=Quaternion.Euler(tFlight*1230,55,tFlight*520);
        if(progress<1)return;
        coin.gameObject.SetActive(false);
        lastRipple=clock;ripple=coinLanding;
        Note("在樱花喷泉边投下硬币，许了个愿。");
        wish=Random.Range(0,wishes.Length);wishUntil=clock+4;
    }
}
