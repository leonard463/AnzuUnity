using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

public static partial class YamateImport
{
    // Retain the individual planting sites. Replace the crossed grass cards by
    // sword-shaped leaves, each with its own length, arch and fall line.
    static Mesh Rushes(string label,Vector3[] cards){
        var rng=new System.Random(710);
        float R()=>(float)rng.NextDouble();
        var v=new List<Vector3>();var n=new List<Vector3>();var uv=new List<Vector2>();
        var colors=new List<Color32>();var ix=new List<int>();
        for(int i=0;i<cards.Length;i+=4){
            var foot=(cards[i+2]+cards[i+3])*.5f-Vector3.up*.038f;
            if(foot.y< -10)continue;
            float scale=Vector3.Distance(cards[i],cards[i+2]);
            float height=Clamp(scale*(.67f+.31f*R()),.24f,.94f);
            Color clump=Color.Lerp(new(.071f,.178f,.059f),new(.31f,.37f,.11f),R());
            for(int j=0;j<12;j++){
                float a=j*2.4f+R(),arc=.12f+.69f*R(),w=.012f+.024f*R();
                var d=new Vector3(Cos(a),0,Sin(a));var side=Vector3.Cross(d,Vector3.up);
                var root=foot+d*(R()*.11f);
                float len=height*(.66f+.58f*R());
                Color c=Color.Lerp(clump,new(.51f,.4f,.115f),Pow(R(),8)*.57f);
                for(int row=0;row<4;row++){
                    float t=row/3f;
                    var p=root+len*(d*(t*t*arc)+Vector3.up*(t*(1.33f-.94f*arc*t))+
                          Vector3.right*(.16f*t*t));
                    float width=w*(1-.99f*t*t);
                    int k=v.Count;
                    for(int s=-1;s<=1;s+=2){
                        v.Add(p+side*(s*width));uv.Add(new((s+1)*.5f,t));
                        n.Add((d*(.61f-.22f*t)+Vector3.up*(.44f+t)+side*(s*.33f)).normalized);
                        colors.Add(c*(.29f+t*.96f));
                    }
                    if(row>0)ix.AddRange(new[]{k-2,k,k+1,k-2,k+1,k-1});
                }
            }
        }
        var mesh=new Mesh{name=label,indexFormat=IndexFormat.UInt32};
        mesh.SetVertices(v);mesh.SetNormals(n);mesh.SetColors(colors);mesh.SetUVs(0,uv);
        mesh.SetTriangles(ix,0);mesh.RecalculateTangents();
        return mesh;
    }

    static void RockSurface(ref Vector3[] points,ref Vector2[] tex,ref Color32[] colors,ref int[] faces){
        var v=new List<Vector3>(points);var uv=new List<Vector2>(tex);var c=new List<Color32>(colors);
        var edges=new Dictionary<(int,int),int>();
        var split=new List<int>(4*faces.Length);
        int Mid(int a,int b){
            if(a>b)(a,b)=(b,a);
            if(edges.TryGetValue((a,b),out int index))return index;
            index=v.Count;edges[(a,b)]=index;
            var p=(v[a]+v[b])*.5f;
            float detail=PerlinNoise(p.x*.81f,p.z*.68f)-.48f;
            p.y+=detail*Min(2.6f,Vector3.Distance(v[a],v[b])*.42f);
            v.Add(p);uv.Add((uv[a]+uv[b])*.5f);c.Add(Color32.Lerp(c[a],c[b],.5f));
            return index;
        }
        for(int i=0;i<faces.Length;i+=3){
            int a=faces[i],b=faces[i+1],d=faces[i+2],ab=Mid(a,b),bd=Mid(b,d),da=Mid(d,a);
            split.AddRange(new[]{a,ab,da,b,bd,ab,d,da,bd,ab,bd,da});
        }
        points=v.ToArray();tex=uv.ToArray();colors=c.ToArray();faces=split.ToArray();
    }

