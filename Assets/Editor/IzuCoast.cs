using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using static UnityEngine.Mathf;

public static partial class YamateImport
{
    const float Tide=-19.31f;
    static float Noise(float x,float z)=>PerlinNoise(x+711.31f,z+187.74f)*2-1;
    static float Relief(float x,float z){
        float sum=0,amp=1;
        for(int i=0;i<5;i++){
            sum+=amp*Noise(x,z);
            (x,z)=(1.72f*x-1.17f*z,1.17f*x+1.72f*z);
            amp*=.5f;
        }
        return sum;
    }

    // The island meshes are 16 fans extruded from single points. Keep the original
    // centres and spans, and join intersecting fans on one eroded height field.
    static Mesh Offshore(string label,Vector3[] fans){
        var v=new List<Vector3>();var faces=new List<int>();
        var shapes=new List<(Vector3 centre,Vector3 span)>();
        const int fan=68*14;
        for(int i=0;i<fans.Length;i+=fan){
            var b=new Bounds(fans[i],Vector3.zero);
            for(int j=i+1;j<i+fan;j++)b.Encapsulate(fans[j]);
            shapes.Add((fans[i],b.extents));
        }
        void Patch(int first,int last,float spacing){
            bool ridge=first==8;
            var bounds=new Bounds(shapes[first].centre,Vector3.zero);
            for(int i=first;i<=last;i++){
                var s=shapes[i];
                bounds.Encapsulate(s.centre+s.span);bounds.Encapsulate(s.centre-s.span);
            }
            bounds.Expand(ridge?82:29);
            int w=CeilToInt(bounds.size.x/spacing)+1,h=CeilToInt(bounds.size.z/spacing)+1;
            int start=v.Count;
            for(int j=0;j<h;j++)for(int i=0;i<w;i++){
                float x=bounds.min.x+i*spacing,z=bounds.min.z+j*spacing;
                float u=x+(ridge?16:4.7f)*Relief(x*.038f,z*.044f);
                float t=z+(ridge?13:5.4f)*Relief(z*.051f,-x*.039f);
                float coast=-100;
                for(int k=first;k<=last;k++){
                    var (p,r)=shapes[k];
                    float dx=(u-p.x)/r.x,dz=(t-p.z)/r.z;
                    float radius=Sqrt(dx*dx+dz*dz);
                    float top=(p.y-Tide)*(ridge?1.2f:1.02f);
                    float y=top*(1-Pow(radius*1.085f,1.79f));
                    coast=Max(coast,y);
                }
                float g=Relief(x*.092f,z*.073f);
                float strata=1-Abs(Noise(.28f*x-.081f*z,.15f*z));
                float erosion=(ridge?4.4f:2.05f)*g+(ridge?8.6f:2.7f)*Relief(x*.028f,z*.027f);
                float above=coast+erosion+strata*.98f+.48f*Relief(.63f*x,.61f*z);
                if(above>0&&above<4.5f)above+=.38f*Sin(above*1.24f);
                float edge=Min(Min(i,j),Min(w-1-i,h-1-j))*spacing;
                above=Min(above,edge*1.9f-4.2f);
                int n=v.Count;
                v.Add(new Vector3(x,Tide+Max(-5.7f,above),z));
                if(i==0||j==0)continue;
                if(v[n].y<Tide-4&&v[n-1].y<Tide-4&&v[n-w].y<Tide-4&&v[n-w-1].y<Tide-4)continue;
                int a=n-w-1,b=n-w,c=n-1;
                if(Abs(v[a].y-v[n].y)<Abs(v[b].y-v[c].y)){
                    faces.Add(a);faces.Add(c);faces.Add(n);faces.Add(n);faces.Add(b);faces.Add(a);
                }else{
                    faces.Add(a);faces.Add(c);faces.Add(b);faces.Add(b);faces.Add(c);faces.Add(n);
                }
            }
        }
        Patch(0,1,.54f);Patch(2,3,.4f);Patch(4,6,.35f);Patch(7,7,.31f);
        Patch(8,11,1.13f);Patch(12,12,.39f);Patch(13,13,.37f);
        Patch(14,14,.96f);Patch(15,15,1.07f);
        var mesh=new Mesh{name=label,indexFormat=IndexFormat.UInt32};
        mesh.SetVertices(v);mesh.SetTriangles(faces,0);mesh.RecalculateNormals();
        var ns=mesh.normals;var uv=new Vector2[v.Count];var colors=new Color32[v.Count];
        for(int i=0;i<v.Count;i++){
            var p=v[i];
            float variation=Noise(p.x*.52f,p.z*.47f)+.6f*Noise(p.x,p.z);
            float green=ScrubCover(p,ns[i]);
            var bed=Color.Lerp(new(.26f,.265f,.27f),new(.99f,.934f,.81f),InverseLerp(-.1f,2.4f,p.y-Tide));
            var leaf=Color.Lerp(new(.13f,.35f,.141f),new(.48f,.72f,.23f),.49f+.63f*variation);
            colors[i]=Color.Lerp(bed,leaf,green)*(.92f+.28f*variation);
            uv[i]=new Vector2(p.x+.4f*p.y,p.z+.76f*p.y);
        }
        mesh.uv=uv;mesh.colors32=colors;mesh.RecalculateTangents();
        return mesh;
    }
    static float ScrubCover(Vector3 p,Vector3 normal){
        float rain=Noise(.13f*p.z,.076f*p.x);
        return SmoothStep(0,1,InverseLerp(3.4f,6.7f,p.y-Tide+2.7f*rain))*InverseLerp(.4f,.78f,normal.y+.12f*rain);
    }

