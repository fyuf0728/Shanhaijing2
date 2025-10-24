Shader "Custom/StretchEffect"
{
    Properties
    {
        _MainTex ("Base Texture", 2D) = "white" {}
        _StretchX ("Stretch X", Float) = 2.0 // X轴拉伸倍数
        _StretchY ("Stretch Y", Float) = 1.5 // Y轴拉伸倍数
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 100

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float _StretchX;
            float _StretchY;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                // 计算拉伸后的UV（原始UV范围是0~1，拉伸后需要调整中心点避免偏移）
                o.uv = (v.uv - 0.5) / float2(_StretchX, _StretchY) + 0.5;
                o.uv = TRANSFORM_TEX(o.uv, _MainTex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // 采样拉伸后的纹理
                fixed4 col = tex2D(_MainTex, i.uv);
                return col;
            }
            ENDCG
        }
    }
}