    static void ShapeCape(Part p,Vector3[] v,Vector2[] uv,Color32[] colors){
        // Lift the brass caps clear of the steel tubes beneath them.
        if(p.file=="m100")for(int i=0;i<v.Length;i++)
            if(v[i].z>161.38f&&Abs(v[i].x)<.54f&&v[i].y>20.67f)v[i].y+=.006f;
        if(p.file=="m80"){
            // Each of the 480 dense shrubs has a low shaded woody core.
            for(int i=0;i<v.Length;i+=432){
                Bounds b=new Bounds(v[i],Vector3.zero);
                for(int j=i;j<i+432;j++)b.Encapsulate(v[j]);
                for(int j=i;j<i+432;j++){
                    float k=PerlinNoise(v[j].x*3.1f,v[j].z*3.8f);
                    v[j]=b.center+(v[j]-b.center)*(.49f+.28f*k)-Vector3.up*b.extents.y*.28f;
                    colors[j]=new Color(.039f,.084f,.027f);
                }
            }
        }
        if(p.file=="m78")for(int i=0;i<v.Length;i+=3){
            var root=(v[i]+v[i+1])*.5f;
            v[i]=Vector3.Lerp(root,v[i],.68f);v[i+1]=Vector3.Lerp(root,v[i+1],.68f);
            v[i+2]=Vector3.Lerp(root,v[i+2],.68f)+Vector3.right*.038f;
            colors[i]=colors[i+1]=new Color(.063f,.112f,.033f);
            colors[i+2]=Color.Lerp(new(.14f,.23f,.065f),new(.39f,.42f,.122f),PerlinNoise(root.x*2,root.z));
        }
        if(p.file=="m72")for(int i=0;i<v.Length;i++){
            var c=(Color)colors[i];float meadow=SmoothStep(0,1,InverseLerp(-8,-1,v[i].y));
            colors[i]=Color.Lerp(new(.37f,.31f,.28f),new Color(.64f,.86f,.58f)*(.62f+c.g),meadow);
        }
        if(p.file=="m74")for(int i=0;i<v.Length;i++){
            var a=v[i];
            float noise=PerlinNoise(.15f*a.x,.15f*a.z)+.32f*PerlinNoise(a.x,a.z);
            v[i].y+=(noise-.66f)*3.6f;
            colors[i]=Color.Lerp(new(.35f,.34f,.32f),new(.184f,.42f,.237f),
                SmoothStep(0,1,(a.y+19)/4))*Lerp(.55f,1.37f,noise);
            uv[i]=new Vector2(a.x+.31f*a.y,a.z+.39f*a.y);
        }
        if(p.file is "m76" or "m77")for(int i=0;i<v.Length;i++){
            var a=v[i];
            float noise=PerlinNoise(a.x*.18f,a.z*.18f);
            float seam=PerlinNoise(a.x*.94f+.28f*a.y,a.z*.63f);
            v[i]+=new Vector3(1.6f*(noise-.5f),1.38f*(seam-.51f)+3.9f*(noise-.52f),.7f*seam);
            colors[i]=Color.white*Lerp(.35f,1,(a.y+20)*.41f);
        }
    }

