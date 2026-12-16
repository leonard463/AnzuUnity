using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using UnityEditor;
using static UnityEngine.Mathf;

public static partial class YamateImport
{
    static Texture2D Scan(string id,string suffix="")=>
        AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Resources/Local/"+id+suffix+(suffix=="-mask"?".png":".jpg"));
    static void FinishScan(Material m,string id){
        var mask=Scan(id,"-mask");
        if(!mask)return;
        m.SetTexture("_MaskMap",mask);
        m.SetTexture("_HeightMap",Scan(id,"-height"));m.SetFloat("_HeightAmplitude",.014f);
        m.SetFloat("_HeightPoMAmplitude",1.4f);m.SetFloat("_HeightCenter",.48f);
        m.SetFloat("_SmoothnessRemapMin",.059f);m.SetFloat("_SmoothnessRemapMax",.57f);
        m.SetFloat("_AORemapMin",.31f);m.SetFloat("_AORemapMax",1);
    }
    static Transform District(Dictionary<string,GameObject> areas){
        var park=areas["Park"].transform;
        var town=Child("Yamate streets",park).transform;
        var palette=new Dictionary<string,Material>();
        void Paint(string k,string rgb,string map="",float smooth=.32f,float metal=0,float size=1){
            var mat=new Material(Shader.Find("HDRP/Lit")){name=k,enableInstancing=true};
            mat.SetColor("_BaseColor",Tint(rgb));mat.SetFloat("_Metallic",metal);mat.SetFloat("_Smoothness",smooth);
            if(map!=""){
                mat.SetTexture("_BaseColorMap",Scan(map));mat.SetTexture("_NormalMap",Scan(map,"-normal"));
                mat.SetTextureScale("_BaseColorMap",Vector2.one*size);
                mat.SetTextureOffset("_BaseColorMap",new Vector2(.27f*palette.Count,.131f*palette.Count));
                mat.SetFloat("_NormalScale",map=="white_plaster_02"?.24f:.71f);
                FinishScan(mat,map);
            }
            if(k=="Lamp")mat.SetColor("_EmissiveColor",new Color(7600,5600,3300));
            if(k=="ParkWalk")mat.SetColor("_BaseColor",new Color(1.33f,1.012f,.82f));
            if(k is "Parking" or "HarbourPark"){
                var sign=Texture(k);
                mat.SetTexture("_BaseColorMap",sign);
                mat.SetTexture("_EmissiveColorMap",sign);
                mat.SetColor("_EmissiveColor",Color.white*(k=="Parking"?3100:1250));
            }
            HDMaterial.ValidateMaterial(mat);palette[k]=mat;AssetDatabase.CreateAsset(mat,Out+"M_"+k+".mat");
        }
        Paint("Concrete","e7e5dc","concrete_wall_005");Paint("Asphalt","eeeeed","asphalt_02",size:.73f);
        Paint("Patch","b4b6b6","asphalt_02",size:.97f);Paint("Sand","fff8eb","coast_sand_01");
        Paint("Path","faf7f0","gravel_concrete_03");Paint("Verge","d5dbbe","leafy_grass");
        Paint("Mulch","ded4b7","brown_mud_leaves_01");Paint("Earth","bec9b0","forest_floor");
        Paint("Ochre","fbe3bb","white_plaster_02");Paint("Mist","cad8d4","white_plaster_02");
        Paint("Ivory","fff9ef","white_plaster_02");Paint("Plaster","ffe6ce","white_plaster_02");
        Paint("Brick","e6c9bc","red_brick",size:1.23f);Paint("Cedar","e5c4b0","japanese_cedar_planks");
        Paint("Iron","34454c","",.45f,.68f);Paint("Old","917767","rusty_metal");
        Paint("Glass","406271","",.921f,.48f);Paint("Mirror","b3cfe6","",.93f,.92f);
        Paint("GlassAmber","354950","",.9f,.35f);Paint("GlassMist","506878","",.88f,.48f);
        Paint("Trim","d4d6cf","",.41f,.41f);Paint("Shade","d8c3ae");Paint("Eave","334147");
        Paint("Sill","e0dfd5","white_plaster_02");Paint("Recess","171f24");
        Paint("Enamel","eff4ea","",.42f,.23f);Paint("Lamp","fff1d8");
        Paint("Brass","c88f55","",.49f,.82f);Paint("Gold","fdad29");Paint("Leaf","4c6732");
        Paint("Tile","43545c","",.41f,.12f);Paint("Slate","5c4540","",.48f,.21f);
        Paint("Teal","1a625d");Paint("Vermilion","c23f27");Paint("White","eae8df");
        Paint("Paving","b78e88","red_brick",size:.84f);
        Paint("DayGlass","d3dfed","",.46f);Paint("Wheat","edd6a4");Paint("Petal","f2c0b1");
        Paint("Ceiling","efe5d6");Paint("Linen","fff5d9","white_plaster_02");Paint("Pine","364950","",.35f);
        Paint("SlateRoof","333948","",.295f);Paint("SlateRib","48555c");
        Paint("Walnut","773d25","japanese_cedar_planks");Paint("Oak","bb7551","japanese_cedar_planks");
        Paint("Floor","cf9976","japanese_cedar_planks",.51f,size:.76f);
        Paint("Foundation","c8c8c6","gravel_concrete_03");Paint("Sage","b4ba7c");Paint("Ice","bdd2d2");
        Paint("Rose","e77d77");Paint("Cord","97866c");Paint("Burgundy","922e2a");Paint("Lilac","e0b3c8");
        Paint("Lagoon","73b9af","white_plaster_02");Paint("Blush","ffc8bf","white_plaster_02");
        Paint("Cream","ede4cc");Paint("Pearl","fff5e0","white_plaster_02");Paint("Flax","d9c493");
        Paint("Terracotta","a15c48");Paint("Bone","fffaf1","",.46f);Paint("Radiator","c3ac84","",.31f,.34f);
        Paint("Grout","9bafb9");
        Paint("Azure","7ea7d1","white_plaster_02",.58f,size:2.7f);Paint("BlueTile","90acd6","white_plaster_02",.51f,size:2.4f);Paint("Amber","fbb448");
        Paint("Pane","839dac","",.86f);Paint("Bath","aadbd6","",.59f);Paint("Foam","f3fff8","",.33f);
        Paint("Stone","fefbf4","white_plaster_02");Paint("Wall","ffd0c8","red_brick",size:.89f);
        Paint("Chrome","e1dacf","",.76f,.76f);Paint("Silver","abbfcd","",.662f,.381f);
        Paint("Cast","646567","",.49f,.482f);Paint("Cobalt","84a2d2","white_plaster_02",.55f,size:3.2f);
        Paint("Bench","ffefe1","japanese_cedar_planks",.41f,size:1.34f);
        Paint("DarkOak","f2ddcd","japanese_cedar_planks",.381f,size:1.34f);
        Paint("Wenge","9d7b68","japanese_cedar_planks",.259f);
        Paint("Bole","c0b4a1","tree_bark_03",size:1.257f);
        Paint("Laurel","b3da69","leafy_grass",size:1.94f);Paint("Boxwood","93ce79","leafy_grass",size:1.81f);
        Paint("Lawn","9ecc6d","leafy_grass",size:.669f);
        palette["Lawn"].SetColor("_BaseColor",new Color(.881f,1.26f,.548f));
        Paint("Trail","d8c192","coast_sand_01");Paint("Shoot","9aad54");
        foreach(var k in new[]{"Leaf","Shoot","Trail"}){
            palette[k].SetFloat("_DoubleSidedEnable",1);HDMaterial.ValidateMaterial(palette[k]);
        }
        Paint("PigPink","ffbfc9","",.246f);Paint("PigLight","ffdcdc");Paint("PigNose","ff939c","",.305f);
        Paint("InnerEar","ff9da9");Paint("RoseRim","c26672");Paint("BlushSpot","ff8a98");
        Paint("BerryEye","401d37","",.638f);Paint("EyeRim","642a44");Paint("Nostril","873745");
        Paint("Hoof","915467","",.312f);Paint("Glint","fffbfe");
        Paint("CrownGold","ffb620","",.57f,.32f);Paint("CrownTrim","ffe278","",.69f,.51f);
        Paint("ParkIron","25252b","",.35f,.286f);
        Paint("ParkWalk","d6af98","gravel_concrete_03",.31f,size:.76f);
        Paint("Granite","ded6bd","concrete_wall_005",.32f,size:1.16f);
        Paint("Coping","c6b29c","gravel_concrete_03",.28f,size:.91f);
        Paint("Ruby","ee1751","",.76f);Paint("Sapphire","14bcec","",.76f);
        palette["Glint"].SetColor("_EmissiveColor",new Color(10400,10400,10400));
        Paint("Go","28bd87");Paint("StopRed","e83528");
        palette["Go"].SetColor("_EmissiveColor",new Color(440,12800,6900));
        palette["StopRed"].SetColor("_EmissiveColor",new Color(16200,417,206));
        Paint("GateTile","dfcdcb","gravel_concrete_03");Paint("Lime","a6dd67","leafy_grass");
        foreach(var k in new[]{"Stone","Lime","Wall","Linen","Floor","Pearl","Lagoon","Blush","Ice","Mist","Bone","Flax","Oak","Walnut","Cream","Teal","Burgundy","Pine","Azure","BlueTile","Verge"}){
            var finish=palette[k];
            if(k is "Ice" or "Mist" or "Petal" or "Flax")finish.SetFloat("_DoubleSidedEnable",1);
            if(k is "Stone" or "Linen" or "Lime" or "Lagoon" or "Blush" or "Pearl" or "Verge"){
                finish.SetColor("_BaseColor",finish.GetColor("_BaseColor")*1.37f);finish.SetFloat("_NormalScale",.138f);
            }
            if(k is "Floor" or "Oak" or "Walnut")finish.SetColor("_BaseColor",new Color(1.16f,1.081f,1.02f)*(k=="Floor"?.777f:k=="Oak"?.529f:.322f));
            HDMaterial.ValidateMaterial(finish);
        }
        var glass=palette["DayGlass"];glass.SetFloat("_DoubleSidedEnable",1);HDMaterial.ValidateMaterial(glass);
        var pane=palette["Pane"];pane.SetFloat("_SurfaceType",1);pane.SetFloat("_ZWrite",0);
        pane.SetColor("_BaseColor",new Color(.47f,.68f,.84f,.145f));pane.renderQueue=3000;HDMaterial.ValidateMaterial(pane);
        palette["Amber"].SetColor("_EmissiveColor",new Color(9700,4770,2030));
        palette["Bath"].SetFloat("_DoubleSidedEnable",1);HDMaterial.ValidateMaterial(palette["Bath"]);
        var source=AssetDatabase.LoadAssetAtPath<GameObject>(Out+"Kit/Yamate.fbx");
        var kit=source.GetComponentsInChildren<MeshFilter>().ToDictionary(r=>r.name);
        var rng=new System.Random(6104);float R()=>(float)rng.NextDouble();
        // Use the door position to establish the imported FBX's facing in Unity.
        var sample=kit["SM_Villa_L0"];
        var srcMesh=sample.sharedMesh;var xyz=srcMesh.vertices;
        int cedar=System.Array.FindIndex(sample.GetComponent<MeshRenderer>().sharedMaterials,m=>m.name=="M_Cedar");
        bool positive=srcMesh.GetTriangles(cedar).Average(i=>xyz[i].z)>0;
        Debug.Log($"Anzu: FBX {kit.Count} pieces, Villa {srcMesh.bounds.size}, imported +Z front {positive}");
        string[] plans={"Villa","HillHome","Cafe","Mansion","Veranda","Court"};
        var colors=new[]{"Ivory","Mist","Plaster","Ochre","Ivory","Mist"};
        Transform Place(string name,Vector3 p,float yaw=0,bool building=false,int variant=0){
            var parent=Child(name,town);
            parent.transform.SetPositionAndRotation(p,Quaternion.Euler(0,yaw+(positive?0:180),0));
            var group=parent.AddComponent<LODGroup>();var lods=new LOD[building?4:1];
            for(int k=0;k<lods.Length;k++){
                var f=kit[$"SM_{name}_L{k}"];
                var tier=Child("LOD"+k,parent.transform);
                var mesh=f.sharedMesh;tier.AddComponent<MeshFilter>().sharedMesh=mesh;
                var mr=tier.AddComponent<MeshRenderer>();
                mr.sharedMaterials=f.GetComponent<MeshRenderer>().sharedMaterials.Select(slot=>{
                    var key=slot.name.Substring(2);
                    if(key=="Glass")key=new[]{"Glass","GlassAmber","GlassMist"}[variant%3];
                    if(building&&colors.Contains(key))key=colors[variant%colors.Length];
                    if(variant%2==1&&key=="Tile")key="Slate";
                    return palette[key];
                }).ToArray();
                mr.shadowCastingMode=k<3?ShadowCastingMode.On:ShadowCastingMode.Off;
                GameObjectUtility.SetStaticEditorFlags(tier,StaticEditorFlags.OccludeeStatic|(building&&k==0?StaticEditorFlags.OccluderStatic:0));
                lods[k]=new LOD(building?new[]{.293f,.148f,.067f,.012f}[k]:.023f,new Renderer[]{mr});
                if(k==0&&building){
                    var block=parent.AddComponent<BoxCollider>();float width=name switch{"Villa"=>8.36f,"HillHome"=>9.58f,"Cafe"=>8.98f,"Mansion"=>11.24f,"Court"=>11.1f,_=>8.8f};
                    var height=mesh.bounds.max.y-.85f;
                    block.size=new Vector3(width,height,name=="Cafe"?6.97f:name=="Villa"?7.24f:7.88f);
                    block.center=Vector3.up*(height*.5f);
                }
                if(!building&&name is "Vending" or "Planter" or "Shelter" or "Tetrapod")
                    tier.AddComponent<MeshCollider>().sharedMesh=mesh;
            }
            group.SetLODs(lods);group.RecalculateBounds();return parent.transform;
        }
        // Road and sidewalk surfaces meet the original park, with a lower waterfront terrace.
        int serial=0;
        var batches=new Dictionary<string,List<CombineInstance>>();
        var cube=Resources.GetBuiltinResource<Mesh>("Cube.fbx");
        void Box(string key,float x,float y,float z,float w,float h,float d,bool solid=false,float slope=0){
            var p=new Vector3(x,y,z);var size=new Vector3(w,h,d);
            var rot=Quaternion.Euler(0,0,slope);
            if(!batches.ContainsKey(key))batches[key]=new();
            batches[key].Add(new CombineInstance{mesh=cube,transform=Matrix4x4.TRS(p,rot,size)});
            if(!solid)return;
            var go=Child("Kerb",town);go.transform.SetPositionAndRotation(p,rot);go.AddComponent<BoxCollider>().size=size;
        }
        void Flush(string area){
            foreach(var pair in batches){
                var mesh=new Mesh{name=area+" "+pair.Key,indexFormat=IndexFormat.UInt32};
                mesh.CombineMeshes(pair.Value.ToArray(),true,true);
                var v=mesh.vertices;var n=mesh.normals;var uv=new Vector2[v.Length];
                for(int i=0;i<v.Length;i++){
                    var a=Vector3.Max(n[i],-n[i]);var p=v[i];
                    uv[i]=.5f*new Vector2(a.x>.66f?p.z:p.x,a.y>.64f?p.z:p.y);
                }
                mesh.uv=uv;mesh.RecalculateTangents();
                AssetDatabase.CreateAsset(mesh,Out+"District "+serial+++" "+pair.Key+".asset");
                var go=Child(mesh.name,town);
                go.AddComponent<MeshFilter>().sharedMesh=mesh;
                go.AddComponent<MeshRenderer>().sharedMaterial=palette[pair.Key];
            }
            batches.Clear();
        }
        // One walk from the west end of the plaza. From home, go north then turn east up the hill.
        const float top=-.8f,road=-7.92f,block=-109,hub=11,grade=7.12f/55;
        float Incline(float x)=>road+Clamp(x+104,0,55)*grade;
        float angle=Atan(grade)*Rad2Deg,length=Sqrt(1+grade*grade);
        void Rise(string key,float start,float end,float z,float offset,float depth,float width,bool solid=false){
            float u=(start+end)*.5f;
            Box(key,u,Incline(u)+offset-depth*.5f*length,z,(end-start)*length,depth,width,solid,angle);
        }
        // At the park only the old flat terrain extension is trimmed. All landmarks stay put.
        // The upper crossing belongs to the park. Move only the residential street and house west.
        var streets=town;
        var approach=Child("Park approach",park).transform;
        town=approach;
        const float cross=-59.4f,crest=-49-Yamate.ParkRoadLength;
        Box("Lawn",(-49+crest)/2,-6.555f,-22,Yamate.ParkRoadLength,11.12f,139,true);
        Box("Asphalt",cross,top-.092f,-22,6.82f,.184f,139,true);
        Box("Asphalt",(cross+crest)/2,top-.096f,hub,cross-crest,.182f,4.58f,true);
        // Crosswalks and short stop bars. Leave the four corners flush to the roadway.
        for(int sign=-1;sign<=1;sign+=2){
            float edge=cross+sign*3.412f;
            float end=sign<0?crest:-49;
            float span=Abs(edge-end),mid=(edge+end)/2;
            if(sign<0)for(int j=0;j<6;j++)
                Box("White",cross+sign*5.066f,top+.004f,hub-1.778f+j*.711f,2.12f,.01f,.339f);
            for(int j=0;j<9;j++)
                Box("White",cross-2.779f+j*.694f,top+.007f,hub+sign*4.109f,.33f,.014f,2.206f);
            if(sign<0)Box("White",cross+sign*6.94f,top+.004f,hub-sign*1.084f,.274f,.012f,2.006f);
            Box("White",cross-sign*1.53f,top+.006f,hub+sign*5.989f,2.956f,.014f,.241f);
            if(sign<0)foreach(int side in new[]{-1,1}){
                float z=hub+side*3.281f;
                Box("Paving",mid,top-.034f,z,span,.278f,1.97f,true);
                Box("White",mid,top+.002f,hub+side*2.109f,span,.012f,.112f);
                Box("Concrete",mid,top+.064f,hub+side*2.377f,span,.147f,.142f);
                for(int i=0;i<5;i++){
                    Box("Gold",cross+sign*(4.206f+i*.427f),top+.115f,hub+side*2.658f,.406f,.017f,.351f);
                    Box("Gold",cross+sign*3.718f,top+.121f,hub+side*(3.325f+i*.413f),.339f,.019f,.396f);
                }
            }
            float stop=sign==1?47.42f:-91.42f;
            float len=Abs(stop-hub)-4.264f;
            float centre=hub+sign*(4.264f+len*.5f);
            for(int side=-1;side<=1;side+=2){
                float x=cross+side*3.496f;
                float recess=side==1?5.736f:0;
                Box("Path",x+side*.859f,top-.061f,centre+sign*recess*.5f,1.889f,.331f,len-recess,true);
                Box("Concrete",x,top+.061f,centre+sign*recess*.5f,.147f,.151f,len-recess,true);
                Box("White",cross+side*3.172f,top+.007f,centre,.133f,.011f,len);
                if(side<0)for(int i=0;i<3;i++){
                    float z=hub+sign*(10.48f+5.423f*i);
                    Box("Iron",x+side*.142f,top+.49f,z,.083f,.849f,.091f,true);
                    if(i<2)for(int j=0;j<2;j++)
                        Box("Enamel",x+side*.142f,top+.564f+j*.298f,z+2.712f,.062f,.056f,5.427f);
                }
            }
            for(float d=8.91f;d<Abs(stop-hub)-1.49f;d+=6.08f)
                Box("White",cross,top+.009f,hub+sign*d,.115f,.012f,3.016f);
            float sx=cross-sign*3.88f;
            float pole=sign==1?3.19f:6.03f;
            Place("SignalMain",new(sx,top+.115f,hub-pole*sign),sign==1?0:180);
            Place("SignalSide",new(sx,top+.115f,hub+pole*sign),sign==1?90:-90);
            foreach(int side in new[]{-1,1})Box("Iron",sx,top+1.02f,hub+pole*side,.169f,1.892f,.169f,true);
        }
        Place("RoadMirror",new(-65.925f,top+.11f,14.848f),128);
        Place("Bike",new(-52.64f,top+.08f,19.291f),0);
        for(int j=0;j<4;j++){
            float z=1.21f-12.063f*j;
            Box("Concrete",-69.843f,top-.556f,z,10.12f,1.179f,11.97f,true);
            Place(plans[(4+j)%6],new(-70.12f,top+.034f,z),90,true,1+j);
        }
        Place("Cafe",new(-70.125f,top-.087f,21.485f),90,true,2);
        Place("Vending",new(-65.37f,top+.038f,3.686f),90);
        Place("Vending",new(-65.37f,top+.038f,2.336f),90);
        Place("Utility",new(-63.79f,top+.106f,1.427f),0);
        Place("Utility",new(-63.79f,top+.106f,-15.573f),0);
        for(int k=-1;k<=1;k++)Wire(town,palette["Iron"],new(-63.79f+k*.937f,top+9.429f,-15.573f),17,.492f+.067f*k);
        Box("Path",-70.168f,top-.231f,21.48f,9.593f,.308f,11.39f,true);
        Box("Wall",-50.202f,top+.258f,-27.54f,.284f,1.12f,57.24f,true);
        Box("Stone",-50.205f,top+.858f,-27.54f,.326f,.088f,57.26f);
        for(int k=0;k<11;k++)Box("Stone",-50.205f,top+.522f,.91f-k*5.694f,.421f,1.401f,.42f);
        Box("Verge",-39,-1.579f,-22,20,1.23f,139,true);
        Box("Verge",-21,-1.568f,44,40,1.18f,25,true);
        // The gate opens into a pedestrian forecourt. The flower border stays intact.
        const float gate=-47.38f,back=-16.45f;
        Box("Path",-55.14f,top-.047f,hub,1.764f,.218f,20,true);
        Box("ParkWalk",-49.78f,top-.041f,hub,8.98f,.222f,18.58f,true);
        Box("Granite",-55.936f,top+.014f,hub,.136f,.08f,20);
        for(int i=0;i<5;i++)
            Box("Granite",-49.78f,top+.072f,hub+(i-2)*3.65f,8.977f,.012f,.164f);
        for(int j=0;j<60;j++){
            float z=1.16f+j*.333f;
            Box("Gold",-55.19f,top+.068f,z,.333f,.018f,.326f);
            if(Abs(Abs(z-hub)-4.11f)<.49f)Box("Gold",-55.645f,top+.067f,z,.564f,.018f,.326f);
        }
        void Post(string key,float x,float z){
            var post=Place(key,new(x,top+.062f,z));
            var c=post.gameObject.AddComponent<CapsuleCollider>();
            c.radius=.059f;c.height=.784f;c.center=Vector3.up*.392f;
        }
        for(int s=-1;s<=1;s+=2){
            foreach(float d in new[]{1.15f,2.65f,5.31f,6.61f,7.91f,9.21f})
                Post("ParkPost",-54.254f,hub+s*d);
            foreach(float d in new[]{.63f,1.78f,2.93f,7.45f,8.65f})
                Post("Marker",-55.81f,hub+s*d);
        }
        Place("Drain",new(-55.54f,top+.046f,7.94f));
        Box("Verge",-35.24f,-.941f,24.4f,20,.163f,39.45f,true);
        Box("Verge",-47.84f,-.968f,33.92f,12.75f,.194f,27.18f,true);
        void HedgeRow(float x,float z,int count,bool across){
            float dx=across?1:0,dz=1-dx;
            for(int i=0;i<count;i++){
                float u=x+dx*2*i,v=z+dz*2*i;
                Box("Coping",u,top+.167f,v,1.38f+dx*.615f,.605f,1.38f+dz*.615f,true);
                Box("Granite",u,top+.483f,v,1.46f+dx*.539f,.076f,1.46f+dz*.539f);
                Place("ClippedHedge",new(u,top+.502f,v),across?0:90);
            }
        }
        HedgeRow(-44.58f,5.79f,8,false);
        HedgeRow(-53.18f,20.98f,4,true);
        HedgeRow(-53.18f,1.02f,2,true);
        Place("GardenLamp",new(-45.99f,top+.076f,18.321f));
        Place("GardenLamp",new(-49.89f,top+.076f,2.386f));
        // Wrap the footpath around the back of the hall and meet the existing church walk.
        var path=new List<Vector3>{new(gate,top+.069f,1.71f)};
        for(int j=0;j<=18;j++){
            float a=j*PI/36;
            path.Add(new(gate+4.4f*(1-Cos(a)),top+.069f,back+4.4f*(1-Sin(a))));
        }
        path.Add(new(-19.246f,top+.069f,back));path.Add(new(-17.03f,top-.015f,back));
        var vv=new List<Vector3>();var tt=new List<int>();
        for(int i=0;i<path.Count;i++){
            var side=i==0?Vector3.right:i>=19?Vector3.forward:
                new Vector3(Cos((i-1)*PI/36),0,Sin((i-1)*PI/36));
            foreach(float t in new[]{-1.775f,1.775f})vv.Add(path[i]+side*t);
            if(i==0)continue;
            int k=i*2;tt.AddRange(new[]{k-2,k-1,k,k,k-1,k+1});
            for(int s=-1;s<=1;s+=2){
                var a=vv[k-2+(s+1)/2];var b=vv[k+(s+1)/2];
                var rot=Quaternion.LookRotation(b-a);
                batches["Granite"].Add(new CombineInstance{mesh=cube,transform=Matrix4x4.TRS(
                    (a+b)*.5f-Vector3.up*.098f,rot,new(.138f,.204f,(a-b).magnitude+.016f))});
            }
        }
        var ribbon=new Mesh{name="Museum walk",vertices=vv.ToArray(),triangles=tt.ToArray()};
        ribbon.RecalculateNormals();
        AssetDatabase.CreateAsset(ribbon,Out+"MuseumWalk.asset");
        batches["ParkWalk"].Add(new CombineInstance{mesh=ribbon,transform=Matrix4x4.identity});
        Child("Museum walk",town).AddComponent<MeshCollider>().sharedMesh=ribbon;
        foreach(float z in new[]{-2.9f,-10.95f})Place("GardenLamp",new(-49.554f,top-.085f,z));
        foreach(float x in new[]{-41.25f,-29.58f})Place("GardenLamp",new(x,top-.052f,back-2.1f));
        var plaque=Child("Harbour View Park",town);
        var board=new Mesh{name="Entry plaque"};
        board.vertices=new Vector3[]{new(0,-.324f,-1.728f),new(0,-.324f,1.728f),new(0,.324f,1.728f),new(0,.324f,-1.728f)};
        board.uv=new Vector2[]{new(1,0),new(0,0),new(0,1),new(1,1)};
        board.triangles=new[]{0,1,2,0,2,3};board.RecalculateNormals();board.RecalculateTangents();
        AssetDatabase.CreateAsset(board,Out+"HarbourPlate.asset");
        plaque.transform.localPosition=new(-45.673f,top+.951f,hub);
        plaque.AddComponent<MeshFilter>().sharedMesh=board;
        Paint("HarbourPark","ffffff","",.36f);
        plaque.AddComponent<MeshRenderer>().sharedMaterial=palette["HarbourPark"];
        Box("Brass",-45.604f,top+.951f,hub,.126f,.69f,3.5f,true);
        foreach(int s in new[]{-1,1})Box("ParkIron",-45.58f,top+.55f,hub+1.26f*s,.11f,1.11f,.117f);
        // The two public faces of the hall are already part of the fountain garden.
        // Finish only the elevations that face the new path.
        void HallWindow(bool rear,float u,float h){
            void Trim(string key,float along,float height,float depth,float width,float tall,float thick){
                if(rear)Box(key,-44.3f-depth,h+height,u+along,thick,tall,width);
                else Box(key,u+along,h+height,-13.4f-depth,width,tall,thick);
            }
            Trim("Bole",0,0,.046f,1.46f,1.83f,.116f);
            Trim("Glass",0,0,.114f,1.269f,1.602f,.036f);
            foreach(var k in new[]{-.64f,0,.64f})Trim("ParkIron",k,0,.144f,.044f,1.643f,.062f);
            foreach(var k in new[]{-.81f,.267f,.81f})Trim("ParkIron",0,k,.149f,1.32f,.058f,.065f);
            Trim("Granite",0,-.962f,.106f,1.58f,.124f,.284f);
            Trim("Cast",0,.971f,.107f,1.526f,.081f,.228f);
        }
        foreach(float h in new[]{1.061f,4.055f}){
            for(int i=0;i<5;i++)HallWindow(true,-11.41f+3.515f*i,h);
            foreach(float x in new[]{-42.49f,-39.11f})HallWindow(false,x,h);
        }
        foreach(float z in new[]{-13.16f,4.32f})Box("Cast",-44.432f,2.43f,z,.108f,6.192f,.109f);
        Flush("Park crossing");town=streets;
        Rise("Lawn",-94,-49,-22,-.192f,1.24f,139,true);
        Rise("Verge",-104,-94,28.1f,-.192f,1.24f,38.8f,true);
        Rise("Verge",-104,-94,-46.65f,-.192f,1.24f,89.7f,true);
        Rise("Concrete",-104,-94,8.821f,-.037f,1.732f,.16f,true);
        Box("Verge",-136,road-.839f,-22,64.2f,1.26f,139,true);
        Box("Asphalt",block,road-.09f,-27,10,.18f,82.72f,true);
        Rise("Asphalt",-104,-49,hub,0,.185f,4.46f,true);
        for(int sign=-1;sign<=1;sign+=2){
            Rise("White",-104,-49,hub+2.011f*sign,.009f,.011f,.116f);
            if(sign==1)Rise("Paving",-104,-49,14.19f,.111f,.248f,1.913f,true);
            else Rise("Path",-94,-49,8.317f,.086f,.247f,.933f,true);
            Rise("Concrete",sign>0?-104:-94,-49,hub+2.231f*sign,.126f,.27f,.163f,true);
            float x=block+3.814f*sign;
            Box("White",x,road+.006f,-30.35f,.11f,.011f,75.08f);
            Box(sign>0?"Path":"Verge",x+sign*.653f,road-.015f,-30.38f,1.145f,.254f,74.94f,true);
            Box("Concrete",x+.071f*sign,road+.043f,-30.33f,.143f,.177f,74.98f,true);
        }
        Box("Gold",block,road+.012f,-31.3f,.093f,.018f,73);
        Box("White",block,road+.016f,6.31f,7.53f,.02f,.25f);
        Box("Path",-109.54f,road-.018f,15.178f,11.26f,.258f,1.501f,true);
        Box("Path",-114.52f,road-.015f,-7.894f,1.06f,.254f,31.16f,true);
        Box("Path",-114.52f,road-.015f,-64.111f,1.06f,.254f,6.996f,true);
        foreach(int side in new[]{1,-1})Box("Verge",-114.47f,road-.082f,-42+10.206f*side,1.22f,.289f,16.4f,true);
        for(int i=0;i<2;i++){
            float x=-99+10.6f*i;
            for(int sx=-1;sx<=1;sx+=2)for(int sz=-1;sz<=1;sz+=2){
                float u=x+sx*.712f;
                Box("White",u,Incline(u)+.016f,hub+sz*.319f,1.59f,.017f,.139f,false,angle);
                var last=batches["White"][^1];
                last.transform=Matrix4x4.TRS(new Vector3(u,Incline(u)+.016f,hub+sz*.319f),
                    Quaternion.Euler(0,0,angle)*Quaternion.Euler(0,sz*sx*24.1f,0),new Vector3(1.59f,.015f,.118f));
                batches["White"][^1]=last;
            }
        }
        // BG018, Ishikawacho post office. The left pavement turns around the mouth of the slope.
        Box("Asphalt",-108.99f,road-.098f,27.774f,7.11f,.195f,29.81f,true);
        Box("Asphalt",-128.011f,road-.094f,11.002f,28.49f,.187f,5.242f,true);
        Box("White",-109.612f,road+.012f,11,.149f,.022f,2.873f);
        Box("White",-109.612f,road+.014f,11,2.934f,.023f,.152f);
        Box("White",-112.121f,road+.009f,28.49f,.115f,.016f,27.793f);
        Box("White",-105.977f,road+.009f,28.49f,.115f,.016f,27.793f);
        for(int i=0;i<9;i++){
            float a=(i+.5f)*PI/18;
            Box("Concrete",-104.01f-1.46f*Cos(a),road+.015f,14.69f-1.46f*Sin(a),.133f,.196f,.286f);
            var entry=batches["Concrete"][^1];
            entry.transform=Matrix4x4.TRS(new(-104.01f-1.46f*Cos(a),road+.015f,14.69f-1.46f*Sin(a)),
                Quaternion.Euler(0,-a*Rad2Deg,0),new(.149f,.196f,.282f));
            batches["Concrete"][^1]=entry;
        }
        for(int i=1;i<4;i++){
            float x=-96.5f+13.54f*i;
            foreach(int sign in new[]{-1,1}){
                if(sign>0&&i==2)continue;
                float z=sign>0&&i==3?33.83f:hub+sign*8.96f;
                Box("Concrete",x,Incline(x)-.798f,z,12.21f,1.676f,9.42f,true);
                Place(plans[(i*2+(sign>0?3:0))%6],new(x,Incline(x)+.059f,z),sign<0?0:180,true,i+(sign<0?1:2));
            }
        }
        // A small forecourt on the steep side of the lane. Continue the grade across the paving.
        Rise("Paving",-60.9f,-49,22.16f,.091f,.36f,14.074f,true);
        Rise("Path",-57.55f,-52.34f,22.01f,.103f,.054f,13.76f);
        foreach(float z in new[]{15.514f,18.92f,23.579f,27.998f}){
            Rise("Stone",-60.9f,-49,z,.111f,.03f,.119f);
            Place("Drain",new(-56.972f,Incline(-56.972f)+.141f,z));
        }
        Place("Shelter",new(-59.489f,Incline(-59.489f)+.096f,21.47f),-90);
        Place("Stop",new(-58.633f,Incline(-58.633f)+.101f,17.937f),-90);
        Place("Vending",new(-51.298f,Incline(-51.298f)+.101f,18.911f),90);
        Place("Bike",new(-51.712f,Incline(-51.712f)+.127f,17.519f),90);
        foreach(float x in new[]{-58.44f,-51.39f}){
            Place("GardenLamp",new(x,Incline(x)+.108f,15.698f));
            Place("Planter",new(x,Incline(x)+.136f,16.86f));
        }
        // Flat parking apron, drain strip and kerbstones against the rising road.
        Box("Asphalt",-99.055f,road+.071f,3.56f,9.904f,.209f,11.07f,true);
        for(int j=0;j<5;j++){
            float x=-103.608f+2.248f*j;
            Box("White",x,road+.189f,3.199f,.088f,.016f,5.775f);
            if(j<4)Box("Gold",x+1.105f,road+.254f,.994f,1.49f,.189f,.167f);
        }
        Box("Concrete",-94.278f,road+.889f,3.471f,.178f,1.77f,10.383f,true);
        Box("Concrete",-98.732f,road+.783f,-1.879f,9.111f,1.554f,.195f,true);
        Box("Vermilion",-102.865f,road+1.249f,13.739f,.497f,.817f,.547f);
        Box("Recess",-103.119f,road+1.476f,13.739f,.036f,.096f,.372f);
        Box("Iron",-102.865f,road+.638f,13.739f,.191f,.886f,.191f);
        foreach(float y in new[]{1.298f,1.209f})Box("White",-103.127f,road+y,13.739f,.027f,.032f,.183f);
        Box("White",-103.127f,road+1.16f,13.739f,.027f,.121f,.031f);
        MeshRenderer Detail(string name,Transform parent,Vector3 p,float yaw=0){
            var src=kit["SM_"+name+"_L0"];var part=Child(name,parent);
            part.transform.localPosition=p;part.transform.localRotation=Quaternion.Euler(0,yaw,0);
            part.transform.localScale=new Vector3(-1,1,-1);
            part.AddComponent<MeshFilter>().sharedMesh=src.sharedMesh;
            var r=part.AddComponent<MeshRenderer>();
            r.sharedMaterials=src.GetComponent<MeshRenderer>().sharedMaterials.Select(m=>palette[m.name.Substring(2)]).ToArray();
            part.AddComponent<MeshCollider>().sharedMesh=src.sharedMesh;
            return r;
        }
        Detail("Ishikawa",town,new(-104,road,hub));
        Detail("Parking",town,new(-104,road,hub));
        var print=Child("Parking tariff",town);
        print.transform.localPosition=new(-95.604f,road+2.399f,hub-5.37f);
        var face=new Mesh{name="Parking panel"};
        face.vertices=new Vector3[]{new(0,-.807f,-1.034f),new(0,-.807f,1.034f),new(0,.807f,1.034f),new(0,.807f,-1.034f)};
        face.uv=new Vector2[]{new(1,0),new(0,0),new(0,1),new(1,1)};
        face.triangles=new[]{0,1,2,0,2,3};face.RecalculateNormals();face.RecalculateTangents();
        AssetDatabase.CreateAsset(face,Out+"ParkingFace.asset");
        print.AddComponent<MeshFilter>().sharedMesh=face;
        Paint("Parking","ffffff","",.264f);
        print.AddComponent<MeshRenderer>().sharedMaterial=palette["Parking"];
        Detail("Compact",town,new(-100.2f,road+.188f,3.66f),180);
        var car=Detail("Compact",town,new(-97.92f,road+.188f,3.734f),180);
        car.sharedMaterials=car.sharedMaterials.Select(m=>m==palette["Enamel"]?palette["Pine"]:m).ToArray();
        foreach(var span in new[]{(-101.68f,-92.4f),(-92.4f,-75.73f)}){
            for(int n=0;n<4;n++){
                var line=Child("Aerial",town).AddComponent<LineRenderer>();line.sharedMaterial=palette["Iron"];
                line.useWorldSpace=false;line.positionCount=19;line.startWidth=line.endWidth=.019f;
                for(int j=0;j<=18;j++){
                    float t=j/18f,x=Lerp(span.Item1,span.Item2,t);
                    line.SetPosition(j,new Vector3(x,Incline(x)+7.08f+.443f*n-1.97f*t*(1-t),13.24f+.078f*n));
                }
            }
        }
        for(int i=0;i<5;i++)Place("Planter",new(-98.313f+1.304f*i,Incline(-98.313f+1.304f*i)+.123f,14.138f),0);
        Place("Bike",new(-112.667f,road+.047f,4.481f),0);
        Place("Villa",new(-90.448f,Incline(-90.448f),-9.53f),-90,true,2);
        for(int j=0;j<5;j++){
            float z=6-j*17;
            if(j<4&&j!=1)Place(plans[(j+2)%5],new(-121.65f,road-.06f,22.23f-j*13.08f),90,true,j);
            if(j>0)Place(plans[(j+1)%5],new(-98.54f,road+1.091f,-16-j*10.71f),-90,true,j);
            Place("Utility",new(-105.09f,road+.085f,z),-90);
            if(j<4)for(int k=-1;k<=1;k++)Wire(town,palette["Iron"],new(-105.09f+k*.937f,road+9.236f,z),17,.492f+.067f*k);
        }
        Flush("School route");town=approach;
        // Carry the ridge below the original thin park meshes down to the bay.
        Box("Earth",-20.3f,-6.711f,-17.82f,35.4f,11.194f,148.66f,true);
        Box("Earth",-41.5f,-7.271f,-22,16.41f,10.1f,139,true);
        for(int i=0;i<23;i++){
            float z=-87.83f+i*6.47f,x=z> -11&&z<29?1.15f:-3.54f;
            float rim= -1.11f-.39f*R();
            Box("Earth",x-2.587f,-6.541f,z,8.226f,10.972f,6.532f,true);
            Box("Verge",x+1.406f,rim-2.817f,z,7.317f,1.619f,6.621f,true,-46.68f);
            Box("Concrete",x+2.385f,-8.52f,z,5.392f,6.53f,6.61f,true);
            Box("Stone",x+4.882f,-5.243f,z,.736f,.28f,6.53f);
            Box("Path",x+5.696f,-9.851f,z,3.526f,2.17f,6.578f,true);
            for(int j=0;j<4;j++)Place("Tetrapod",new(x+7.212f+R()*.92f,-10.078f,z-2.45f+j*1.614f),R()*360);
        }
        Flush("Park shore");town=streets;
        Manor(kit,palette,town);
        for(int j=0;j<4;j++)for(int side=-1;side<=1;side+=2){
            var c=Detail("DiningChair",town.Find("Takakura"),new(-7.19f+side*1.116f,.024f,2.437f+.989f*j),side<0?180:0);
            c.name=$"Seat {j} {side}";
        }
        // BG001. The street is 1.47 m below the hall. The gate opens onto a tiled pad and six risers.
        const float lawn=-6.813f;
        Box("Lawn",-137.627f,lawn-1.07f,-42,39.246f,2.14f,39,true);
        foreach(int side in new[]{-1,1})Box("Verge",-116.812f,lawn-1.14f,-42+10.51f*side,2.436f,2.28f,17.976f,true);
        // Keep the centre of the forecourt free under the first steps.
        Box("Path",-121.818f,lawn-.057f,-42,7.941f,.167f,2.964f,true);
        Box("GateTile",-115.098f,road+.067f,-42,2.472f,.155f,3.685f,true);
        for(int i=0;i<4;i++)for(int j=0;j<6;j++)
            Box("GateTile",-114.284f-.556f*i,road+.152f,-43.485f+.595f*j,.543f,.041f,.578f);
        for(int j=0;j<6;j++){
            float h=road+.161f+(j+1)*.16f;
            Box("Concrete",-116.276f-.319f*j,h-.6f,-42,.321f,1.199f,2.689f,true);
        }
        for(int i=0;i<2;i++)Box("Foundation",-124.978f-i*.361f,lawn+.169f+i*.175f-.418f,-42,.393f,.837f,3.134f,true);
        for(int side=-1;side<=1;side+=2){
            Box("Stone",-115.036f,road+1.461f,-42+side*1.573f,.509f,2.693f,.477f,true);
            Box("Wall",-116.773f,road+.816f,-42+side*1.51f,3.218f,1.623f,.274f,true);
            Box("Wall",-115.317f,road+.677f,-42+side*10.723f,.384f,1.559f,17.861f,true);
            Box("Wall",-115.317f,road+1.492f,-42+side*10.748f,.474f,.118f,17.822f);
            Box("Lime",-116.026f,road+1.971f,-42+side*10.846f,1.279f,1.256f,17.898f,true);
            Box("Wall",-135.72f,road+.801f,-42+side*19.394f,40.83f,1.911f,.255f,true);
            for(int i=0;i<4;i++)Box("Wall",-115.142f,road+.725f,-42+side*(6.234f+i*4.241f),.458f,1.498f,1.08f);
        }

        Box("Foundation",-142.36f,lawn-.222f,-43.32f,.63f,.802f,2.55f,true);
        Flush("Takakura garden");
        void Plant(string key,float x,float y,float z,float size){
            var shrub=Object.Instantiate(areas[key],new Vector3(x,y,z),Quaternion.Euler(0,360*R(),0),town);
            shrub.transform.localScale=Vector3.one*size;
        }
        town=approach;
        for(int j=0;j<17;j++){
            float z=.086f-j*5.461f;
            Plant("Sapling",-51.378f,-1.132f,z,.227f+R()*.164f);
            for(int i=0;i<4;i++)Plant("Fern",-51.254f-R()*1.272f,-1.047f,z-R()*5.14f,2.211f+R()*2.475f);
        }
        for(int i=0;i<72;i++){
            float z=-88.39f+i*2.01f;
            float x=(z> -11&&z<29?1.15f:-3.54f)+1.24f+R()*1.4f;
            Plant("Fern",x,-3.417f,z,2.83f+R()*2.26f);
        }
        town=streets;
        Plant("Sapling",-88.61f,Incline(-88.61f),7.12f,.339f);
        Plant("Sapling",-76.661f,Incline(-76.661f),15.617f,.353f);
        Plant("Sapling",-114.398f,road,-35.709f,.51f);
        // Stand the existing leaf clusters and their fine branches over the hand-built main fork.
        var crown=Object.Instantiate(areas["Sapling"],new Vector3(-147.76f,lawn+1.617f,-35.883f),Quaternion.Euler(0,38,0),town);
        crown.transform.localScale=new(.435f,.347f,.456f);
        const string trunkName="Sapling-jacaranda_tree_trunk-jacaranda_tree_trunk";
        Object.DestroyImmediate(crown.transform.Find(trunkName).gameObject);
        for(int j=0;j<3;j++){
            var leaves=Object.Instantiate(areas["Sapling"],new Vector3(-147.76f,lawn+1.879f,-35.883f),Quaternion.Euler(0,135+j*103,0),town);
            leaves.transform.localScale=new(.353f,.166f,.307f);
            Object.DestroyImmediate(leaves.transform.Find(trunkName).gameObject);
        }
        var gardenLeaves=Object.Instantiate(crown.transform.Find("Sapling-jacaranda_tree_leaves-jacaranda_tree_leaves").GetComponent<MeshRenderer>().sharedMaterial);
        gardenLeaves.name="Garden leaves";gardenLeaves.SetColor("_BaseColor",new Color(1.162f,1.694f,.732f));
        AssetDatabase.CreateAsset(gardenLeaves,Out+"M_GardenLeaves.mat");
        foreach(var tree in town.Cast<Transform>().Where(t=>t.name=="Sapling(Clone)" && t.position.x< -144))
            foreach(var item in tree.GetComponentsInChildren<MeshRenderer>().Where(r=>r.name.Contains("tree_leaves")))item.sharedMaterial=gardenLeaves;
        var bole=Child("Garden trunk",town).AddComponent<CapsuleCollider>();
        bole.transform.position=new(-147.76f,lawn+1.34f,-35.883f);bole.radius=.492f;bole.height=2.84f;
        foreach(var p in new[]{new Vector3(-148.1f,lawn,-29.14f),new(-151.6f,lawn,-26.69f),new(-146.92f,lawn,-41.58f),new(-151.4f,lawn,-49.24f)}){
            Plant("Sapling",p.x,p.y,p.z,p.z> -32?.193f:.376f);
            var trunk=Child("Garden tree",town).AddComponent<CapsuleCollider>();
            trunk.transform.position=p+Vector3.up*1.16f;trunk.radius=.147f;trunk.height=2.32f;
        }
        for(int j=0;j<38;j++){
            float z=-39.213f+R()*15.38f;
            if(Abs(z+28.573f)>.572f)Plant("Fern",-152.371f-R()*1.537f,lawn,z,2.11f+R()*2.16f);
        }
        for(int i=0;i<11;i++)Plant("Sapling",-158.51f-R()*4.2f,lawn-2.037f,-58+i*3.52f,.227f+R()*.092f);
        for(int i=0;i<114;i++){
            float z=-60.86f+R()*37.51f;
            if(Abs(z+42)>3.11f&&i%3==0)Plant("Fern",-115.61f,road+1.771f,z,2.23f+R()*1.26f);
            if(i%4==0)Plant("Fern",-156.498f,lawn,z,2.61f+R()*2.13f);
        }
        for(int i=0;i<27;i++){
            float x=-156+R()*105,z=i<17?21+R()*14:-79+R()*10;
            if(z>0&&x> -64.1f)z=39+R()*6;
            Plant("Sapling",x,Incline(x)-.316f,z,.37f+R()*.32f);
        }
        // Follow the fall line behind the roofs. Keep the slope and all entrances clear.
        for(int row=0;row<5;row++){
            float z=-15.1f-row*13.31f;
            for(int j=0;j<4;j++){
                float x=-89.4f+10*j+R()*4.5f;
                if((row+j)%5==2)continue;
                var p=new Vector3(x,Incline(x)-.292f,z+R()*6.03f);
                Plant("Sapling",x,p.y,p.z,.348f+R()*.296f);
                for(int h=0;h<5;h++){
                    float a=R()*6.283f,u=x+Cos(a)*3.76f;
                    Plant("Fern",u,Incline(u)-.226f,p.z+Sin(a)*3.222f,2.085f+R()*2.113f);
                }
            }
        }
        for(int i=0;i<13;i++){
            float x=-142+R()*21;
            Plant("Sapling",x,lawn-.133f,-60+R()*1.348f,.267f+R()*.203f);
        }
        // Behind the entrance the lawn and tree belt frame the brick hall, without cutting the cherry garden.
        town=approach;
        foreach(var spot in new[]{new Vector2(-42.3f,9.4f),new(-39.7f,17.6f),new(-42,20.8f),new(-48.6f,24.3f),
            new(-52.2f,31),new(-35.5f,23.78f),new(-31.6f,21.5f),new(-25.76f,28.42f),new(-44,30.72f),
            new(-35.4f,34.14f),new(-39.64f,41),new(-46.35f,-20.54f),new(-41.67f,-24.38f)}){
            float size=.29f+.21f*R();
            Plant("Sapling",spot.x,-1.04f,spot.y,size);
            var trunk=Child("Park trunk",town).AddComponent<CapsuleCollider>();
            trunk.transform.localPosition=new(spot.x,.6f,spot.y);trunk.height=3;trunk.radius=.48f*size;
            for(int j=0;j<6;j++)Plant("Fern",spot.x+(R()-.5f)*3.22f,-.94f,spot.y+(R()-.5f)*3.57f,2+2.65f*R());
        }
        for(int i=0;i<12;i++)Plant("Fern",-43.49f+R(),-.96f,6.11f+i*1.289f,2.12f+2.52f*R());
        for(int j=0;j<8;j++){
            Plant("Sapling",-66.32f-R()*2.28f,-1.06f,-42.31f-5.6f*j,.39f+R()*.29f);
            Plant("Sapling",-67.9f-R()*1.16f,-1.06f,29.43f+2.19f*j,.29f+R()*.19f);
        }
        streets.localPosition=Vector3.left*Yamate.ParkRoadLength;

        var pig=Child("Piglet").transform;
        void PigPart(string key,Vector3 p){
            var src=kit["SM_Pig"+key+"_L0"];var part=Child(key,pig);
            part.transform.localPosition=p;part.transform.localScale=new(-1,1,-1);
            part.AddComponent<MeshFilter>().sharedMesh=src.sharedMesh;
            part.AddComponent<MeshRenderer>().sharedMaterials=src.GetComponent<MeshRenderer>().sharedMaterials
                .Select(m=>palette[m.name.Substring(2)]).ToArray();
        }
        PigPart("Body",Vector3.zero);
        PigPart("Curl",new(0,.631f,-.728f));
        for(int i=0;i<4;i++)PigPart("Foot",new((i%2==0?-1:1)*.23f,.337f,i<2?.421f:-.438f));
        pig.gameObject.SetActive(false);
        return pig;
    }
    static void Manor(Dictionary<string,MeshFilter> kit,Dictionary<string,Material> palette,Transform town){
        var entry=Child("Takakura",town).transform;
        entry.SetPositionAndRotation(new Vector3(-128,-6.45f,-42),Quaternion.Euler(0,-90,0));
        var bounds=kit["SM_House007_L0"].sharedMesh.bounds.center;
        var scale=new Vector3(-Sign(bounds.x),1,Sign(bounds.z));
        Debug.Log($"Anzu: kitchen centroid {bounds} FBX orientation {scale}");
        foreach(var item in kit.Where(e=>e.Key.StartsWith("SM_House"))){
            var id=item.Key.Substring(8).Replace("_L0","");
            var f=item.Value;
            var piece=Child("BG"+id,entry);piece.transform.localScale=scale;
            if(id is "002" or "003" or "034" or "Library")piece.transform.localPosition=new(0,4.32f,0);
            if(id=="Tower")piece.transform.localPosition=new(0,.72f,0);
            if(id=="Tub")piece.transform.localPosition=new(0,0,-1.27f);
            if(id=="Basin")piece.transform.localPosition=new(0,0,.446f);
            if(id=="Pan"){
                piece.transform.localPosition=new(-2.986f,0,21.415f);
                piece.transform.localRotation=Quaternion.Euler(0,90,0);
            }
            if(id=="Lid"){
                piece.transform.localPosition=new(10.57f,.473f,12.34f);
                piece.transform.localRotation=Quaternion.Euler(0,90,0);
            }
            piece.AddComponent<MeshFilter>().sharedMesh=f.sharedMesh;
            var mr=piece.AddComponent<MeshRenderer>();
            mr.sharedMaterials=f.GetComponent<MeshRenderer>().sharedMaterials.Select(s=>palette[s.name.Substring(2)]).ToArray();
            if(id is not ("Stairs" or "Lid" or "Meadow" or "Arbor" or "Hedge"))piece.AddComponent<MeshCollider>().sharedMesh=f.sharedMesh;
        }
        void Block(Vector3 centre,Vector3 size,float pitch=0,float roll=0){
            var t=Child("Joinery",entry).transform;t.localPosition=centre;t.localRotation=Quaternion.Euler(pitch,0,roll);
            t.gameObject.AddComponent<BoxCollider>().size=size;
        }
        Block(new(.07f,3.8f,6.52f),new(6.7f,7.63f,.161f));
        Block(new(1.88f,.818f,5.432f),new(2.61f,1.62f,1.67f));
        float pitch=Atan(.72f/1.32f),slope=Atan(3.6f/4.66f);
        Block(new(-1.972f,.349f,5.33f),new(1.411f,.74f,2.186f));
        Block(new(-1.972f,.345f,3.605f),new(1.397f,.173f,1.58f),-pitch*Rad2Deg);
        Block(new(1.03f,2.50f,5.369f),new(5.97f,.19f,1.862f),0,slope*Rad2Deg);
        foreach(float x in new[]{-2.625f,-1.309f})Block(new(x,.879f,3.61f),new(.129f,.984f,1.593f),-pitch*Rad2Deg);
        foreach(float z in new[]{4.468f,6.259f})Block(new(1.03f,3.05f,z),new(6.097f,.834f,.132f),0,slope*Rad2Deg);
        Block(new(-2.59f,1.156f,5.348f),new(.148f,.983f,2.107f));
        Block(new(-1.97f,1.193f,6.299f),new(1.36f,1.016f,.152f));
        foreach(float z in new[]{2.982f,6.357f})Block(new(.314f,4.848f,z),new(6.122f,1.068f,.144f));
        Block(new(-2.688f,4.846f,4.68f),new(.136f,1.044f,3.42f));
        Block(new(3.337f,4.846f,3.682f),new(.125f,1.044f,1.387f));
    }
    static void Wire(Transform parent,Material mat,Vector3 start,float length,float sag){
        var cable=Child("Power line",parent).AddComponent<LineRenderer>();
        cable.sharedMaterial=mat;cable.useWorldSpace=false;cable.positionCount=17;
        cable.startWidth=cable.endWidth=.021f;cable.shadowCastingMode=ShadowCastingMode.Off;
        for(int j=0;j<=16;j++){
            float t=j/16f;
            cable.SetPosition(j,start+Vector3.back*(t*length)-Vector3.up*(4*sag*t*(1-t)));
        }
    }
}
