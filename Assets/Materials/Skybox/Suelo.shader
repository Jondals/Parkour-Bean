Shader "Custom/AnimatedGridFloor"
{
    Properties
    {
        _Color ("Color", Color) = (1, 1, 1, 1)
        _GridColor ("Grid Color", Color) = (0.0, 1.0, 1.0, 1.0)
        _GridSize ("Grid Size", Float) = 10
        _Speed ("Animation Speed", Float) = 1
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" }
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma exclude_renderers gles xbox360

            struct appdata_t
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
            };

            struct v2f
            {
                float4 pos : POSITION;
                float2 uv : TEXCOORD0;
            };

            float4 _Color;
            float4 _GridColor;
            float _GridSize;
            float _Speed;

            v2f vert (appdata_t v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.vertex.xy;
                return o;
            }

            float4 frag (v2f i) : SV_Target
            {
                float grid = abs(sin(i.uv.x * _GridSize + _Time.y * _Speed) * sin(i.uv.y * _GridSize + _Time.y * _Speed));
                float4 gridColor = _GridColor * grid;
                return lerp(_Color, gridColor, grid);
            }
            ENDCG
        }
    }
    FallBack "Diffuse"
}