    // Widen the talus below the trail. Leave the entire walkable crest untouched.
    static void HeadlandRelief(Vector3[] v,Color32[] colors){
        for(int i=0;i<v.Length;i++){
            var p=v[i];float crest=v[i/145*145+72].y;
            float cut=SmoothStep(0,1,(Max(crest,p.z>169?5.46f:-3)-p.y-.35f)/6);
            float d=Noise(p.x*.156f,p.z*.131f);
            float swell=Relief(.041f*p.x,.052f*p.z);
            var outwards=new Vector3(i%145-72,0,Max(0,p.z-166)*3).normalized;
            var widening=SmoothStep(0,1,(crest-p.y)/23);
            p+=outwards*cut*(1.72f+2.42f*swell+1.41f*d+widening*(3.33f+2.1f*d));
            p.y+=cut*(1.74f*d+.97f*Relief(p.x*.47f,p.z*.4f));
            var c=(Color)colors[i];
            colors[i]=Color.Lerp(new Color(.61f,.82f,.48f)*(.66f+c.g+.25f*d),new(.8f,.76f,.72f),cut);
            v[i]=p;
        }
    }

    // A cross-section starts at the trail and meets the water on either side.
    class Bank{
        readonly Vector3[] row;
        readonly int side;
        public Bank(Transform coast,int sign){
            side=sign;row=coast.Find("Cape-m72-diff").GetComponent<MeshFilter>().sharedMesh.vertices;
        }
        public float Crest(float z)=>row[RoundToInt((z+14)*2)*145+72].y;
        float At(int line,float y){
            int i=line*145+72;
            for(int j=0;j<72;j++,i+=side){
                var a=row[i];var b=row[i+side];
                if(b.y<=y)return Lerp(a.x,b.x,InverseLerp(a.y,b.y,y));
            }
            return row[i].x;
        }
        public float X(float z,float y){
            float line=(z+14)*2;int i=FloorToInt(line);
            return Lerp(At(i,y),At(i+1,y),line-i);
        }
    }

