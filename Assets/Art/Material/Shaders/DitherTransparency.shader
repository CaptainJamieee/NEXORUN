Shader "Dithered Transparent/Dithered"
{
    Properties 
    {
        _Color ("Color", Color) = (1,1,1,1)
    }

    SubShader
    {
        Tags
        { 
            "RenderType" = "Opaque"
            "Queue" = "Geometry" 
        }

        Pass
        {

            CGPROGRAM
            #include "UnityCG.cginc"
            #include "./Dither.cginc"
            #pragma vertex vert
            #pragma fragment frag

            float4 _Color;

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float2 texcoord : TEXCOORD0;
            };
            
            struct v2f
            {
                float4 pos      : POSITION;
                float2 uv       : TEXCOORD0;
                float4 spos     : TEXCOORD1;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.texcoord;
                o.spos = ComputeScreenPos(o.pos);

                return o;
            }

            float4 frag(v2f i) : COLOR
            {
                float4 col = _Color;
                ditherClip(i.spos.xy / i.spos.w, col.a);

                return col;
            }

            ENDCG
        }
    }
}