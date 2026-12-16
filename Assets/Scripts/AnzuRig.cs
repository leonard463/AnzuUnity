using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public partial class AnzuRig : MonoBehaviour
{
    public Transform[] joints;
    public Transform groove, pivot, head, beret;
    public SkinnedMeshRenderer face;
    public SkinnedMeshRenderer[] pieces;
    public int[] tags, outfits;
    public bool uniform, barefoot;
    [Serializable] public class Clip { public string name, file; public float seconds; public int frames; [NonSerialized] public float[] values; }
    [Serializable] public class Library { public Clip[] clips; }
    readonly Dictionary<string, Clip> clips = new();
    string state;
    float age;
    public void Dress()
    {
        for(int i=0;i<pieces.Length;i++)
            pieces[i].enabled=(outfits[i]<0 || outfits[i]==(uniform?1:0)) && !(barefoot && (tags[i]==14||tags[i]==26));
    }
    // Keep the lip positions and all expressions. A broad lighting normal
    // carries the cheek highlight over the densely folded rim of the mouth.
    void SoftenMouth()
    {
        var skin=Instantiate(face.sharedMesh);
        var p=skin.vertices;
        var normals=skin.normals;
        for(int i=0;i<p.Length;i++){
            Vector3 v=p[i];
            if(v.z>-.071f)continue;
            float x=v.x/.048f,y=(v.y-1.342f)/.032f;
            float weight=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.23f,1,x*x+y*y));
            var cheek=new Vector3(v.x*7.2f,(v.y-1.362f)*4,-1).normalized;
            normals[i]=Vector3.Lerp(normals[i],cheek,.986f*weight).normalized;
        }
        skin.normals=normals;
        face.sharedMesh=skin;
        face.material.SetFloat("_Smoothness",.12f);
        face.material.SetColor("_EmissiveColor",new Color(2300,1480,1160));
    }
    void Awake()
    {
        SoftenMouth();
        SetupMotion();
        string path=Path.Combine(Application.streamingAssetsPath,"Motion");
        foreach(var clip in JsonUtility.FromJson<Library>(File.ReadAllText(Path.Combine(path,"clips.json"))).clips){
            byte[] b=File.ReadAllBytes(Path.Combine(path,clip.file+".bin"));
            clip.values=new float[b.Length/4];Buffer.BlockCopy(b,0,clip.values,0,b.Length);
            clips.Add(clip.name,clip);
        }
        Dress();
    }
    static Quaternion Read(float[] a,int i) => new(a[i],a[i+1],a[i+2],a[i+3]);
    public void SampleFrozenFace(int mood)
    {
        var automatic=state.StartsWith("mood")?"idle":state;
        var c=clips[mood==0?automatic:"mood"+mood];
        int n=face.sharedMesh.blendShapeCount;
        int offset=8+joints.Length*4;
        int start=(int)((age/c.seconds%1)*c.frames)*(offset+n)+offset;
        for(int i=0;i<n;i++)face.SetBlendShapeWeight(i,100*c.values[start+i]);
    }
    public void Sample(string action, int mood, float dt, float roll, float wet, bool snap=false)
    {
        RestorePose(snap);
        if (state!=action){state=action;age=0;}
        age+=dt;
        Clip c=clips[action];
        float f=(age/c.seconds%1)*c.frames;
        int stride=8+joints.Length*4+face.sharedMesh.blendShapeCount;
        int a=(int)f*stride, b=((int)f+1)%c.frames*stride;
        float u=f-(int)f, blend=snap?1:1-Mathf.Exp(-20*dt);
        float L(int i)=>Mathf.Lerp(c.values[a+i],c.values[b+i],u);
        Quaternion Q(int i)=>Quaternion.Slerp(Read(c.values,a+i),Read(c.values,b+i),u);
        pivot.localPosition=Vector3.Lerp(pivot.localPosition,Vector3.up*(.82f+L(0)-(barefoot?.035f:0)),blend);
        pivot.localRotation=Quaternion.AngleAxis(roll,Vector3.right)*Q(1);
        groove.localPosition=Vector3.Lerp(groove.localPosition,new Vector3(L(5),L(6),L(7)),blend);
        for(int i=0;i<joints.Length;i++){
            var j=joints[i]; j.localRotation=Quaternion.Slerp(j.localRotation,Q(8+4*i),blend);
        }
        if(mood!=0){
            c=clips["mood"+mood];f=(age/c.seconds%1)*c.frames;
            a=(int)f*stride;b=((int)f+1)%c.frames*stride;u=f-(int)f;
        }
        for(int i=0;i<face.sharedMesh.blendShapeCount;i++)
            face.SetBlendShapeWeight(i,Mathf.Lerp(face.GetBlendShapeWeight(i),L(8+joints.Length*4+i)*100,snap||dt==0?1:blend));
        for(int i=0;i<tags.Length;i++)
            if(tags[i] is 12 or 14 or 25 or 26)pieces[i].material.SetFloat("_Smoothness",.26f+.53f*wet);
    }
}
