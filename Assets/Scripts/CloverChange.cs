using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

public partial class Yamate
{
    const float ChangeLength=1.45f;
    float changeAt;
    bool changing,schoolNext;
    CloverChange magic;
    void Outfit(){
        if(scope||changing&&clock-changeAt<1.18f)return;
        magic??=new CloverChange(actor);
        schoolNext=!actor.uniform;changeAt=clock;changing=true;
        magic.Show(true);
        Voice(schoolNext?"uniform":"alice");
    }
    void ChangeFrame(){
        if(!changing)return;
        float u=Clamp01((clock-changeAt)/ChangeLength);
        if(u>=.37f)WearNext();
        if(u>=1){EndChange();return;}
        magic.Draw(u,lens);
    }
    void WearNext(){
        if(actor.uniform==schoolNext)return;
        actor.uniform=schoolNext;actor.Dress();
        Note(schoolNext?"换上了校服。":"换上了爱丽丝服。",schoolNext?"uniform":"alice");
    }
    void EndChange(){
        if(!changing)return;
        WearNext();magic.Show(false);changing=false;
    }

    // One animated mesh for the orbiting leaves, sparks and three winding trails.
    sealed class CloverChange
    {
        const int Leaves=17,Bits=54,Steps=56,PointCount=Bits*4+3*(Steps+1)*2;
        readonly AnzuRig rig;
        readonly Transform origin;
        readonly Mesh mesh;
        readonly Material sweep;
        readonly Vector3[] vertices=new Vector3[PointCount];
        readonly Vector4[] uv=new Vector4[PointCount];
        public CloverChange(AnzuRig actor){
            rig=actor;
            var go=new GameObject("Clover change");
            origin=go.transform;origin.SetParent(actor.transform,false);go.SetActive(false);
            var renderer=go.AddComponent<MeshRenderer>();
            renderer.shadowCastingMode=ShadowCastingMode.Off;
            renderer.receiveShadows=false;renderer.motionVectorGenerationMode=MotionVectorGenerationMode.ForceNoMotion;
            renderer.sharedMaterial=new Material(Resources.Load<Shader>("CloverMagic"));
            sweep=new Material(Resources.Load<Shader>("DressSweep"));
            mesh=go.AddComponent<MeshFilter>().mesh;mesh.MarkDynamic();
            int[] indices=new int[(Bits+3*Steps)*6];
            for(int i=0;i<Bits+3*Steps;i++){
                int start=i<Bits?4*i:Bits*4+2*(i-Bits+(i-Bits)/Steps);
                int j=i*6;
                indices[j]=start;indices[j+1]=start+1;indices[j+2]=start+2;
                indices[j+3]=start+2;indices[j+4]=start+1;indices[j+5]=start+3;
            }
            mesh.vertices=vertices;mesh.triangles=indices;
            mesh.bounds=new Bounds(Vector3.zero,Vector3.one*6);
        }
        public void Show(bool visible){
            if(origin.gameObject.activeSelf==visible)return;
            origin.gameObject.SetActive(visible);
            for(int i=0;i<rig.pieces.Length;i++){
                if(rig.outfits[i]<0)continue;
                var r=rig.pieces[i];var cloth=r.sharedMaterial;
                r.sharedMaterials=visible?new[]{cloth,sweep}:new[]{cloth};
            }
        }
        static float Ease(float t)=>SmoothStep(0,1,t);
        public void Draw(float u,Transform camera){
            float flash=Ease(u/.37f)*Ease((.66f-u)/.29f);
            float radius=.39f+.23f*Sin(PI*u);
            float stand=rig.transform.position.y;
            float centre=Clamp(rig.head.position.y-stand-.49f,.23f,.8f);
            origin.SetPositionAndRotation(rig.transform.position+Vector3.up*centre,Quaternion.identity);
            sweep.SetVector("_Wave",new Vector4(stand+3.45f*u-.34f+centre-.8f,flash*.88f,0,0));
            var right=camera.right;var up=camera.up;
            for(int i=0;i<Bits;i++){
                float angle=i*2.4f+u*(i%2==1?5.5f:-4.7f),q=Repeat(i*.618f,1);
                float t=Clamp01((u-q*.18f)/.82f),r=radius*(.78f+.26f*Sin(i*73.1f))+.41f*Ease((t-.48f)/.5f);
                var p=new Vector3(r*Cos(angle),-1.01f+1.84f*t+.77f*(q-.3f)+.13f*Cos(i+t*8),r*Sin(angle));
                bool leaf=i<Leaves;
                float size=(leaf?.055f+.051f*q:.024f+.071f*q)*(.60f+.59f*flash+.24f*Sin(28*u+i));
                float opacity=Ease(t/.18f)*Ease((1-t)/.33f)*(leaf?1:.78f);
                float a=angle*.69f;
                Vector3 dx=size*(right*Cos(a)+up*Sin(a)),dy=size*(up*Cos(a)-right*Sin(a));
                for(int j=0;j<4;j++){
                    int x=(j&1)*2-1,y=(j&2)-1,k=i*4+j;
                    vertices[k]=p+x*dx+y*dy;uv[k]=new Vector4(x,y,leaf?0:1,opacity);
                }
            }
            float fade=Ease(u/.27f)*Ease((.88f-u)/.35f);
            for(int i=0;i<3;i++)for(int j=0;j<=Steps;j++){
                float t=(float)j/Steps,angle=i*2*PI/3+t*4.1f+u*11;
                float r=radius*(1+.095f*Sin(t*5)),tip=Sin(PI*t);
                var p=new Vector3(r*Cos(angle),-1.58f+3*Ease(u)+.93f*t+.18f*Sin(angle),r*Sin(angle));
                var width=Vector3.up*(.085f*tip);
                int k=Bits*4+(i*(Steps+1)+j)*2;
                vertices[k]=p-width;vertices[k+1]=p+width;
                uv[k]=new Vector4(t,-1,2+i,fade*tip);
                uv[k+1]=new Vector4(t,1,2+i,fade*tip);
            }
            mesh.vertices=vertices;mesh.SetUVs(0,uv);
        }
    }
}
