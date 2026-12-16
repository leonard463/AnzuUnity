Shader "Yamate/DressSweep"
{
    Properties { _Wave("Height and strength", Vector) = (0,0,0,0) }
    SubShader
    {
        Tags { "RenderPipeline"="HDRenderPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            Tags { "LightMode"="ForwardOnly" }
            // Only brighten fragments already on the visible skin of the outfit.
            Cull Off ZTest Equal ZWrite Off Blend One One
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"
            #include "Packages/com.unity.render-pipelines.high-definition/Runtime/ShaderLibrary/ShaderVariables.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float4 _Wave;
            CBUFFER_END
            struct Varyings { float4 position:SV_POSITION; float2 light:TEXCOORD0; };
            Varyings Vert(float3 position:POSITION,float3 normal:NORMAL){
                Varyings o;
                float3 p=TransformObjectToWorld(position);
                o.position=TransformWorldToHClip(p);
                float rim=1-saturate(abs(dot(TransformObjectToWorldNormal(normal),GetWorldSpaceNormalizeViewDir(p))));
                o.light=float2(GetAbsolutePositionWS(p).y-_Wave.x,rim*rim);
                return o;
            }
            float4 Frag(Varyings i):SV_Target{
                float3 mint=float3(.175,.79,.56)*(.21+.91*i.light.y);
                float3 gold=float3(1.36,1.06,.36)*exp(-9*abs(i.light.x));
                return float4((mint+gold)*_Wave.y,0);
            }
            ENDHLSL
        }
    }
}
