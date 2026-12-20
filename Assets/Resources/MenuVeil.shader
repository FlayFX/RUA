Shader "Rua/MenuVeil"
{
    Properties { _MainTex("Camera",2D)="black"{} _Soft("Flou",2D)="black"{} _Fade("Bord",Float)=.54 }
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex, _Soft;
            float4 _Soft_TexelSize;
            float _Fade, _Blur, _Bag;
            half4 frag(v2f_img i) : SV_Target
            {
                float2 uv=i.uv, offset=_Soft_TexelSize.xy*1.22;
                half3 scene=tex2D(_MainTex,uv).rgb;
                half3 wash=tex2D(_Soft,uv).rgb*4;
                wash+=tex2D(_Soft,uv+offset).rgb;
                wash+=tex2D(_Soft,uv-offset).rgb;
                wash+=tex2D(_Soft,uv+offset*float2(1,-1)).rgb;
                wash+=tex2D(_Soft,uv+offset*float2(-1,1)).rgb;
                if(_Bag>.5) return half4(lerp(scene,wash*.125,_Blur)*.42,1);
                float mask=1-smoothstep(_Fade-.095,_Fade+.23,uv.x);
                float bottom=1-smoothstep(0,.155,uv.y);
                float shade=lerp(.88,.975,saturate(1-uv.x/_Fade));
                float3 tint=lerp(float3(.007,.010,.014),float3(.014,.018,.023),uv.y);
                half3 soft=lerp(scene,wash*.125,_Blur*mask);
                return half4(lerp(soft,tint,max(mask*shade,bottom*.55)),1);
            }
            ENDCG
        }
    }
}