    // Follow both edges of the curved path, with roots on the terrain rather than on the paving.
    static void Verges(Transform coast){
        var road=coast.Find("Cape-m73-diff").GetComponent<MeshFilter>().sharedMesh.vertices;
        var ground=coast.Find("Cape-m72-diff").GetComponent<MeshCollider>();
        Physics.SyncTransforms();
        var rng=new System.Random(2890);
        float R()=>(float)rng.NextDouble();
        var v=new List<Vector3>();var normals=new List<Vector3>();
        var colors=new List<Color32>();var faces=new List<int>();
        void Strip(Vector3 a,Vector3 b,Vector3 width,Vector3 tip,Color c,Color end,Vector3 normal){
            int i=v.Count;
            v.Add(a-width);v.Add(a+width);v.Add(b-tip);v.Add(b+tip);
            colors.Add(c);colors.Add(c);colors.Add(end);colors.Add(end);
            for(int k=0;k<4;k++)normals.Add(normal);
            faces.AddRange(new[]{i,i+1,i+2,i+2,i+1,i+3});
        }
        Vector3 Radial(float a)=>new Vector3(Cos(a),0,Sin(a));
        for(int row=0;row<road.Length-2;row+=2){
            if(row%24==0){
                var joint=new Color(.09f,.082f,.077f);
                var width=(road[row+2]-road[row])*.023f;
                Strip(road[row]+Vector3.up*.002f,road[row+1]+Vector3.up*.002f,width,width,joint,joint,Vector3.up);
            }
            for(int j=0;j<11;j++){
                int edge=j%2;
                var along=Vector3.Lerp(road[row+edge],road[row+2+edge],R());
                var direction=(road[row+edge]-road[row+1-edge]).normalized;
                var p=along+direction*(.115f+Pow(R(),1.7f)*2.35f);
                if(!ground.Raycast(new Ray(p+Vector3.up*2,Vector3.down),out var hit,3))continue;
                var root=hit.point-Vector3.up*.009f;
                float mass=PerlinNoise(root.x*.87f,root.z*.64f);
                float size=(.074f+.32f*mass*mass)*(.62f+.81f*R());
                var leaf=Color.Lerp(new(.072f,.21f,.069f),new(.41f,.387f,.119f),R()*.74f);
                for(int k=0;k<9;k++){
                    Vector3 d=Radial(k*2.4f+R());
                    var w=Vector3.Cross(d,Vector3.up)*(.003f+.009f*R());
                    var basePoint=root+d*.028f;
                    var mid=basePoint+(Vector3.up*.7f+d*.31f)*size;
                    var top=mid+size*(d*(.18f+R()*.7f)+Vector3.up*(R()-.23f)+Vector3.right*.17f);
                    var n=(Vector3.up+d*.7f).normalized;
                    Strip(basePoint,mid,w*.6f,w,leaf*.24f,leaf*.78f,n);
                    Strip(mid,top,w,w*.015f,leaf*.78f,leaf*1.26f,n);
                }
                if(mass<.52f||R()>.47f)continue;
                var head=root+Vector3.up*(.19f+size)+Radial(R()*PI*2)*.08f;
                var stem=Vector3.right*.002f;
                Strip(root,head,stem,stem,leaf*.4f,leaf,Vector3.forward);
                var axis=(Vector3.up+Radial(R()*6.28f)*.71f).normalized;
                var spin=Quaternion.FromToRotation(Vector3.up,axis);
                float radius=.018f+.016f*R();
                Color white=new(.91f,.895f,.77f),gold=new(.95f,.52f,.055f);
                for(int k=0;k<8;k++){
                    var d=spin*Radial(k*PI*.25f);
                    var w=Vector3.Cross(axis,d)*radius*.29f;
                    Strip(head,head+d*radius+axis*.006f,w*.42f,w,white*.6f,white,axis);
                }
                var c=head+axis*.006f;
                var centre=spin*Vector3.right*.006f;
                Strip(c-spin*Vector3.forward*.006f,c+spin*Vector3.forward*.006f,centre,centre,gold,gold,axis);
            }
        }
        var mesh=new Mesh{name="Coast verge",indexFormat=IndexFormat.UInt32};
        mesh.SetVertices(v);mesh.SetNormals(normals);mesh.SetColors(colors);
        mesh.SetTriangles(faces,0);
        mesh.tangents=Enumerable.Repeat(new Vector4(1,0,0,1),v.Count).ToArray();
        AssetDatabase.CreateAsset(mesh,Out+"Coast verge.asset");
        var stems=Child("Coastal meadow",coast);
        stems.AddComponent<MeshFilter>().sharedMesh=mesh;
        stems.AddComponent<MeshRenderer>().sharedMaterial=coast.Find("Cape-m78-ffffff").GetComponent<MeshRenderer>().sharedMaterial;
        Debug.Log($"Anzu: coastal verge {faces.Count/3} triangles");
    }

    static void Gallery(Transform coast){
        // Separate the non-slip deck from the white paint, leaving the original hatch open.
        var balcony=coast.Find("Cape-m95-eff5f9");
        var surface=balcony.GetComponent<MeshFilter>().sharedMesh;
        var xyz=surface.vertices;var tri=surface.triangles;
        var floor=new List<int>();var rest=new List<int>();
        bool OnDeck(int index)=>Abs(xyz[index].y-19.906f)<.003f;
        for(int i=0;i<tri.Length;i+=3){
            int a=tri[i],b=tri[i+1],c=tri[i+2];
            var group=OnDeck(a)&&OnDeck(b)&&OnDeck(c)?floor:rest;
            group.Add(a);group.Add(b);group.Add(c);
        }
        surface.subMeshCount=2;
        surface.SetTriangles(rest,0);surface.SetTriangles(floor,1);
        EditorUtility.SetDirty(surface);
        var concrete=new Material(coast.Find("Cape-m73-diff").GetComponent<MeshRenderer>().sharedMaterial);
        concrete.SetTextureScale("_BaseColorMap",Vector2.one*.47f);
        concrete.SetColor("_BaseColor",new Color(1.27f,1.27f,1.25f));
        AssetDatabase.CreateAsset(concrete,Out+"Gallery deck.mat");
        var railing=balcony.GetComponent<MeshRenderer>();
        railing.sharedMaterials=new[]{railing.sharedMaterial,concrete};

        var vertices=new List<Vector3>();var faces=new List<int>();
        void Collar(Vector3 p,float r,float h,int n){
            int first=vertices.Count;
            vertices.Add(p+Vector3.up*h);
            for(int i=0;i<n;i++){
                float a=i*2*PI/n;
                var edge=new Vector3(Cos(a),0,Sin(a))*r;
                vertices.Add(p+edge);
                vertices.Add(p+edge+Vector3.up*(h*.74f));
                vertices.Add(p+edge*.87f+Vector3.up*h);
                int k=first+1+i*3,next=first+1+(i+1)%n*3;
                faces.AddRange(new[]{k,k+1,next,next,k+1,next+1,k+1,k+2,next+1,next+1,k+2,next+2,
                                     first,next+2,k+2});
            }
        }
        for(int i=0;i<15;i++){
            float a=Lerp(.68581f,2*PI-.68581f,i/14f);
            var p=new Vector3(2.54f*Cos(a),19.905f,160+2.54f*Sin(a));
            Collar(p,.086f,.021f,24);Collar(p,.041f,.088f,24);
            for(int j=0;j<4;j++){
                float b=a+.25f*PI+.5f*PI*j;
                Collar(p+new Vector3(.059f*Cos(b),.019f,.059f*Sin(b)),.0115f,.012f,6);
            }
        }
        var mesh=new Mesh{name="Flanges and anchor bolts",vertices=vertices.ToArray(),triangles=faces.ToArray()};
        mesh.RecalculateNormals();
        AssetDatabase.CreateAsset(mesh,Out+"Rail fittings.asset");
        var fixtures=Child("Rail fittings",coast);
        fixtures.AddComponent<MeshFilter>().sharedMesh=mesh;
        fixtures.AddComponent<MeshRenderer>().sharedMaterial=coast.Find("Cape-m97-323b43").GetComponent<MeshRenderer>().sharedMaterial;
    }

