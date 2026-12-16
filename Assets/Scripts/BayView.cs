using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

public partial class Yamate
{
    Material bay;
    Transform[] hedges;
    void BuildBay(){
        // The photographed shore is closer than the skyline. A curved strip follows
        // the depression angle from the observation deck, with the bridge furthest out.
        const int cols=160,rows=40;
        var v=new Vector3[(cols+1)*(rows+1)];
        var uv=new Vector2[v.Length];var tri=new int[cols*rows*6];
        int n=0;
        for(int j=0;j<=rows;j++){
            float elevation=Lerp(-.45f,.19f,(float)j/rows);
            // Keep the photographed waterfront beyond the breakwater but above the HDRP water plane.
            float distance=Clamp(9.2f/Max(.01f,-Tan(elevation)),179,906);
            for(int i=0;i<=cols;i++){
                float a=Lerp(-.68f,3.21f,(float)i/cols);
                int k=j*(cols+1)+i;
                v[k]=new Vector3(.62f,1.64f,4)+new Vector3(Sin(a),Tan(elevation),Cos(a))*distance;
                uv[k]=new Vector2(a,elevation);
                if(i==0||j==0)continue;
                tri[n++]=k-cols-2;tri[n++]=k-1;tri[n++]=k;
                tri[n++]=k-cols-2;tri[n++]=k;tri[n++]=k-cols-1;
            }
        }
        var go=new GameObject("Yokohama Bay");
        go.transform.SetParent(park.transform,false);
        go.AddComponent<MeshFilter>().mesh=new Mesh{name="Shoreline",vertices=v,uv=uv,triangles=tri};
        bay=new Material(Resources.Load<Shader>("YamateBay"));
        var renderer=go.AddComponent<MeshRenderer>();renderer.sharedMaterial=bay;renderer.shadowCastingMode=ShadowCastingMode.Off;
        hedges=new Transform[9];
        for(int i=0;i<hedges.Length;i++)hedges[i]=park.transform.Find("Bay shrubs "+i);
    }
    void SetBay(bool dark){
        bay.SetFloat("_Dark",dark?1:0);
        bay.SetTexture("_Photo",Resources.Load<Texture2D>(dark?"Local/BayNight":"Local/BayDay"));
    }
    void HarborWind(float time){
        for(int i=0;i<hedges.Length;i++){
            float gusts=Sin(time*1.74f-i*.73f)+.39f*Sin(time*3.88f-i*.62f);
            hedges[i].localRotation=Quaternion.Euler(.52f*gusts,.32f*gusts,2.05f*gusts);
        }
    }
}
