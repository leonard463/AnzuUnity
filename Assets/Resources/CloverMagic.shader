Shader "Yamate/CloverMagic"
{
    SubShader
    {
        Tags { "RenderPipeline"="HDRenderPipeline" "Queue"="Transparent+5" "RenderType"="Transparent" }
        Pass
        {
            Tags { "LightMode"="ForwardOnly" }
            Cull Off ZWrite Off Blend One OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"
            #include "Packages/com.unity.render-pipelines.high-definition/Runtime/ShaderLibrary/ShaderVariables.hlsl"
            struct Varyings { float4 position:SV_POSITION; float4 uv:TEXCOORD0; };
            Varyings Vert(float3 position:POSITION,float4 uv:TEXCOORD0){
                Varyings o;
                o.position=TransformObjectToHClip(position);
                o.uv=uv;
                return o;
            }
            // One heart-shaped leaf repeated at each quarter turn.
            float4 Clover(float2 p){
                float x=min(p.x,p.y),y=max(p.x,p.y);
                float t=saturate((y-.035)*1.87);
                float edge=y<.57 ? max(.035-y,x-t*(.58-.25*t)) : length(float2(x-.155,y-.57))-.175;
                float aa=max(.009,fwidth(edge)*.6);
                float leaf=1-smoothstep(-aa,aa,edge);
                float rim=1-smoothstep(.006,.044+aa,abs(edge+.016));
                float3 mint=lerp(float3(.014,.32,.145),float3(.45,1.48,.37),smoothstep(.05,.78,y));
                float vein=exp(-x*42)*smoothstep(.03,.26,y)*(1-smoothstep(.32,.57,y));
                float3 c=mint+float3(1,.93,.48)*(.5*vein+1.32*rim);
                float glow=exp(-max(0,edge)*10)*.31;
                return float4(c*leaf+float3(.28,1,.57)*glow,leaf*.96);
            }
            float4 Frag(Varyings i):SV_Target{
                float2 p=abs(i.uv.xy);
                float kind=i.uv.z;
                float4 c;
                if(kind<.5)c=Clover(p);
                else if(kind<1.5){
                    float r=length(p);
                    float core=1-smoothstep(.46,1.03,r+38*p.x*p.y);
                    c=float4(float3(3.9,3.4,2.15)*core+float3(1.8,1.17,.34)*exp(-5*r),0);
                }else{
                    float3 tint=kind<2.5?float3(.14,1,.7):kind<3.5?float3(1,.61,.16):float3(.77,1,.35);
                    float y=p.y;
                    float halo=exp(-y*4.8);
                    float thread=1-smoothstep(.014,.052,abs(y-.39));
                    float centre=1-smoothstep(.016,.155,y);
                    c=float4(tint*(halo*1.18+thread*.86)+centre*float3(1.38,1.28,.97),0);
                }
                return c*i.uv.w;
            }
            ENDHLSL
        }
    }
}
