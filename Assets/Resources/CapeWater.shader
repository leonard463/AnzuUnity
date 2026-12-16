Shader "Yamate/Pacific"
{
    Properties {
        _Dark("Night", Float)=0
        _Shore("Distance to coast",2D)="white" {}
    }
    SubShader
    {
        Tags { "RenderPipeline"="HDRenderPipeline" "Queue"="Transparent-82" "RenderType"="Transparent" }
        Pass
        {
            Tags { "LightMode"="ForwardOnly" }
            Cull Off ZWrite On Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"
            #include "Packages/com.unity.render-pipelines.high-definition/Runtime/ShaderLibrary/ShaderVariables.hlsl"
            TEXTURE2D(_Shore);
            SAMPLER(sampler_Shore);
            CBUFFER_START(UnityPerMaterial)
                float _Dark;
            CBUFFER_END
            struct Varyings {float4 position:SV_POSITION;float3 sea:TEXCOORD0;};
            Varyings Vert(float3 p:POSITION){
                Varyings o;
                p.y+=.28*sin(.47*p.x+.29*p.z+1.8*_Time.y)+.13*sin(.38*p.x-.65*p.z+1.7*_Time.y);
                o.position=TransformObjectToHClip(p);
                o.sea=p;
                return o;
            }
            float Hash(float2 p){
                float3 x=frac(p.xyx*.1031);
                x+=dot(x,x.yzx+33.33);
                return frac((x.x+x.y)*x.z);
            }
            float Noise(float2 p){
                float2 f=frac(p),u=f*f*(3-2*f);
                p=floor(p);
                return lerp(lerp(Hash(p),Hash(p+float2(1,0)),u.x),
                            lerp(Hash(p+float2(0,1)),Hash(p+1),u.x),u.y);
            }
            float4 Frag(Varyings i):SV_Target{
                float2 x=i.sea.xz;
                float2 atlas=(x+float2(256,156))/512;
                float margin=max(abs(atlas.x-.5),abs(atlas.y-.5));
                float shore=SAMPLE_TEXTURE2D(_Shore,sampler_Shore,atlas).r*28.33;
                shore+=smoothstep(.438,.494,margin)*30;
                float slow=Noise(.107*x+_Time.y*.081);
                float chop=Noise(x*.54-_Time.y*.22);
                float grain=Noise(x*2.3-_Time.y*.33);
                x+=slow*4.3+chop*.67;
                float2 slope=0;
                float crest=0;
                float2 dir=normalize(float2(1,.46));
                float k=.475,amplitude=.075;
                float footprint=max(length(ddx(x)),length(ddy(x)));
                for(int j=0;j<9;j++){
                    float fade=1-smoothstep(.45,3.1,k*footprint);
                    float a=k*dot(x,dir)-sqrt(9.81*k)*_Time.y+chop*3;
                    float s=sin(a),c=cos(a);
                    slope+=dir*(c+.3*c*s)*amplitude*fade;
                    crest+=s*fade*amplitude;
                    x-=dir*c*amplitude/k;
                    dir=mul(float2x2(.565,-.825,.825,.565),dir);
                    k*=1.86;amplitude*=.88;
                }
                float3 N=normalize(float3(-slope.x,1,-slope.y));
                float3 V=normalize(_WorldSpaceCameraPos-i.sea);
                float3 R=reflect(-V,N);
                float f=.055+.9*pow(1-saturate(dot(N,V)),4);
                float shoal=exp(-shore*.138);
                float3 water=lerp(float3(.005,.047,.094),float3(.009,.154,.20),saturate(.33+crest*1.83+slow*.24));
                water=lerp(water,float3(.031,.41,.365),shoal*(.57+.52*chop));
                float surface=shore+.63*sin(_Time.y*1.28+slow*9)+chop*1.68+grain*.82;
                float foam=smoothstep(.42,1.37,grain+.6*chop)*exp(-max(0,surface-1)*.84);
                foam+=.51*exp(-3.1*abs(surface-2.41))*smoothstep(.33,.82,grain);
                float3 cloud=lerp(float3(.37,.54,.67),float3(.13,.32,.56),saturate(R.y*2.6));
                float gleam=pow(saturate(dot(R,normalize(float3(7,8,-4)))),340);
                float fade=1-exp(-.0028*length(_WorldSpaceCameraPos-i.sea));
                float3 c=lerp(lerp(water,cloud,f)+gleam*3.7,float3(.58,.73,.81),fade);
                float3 night=lerp(float3(.001,.012,.025)+water*.069,float3(.053,.071,.116),f)+gleam*.74;
                c=lerp(c,float3(.79,.932,.938),saturate(foam*1.07));
                night+=float3(.046,.073,.11)*foam;
                float horizon=1-smoothstep(260,652,length(_WorldSpaceCameraPos.xz-i.sea.xz));
                return float4(lerp(c*11600,night*3850,_Dark)*GetCurrentExposureMultiplier(),horizon);
            }
            ENDHLSL
        }
    }
}
