Shader "Yamate/Pacific"
{
    Properties {
        _Native("HDRP ocean",Float)=0
        _Sun("Direction",Vector)=(7,8,-4,0)
        _Dark("Night", Float)=0
        _Shore("Distance to coast",2D)="white" {}
    }
    SubShader
    {
        Tags { "RenderPipeline"="HDRenderPipeline" "Queue"="Transparent-82" "RenderType"="Transparent" }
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
            TEXTURE2D(_Shore);
            SAMPLER(sampler_Shore);
            CBUFFER_START(UnityPerMaterial)
                float _Dark,_Native;
                float4 _Sun;
            CBUFFER_END
            struct Varyings {float4 position:SV_POSITION;float3 sea:TEXCOORD0;};
            Varyings Vert(float3 p:POSITION){
                Varyings o;
                // Concentrate vertices at the tide line and push the outer rings to the horizon.
                float2 delta=p.xz-float2(0,96);
                float2 edge=saturate((abs(delta)-390)/380);
                p.xz+=sign(delta)*edge*edge*3200;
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
                if(_Native>.5)clip(12-shore);
                float2 wind=float2(.86,.49);
                float t=_Time.y;
                float slow=Noise(.087*x+float2(.071,-.043)*t);
                float swell=Noise(.037*x-wind*t*.114);
                float depth=shore*(.72+.65*swell)+1.13*slow;
                float chop=Noise(x*.54-_Time.y*.22);
                float grain=Noise(x*2.3-_Time.y*.33);
                float2 drift=float2(slow,swell);
                float bed=Noise(x*.49+drift*.38)+.52*Noise(x*1.53+drift);
                float lace=Noise(4.4*x+drift*4-t*wind*.68);
                x+=drift*5+chop*.48;
                float2 slope=0;
                float crest=0;
                float2 dir=normalize(float2(1,.46));
                float k=.397,amplitude=.067;
                float footprint=max(length(ddx(x)),length(ddy(x)));
                for(int j=0;j<11;j++){
                    float fade=1-smoothstep(.45,3.1,k*footprint);
                    float a=k*dot(x,dir)-sqrt(9.81*k)*_Time.y+chop*3;
                    float s=sin(a),c=cos(a);
                    slope+=dir*(c+.3*c*s)*amplitude*fade;
                    crest+=s*fade*amplitude;
                    x-=dir*c*amplitude/k;
                    dir=mul(float2x2(.565,-.825,.825,.565),dir);
                    k*=1.91;amplitude*=.894;
                }
                float3 N=normalize(float3(-slope.x,1,-slope.y));
                float3 V=normalize(_WorldSpaceCameraPos-i.sea);
                float3 R=reflect(-V,N);
                float distance=length(_WorldSpaceCameraPos-i.sea);
                float f=.023+.55*pow(1-saturate(dot(N,V)),4.6);
                float shoal=exp(-depth*.091);
                float3 water=lerp(float3(.003,.036,.114),float3(.006,.128,.24),saturate(.3+crest*1.17+swell*.56));
                float3 shallows=lerp(float3(.006,.102,.15),float3(.028,.46,.385),smoothstep(.16,1.27,bed+.19*slow));
                water=lerp(water,shallows,shoal);
                float peak=sin(shore*1.32+slow*5.8+chop*1.73+t*2.17);
                float uprush=shore-1.14*peak-.71*sin(t*1.3+6*swell)-.31*grain;
                float film=.51*grain+.34*chop+.39*lace;
                float wash=saturate(1.1-uprush*.32);
                float foam=smoothstep(.62,1.14,film+.28*wash)*wash;
                float breakLine=abs(uprush-2.32-.83*grain-.4*lace);
                foam+=exp(-breakLine*1.81)*smoothstep(.35,.84,film)*.84;
                foam+=.32*smoothstep(.65,.84,film)*exp(-shore*.21);
                float whiteCaps=smoothstep(.171,.243,crest+.048*(grain-.5))*saturate((chop+lace-.64)*1.2);
                foam=saturate(foam+whiteCaps*.36);
                if(_Native>.5){
                    float spray=foam*smoothstep(.12,.5,film)*(.48+.4*slow);
                    return float4(float3(.73,.872,.913)*lerp(10800,522,_Dark)*GetCurrentExposureMultiplier(),spray);
                }
                float3 cloud=lerp(float3(.2,.356,.505),float3(.098,.237,.43),saturate(R.y*2.6));
                float spec=saturate(dot(R,normalize(_Sun.xyz)));
                float gleam=pow(spec,710)*4.3+pow(spec,82)*.23;
                float3 c=lerp(water,cloud,f)+gleam;
                c=lerp(c,float3(.68,.88,.967)*(.62+.49*lace),foam);
                float3 night=lerp(float3(.001,.009,.025)+water*.053,float3(.044,.064,.116),f)+gleam*.19;
                night+=float3(.058,.103,.141)*foam;
                float haze=1-exp(-.00117*distance);
                c=lerp(c,float3(.195,.331,.493),haze);
                float horizon=1-smoothstep(740,3010,distance);
                return float4(lerp(c*10150,night*3850,_Dark)*GetCurrentExposureMultiplier(),horizon);
            }
            ENDHLSL
        }
    }
}
