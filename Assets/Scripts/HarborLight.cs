using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using static UnityEngine.Mathf;

public partial class Yamate
{
    bool night;
    Light sun, beacon;
    HDRISky sky;
    Exposure exposure;
    Material pool, sea;
    Transform[] gulls;
    Mesh drops, petals;
    Vector3[] dropsV,petalV;
    float gust=-8, birds=-12;
    Vector3 gustCenter, flight;
    Light Lamp(Transform parent, Vector3 pos, Color color, float power, float radius)
    {
        var go=new GameObject("Light");
        go.transform.SetParent(parent,false);go.transform.position=pos;
        var l=go.AddComponent<Light>();l.type=LightType.Point;
        go.AddComponent<HDAdditionalLightData>();l.color=color;l.range=radius;l.intensity=power;
        return l;
    }
    void LightScene()
    {
        var go=new GameObject("Harbor • HDRP");
        sun=go.AddComponent<Light>();sun.type=LightType.Directional;
        go.AddComponent<HDAdditionalLightData>();
        sun.shadows=LightShadows.Soft;
        sun.transform.rotation=Quaternion.LookRotation(new Vector3(-7,-8,4));
        var volume=go.AddComponent<Volume>();volume.isGlobal=true;volume.priority=10;
        var profile=volume.profile;
        profile.Add<VisualEnvironment>().skyType.Override(1);
        sky=profile.Add<HDRISky>();
        sky.skyIntensityMode.Override(SkyIntensityMode.Multiplier);
        exposure=profile.Add<Exposure>();
        exposure.mode.Override(ExposureMode.Fixed);exposure.fixedExposure.Override(13.2f);
        profile.Add<Tonemapping>().mode.Override(TonemappingMode.ACES);
        profile.Add<Bloom>().intensity.Override(.13f);
        var ao=profile.Add<ScreenSpaceAmbientOcclusion>();ao.intensity.Override(.75f);ao.radius.Override(.58f);
        var lamps=new GameObject("Night");lamps.transform.SetParent(park.transform);
        foreach(var p in lampPositions)Lamp(lamps.transform,p,new Color(1,.56f,.23f),36000,10);
        Lamp(lamps.transform,Pool+Vector3.up*1.5f,Color.cyan,37000,7);
        for(int i=0;i<5;i++)
            Lamp(park.transform,new Vector3(-16.8f,6,-57-5*i),new Color(.85f,.92f,1),52000,11);
        beacon=Lamp(cape.transform,new Vector3(0,22,160),new Color(1,.74f,.38f),180000,38);
        Lamp(cape.transform,new Vector3(0,9,160),new Color(1,.82f,.69f),13500,5);
        pool=park.GetComponentsInChildren<MeshRenderer>().First(r=>r.name.EndsWith("-pool")).material;
        sea=cape.GetComponentsInChildren<MeshRenderer>(true).First(r=>r.name.EndsWith("-sea")).material;
        gulls=Enumerable.Range(0,9).Select(_=>Instantiate(bird).transform).ToArray();
        drops=Stream("Cascade",park.transform,4400,new Color(.72f,.91f,1),out dropsV);
        petals=Stream("Somei Yoshino",park.transform,1450,new Color(1,.48f,.64f),out petalV);
        BuildBay();
    }
    public void Sky(bool dark)
    {
        night=dark;
        exposure.fixedExposure.Override(dark?11.7f:13.2f);
        sun.intensity=dark?5700:54500;
        sun.color=dark?new Color(.38f,.57f,1):new Color(1,.944f,.87f);
        sky.hdriSky.Override(Resources.Load<Cubemap>(dark?"Local/CapeNight":"Local/CapeDay"));
        if(!coast)SetBay(dark);
        sky.multiplier.Override(dark?8100:14900);
        park.transform.Find("Night").gameObject.SetActive(dark);
        beacon.enabled=dark;
    }
    Mesh Stream(string title,Transform parent,int n,Color tint,out Vector3[] v){
        var go=new GameObject(title);go.transform.SetParent(parent,false);
        var mat=new Material(Shader.Find("HDRP/Lit"));
        mat.SetColor("_BaseColor",tint);mat.SetFloat("_Smoothness",.68f);
        mat.SetColor("_EmissiveColor",tint*3600);mat.SetFloat("_DoubleSidedEnable",1);
        HDMaterial.ValidateMaterial(mat);
        var mesh=go.AddComponent<MeshFilter>().mesh;
        go.AddComponent<MeshRenderer>().sharedMaterial=mat;
        mesh.MarkDynamic();
        int[] tris=new int[n*6];v=new Vector3[n*4];
        for(int i=0;i<n;i++){
            int k=i*4,j=i*6;
            tris[j]=k;tris[j+1]=k+1;tris[j+2]=k+2;tris[j+3]=k+2;tris[j+4]=k+3;tris[j+5]=k;
        }
        mesh.vertices=v;mesh.triangles=tris;
        mesh.normals=Enumerable.Repeat(Vector3.up,n*4).ToArray();
        mesh.tangents=Enumerable.Repeat(new Vector4(1,0,0,1),n*4).ToArray();
        return mesh;
    }
    static void Quad(Vector3[] v,int i,Vector3 p,Vector3 dx,Vector3 dy)
    {
        int k=4*i;v[k]=p+dx;v[k+1]=p+dy;v[k+2]=p-dx;v[k+3]=p-dy;
    }
    void Breeze(float time)
    {
        var water=coast?sea:pool;
        water.SetTextureOffset("_BaseColorMap",new Vector2(time*.034f,time*.062f));
        for(int i=0;i<gulls.Length;i++){
            float s=time-birds;
            var g=gulls[i];g.gameObject.SetActive(s<10);
            if(s>=10)continue;
            Vector3 dir=Vector3.Cross(Vector3.up,flight);
            g.position=actor.transform.position+flight*(11+i*1.6f)+dir*(s*5-18-i)+Vector3.up*(3.4f+.31f*i+Sin(time*3+i));
            g.rotation=Quaternion.LookRotation(dir)*Quaternion.Euler(0,0,15*Sin(2*s+i));
        }
        if(coast)return;
        HarborWind(time);
        for(int i=0;i<dropsV.Length/4;i++){
            bool high=i<1500;
            float u=Repeat(Sin(i*71.369f)*437.3f+time*(high?1.98f:1.65f),1);
            float a=i*2.4f+.11f*Sin(i*8.13f),r=(high?.61f:1.06f)+u*(high?.22f:.34f)+.027f*Sin(i*11+time);
            Vector3 p=Pool+new Vector3(r*Cos(a),(high?3.225f:2.1f)-u*u*(high?1.16f:1.82f),r*Sin(a));
            if(i>=4180){
                float q=Repeat(i*.755f+time*1.3f,1);
                p=Pool+new Vector3(.61f*q*Cos(a),3.65f+1.44f*q-1.88f*q*q,.61f*q*Sin(a));
            }
            Quad(dropsV,i,p,cameraRig.transform.right*(.006f+.006f*u),Vector3.up*(.009f+.039f*u));
        }
        drops.vertices=dropsV;drops.RecalculateBounds();
        float wind=time-gust;
        for(int i=0;i<petalV.Length/4;i++){
            float a=i*2.39996f+time*.19f,u=Repeat(i*.618f+time*.097f,1);
            float r=3.95f+Repeat(i*.28371f,1)*12;
            var p=Pool+new Vector3(Cos(a)*r,6.75f-6.74f*u,Sin(a)*r);
            if(i<290&&wind<4){
                float b=a+wind*3.3f,l=wind*(.36f+.3f*Sin(i))+.62f;
                p=gustCenter+new Vector3(l*Cos(b),.1f+wind*(1.3f+u)-wind*wind*.38f,l*Sin(b));
            }
            Quad(petalV,i,p,new Vector3(.02f,.01f*Sin(i+time),0),new Vector3(0,.013f*Sin(a+time*3),.016f));
        }
        petals.vertices=petalV;petals.RecalculateBounds();
    }
}