    // Broken prismatic rock at Tawara-iso. Shared bedding, sloping joints,
    // bevelled and chipped crowns. Each block penetrates the submerged shelf.
    static Mesh Columns(string label,Transform coast,int side){
        var bank=new Bank(coast,side);
        var v=new List<Vector3>();var cs=new List<Color32>();var uv=new List<Vector2>();var faces=new List<int>();
        var rng=new System.Random(645+side);
        float R()=>(float)rng.NextDouble();
        void Column(float x,float z,float top,float radius,float lean){
            int start=v.Count;
            float y0=Min(Tide-2,top-1.8f),slope=.24f*Noise(x*.37f,z*.3f),yaw=.17f*Noise(.56f*x,z*.47f);
            Color color=Color.Lerp(new(.48f,.455f,.428f),new(.99f,.935f,.867f),R());
            for(int j=0;j<6;j++){
                float a=j*PI/3+yaw;
                float dx=Cos(a)*radius*(.9f+.18f*R()),dz=Sin(a)*radius*(.87f+.22f*R());
                float h=top+dx*slope+dz*.16f+radius*(R()-.52f)*.22f;
                float chip=.09f+R()*.22f;
                for(int k=0;k<5;k++){
                    float y=k==0?y0:k==1?Lerp(y0,h,.68f):k==2?h-radius*chip:k==3?h-.026f:h;
                    float scale=k==0?1.18f:k==1?1.015f:k==2?.99f:k==3?1-chip:.47f;
                    var p=new Vector3(x+dx*scale+lean*(y-h),y,z+dz*scale+.072f*(y-h));
                    v.Add(p);uv.Add(new(p.x+.43f*p.y,p.z+.81f*p.y));
                    float damp=Lerp(.37f,1,InverseLerp(-.35f,2.35f,y-Tide));
                    cs.Add(color*(damp*(k==0?.46f:k<3?.82f:1.15f)));
                    if(k==0)continue;
                    int s=start+j*5+k,t=start+(j+1)%6*5+k;
                    faces.Add(s-1);faces.Add(s);faces.Add(t-1);
                    faces.Add(t-1);faces.Add(s);faces.Add(t);
                }
            }
            for(int j=1;j<5;j++){faces.Add(start+4);faces.Add(start+4+(j+1)*5);faces.Add(start+4+j*5);}
        }
        for(int line=0;line<11;line++){
            for(float z=3+line%2*.48f;z<175;z+=.97f){
                float lip=Noise(8*side,.098f*z);
                float ridge=Relief(.21f*line,.102f*z);
                float width=4+4.6f*lip+3.5f*Noise(1.3f*side,z*.034f)+(side<0?2.1f:0);
                float tall=side<0?1.27f:.79f;
                float y=Tide+((width-line)*1.13f+ridge*2.83f+R()*1.2f)*tall;
                if(y<Tide-.64f)continue;
                float x=bank.X(z,Tide+1.34f)+side*(line*.83f-2.6f);
                Column(x,z,y,.51f+R()*.19f,side*(.16f+lip*.23f));
            }
        }
        var mesh=new Mesh{name=label,indexFormat=IndexFormat.UInt32};
        mesh.SetVertices(v);mesh.SetColors(cs);mesh.SetUVs(0,uv);mesh.SetTriangles(faces,0);
        mesh.RecalculateNormals();mesh.RecalculateTangents();
        return mesh;
    }

