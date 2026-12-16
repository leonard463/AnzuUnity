Shader "Yamate/Tide Gate"
{
    Properties {
        _Passage("Crossing",Float)=0
        _Screen("Camera veil",Float)=0
        _Clock("Time",Float)=0
        _Test("Depth",Float)=4
    }
    SubShader
    {
        Tags { "RenderPipeline"="HDRenderPipeline" "Queue"="Transparent+15" "RenderType"="Transparent" }
        Pass
        {
            Tags { "LightMode"="ForwardOnly" }
            Cull Off ZWrite Off ZTest [_Test] Blend One OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"
            #include "Packages/com.unity.render-pipelines.high-definition/Runtime/ShaderLibrary/ShaderVariables.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float _Passage,_Screen,_Clock;
            CBUFFER_END
            struct Varyings {float4 position:SV_POSITION;float2 uv:TEXCOORD0;};
            Varyings Vert(float3 p:POSITION,float2 uv:TEXCOORD0){
                Varyings o;
                o.position=TransformObjectToHClip(p);
                if(_Screen>.5)o.position.xy=p.xy*2*o.position.w;
                o.uv=uv*2-1;
                return o;
            }
            float4 Frag(Varyings i):SV_Target{
                float t=_Clock;
                float2 p=i.uv;
                if(_Screen>.5)p.x*=_ScreenSize.x/_ScreenSize.y;
                float r=length(p);
                float a=atan2(p.y,p.x);
                float tide=.5+.5*sin(9*r-2*t+2*sin(3*a+1.7*t+3*r));
                float edge=1-r;
                float shimmer=sin(15*a-3*t+13*r)*sin(11*a+2*t-25*r);
                float3 ocean=lerp(float3(.013,.104,.31),float3(.064,.75,.85),tide*.68+.21);
                float3 glint=float3(1,.82,.4);
                if(_Screen<.5){
                    float halo=exp(-abs(edge-.09)*32);
                    float lace=.54+.12*cos(4*a-1.3*t)+.035*sin(8*a-2.6*t);
                    float petal=exp(-abs(r-lace)*95);
                    float curl=pow(saturate(tide),9)*smoothstep(.1,.9,r);
                    float flare=halo*(1.1+shimmer)+.28*petal+curl*.22;
                    float alpha=saturate(.41+.28*tide+.18*halo+_Passage);
                    return float4(ocean*alpha+flare*glint+_Passage*float3(.7,1,1),alpha);
                }
                float open=smoothstep(0,.44,_Passage)*(1-smoothstep(.56,1,_Passage));
                // A four-lobed iris closes, covers the swap and unfolds over the destination.
                float s=r/length(float2(_ScreenSize.x/_ScreenSize.y,1));
                float iris=s*(.87+.217*cos(4*a-.7*t)+.054*cos(8*a-1.4*t));
                float wave=iris-1.39+1.73*open;
                float alpha=smoothstep(-.113,.17,wave);
                float rim=exp(-abs(wave)*72)+.56*exp(-abs(wave-.06)*139);
                float rays=pow(saturate(.5+.5*shimmer),6);
                float3 c=lerp(ocean,float3(.63,1.02,.95),.28*open+.34*(1-s));
                float2 q=abs(p);
                float2 leaf=float2(min(q.x,q.y),max(q.x,q.y));
                float h=saturate((leaf.y-.009)*7.5);
                float flower=leaf.y<.143 ? max(.009-leaf.y,leaf.x-h*(.14-.06*h)) :
                    length(float2(leaf.x-.039,leaf.y-.143))-.044;
                float logo=1-smoothstep(-.006,.006,flower);
                float heart=exp(-abs(flower)*138);
                float3 mark=logo*float3(.038,.25,.088)+heart*glint*1.1;
                c=lerp(c,mark,saturate(logo+heart)*smoothstep(.79,1,open));
                return float4(c*alpha+glint*(rim*(1.15+rays)+rays*.19*alpha),alpha);
            }
            ENDHLSL
        }
    }
}
