Shader "Custom/SynthwaveSkybox"
{
    Properties
    {
        _TopColor ("Top Color", Color) = (0,0,0,1)
        _BottomColor ("Bottom Color", Color) = (0.1,0.1,0.3,1)
        _HorizonColor ("Horizon Color", Color) = (1,0.5,0,1)
        _StarIntensity ("Star Intensity", Range(0,1)) = 0.8
        _StarTex ("Star Texture", 2D) = "white" {}
        _SunTex ("Sun Texture", 2D) = "white" {}
        _SunPosition ("Sun Position", Vector) = (0.5, 0.5, 0, 0)
        _SunSize ("Sun Size", Float) = 0.2
    }
    SubShader
    {
        Tags { "Queue" = "Background" }
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata_t
            {
                float4 vertex : POSITION;
            };

            struct v2f
            {
                float4 pos : POSITION;
                float3 pos3 : TEXCOORD0;
            };

            sampler2D _StarTex;
            sampler2D _SunTex;
            float4 _TopColor;
            float4 _BottomColor;
            float4 _HorizonColor;
            float _StarIntensity;
            float4 _SunPosition; // (x, y, 0, 0) where x and y are normalized coordinates (0 to 1)
            float _SunSize;

            v2f vert (appdata_t v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.pos3 = v.vertex.xyz;
                return o;
            }

            half4 frag (v2f i) : SV_Target
            {
                // Compute the gradient color for the sky
                float gradient = (i.pos3.y + 1) * 0.5; // Normalize the y coordinate
                half4 skyColor = lerp(_BottomColor, _TopColor, gradient);

                // Compute the horizon effect
                float horizon = smoothstep(-0.5, 1.0, i.pos3.y);

                // Add horizon color
                skyColor = lerp(skyColor, _HorizonColor, horizon);

                // Compute star field effect
                float2 uv = i.pos3.xy * 0.5 + 0.5; // Normalize UVs
                float star = tex2D(_StarTex, uv).r * _StarIntensity;
                float noise = (sin(i.pos3.x * 10.0) * cos(i.pos3.y * 10.0)) * 0.5 + 0.5;
                float starField = star * noise;

                // Add the sun effect
                float2 sunUV = (uv - _SunPosition.xy) * 2.0; // Scale and center UV coordinates
                float sunDist = length(sunUV);
                float sun = smoothstep(_SunSize, _SunSize - 0.05, 1.0 - sunDist);

                // Combine stars, sun, and the sky color
                return half4(skyColor.rgb + starField + sun, 1);
            }
            ENDCG
        }
    }
    FallBack "Skybox"
}
