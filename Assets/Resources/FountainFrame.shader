Shader "Yamate/Fountain Frame"
{
    Properties {
        _Picture("Picture",2D)="white" {}
        _Opacity("Opacity",Float)=1
    }
    SubShader
    {
        Tags { "RenderPipeline"="HDRenderPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            Tags { "LightMode"="ForwardOnly" }
            Cull Off ZWrite Off ZTest LEqual Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"
            #include "Packages/com.unity.render-pipelines.high-definition/Runtime/ShaderLibrary/ShaderVariables.hlsl"
            TEXTURE2D(_Picture);
            SAMPLER(sampler_Picture);
            CBUFFER_START(UnityPerMaterial)
                float _Opacity;
            CBUFFER_END
            struct Output { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; };
            Output Vert(float3 pos:POSITION,float2 uv:TEXCOORD0){
                Output o;o.pos=TransformObjectToHClip(pos);o.uv=uv;return o;
            }
            float4 Frag(Output i):SV_Target{
                float2 margin=min(i.uv,1-i.uv);
                float edge=min(margin.x*1.778,margin.y);
                float3 picture=SAMPLE_TEXTURE2D(_Picture,sampler_Picture,i.uv).rgb;
                float3 rim=lerp(float3(.81,.52,.13),float3(1,.934,.833),smoothstep(.002,.006,edge));
                return float4(lerp(rim,picture,smoothstep(.008,.012,edge))*.74,_Opacity*smoothstep(0,.002,edge));
            }
            ENDHLSL
        }
    }
}
