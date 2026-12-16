Shader "Yamate/Harbour"
{
    Properties
    {
        _Photo("Panorama", 2D)="white" {}
        _Dark("Night", Float)=0
    }
    SubShader
    {
        Tags { "RenderPipeline"="HDRenderPipeline" "Queue"="Transparent-70" "RenderType"="Transparent" }
        Pass
        {
            Tags { "LightMode"="ForwardOnly" }
            Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"
            #include "Packages/com.unity.render-pipelines.high-definition/Runtime/ShaderLibrary/ShaderVariables.hlsl"
            TEXTURE2D(_Photo);
            SAMPLER(sampler_Photo);
            CBUFFER_START(UnityPerMaterial)
                float _Dark;
            CBUFFER_END
            struct Varyings { float4 position : SV_POSITION; float2 polar : TEXCOORD0; };
            Varyings Vert(float3 position : POSITION, float2 polar : TEXCOORD0)
            {
                Varyings o;
                o.position=TransformObjectToHClip(position);
                o.polar=polar;
                return o;
            }
            float4 Frag(Varyings i) : SV_Target
            {
                float u=.54+.277*(i.polar.x-1.31);
                float e=i.polar.y;
                float offset=u-.46;
                float v=.803-.49*offset*offset-.079*offset+(e+.006)*1.08;
                float2 uv=lerp(float2(u,v),float2(.5075+.976*(u-.541),.60+2.09*e),_Dark);
                float3 c=SAMPLE_TEXTURE2D(_Photo,sampler_Photo,uv).rgb;
                float2 edge=smoothstep(float2(.004,.01),float2(.074,.147),min(uv,1-uv));
                float fade=edge.x*edge.y*(1-smoothstep(.065,.171,e))*smoothstep(-.44,-.305,e);
                // Lift the bridge out of the haze while keeping the skyline continuous.
                float3 day=pow(max(c,.001),1.19)*float3(.91,1.02,1.14)+float3(.009,.017,.028);
                float3 night=c*1.16+float3(.006,.009,.021);
                float3 radiance=lerp(day*13900,night*5850,_Dark);
                return float4(radiance*GetCurrentExposureMultiplier(),fade);
            }
            ENDHLSL
        }
    }
}
