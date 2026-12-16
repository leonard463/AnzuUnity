using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
using UnityEditor;
using static UnityEngine.Mathf;

public static partial class YamateImport
{
    // The source mesh stops at the waist, shoulder line and wrists. Join the
    // openings with a close-fitting, opaque foundation following the same rig.
    static SkinnedMeshRenderer MakeLining(Transform body,Transform[] bones,Matrix4x4[] bind)
    {
        var vertices=new List<Vector3>();var weights=new List<BoneWeight>();var faces=new List<int>();
        const int count=24;
        void Ring(Vector3 center,Vector3 u,float depth,int bone,int next,float mix,bool start=false){
            int first=vertices.Count;
            for(int i=0;i<count;i++){
                float a=i*(2*PI/count);
                vertices.Add(center+u*Cos(a)+Vector3.forward*(depth*Sin(a)));
                weights.Add(new BoneWeight{boneIndex0=bone,boneIndex1=next,weight0=1-mix,weight1=mix});
                if(start)continue;
                int j=first+i,k=first+(i+1)%count;
                faces.AddRange(new[]{j-count,j,k,j-count,k,k-count});
            }
        }
        void Body(float y,float z,float rx,float rz,int bone,int next,float t,bool start=false)
            =>Ring(new Vector3(0,y,z),Vector3.right*rx,rz,bone,next,t,start);
        Body(.795f,-.002f,.119f,.077f,4,125,0,true);
        Body(.852f,.001f,.125f,.079f,4,125,.04f);
        Body(.94f,-.009f,.103f,.069f,4,125,.58f);
        Body(1.036f,-.015f,.082f,.056f,125,126,.33f);
        Body(1.11f,-.015f,.09f,.068f,125,126,.83f);
        Body(1.193f,-.012f,.1f,.071f,126,127,0);
        Body(1.24f,.001f,.104f,.054f,126,127,0);
        Body(1.266f,.004f,.08f,.039f,126,127,.12f);
        Body(1.285f,.006f,.029f,.026f,126,127,.53f);
        foreach(int side in new[]{-1,1}){
            int arm=side<0?233:212;
            Vector3 a=bones[arm].position,b=bones[arm+2].position,c=bones[arm+4].position;
            var cross=new Vector3(.62f*side,.784f,0);
            Ring(a,cross*.032f,.032f,126,arm,.68f,true);
            Ring(Vector3.Lerp(a,b,.22f),cross*.035f,.033f,arm,arm+1,.1f);
            Ring(Vector3.Lerp(a,b,.82f),cross*.025f,.024f,arm,arm+1,.64f);
            Ring(b,cross*.023f,.023f,arm+1,arm+2,.5f);
            Ring(Vector3.Lerp(b,c,.27f),cross*.025f,.024f,arm+2,arm+3,.28f);
            Ring(Vector3.Lerp(b,c,.96f),cross*.017f,.017f,arm+3,arm+4,.36f);
        }
        var mesh=new Mesh{name="Alice foundation",vertices=vertices.ToArray(),triangles=faces.ToArray(),boneWeights=weights.ToArray(),bindposes=bind};
        mesh.RecalculateNormals();mesh.RecalculateBounds();
        AssetDatabase.CreateAsset(mesh,Out+"AliceFoundation.asset");
        var material=new Material(Shader.Find("HDRP/Lit"));
        material.SetColor("_BaseColor",Tint("bed3ed"));
        material.SetFloat("_DoubleSidedEnable",1);material.SetFloat("_Smoothness",.16f);
        HDMaterial.ValidateMaterial(material);AssetDatabase.CreateAsset(material,Out+"AliceFoundation.mat");
        var r=Child("Alice foundation",body).AddComponent<SkinnedMeshRenderer>();
        r.sharedMesh=mesh;r.sharedMaterial=material;r.bones=bones;r.rootBone=bones[0];r.updateWhenOffscreen=true;
        return r;
    }

    static void DeckGarden(Transform parent){
        // Interleaved curved sprays on the slope outside the deck, away from the walkway.
        var rng=new System.Random(2968);
        float R()=> (float)rng.NextDouble();
        var mat=new Material(Shader.Find("HDRP/Lit"));
        mat.SetTexture("_BaseColorMap",Texture("jacaranda_tree_leaves"));
        mat.SetColor("_BaseColor",new Color(.79f,.97f,.63f));
        mat.SetFloat("_DoubleSidedEnable",1);mat.SetFloat("_DoubleSidedNormalMode",2);
        mat.SetFloat("_Smoothness",.21f);mat.SetFloat("_AlphaCutoffEnable",1);mat.SetFloat("_AlphaCutoff",.38f);
        HDMaterial.ValidateMaterial(mat);AssetDatabase.CreateAsset(mat,Out+"Bay shrubs.mat");
        for(int group=0;group<9;group++){
            var v=new List<Vector3>();var uv=new List<Vector2>();var normals=new List<Vector3>();var f=new List<int>();
            float b=(-6.79f+group*4.15f)/31;
            var anchor=new Vector3(-33.08f+35.36f*Cos(b),-.31f,35.36f*Sin(b));
            for(int n=0;n<90;n++){
                float a=b+(R()-.5f)*.145f,rad=34.85f+R()*1.36f;
                var origin=new Vector3(-33.08f+rad*Cos(a),-.12f-(rad-34.85f)*.21f,rad*Sin(a))-anchor;
                float h=1.05f+.145f*Sin(a*48)+.48f*R();
                for(int i=0;i<6;i++){
                    float angle=i*2.4f+R();
                    var d=new Vector3(Cos(angle),0,Sin(angle));
                    Vector3 right=Vector3.Cross(Vector3.up,d)*(.3f+.27f*R());
                    float height=h*(.74f+.38f*R());
                    for(int row=0;row<4;row++){
                        float t=row/3f;
                        Vector3 p=origin+Vector3.up*(height*t*(1.68f-.68f*t))+d*(.61f*t*t);
                        for(int side=-1;side<=1;side+=2){
                            v.Add(p+right*side*.65f);
                            uv.Add(new Vector2(side*.5f+.5f,t));
                            normals.Add((Vector3.up*(.65f+t)+d*.74f+right*side*.31f).normalized);
                        }
                        int j=v.Count-2;
                        if(row>0)f.AddRange(new[]{j-2,j,j+1,j-2,j+1,j-1});
                    }
                }
            }
            var mesh=new Mesh{name="Deck shrubs",vertices=v.ToArray(),normals=normals.ToArray(),uv=uv.ToArray(),triangles=f.ToArray()};
            mesh.RecalculateTangents();
            AssetDatabase.CreateAsset(mesh,Out+"Bay shrubs "+group+".asset");
            var plant=Child("Bay shrubs "+group,parent);plant.transform.position=anchor;
            plant.AddComponent<MeshFilter>().sharedMesh=mesh;
            plant.AddComponent<MeshRenderer>().sharedMaterial=mat;
        }
    }
}