    // Bake planar distance to the actual tide line, including every islet and reef.
    // This drives the shallow tint and breaking surf independently of the camera.
    static void BakeTide(Transform coast){
        const int size=1536;
        var distance=new float[size*size];
        System.Array.Fill(distance,90);
        foreach(var filter in coast.GetComponentsInChildren<MeshFilter>()){
            var mesh=filter.sharedMesh;
            if(!new[]{"m72","m74","m76","m77"}.Contains(mesh.name.Split('-')[1]))continue;
            var v=mesh.vertices;var tri=mesh.triangles;
            for(int i=0;i<v.Length;i++)v[i]=new Vector3((v[i].x+256)*3,(v[i].z+156)*3,v[i].y);
            for(int i=0;i<tri.Length;i+=3){
                Vector3 a=v[tri[i]],b=v[tri[i+1]],c=v[tri[i+2]];
                if(a.z< -19.7f&&b.z< -19.7f&&c.z< -19.7f)continue;
                Vector3 lo=Vector3.Min(Vector3.Min(a,b),c),hi=Vector3.Max(Vector3.Max(a,b),c);
                Vector3 e=b-a,f=c-a;
                float det=e.x*f.y-e.y*f.x;
                if(Abs(det)<.001f)continue;
                for(int y=Max(0,CeilToInt(lo.y));y<=Min(size-1,hi.y);y++)
                for(int x=Max(0,CeilToInt(lo.x));x<=Min(size-1,hi.x);x++){
                    float u=((x-a.x)*f.y-(y-a.y)*f.x)/det;
                    float w=(e.x*(y-a.y)-e.y*(x-a.x))/det;
                    if(u>=0&&w>=0&&u+w<=1&&a.z+u*e.z+w*f.z>=-19.7f)distance[x+size*y]=0;
                }
            }
        }
        void Scan(int i,int step){
            int q=i-step*size;
            distance[i]=Min(distance[i],Min(1+Min(distance[i-step],distance[q]),
                1.4142f+Min(distance[q-1],distance[q+1])));
        }
        for(int i=size+1;i<distance.Length-size-1;i++)Scan(i,1);
        for(int i=distance.Length-size-2;i>size;i--)Scan(i,-1);
        var pixels=new byte[distance.Length];
        for(int i=0;i<pixels.Length;i++)pixels[i]=(byte)Min(255,distance[i]*3);
        var shore=new Texture2D(size,size,TextureFormat.R8,true,true){name="Shore",wrapMode=TextureWrapMode.Clamp};
        shore.SetPixelData(pixels,0);shore.Apply(true,true);
        AssetDatabase.CreateAsset(shore,Out+"Tide.asset");
        var water=new Material(Resources.Load<Shader>("CapeWater"));
        water.SetTexture("_Shore",shore);
        AssetDatabase.CreateAsset(water,Out+"Pacific.mat");
        coast.GetComponentsInChildren<MeshRenderer>().First(r=>r.name.EndsWith("-sea")).sharedMaterial=water;
    }
}
