using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using static UnityEngine.Mathf;

public partial class Yamate
{
    static readonly string[] seasons={"晴天","阴天","夕阳","夜晚"},qualities={"High","Ultra","Cinematic"};
    int daylight,quality;
    Light skylight;
    PhysicallyBasedSky air;
    VisualEnvironment atmosphere;
    VolumetricClouds clouds;
    WhiteBalance balance;
    ScreenSpaceReflection reflection;
    GlobalIllumination indirect;
    HDShadowSettings shadows;
    WaterSurface pacific,harbor;
    WaterRendering waves;
    Material[] panes,painted;
    GameObject quayLights;
    ReflectionProbe[] probes;
    Mesh spray;
    Vector3[] foamVertices,rocks;

    WaterSurface Ocean(Transform root,float y,bool quiet){
        var go=new GameObject(quiet?"Inner harbour":"Sagami • swell");
        go.SetActive(false);go.transform.SetParent(root,false);go.transform.position=Vector3.up*y;
        var w=go.AddComponent<WaterSurface>();
        w.surfaceType=WaterSurfaceType.OceanSeaLake;w.geometryType=WaterGeometryType.Infinite;

        w.repetitionSize=quiet?186:370;w.largeOrientationValue=116;w.largeChaos=.74f;
        w.largeWindSpeed=quiet?9:21;w.ripplesWindSpeed=quiet?4:8;
        w.largeBand0Multiplier=quiet?.35f:.8f;w.largeBand1Multiplier=.86f;
        w.refractionColor=new(.08f,.56f,.63f);w.absorptionDistance=quiet?4.7f:8.3f;
        w.scatteringColor=quiet?new(.032f,.15f,.18f):new(.046f,.37f,.52f);
        w.caustics=!quiet;w.causticsIntensity=.39f;w.foam=!quiet;w.simulationFoamAmount=.23f;
        return w;
    }
    ReflectionProbe Reflect(Transform root,Vector3 point,Vector3 size){
        var go=new GameObject("Local sky and buildings");go.SetActive(false);
        go.transform.SetParent(root,false);go.transform.position=point;
        var r=go.AddComponent<ReflectionProbe>();r.size=size;r.boxProjection=true;r.resolution=128;
        r.mode=ReflectionProbeMode.Realtime;r.refreshMode=ReflectionProbeRefreshMode.OnAwake;
        r.timeSlicingMode=ReflectionProbeTimeSlicingMode.IndividualFaces;r.nearClipPlane=.2f;
        r.farClipPlane=320;r.cullingMask=~(1<<2);return r;
    }
    void WeatherSetup(VolumeProfile profile){
        atmosphere=profile.Add<VisualEnvironment>();
        atmosphere.skyAmbientMode.Override(SkyAmbientMode.Dynamic);
        air=profile.Add<PhysicallyBasedSky>();air.skyIntensityMode.Override(SkyIntensityMode.Multiplier);
        var bounce=new GameObject("Diffuse sky bounce");
        skylight=bounce.AddComponent<Light>();skylight.type=LightType.Directional;
        var fill=bounce.AddComponent<HDAdditionalLightData>();
        fill.interactsWithSky=false;fill.affectSpecular=false;
        skylight.transform.rotation=Quaternion.LookRotation(new Vector3(5,-4,-3));
        skylight.color=new Color(.69f,.838f,1);
        air.groundTint.Override(new Color(.17f,.158f,.121f));
        clouds=profile.Add<VolumetricClouds>();balance=profile.Add<WhiteBalance>();
        reflection=profile.Add<ScreenSpaceReflection>();indirect=profile.Add<GlobalIllumination>();
        shadows=profile.Add<HDShadowSettings>();waves=profile.Add<WaterRendering>();
        pacific=Ocean(cape.transform,-19.31f,false);harbor=Ocean(park.transform,-10.68f,true);
        probes=new[]{
            Reflect(park.transform,Residential(-129,-4,-42),new(26,11,24)),
            Reflect(park.transform,new(-16,2,4),new(30,16,30)),
            Reflect(cape.transform,new(-13,-15,151),new(90,38,103))
        };
        var district=park.transform.Find("Yamate streets");
        panes=district.GetComponentsInChildren<MeshRenderer>(true).SelectMany(r=>r.sharedMaterials)
            .Where(m=>m.name.StartsWith("M_Glass")).Distinct().ToArray();
        painted=district.GetComponentsInChildren<MeshRenderer>(true).SelectMany(r=>r.sharedMaterials)
            .Where(m=>new[]{"DayGlass","Boxwood","Laurel","Bench","DarkOak","Bole","Lawn","Shoot","Leaf","Trail","Cobalt","Stone","Lime","Wall","Linen","Floor","Pearl","Lagoon","Blush","Ice","Mist","Bone","Flax","Oak","Walnut","Cream","Teal","Burgundy","Pine","Azure","BlueTile","Verge"}.Any(k=>m.name=="M_"+k)).Distinct().ToArray();
        quayLights=new GameObject("Dusk");quayLights.transform.SetParent(district,false);
        foreach(float x in new[]{-58.44f-ParkRoadLength,-51.39f-ParkRoadLength})Lamp(quayLights.transform,new(x,1.74f,15.698f),new Color(1,.784f,.542f),67500,12);
        for(int i=0;i<4;i++){
            Lamp(quayLights.transform,Residential(-106,-2.3f,12-17*i),new Color(1,.739f,.49f),84000,14);
            Lamp(quayLights.transform,Residential(-97+14*i,-2.3f+i*1.81f,14),new Color(1,.822f,.64f),79000,12);
        }
        foreach(float x in new[]{-63.28f,-55.52f})foreach(float z in new[]{7.81f,14.19f})
            Lamp(quayLights.transform,new(x,3.441f,z),new Color(1,.831f,.653f),81000,12);
        var house=district.Find("Takakura");
        foreach(var p in new Vector3[]{new(0,2.69f,2.03f),new(-7.19f,2.62f,4),new(7.78f,2.58f,4.29f),
            new(-6.9f,2.47f,11),new(7.45f,2.53f,10.32f),new(1,2.68f,10.5f),
            new(-7.4f,6.93f,11.68f),new(-7.38f,6.96f,4.44f),new(7.79f,6.86f,4.06f),
            new(1,6.71f,4.11f),new(.7f,6.91f,11),new(8,6.93f,10.8f),new(0,2.51f,-1.77f)})
            Lamp(house,house.TransformPoint(p),new Color(1,.971f,.921f),147000,7.78f);
        foreach(var p in new Vector3[]{new(9.39f,2.43f,12.73f),new(9.48f,2.51f,9.77f)})
            Lamp(house,house.TransformPoint(p),new Color(.94f,.976f,1),46100,3.74f);
        rocks=cape.transform.Find("Izu volcanic coast").Cast<Transform>().Where(r=>r.name=="Surf ledge"&&Abs(r.position.x)<56)
            .Select(r=>new Vector3(r.position.x,-19.21f,r.position.z)).ToArray();
        spray=Stream("Spindrift",cape.transform,rocks.Length*6,new(.76f,.91f,.94f),out foamVertices);
        QualitySettings.streamingMipmapsActive=true;cameraRig.useOcclusionCulling=true;
        quality=PlayerPrefs.GetInt("environmentTier",1);
    }
    void Weather(bool dark){
        bool grey=daylight==1&&!dark,dusk=daylight==2&&!dark,full=quality>0,film=quality==2;
        var hd=cameraRig.GetComponent<HDAdditionalCameraData>();hd.customRenderingSettings=true;
        void Set(FrameSettingsField f,bool on){
            hd.renderingPathCustomFrameSettingsOverrideMask.mask[(uint)f]=true;
            hd.renderingPathCustomFrameSettings.SetEnabled(f,on);
        }
        Set(FrameSettingsField.AtmosphericScattering,true);Set(FrameSettingsField.Volumetrics,full);
        Set(FrameSettingsField.VolumetricClouds,!dark&&full);Set(FrameSettingsField.ShadowMaps,true);
        Set(FrameSettingsField.SSR,full);Set(FrameSettingsField.SSGI,full);
        Set(FrameSettingsField.ContactShadows,true);Set(FrameSettingsField.Water,full||!coast);
        indirect.enable.Override(full);reflection.enabled.Override(full);
        shadows.maxShadowDistance.Override(film?165:full?92:58);
        QualitySettings.lodBias=film?1.64f:full?1:.77f;
        QualitySettings.streamingMipmapsMemoryBudget=film?4096:full?2896:1792;
        atmosphere.skyType.Override(dark?1:4);
        sun.transform.rotation=Quaternion.LookRotation(dusk?new Vector3(-.31f,-.125f,-1):new Vector3(-3.4f,-10,5.1f));
        air.multiplier.Override(dusk?1.37f:grey?2.04f:1.75f);
        skylight.intensity=dark?0:grey?4600:dusk?1470:6700;
        clouds.cloudPreset=grey?VolumetricClouds.CloudPresets.Overcast:VolumetricClouds.CloudPresets.Sparse;
        clouds.SetAllOverridesTo(true);
        clouds.enable.Override(!dark&&full);clouds.numPrimarySteps.Override(film?72:36);
        clouds.densityMultiplier.Override(grey?.52f:dusk?.34f:.23f);clouds.shadows.Override(!dark&&full);
        mist.enabled.Override(!dark||!coast);mist.enableVolumetricFog.Override(full);
        mist.meanFreePath.Override(grey?466:dusk?710:dark?1300:1070);mist.depthExtent.Override(film?198:112);
        mist.tint.Override(dusk?new Color(1,.67f,.41f):new Color(.76f,.85f,.97f));
        balance.temperature.Override(dusk?11:grey?-5:1);
        if(!dark){
            sun.intensity=grey?23500:dusk?29400:60000;
            sun.color=dusk?new Color(1,.631f,.379f):grey?new Color(.943f,.974f,1):new Color(.965f,.977f,1);
            exposure.fixedExposure.Override(grey?12.11f:dusk?11.4f:13.04f);
        }
        for(int i=0;i<panes.Length;i++)panes[i].SetColor("_EmissiveColor",
            dark||dusk?new Color(1,.626f,.31f)*((i%3==0?72:i%3==1?3100:1450)*(dark?1:.4f)):Color.black);
        foreach(var m in painted){
            var c=m.GetColor("_BaseColor");
            float scale=m.name switch{"M_DayGlass"=>10620,"M_Bench" or "M_DarkOak"=>452,"M_Lawn"=>184,"M_Trail"=>1944,"M_Azure" or "M_BlueTile" or "M_Cobalt"=>591,"M_Bole"=>276,"M_Leaf" or "M_Shoot"=>866,"M_Stone"=>1240,"M_Lime" or "M_Laurel" or "M_Boxwood"=>866,"M_Linen"=>2060,"M_Verge"=>48,"M_Wall"=>310,"M_Lagoon" or "M_Blush"=>840,"M_Pearl"=>762,"M_Oak" or "M_Floor"=>122,"M_Walnut"=>62,_=>271};
            m.SetColor("_EmissiveColor",c.linear*scale*(dark?.042f:dusk?.124f:grey?.55f:1));
        }
        quayLights.SetActive(dark||dusk);
        foreach(var p in probes){p.gameObject.SetActive(false);p.gameObject.SetActive(full);}
        waves.enable.Override(full||!coast);pacific.gameObject.SetActive(full);harbor.gameObject.SetActive(true);
        sea.SetFloat("_Native",full?1:0);sea.SetVector("_Sun",-sun.transform.forward);
    }
    void Spindrift(float t){
        for(int i=0;i<foamVertices.Length/4;i++){
            Vector3 p=rocks[i/6];
            float angle=2.4f*i;
            float age=Repeat(t*.48f+.91f*(i/6)+.007f*(i%6),1)*3.4f;
            if(age>1||(p-lens.position).sqrMagnitude>5300){Quad(foamVertices,i,p,Vector3.zero,Vector3.zero);continue;}
            float r=(1+age*.73f)*(1.52f+.32f*Sin(i*46));
            p+=new Vector3(Cos(angle)*r,age*(1-age)*(2.8f+1.9f*Sin(i*75)),Sin(angle)*r);
            Quad(foamVertices,i,p,lens.right*(.012f+.022f*age),lens.up*.043f);
        }
        spray.vertices=foamVertices;spray.RecalculateBounds();
    }
}
