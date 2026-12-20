Shader "Rua/Ceu" {
    Properties { _Style("Palette",Float)=0 _Day("Day", Range(0,1))=1 _Dusk("Dusk",Range(0,1))=0 }
    SubShader {
        Tags {"Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" "RenderPipeline"="UniversalPipeline"}
        Cull Off ZWrite Off
        Pass {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct V {float4 p:SV_POSITION; float3 ray:TEXCOORD0;};
            float _Day,_Dusk,_Style; float4 _SunDirection;
            V vert(float4 pos:POSITION) { V v; v.p=TransformObjectToHClip(pos.xyz); v.ray=pos.xyz; return v; }
            float hash21(float2 p) {
                float3 p3=frac(p.xyx*float3(.1031,.1030,.0973));
                p3+=dot(p3,p3.yzx+33.33);
                return frac((p3.x+p3.y)*p3.z);
            }
            float n(float2 p) {
                float2 f=frac(p); f=f*f*(3-2*f); float2 i=floor(p);
                return lerp(lerp(hash21(i),hash21(i+float2(1,0)),f.x),lerp(hash21(i+float2(0,1)),hash21(i+1),f.x),f.y);
            }
            half4 frag(V i):SV_Target {
                float3 v=normalize(i.ray); float h=saturate(v.y);
                if(_Style>.5)
                {
                    // Large colour fields, no procedural speckle. Values in linear light.
                    float3 top = _Style<1.5 ? float3(.113,.159,.203)
                               : _Style<2.5 ? float3(.102,.168,.185)
                               : _Style<3.5 ? float3(.032,.079,.188)
                               : _Style<4.5 ? float3(.128,.074,.181) : float3(.021,.049,.10);
                    float3 low = _Style<1.5 ? float3(.82,.65,.493)
                               : _Style<2.5 ? float3(.49,.585,.565)
                               : _Style<3.5 ? float3(.644,.492,.433)
                               : _Style<4.5 ? float3(.924,.419,.311) : float3(.31,.424,.568);
                    float3 haze = lerp(low, float3(.76,.231,.117), _Dusk*.61);
                    float3 light = lerp(haze,top,smoothstep(-.12,.58,h));
                    float3 dark = lerp(float3(.034,.064,.124),float3(.004,.009,.032),smoothstep(0,.64,h));
                    if(_Style<2.5)
                    {
                        float2 wind=v.xz/(h+.09)*float2(.6,1.95)+_Time.x*.033;
                        light+=.09*smoothstep(.46,.85,n(wind))*smoothstep(.01,.35,h);
                    }
                    // Un disque bas derrière les toits et un halo chaud sur le ciel seulement.
                    float3 sun=normalize(_SunDirection.xyz);
                    float angle=max(0,1-dot(v,sun));
                    float3 glow=float3(1,.70,.37)*(.36*exp(-angle*9)+1.1*exp(-angle*170));
                    glow+=float3(5.8,4.6,3.4)*(1-smoothstep(.00029,.00044,angle));
                    return half4(lerp(dark,light,_Day)+glow*smoothstep(-.05,.14,sun.y)*_Day,1);
                }
                float3 sky=lerp(float3(.62,.83,.97),float3(.035,.285,.72),smoothstep(-.06,.65,h));
                float2 p=v.xz/(h+.09)*float2(1.2,2.7)+_Time.x*.11;
                float c=n(p)*.55+n(p*2.1)*.27+n(p*4.5)*.13+n(p*9)*.05;
                sky=lerp(sky,float3(1,1,.97),smoothstep(.55,.76,c)*.87*smoothstep(.02,.24,h));
                sky=lerp(sky,float3(1,.34,.14),_Dusk*pow(1-h,3));
                float3 night=lerp(float3(.046,.084,.177),float3(.006,.016,.055),h);
                night+=smoothstep(.9987,1,hash21(floor(v.xz/(h+.4)*420)))*h;
                return half4(lerp(night,sky,_Day),1);
            }
            ENDHLSL
        }
    }
}
