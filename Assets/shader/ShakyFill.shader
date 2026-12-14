Shader "Custom/ShakyFill"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Color", Color) = (0,0,0,1)
        _OutlineWidth ("Outline Width", Range(0, 0.5)) = 0.05
        _ShakeSpeed ("Shake Framerate", Float) = 12.0
        _ShakeAmount ("Shake Amount", Range(0, 20.0)) = 0.05
        _NoiseScale ("Noise Scale", Range(0.01, 20.0)) = 1.0
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent+1"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }

        Cull Off
        Lighting Off
        ZWrite Off
        Blend One OneMinusSrcAlpha

        Stencil
        {
            Ref 1
            Comp NotEqual
        }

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
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
                float2 worldPos : TEXCOORD1;
                float2 worldToUV : TEXCOORD2;
            };

            sampler2D _MainTex;
            fixed4 _Color;
            float _OutlineWidth;
            float _ShakeSpeed;
            float _ShakeAmount;
            float _NoiseScale;

            float hash(float2 p)
            {
                p = frac(p * float2(123.34, 456.21));
                p += dot(p, p + 45.32);
                return frac(p.x * p.y);
            }

            float noise(float2 p)
            {
                float2 i = floor(p);
                float2 f = smoothstep(0.0, 1.0, frac(p));
                float a = hash(i);
                float b = hash(i + float2(1, 0));
                float c = hash(i + float2(0, 1));
                float d = hash(i + float2(1, 1));
                return lerp(lerp(a, b, f.x), lerp(c, d, f.x), f.y) * 2.0 - 1.0;
            }

            float sampleAlpha(float2 uv)
            {
                if (uv.x < 0.0 || uv.x > 1.0 || uv.y < 0.0 || uv.y > 1.0)
                    return 0.0;
                return tex2D(_MainTex, uv).a;
            }

            v2f vert(appdata v)
            {
                v2f o;

                float2 scale = max(float2(
                    length(unity_ObjectToWorld._m00_m10_m20),
                    length(unity_ObjectToWorld._m01_m11_m21)
                ), 0.0001);

                float margin = (_OutlineWidth + _ShakeAmount) * 1.5;
                float2 expand = margin / scale;
                float2 halfSize = max(abs(v.vertex.xy), 0.0001);

                o.uv = (v.uv - 0.5) * ((halfSize + expand) / halfSize) + 0.5;
                v.vertex.xy += sign(v.uv - 0.5) * expand;

                o.vertex = UnityObjectToClipPos(v.vertex);
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xy;
                o.worldToUV = 1.0 / (halfSize * 2.0 * scale);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                static const float2 dirs[8] = {
                    float2(-1, -1), float2(0, -1), float2(1, -1),
                    float2(-1,  0),                float2(1,  0),
                    float2(-1,  1), float2(0,  1), float2(1,  1)
                };

                float time = floor(_Time.y * _ShakeSpeed) / _ShakeSpeed;
                float2 p = i.worldPos * _NoiseScale;

                float2 wave = float2(
                    noise(p + float2(time * 7.3, time * 3.1)),
                    noise(p + float2(-time * 4.7, time * 8.9) + 19.3)
                );

                float2 shakenUV = i.uv + wave * _ShakeAmount * i.worldToUV;
                float2 radiusUV = _OutlineWidth * i.worldToUV;

                float alpha = 0.0;
                for (int s = 0; s < 8; s++)
                {
                    alpha = max(alpha, sampleAlpha(shakenUV + dirs[s] * radiusUV));
                }

                fixed4 col = _Color;
                col.a *= alpha;
                clip(col.a - 0.01);
                col.rgb *= col.a;
                return col;
            }
            ENDCG
        }
    }
}
