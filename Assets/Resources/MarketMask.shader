Shader "Hidden/Rua/MarketMask"
{
    Properties { _MainTex ("JPEG de Tiago", 2D) = "white" {} }
    SubShader
    {
        Pass
        {
            ZTest Always ZWrite Off Cull Off
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            half4 frag(v2f_img input) : SV_Target
            {
                // Couverture inverse. Les seuils absorbent les faibles écarts de compression JPEG.
                half gray = tex2D(_MainTex, input.uv).r;
                half alpha = saturate((0.965h - gray) / 0.93h);
                return half4(1,1,1,alpha);
            }
            ENDCG
        }
    }
}
