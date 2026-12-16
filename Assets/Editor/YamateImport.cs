using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.SceneManagement;

public static partial class YamateImport
{
    const string Raw="Local/raw/", Out="Assets/Generated/", ScenePath=Out+"Yamate.unity";
#pragma warning disable 0649
    [Serializable] class Part {
        public string zone,kind,hex,tex,file,indexFile;
        public int count,indices,tag,mode;
        public bool solid,vc,glow;
        public float cut,metal,gloss;
    }
    [Serializable] class Joint { public string name; public int parent; public Vector3 pos; }
    [Serializable] class World { public Part[] parts, meshes; public Joint[] bones; public string[] shapes; public Vector3[] lights; public Vector3 friend; public int pictures; public int[] wishes; }
#pragma warning restore 0649
    static GameObject Child(string name, Transform parent=null){
        var go=new GameObject(name);
        go.transform.SetParent(parent,false);
        return go;
    }
    static float[] Floats(string path){
        var bytes=File.ReadAllBytes(Raw+path);
        var result=new float[bytes.Length/4];
        Buffer.BlockCopy(bytes,0,result,0,bytes.Length);
        return result;
    }
    static Mesh LoadMesh(Part part, string label, string[] shapes=null)
    {
        bool skin=part.tag>0;
        var mesh=new Mesh {name=label,indexFormat=IndexFormat.UInt32};
        var xyz=new Vector3[part.count];var normals=new Vector3[part.count];
        var uv=new Vector2[part.count];var colors=new Color32[part.count];
        var weights=skin?new BoneWeight[part.count]:null;
        float[] v=Floats(part.file+".v");
        for(int j=0,i=0;j<part.count;j++,i+=skin?19:11){
            xyz[j]=new Vector3(v[i],v[i+1],v[i+2]);
            normals[j]=new Vector3(v[i+3],v[i+4],v[i+5]);
            uv[j]=new Vector2(v[i+6],v[i+7]);
            if(part.tag==1&&part.mode==0&&xyz[j].y<.8f){
                // Keep the restored upper legs inside the opaque stockings.
                Vector3 axis=new Vector3(Mathf.Sign(xyz[j].x)*.065f,xyz[j].y,-.016f);
                xyz[j]=Vector3.Lerp(xyz[j],axis,.17f*Mathf.InverseLerp(.8f,.74f,xyz[j].y));
            }
            if(part.tag==8&&xyz[j].y>.87f&&Mathf.Abs(xyz[j].x)>.32f){
                float shorten=.043f*Mathf.InverseLerp(.32f,.45f,Mathf.Abs(xyz[j].x));
                xyz[j]+=new Vector3(-Mathf.Sign(xyz[j].x),.78f,0)*shorten;
            }
            colors[j]=new Color(v[i+8],v[i+9],v[i+10]);
            if(skin) weights[j]=new BoneWeight {
                boneIndex0=(int)v[i+11],boneIndex1=(int)v[i+12],boneIndex2=(int)v[i+13],boneIndex3=(int)v[i+14],
                weight0=v[i+15],weight1=v[i+16],weight2=v[i+17],weight3=v[i+18]};
        }
        if(part.file=="m7")for(int j=0;j<xyz.Length;j++)xyz[j].x=Mathf.Max(-49f,xyz[j].x);
        if(part.zone=="Cape"){
            if(part.kind=="art3")return Rushes(label,xyz);
            if(part.file=="m74")return Offshore(label,xyz);
            ShapeCape(part,xyz,colors);
        }
        var tri=new int[part.indices];
        Buffer.BlockCopy(File.ReadAllBytes(Raw+(skin?part.indexFile:part.file+".i")),0,tri,0,tri.Length*4);
        // Shape the original flat foliage clusters into shallow sprays with curved normals.
        if(part.kind is "art0" or "art1" or "art2" or "art4"){
            var verts=new List<Vector3>();var ns=new List<Vector3>();var tc=new List<Vector2>();
            var cs=new List<Color32>();var faces=new List<int>();
            for(int i=0;i<xyz.Length;i+=4){
                int start=verts.Count;
                Vector3 center=(xyz[i]+xyz[i+3])*.5f;
                Vector3 dx=xyz[i+1]-xyz[i],dy=xyz[i]-xyz[i+2];
                Vector3 axis=normals[i]*(normals[i].y<0?-1:1);
                float scale=part.kind=="art0"?.86f:part.kind=="art4"?.75f:.91f;
                if(part.kind=="art4"){
                    float shade=.74f+.22f*Mathf.Sin(i*1.847f);
                    colors[i]=new Color(shade,shade*1.14f,shade*.89f);
                    center+=new Vector3(.12f*Mathf.Sin(i*3),.11f*Mathf.Cos(i*7),.1f*Mathf.Cos(i*11));
                }
                for(int j=0;j<=3;j++)for(int k=0;k<=3;k++){
                    float a=k/3f-.5f,b=j/3f-.5f;
                    var edge=a*dx+b*dy;
                    float lift=(.24f-a*a-b*b)*.49f*dx.magnitude;
                    verts.Add(center+edge*scale+axis*lift);
                    ns.Add((Vector3.up*.79f+axis*.24f+edge.normalized*.45f).normalized);
                    tc.Add(new Vector2(a+.5f,b+.5f));cs.Add(colors[i]);
                    if(j*k==0)continue;
                    int t=start+j*4+k;
                    faces.AddRange(new[]{t-5,t-1,t,t-5,t,t-4});
                }
            }
            xyz=verts.ToArray();normals=ns.ToArray();uv=tc.ToArray();tri=faces.ToArray();colors=cs.ToArray();
        }
        mesh.vertices=xyz;mesh.uv=uv;mesh.triangles=tri;
        if(part.file=="m72")mesh.RecalculateNormals();else mesh.normals=normals;
        if(part.vc)mesh.colors32=colors;
        if(skin)mesh.boneWeights=weights;
        mesh.RecalculateTangents();mesh.RecalculateBounds();
        if(part.tag==2)for(int i=0;i<shapes.Length;i++){
            float[] delta=Floats("shape"+i);
            for(int k=0;k<part.count;k++)xyz[k]=new Vector3(delta[k*3],delta[k*3+2],delta[k*3+1]);
            mesh.AddBlendShapeFrame(shapes[i],100,xyz,null,null);
        }
        return mesh;
    }
    static Texture2D Texture(string name)=>AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Resources/Local/"+name+".png");
    static Color Tint(string hex){ ColorUtility.TryParseHtmlString("#"+hex,out var color);return color; }
    static Material Surface(Part p,string label)
    {
        var m=new Material(Shader.Find("HDRP/Lit")){name=label};
        bool actor=p.tag>0;
        string k=p.kind,tex=p.tex;
        bool water=k is "pool" or "sea";
        bool bark=k is "554137" or "795840";
        bool masonry=k is "d9d3bf" or "eee8d9" or "777777" or "deck1" or "dcc59d" or "91b654" or "58723b" or "465b36" or "b3a995" or "74875a" or "ab8069" or "44756a" or "eff5f9";
        var color=actor?Color.white:Tint(p.hex);
        if(k=="plaza")tex="StoneRings";
        if(k=="pool")color=Tint("4a9ba0");
        if(k=="sea")color=Tint("166e87");
        if(k=="gate")color=Tint("4da6ed");
        if(k=="glass")tex="Stained";
        if(p.tag is 3 or 4 or 16)color=Tint("ffcd85");
        if(p.tag==1)color=Tint("ffe1d4");
        if(p.tag==2)color=Tint("ffd2b8");
        if(p.tag is 2 or 17)p.cut=.46f;
        if(masonry||bark){
            tex="diff";color=Color.Lerp(color,Color.white,.08f)*1.36f;color.a=1;
            m.SetTextureScale("_BaseColorMap",bark?new Vector2(3.6f,.39f):Vector2.one*.62f);
        }
        if(water||masonry||bark||k=="plaza"){
            m.SetTexture("_NormalMap",Texture("nor_gl"));
            m.SetFloat("_NormalScale",water?.55f:k=="plaza"?.32f:bark?1.15f:.46f);
        }
        bool white=k is "cac9be" or "f0ede2" or "f7e8d4" or "a09a87" or "b29680" or "dfd4c7" or "e4d9c1" or "cab6ae";
        bool grass=k is "91b654" or "58723b" or "74875a" or "465b36" or "325e39";
        bool wood=k is "986243" or "704230" or "cd9058" or "bb826a" or "663522" or "deck4" or "c1aa89";
        bool column=k=="deck6";
        if(white||column){
            float shade=k switch{"a09a87"=>.68f,"b29680" or "cab6ae"=>.87f,"cac9be"=>.94f,_=>1};
            color=(column?Tint("f9f6ec"):Tint("fffdf8"))*shade;
            color.a=1;
            // Fine painted masonry. Edges and relief come from the bevels and mouldings.
            m.SetColor("_EmissiveColor",new Color(723,695,657)*shade);
            p.gloss=column?.43f:.29f;
            p.vc=false;
        }
        if(k=="deck0")p.gloss=.39f;
        string scan=grass?"leafy_grass":bark?"tree_bark_03":wood?"japanese_cedar_planks":k=="b35f44"?"red_brick":"";
        bool tower=p.zone=="Cape"&&k is "c4d0d7" or "f2f8ff" or "eff5f9";
        if(white||column||tower)scan="white_plaster_02";
        if(p.file is "m73" or "m75" or "m92" or "m0" or "m9" or "m10" or "m11" or "m29")scan="gravel_concrete_03";
        if(p.file is "m74" or "m76" or "m77")scan="seaside_rock";
        if(p.file=="m72")scan="leafy_grass";

        if(scan!=""){
            tex="";
            Texture2D Map(string suffix)=>AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Resources/Local/"+scan+suffix+".jpg");
            m.SetTexture("_BaseColorMap",Map(""));
            m.SetTexture("_NormalMap",Map("-normal"));
            FinishScan(m,scan);
            m.SetFloat("_NormalScale",grass?.83f:.65f);
            m.SetTextureScale("_BaseColorMap",Vector2.one*(grass?.33f:bark?.84f:wood?.66f:.71f));
            if(grass)color=Tint(k is "465b36" or "325e39"?"7dc48d":"aeff9f");
            if(wood){
                color=Tint(k is "704230" or "663522"?"ac6946":k=="bb826a"?"d29972":"bd805c");
                m.SetFloat("_NormalScale",.31f);p.gloss=k=="bb826a"?.41f:.31f;
                m.SetTextureScale("_BaseColorMap",Vector2.one*(k=="bb826a"?.32f:.24f));
            }
            if(white||column||tower){
                if(tower)color=Tint("faf9f4");
                m.SetTexture("_BaseColorMap",null);
                m.SetFloat("_NormalScale",.057f);
                m.SetTextureScale("_BaseColorMap",Vector2.one*.36f);
                p.gloss=column?.42f:.29f;
            }
            if(scan=="gravel_concrete_03"){
                color=Tint(p.file switch{"m75" or "m92"=>"9a8f83","m73"=>"ded9cb",_=>"ede6d3"});
                if(p.file=="m73")color=new Color(1.39f,1.35f,1.28f);
                m.SetFloat("_NormalScale",.53f);p.gloss=.24f;
                m.SetTextureScale("_BaseColorMap",Vector2.one*(p.file=="m73"?1.17f:.62f));
            }
            if(scan=="seaside_rock"){
                color=new Color(1.29f,1.37f,1.37f);
                m.SetTextureScale("_BaseColorMap",Vector2.one*(p.file=="m74"?.26f:.43f));
                p.gloss=.29f;
            }
            if(p.file=="m72"){
                color=new Color(.65f,.78f,.66f);
                m.SetTextureScale("_BaseColorMap",Vector2.one*1.73f);
            }
            if(bark)color=Tint("958378");
            if(k=="b35f44")color=Tint("fac9b8");
        }
        if(k is "art0" or "art1" or "art2" or "art4")p.cut=.32f;
        if(k=="art0")color=Tint("ffeae8");
        if(k is "art1" or "art2" or "art4")color=Tint("b9c09d");
        if(k=="art4"){tex="jacaranda_tree_leaves";color=Tint("a5c794");p.cut=.41f;}
        if(k=="art3"){tex="";color=Color.white;p.gloss=.17f;p.cut=0;}
        if(p.tag==12)color=Tint("fff2e9");
        if(p.zone is "Sapling" or "Fern")color=new Color(1.12f,1.17f,.97f);
        if(!string.IsNullOrEmpty(tex))m.SetTexture("_BaseColorMap",Texture(tex));
        m.SetColor("_BaseColor",color);
        m.SetFloat("_Smoothness",water?.91f:actor?.24f:Mathf.Clamp(p.gloss,.08f,.76f));
        m.SetFloat("_Metallic",water?.18f:p.metal);
        m.SetFloat("_DoubleSidedEnable",1);
        m.SetFloat("_DoubleSidedNormalMode",p.cut>0&&!actor?2:1);
        if(p.cut>0){m.SetFloat("_AlphaCutoffEnable",1);m.SetFloat("_AlphaCutoff",p.cut);}
        if((p.glow&&!white&&!wood)||k=="gate"||actor||k=="fff9de"){
            float amount=k=="glass"?7400:k=="gate"?2100:actor?(p.tag is 2 or 17?1720:790):1600;
            m.SetColor("_EmissiveColor",color.linear*amount);
            if(!string.IsNullOrEmpty(tex))m.SetTexture("_EmissiveColorMap",Texture(tex));
            if(p.vc)m.SetColor("_EmissiveColor",Color.black);
        }
        m.enableInstancing=!actor;
        HDMaterial.ValidateMaterial(m);
        if(p.vc)m.shader=AssetDatabase.LoadAssetAtPath<Shader>("Assets/Resources/Local/AnzuLit.shader");
        AssetDatabase.CreateAsset(m,Out+label+".mat");
        return m;
    }
    static AnzuRig Actor(World src)
    {
        var avatar=Child("杏铃").AddComponent<AnzuRig>();
        avatar.pivot=Child("Pivot",avatar.transform).transform;avatar.pivot.localPosition=Vector3.up*.82f;
        var body=Child("Body",avatar.pivot).transform;body.localPosition=Vector3.down*.82f;
        var bones=new Transform[src.bones.Length];
        for(int i=0;i<bones.Length;i++){
            var b=src.bones[i];var joint=bones[i]=Child(b.name,b.parent<0?body:bones[b.parent]).transform;
            joint.localPosition=b.pos;
            if(b.name=="グルーブ")avatar.groove=joint;
            if(b.name=="頭")avatar.head=joint;
        }
        avatar.joints=bones;
        var bind=bones.Select(b=>b.worldToLocalMatrix*body.localToWorldMatrix).ToArray();
        avatar.pieces=new SkinnedMeshRenderer[src.parts.Length+1];
        avatar.tags=src.parts.Select(p=>p.tag).Append(28).ToArray();avatar.outfits=src.parts.Select(p=>p.mode).Append(0).ToArray();
        for(int i=0;i<src.parts.Length;i++){
            var p=src.parts[i];string label=$"Costume-{i:D2}-{p.tag}";
            var r=avatar.pieces[i]=Child(label,body).AddComponent<SkinnedMeshRenderer>();
            var mesh=LoadMesh(p,label,src.shapes);mesh.bindposes=bind;
            AssetDatabase.CreateAsset(mesh,Out+label+".asset");
            r.sharedMesh=mesh;r.sharedMaterial=Surface(p,label);
            r.bones=bones;r.rootBone=bones[0];r.updateWhenOffscreen=true;
            if(p.tag==2)avatar.face=r;
            if(p.tag==24){
                var hat=Child("Beret");
                var copy=new Mesh{name="Spare beret",vertices=mesh.vertices.Select(v=>v-mesh.bounds.center).ToArray(),
                    normals=mesh.normals,uv=mesh.uv,tangents=mesh.tangents,triangles=mesh.triangles};
                AssetDatabase.CreateAsset(copy,Out+"Beret.asset");
                hat.AddComponent<MeshFilter>().sharedMesh=copy;
                hat.AddComponent<MeshRenderer>().sharedMaterial=r.sharedMaterial;
                hat.SetActive(false);avatar.beret=hat.transform;
            }
        }
        avatar.pieces[^1]=MakeLining(body,bones,bind);
        avatar.Dress();
        return avatar;
    }
    static void Garden(Dictionary<string,GameObject> areas)
    {
        var parent=areas["Park"].transform;
        var tree=areas["Sapling"];
        var herb=areas["Fern"];
        var rng=new System.Random(356);
        float R()=> (float)rng.NextDouble();
        void SetPlant(GameObject prefab, Vector3 p,float size){
            var plant=UnityEngine.Object.Instantiate(prefab,p,Quaternion.Euler(0,360*R(),0),parent);
            plant.transform.localScale=Vector3.one*size;
        }
        var trunk=tree.AddComponent<CapsuleCollider>();trunk.height=5;trunk.center=Vector3.up*2.5f;trunk.radius=.64f;
        foreach(var p in new[]{new Vector3(-30,-1,9.5f),new Vector3(-33,-1,-3),new Vector3(-24,-1,20),
            new Vector3(-7,-1,-11),new Vector3(-25,-1,-23),new Vector3(-3.2f,-1,-37),new Vector3(-30,.37f,-46),
            new Vector3(-5,.59f,-58),new Vector3(-31,.59f,-60)})
            SetPlant(tree,p,.36f+R()*.22f);
        for(int i=0;i<86;i++){
            float a=1.29f+R()*3.62f;
            if(a>4.43f)continue;
            float radius=11.95f+R()*1.23f;
            SetPlant(herb,new Vector3(-16.8f+radius*Mathf.Cos(a),-.93f,4.4f+radius*Mathf.Sin(a)),1.6f+R()*2.3f);
        }
        for(int i=0;i<35;i++){
            float w=14+R()*35;
            float t=(w-12)/43;
            float bend=-2.6f*Mathf.Pow(Mathf.Sin(t*Mathf.PI),2)+2.25f*Mathf.Sin(t*2*Mathf.PI)*Mathf.Sin(t*Mathf.PI);
            float x=-16.8f-bend+(i%2==0?-1:1)*(2.65f+R()*2.6f);
            if(x< -18.5f&&Mathf.Abs(w-20.85f)<2.85f)w+=5.72f;
            float y=-.88f+1.53f*Mathf.SmoothStep(0,1,(w-35)/18);
            SetPlant(herb,new Vector3(x,y,4.4f-w),1.3f+R()*2);
        }
        UnityEngine.Object.DestroyImmediate(tree);
        UnityEngine.Object.DestroyImmediate(herb);
    }
    [MenuItem("Anzu/Rebuild local scenes")]
    public static void Generate()
    {
        Directory.CreateDirectory(Out);
        const string motion="Assets/StreamingAssets/Motion/";
        Directory.CreateDirectory(motion);
        File.Copy(Raw+"clips.json",motion+"clips.json",true);
        foreach(var clip in JsonUtility.FromJson<AnzuRig.Library>(File.ReadAllText(Raw+"clips.json")).clips)
            File.Copy(Raw+clip.file,motion+clip.file+".bin",true);
        AssetDatabase.Refresh();
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var src=JsonUtility.FromJson<World>(File.ReadAllText(Raw+"world.json"));
        var areas=new Dictionary<string,GameObject>();
        foreach(var p in src.meshes){
            if(!areas.ContainsKey(p.zone))areas.Add(p.zone,Child(p.zone));
            string label=$"{p.zone}-{p.file}-{p.kind}";
            var obj=Child(label,areas[p.zone].transform);
            var mesh=p.file is "m76" or "m77"
                ? Columns(label,areas["Cape"].transform,p.file=="m76"?-1:1)
                : LoadMesh(p,label);
            AssetDatabase.CreateAsset(mesh,Out+label+".asset");
            obj.AddComponent<MeshFilter>().sharedMesh=mesh;
            var r=obj.AddComponent<MeshRenderer>();r.sharedMaterial=Surface(p,label);
            if(p.solid && !(p.zone=="Park"&&p.count==397791) && !(p.zone=="Cape"&&p.count==207360))
                obj.AddComponent<MeshCollider>().sharedMesh=mesh;
            if(p.kind is "sea" or "pool" or "gate")r.shadowCastingMode=ShadowCastingMode.Off;
        }
        BuildShore(areas["Cape"].transform);
        BakeTide(areas["Cape"].transform);
        Verges(areas["Cape"].transform);
        Gallery(areas["Cape"].transform);
        var pig=District(areas);
        Garden(areas);
        DeckGarden(areas["Park"].transform);
        areas["Door"].transform.SetParent(areas["Cape"].transform);
        areas["Door"].transform.position=new Vector3(-.719f,6.483f,157.798f);
        foreach(string zone in new[]{"Cape","Bird","Book","Toy"})areas[zone].SetActive(false);
        var rig=Actor(src);
        var motor=Child("Walk").AddComponent<CharacterController>();
        motor.radius=.205f;motor.height=1.47f;motor.center=Vector3.up*.735f;
        motor.skinWidth=.018f;motor.stepOffset=.245f;motor.minMoveDistance=0;motor.slopeLimit=52;
        motor.transform.position=rig.transform.position=new Vector3(-8.16f,-.84f,2.04f);
        rig.transform.rotation=Quaternion.Euler(0,-91.85f,0);
        var camera=Child("Yamate Camera").AddComponent<Camera>();
        camera.usePhysicalProperties=true;camera.sensorSize=new Vector2(36,20.25f);camera.aperture=5.6f;camera.iso=100;camera.shutterSpeed=1/320f;
        camera.tag="MainCamera";camera.fieldOfView=42;camera.nearClipPlane=.035f;camera.farClipPlane=3900;
        camera.transform.position=new Vector3(-4.76f,.095f,2.15f);camera.transform.rotation=Quaternion.Euler(-2,-91.85f,0);
        camera.gameObject.AddComponent<AudioListener>();
        var hd=camera.gameObject.AddComponent<HDAdditionalCameraData>();
        hd.antialiasing=HDAdditionalCameraData.AntialiasingMode.TemporalAntialiasing;
        hd.volumeLayerMask=1;
        var game=motor.gameObject.AddComponent<Yamate>();
        game.cameraRig=camera;game.actor=rig;game.park=areas["Park"];game.cape=areas["Cape"];
        game.door=areas["Door"].transform;game.book=areas["Book"];game.plush=areas["Toy"];
        game.bird=areas["Bird"];game.pig=pig;
        game.lampPositions=src.lights;game.friend=src.friend;game.pictures=src.pictures;game.wishes=src.wishes;
        EditorSceneManager.SaveScene(scene,ScenePath);
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(ScenePath,true)};
        AssetDatabase.SaveAssets();
        Debug.Log($"Anzu: Saved {src.meshes.Length} mesh batches, {src.bones.Length} joints, {src.shapes.Length} blend shapes.");
    }
    public static void Build()
    {
        var portrait=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Brand/Anzu.png");
        foreach(var target in new[]{NamedBuildTarget.Unknown,NamedBuildTarget.Standalone}){
            var sizes=PlayerSettings.GetIconSizes(target,IconKind.Application);
            PlayerSettings.SetIcons(target,sizes.Select(_=>portrait).ToArray(),IconKind.Application);
            Debug.Log("Anzu: Icon "+target.TargetName+" "+string.Join(", ",sizes));
        }
        AssetDatabase.SaveAssets();
        Directory.CreateDirectory("Build/Win64");
        var report=BuildPipeline.BuildPlayer(new[]{ScenePath},"Build/Win64/"+PlayerSettings.productName+".exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
        Debug.Log("Anzu: "+report.summary.result);
        if(report.summary.totalErrors>0)EditorApplication.Exit(1);
    }
}
