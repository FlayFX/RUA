Shader "Rua/Ceu" {
    Properties { _Day("Day", Range(0,1))=1 _Dusk("Dusk",Range(0,1))=0 }
    SubShader {
        Tags {"Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" "RenderPipeline"="UniversalPipeline"}
        Cull Off ZWrite Off
        Pass {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct V {float4 p:SV_POSITION; float3 ray:TEXCOORD0;};
            float _Day,_Dusk;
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
