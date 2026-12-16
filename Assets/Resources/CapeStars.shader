Shader "Yamate/Cape stars"
{
    Properties { _Sky("Galactic coordinates",2D)="black" {} }
    SubShader
    {
        Tags { "RenderPipeline"="HDRenderPipeline" "Queue"="Transparent-95" "RenderType"="Transparent" }
        Pass
        {
            Tags { "LightMode"="ForwardOnly" }
            Cull Front ZWrite Off
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"
            #include "Packages/com.unity.render-pipelines.high-definition/Runtime/ShaderLibrary/ShaderVariables.hlsl"
            TEXTURE2D(_Sky);
            SAMPLER(sampler_Sky);
            struct Varyings { float4 position:SV_POSITION; float3 dir:TEXCOORD0; };
            Varyings Vert(float3 p:POSITION){
                Varyings o;
                o.position=TransformObjectToHClip(p);
                o.dir=p;
                return o;
            }
            float4 Frag(Varyings i):SV_Target{
                // June composition. Place the core above the sea to the right of the lighthouse.
                float3 d=normalize(i.dir);
                const float3 core=float3(.314,.359,.878);
                const float3 along=float3(-.888,.45,.134);
                float3 north=normalize(cross(along,core));
                float2 uv=float2(.5-atan2(dot(d,along),dot(d,core))/(2*PI),
                                 .5+asin(clamp(dot(d,north),-1,1))/PI);
                // Keep the mip gradient continuous across the longitude seam.
                float2 dx=ddx(uv),dy=ddy(uv);
                dx.x-=round(dx.x);dy.x-=round(dy.x);
                float3 sky=SAMPLE_TEXTURE2D_GRAD(_Sky,sampler_Sky,uv,dx*.79,dy*.79).rgb;
                float3 dust=SAMPLE_TEXTURE2D_LOD(_Sky,sampler_Sky,uv,2.35).rgb;
                float3 stars=max(0,sky-dust);
                float h=saturate(d.y);
                float extinction=smoothstep(-.015,.21,h);
                float3 glow=lerp(float3(.012,.025,.061),float3(.055,.081,.132),exp(-3.8*h));
                glow+=float3(.067,.042,.028)*exp(-13*h);
                float3 cloud=dust*float3(2.17,1.89,2.46);
                float3 c=glow+extinction*(cloud+stars*float3(1.45,1.63,1.94));
                return float4(c*(4250*GetCurrentExposureMultiplier()),1);
            }
            ENDHLSL
        }
    }
}