    static void BuildShore(Transform coast){
        var head=coast.Find("Cape-m72-diff");
        var ground=head.GetComponent<MeshFilter>().sharedMesh;
        var gv=ground.vertices;var gn=ground.normals;var gt=ground.triangles;
        var turf=new List<int>();var stone=new List<int>();
        var tc=ground.uv;
        for(int i=0;i<gt.Length;i+=3){
            int a=gt[i],b=gt[i+1],c=gt[i+2];
            var p=(gv[a]+gv[b]+gv[c])/3;
            var slope=(gn[a].y+gn[b].y+gn[c].y)/3;
            float line=p.y+Noise(p.x*.37f,p.z*.29f)*2;
            var group=line< -5||slope<.55f&&line<1.7f?stone:turf;
            group.Add(a);group.Add(b);group.Add(c);
        }
        for(int i=0;i<gv.Length;i++)if(gv[i].y< -3)tc[i]=new Vector2(gv[i].x+.62f*gv[i].y,gv[i].z+.42f*gv[i].y);
        ground.uv=tc;ground.subMeshCount=2;ground.SetTriangles(turf,0);ground.SetTriangles(stone,1);
        ground.RecalculateTangents();EditorUtility.SetDirty(ground);
        var land=head.GetComponent<MeshRenderer>();
        land.sharedMaterials=new[]{land.sharedMaterial,coast.Find("Cape-m74-ffffff").GetComponent<MeshRenderer>().sharedMaterial};

        var parts=JsonUtility.FromJson<World>(File.ReadAllText(Raw+"shore.json")).meshes;
        var scans=parts.Select(p=>LoadMesh(p,p.file)).ToArray();
        var finishes=new Material[3];
        for(int i=0;i<3;i++){
            string name=parts[i*2].kind;
            var mat=new Material(Shader.Find("HDRP/Lit")){name=name,enableInstancing=true};
            Texture2D Map(string suffix)=>AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Resources/Local/"+name+suffix+".jpg");
            mat.SetTexture("_BaseColorMap",Map(""));mat.SetTexture("_NormalMap",Map("-normal"));
            mat.SetColor("_BaseColor",i==2?new(.72f,.77f,.82f):new(.86f,.91f,.98f));
            mat.SetFloat("_Smoothness",i==2?.38f:.23f);mat.SetFloat("_NormalScale",1.08f);
            HDMaterial.ValidateMaterial(mat);finishes[i]=mat;
            AssetDatabase.CreateAsset(mat,Out+name+".mat");
        }
        for(int i=4;i<=5;i++)AssetDatabase.CreateAsset(scans[i],Out+scans[i].name+".asset");
        var rng=new System.Random(9137);
        float R()=>(float)rng.NextDouble();
        var faces=Child("Izu volcanic coast",coast).transform;
        void Pair(string name,int kind,Mesh[] pair,Vector3 at,Vector3 scale,Quaternion rot){
            var root=Child(name,faces);root.transform.SetPositionAndRotation(at,rot);
            root.transform.localScale=scale;
            var lod=root.AddComponent<LODGroup>();var levels=new LOD[2];
            for(int l=0;l<2;l++){
                var go=Child("LOD"+l,root.transform);
                go.AddComponent<MeshFilter>().sharedMesh=pair[l];
                var r=go.AddComponent<MeshRenderer>();r.sharedMaterial=finishes[kind];
                levels[l]=new LOD(l==0?.18f:kind==2?.009f:.001f,new Renderer[]{r});
            }
            root.AddComponent<MeshCollider>().sharedMesh=pair[1];
            lod.SetLODs(levels);lod.RecalculateBounds();
        }
        for(int side=-1;side<=1;side+=2){
            var bank=new Bank(coast,side);
            for(int j=0;j<6;j++){
                int type=(j+(side+1)/2)%2;
                string label="Bluff "+side+" "+j;
                var pair=new Mesh[2];
                for(int l=0;l<2;l++){
                    var raw=scans[2*type+l];
                    var mesh=pair[l]=Object.Instantiate(raw);
                    mesh.name=label+"-"+l;
                    var v=raw.vertices;var b=raw.bounds;
                    for(int i=0;i<v.Length;i++){
                        float u=InverseLerp(b.min.x,b.max.x,v[i].x);
                        float h=InverseLerp(b.min.y,b.max.y,v[i].y);
                        float z=1+j*28+(side<0?u:1-u)*34;
                        float cap=bank.Crest(z)-1.22f-Abs(3.6f*Noise(z*.096f,side*2));
                        float y=Lerp(Tide-3,cap,h);
                        float inset=SmoothStep(0,1,InverseLerp(.81f,.99f,h));
                        float edge=SmoothStep(0,1,Min(u,1-u)*8);
                        float relief=.85f-(v[i].z-b.center.z)*.56f;
                        float x=bank.X(z,y)+side*(edge*relief-inset*3-(1-edge)*2.21f);
                        v[i]=new(x,y,z);
                    }
                    var idx=raw.triangles;
                    for(int k=0;k<idx.Length;k+=3)(idx[k],idx[k+1])=(idx[k+1],idx[k]);
                    mesh.vertices=v;mesh.triangles=idx;mesh.RecalculateNormals();mesh.RecalculateTangents();mesh.RecalculateBounds();
                    AssetDatabase.CreateAsset(mesh,Out+mesh.name+".asset");
                }
                Pair(label,type,pair,Vector3.zero,Vector3.one,Quaternion.identity);
            }
        }
        // Continue the cliff around the end of the promontory, beyond the side strips.
        {
            var pair=new Mesh[2];
            for(int l=0;l<2;l++){
                var raw=scans[2+l];
                var mesh=pair[l]=Object.Instantiate(raw);
                mesh.name="North ledges "+l;
                var v=raw.vertices;var b=raw.bounds;
                for(int i=0;i<v.Length;i++){
                    float u=InverseLerp(b.min.x,b.max.x,v[i].x);
                    float h=InverseLerp(b.min.y,b.max.y,v[i].y);
                    float edge=SmoothStep(0,1,Min(u,1-u)*6);
                    float x=Lerp(18,-18,u);
                    float y=Lerp(Tide-3,2.22f-4.2f*Pow(x/18,2)+1.27f*Noise(x*.3f,1),h);
                    float z=171.5f+(1-h)*11.87f-.64f*v[i].z-5*(1-edge)-3.5f*SmoothStep(0,1,InverseLerp(.79f,1,h));
                    v[i]=new(x,y,z);
                }
                mesh.vertices=v;mesh.RecalculateNormals();mesh.RecalculateTangents();mesh.RecalculateBounds();
                AssetDatabase.CreateAsset(mesh,Out+mesh.name+".asset");
            }
            Pair("Northern face",1,pair,Vector3.zero,Vector3.one,Quaternion.identity);
        }
        var shelves=new[]{scans[4],scans[5]};
        var offshore=coast.Find("Cape-m74-ffffff").GetComponent<MeshFilter>().sharedMesh;
        var ov=offshore.vertices;var on=offshore.normals;
        var used=new HashSet<Vector2Int>();
        void Ledge(Vector3 p,float radius){
            var scale=new Vector3(radius,radius*(.9f+.74f*R()),radius*(.73f+.55f*R()));
            var rotation=Quaternion.Euler(R()*16-8,360*R(),R()*24-12);
            Pair("Surf ledge",2,shelves,p-Vector3.up*(.32f*radius),scale,rotation);
        }
        for(int i=0;i<ov.Length;i++){
            var p=ov[i];
            if(p.y<Tide-.86f||p.y>Tide+1.45f||Abs(p.x)>204||p.z<1||R()>.18f)continue;
            float patch=Noise(p.x*.091f,p.z*.088f);
            if(patch<-.12f||!used.Add(new Vector2Int(FloorToInt(p.x/6),FloorToInt(p.z/6))))continue;
            Ledge(p,1.38f+R()*1.8f);
        }
        foreach(int side in new[]{-1,1}){
            var bank=new Bank(coast,side);
            for(float z=8;z<174;z+=2+5*R()){
                var p=new Vector3(bank.X(z,Tide+1)+side*(2.47f+R()*2),Tide,z);
                Ledge(p,2.25f+R()*2.2f);
            }
        }
        for(float x=-17;x<19;x+=2+R()*3.1f)
            Ledge(new Vector3(x,Tide+.68f,182+R()*3.8f),2.7f+R()*2.7f);
        for(int i=0;i<4;i++)Object.DestroyImmediate(scans[i]);
        Scrub(coast,gv,gn,ov,on);
        Debug.Log($"Anzu: coast {offshore.vertexCount} vertices, {faces.childCount} scan placements.");
    }

    // Wind-pruned shrubs. Dense, shaded interiors carry the silhouette over distance,
    // with individually tilted sprays of scanned leaves along the sunlit margins.
    static void Scrub(Transform coast,Vector3[] gv,Vector3[] gn,Vector3[] ov,Vector3[] on){
        var rng=new System.Random(4057);
        float R()=>(float)rng.NextDouble();
        var v=new List<Vector3>();var ns=new List<Vector3>();var uv=new List<Vector2>();
        var cs=new List<Color32>();var core=new List<int>();var tips=new List<int>();
        void Add(Vector3 p,Vector3 n,Vector2 tex,Color c){
            v.Add(p);ns.Add(n.normalized);uv.Add(tex);cs.Add(c);
        }
        void Crown(Vector3 p,float r,bool near){
            int start=v.Count;
            p-=Vector3.up*r*.19f;
            float h=r*(.51f+.41f*R()),phase=R()*6.28f;
            float sun=Clamp01(.56f+.4f*Noise(.18f*p.x,.16f*p.z)+R()*.38f);
            Color leaf=Color.Lerp(new(.275f,.446f,.32f),new(.74f,.816f,.421f),sun);
            Vector2 BarkUV(Vector3 q)=>new(q.x+.47f*q.y,q.z+.89f*q.y);
            const int count=9;
            for(int j=0;j<3;j++){
                float y=j==0?-.73f:j==1?.29f:.82f;
                for(int k=0;k<count;k++){
                    float a=k*2*PI/count+phase+.24f*j;
                    var dir=new Vector3(Cos(a),0,Sin(a));
                    float spread=(j==0?.71f:j==1?.83f:.44f)*(.68f+.47f*R());
                    var edge=p+dir*r*spread+Vector3.up*h*(y+R()*.22f)+Vector3.right*(r*.21f*y);
                    Add(edge,dir*.83f+Vector3.up*(.34f+y),BarkUV(edge),leaf*((.26f+.37f*j)*(.57f+.69f*R())));
                    int i=start+j*count+k,t=start+j*count+(k+1)%count;
                    if(j>0){
                        core.Add(i-count);core.Add(i);core.Add(t);
                        core.Add(t);core.Add(t-count);core.Add(i-count);
                    }
                    if(j==2){core.Add(i);core.Add(start+3*count);core.Add(t);}
                }
            }
            var tip=p+Vector3.up*h*1.04f;
            Add(tip,Vector3.up,BarkUV(tip),leaf);
            int sprays=near?29:16;
            for(int j=0;j<sprays;j++){
                float a=phase+j*2.4f;
                var d=new Vector3(Cos(a),0,Sin(a));
                var width=Vector3.Cross(Vector3.up,d)*r*(.32f+.41f*R());
                float level=.08f+.96f*R();
                var centre=p+d*(r*(.91f-.43f*level))+Vector3.up*(level*h);
                var up=(Vector3.up*(.41f-R()*.23f)-d*.29f)*r;
                var c=Color.Lerp(new(.55f,.7f,.63f),new(1,1,.78f),sun)*(.66f+.45f*R());
                int a0=v.Count;
                for(int k=0;k<4;k++){
                    var q=d*.58f+Vector3.up*(.3f+level);
                    var e=width*((k%2)*2-1)+up*(k<2?-1:1);
                    Add(centre+e,q+e.normalized*.42f,new(.22f+.78f*(k%2),.51f+.48f*(k/2)),c*(k<2?.66f:1.26f));
                }
                tips.Add(a0);tips.Add(a0+2);tips.Add(a0+1);
                tips.Add(a0+1);tips.Add(a0+2);tips.Add(a0+3);
            }
        }
        var taken=new HashSet<Vector2Int>();
        for(int i=0;i<ov.Length;i++){
            var p=ov[i];
            if(p.y<Tide+3||on[i].y<.63f||ScrubCover(p,on[i])<.39f||R()>.26f)continue;
            float cell=Abs(p.x)<153&&p.z>31?1.75f:2.97f;
            if(!taken.Add(new Vector2Int(FloorToInt(p.x/cell),FloorToInt(p.z/cell))))continue;
            Crown(p,cell*(.52f+.68f*R()),cell<3);
        }
        for(int i=0;i<gv.Length;i++){
            var p=gv[i];float drop=gv[i/145*145+72].y-p.y;
            if(drop<.31f||drop>5.7f||p.y< -5.28f||gn[i].y<.39f||p.z<12||R()>.177f)continue;
            if(Noise(p.x*.16f,p.z*.19f)<-.16f)continue;
            Crown(p,.43f+R()*.74f,true);
        }
        var mesh=new Mesh{name="Maritime thickets",indexFormat=IndexFormat.UInt32};
        mesh.SetVertices(v);mesh.SetNormals(ns);mesh.SetUVs(0,uv);mesh.SetColors(cs);
        mesh.subMeshCount=2;mesh.SetTriangles(core,0);mesh.SetTriangles(tips,1);
        mesh.RecalculateTangents();
        var understory=new Material(coast.Find("Cape-m72-diff").GetComponent<MeshRenderer>().sharedMaterial);
        understory.SetColor("_BaseColor",new Color(.96f,1.07f,.99f));
        understory.SetTextureScale("_BaseColorMap",Vector2.one*.37f);understory.SetFloat("_NormalScale",1.34f);
        AssetDatabase.CreateAsset(understory,Out+"Thicket interior.mat");
        AssetDatabase.CreateAsset(mesh,Out+"Maritime thickets.asset");
        var cover=Child("Maritime thickets",coast);
        cover.AddComponent<MeshFilter>().sharedMesh=mesh;
        cover.AddComponent<MeshRenderer>().sharedMaterials=new[]{
            understory,
            coast.Find("Cape-m81-art4").GetComponent<MeshRenderer>().sharedMaterial};
        Debug.Log($"Anzu: evergreen cover {taken.Count} outer crowns, {v.Count} vertices.");
    }
}
