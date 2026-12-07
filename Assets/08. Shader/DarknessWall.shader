Shader "Custom/DarknessWall"
{
    Properties
    {
        [HideInInspector] _MainTex ("Sprite", 2D) = "white" {}
        _DarkColor ("Dark Color", Color) = (0.02, 0.0, 0.05, 1)
        _EdgeColor ("Edge Color", Color) = (0.45, 0.1, 0.8, 1)
        _FadeWidth ("Fade Width", Float) = 1.2
        _GlowWidth ("Glow Width", Float) = 0.5
        _NoiseScale ("Noise Scale", Float) = 1.2
        _NoiseStrength ("Edge Noise Strength", Float) = 0.8
        _ScrollSpeed ("Scroll Speed", Float) = 0.6
        [HideInInspector] _EdgeDir ("Edge Dir", Vector) = (1, 0, 0, 0)
        [HideInInspector] _Length ("Length", Float) = 1
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes { float4 positionOS : POSITION; float2 uv : TEXCOORD0; float4 color : COLOR; };
            struct Varyings  { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; float3 positionWS : TEXCOORD1; float4 color : COLOR; };

            float4 _DarkColor, _EdgeColor, _EdgeDir;
            float _FadeWidth, _GlowWidth, _NoiseScale, _NoiseStrength, _ScrollSpeed, _Length;

            float hash(float2 p) { p = frac(p * float2(123.34, 456.21)); p += dot(p, p + 45.32); return frac(p.x * p.y); }
            float vnoise(float2 p)
            {
                float2 i = floor(p), f = frac(p);
                float a = hash(i), b = hash(i + float2(1,0)), c = hash(i + float2(0,1)), d = hash(i + float2(1,1));
                float2 u = f * f * (3 - 2 * f);
                return lerp(lerp(a, b, u.x), lerp(c, d, u.x), u.y);
            }
            float fbm(float2 p)
            {
                float v = 0, amp = 0.5;
                for (int k = 0; k < 4; k++) { v += amp * vnoise(p); p *= 2.0; amp *= 0.5; }
                return v;
            }

            Varyings vert(Attributes v)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                o.uv = v.uv;
                o.color = v.color;
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                float2 dir = normalize(_EdgeDir.xy);

                float t = dot(i.uv - 0.5, dir) + 0.5;
                float distToEdge = (1 - t) * _Length;

                float2 p = i.positionWS.xy * _NoiseScale;
                float time = _Time.y * _ScrollSpeed;
                float n1 = fbm(p - dir * time + float2(0, time * 0.3));
                float n2 = fbm(p * 2.3 + dir * time * 0.5);

                float edge = distToEdge + (n1 - 0.5) * 2.0 * _NoiseStrength;

                float alpha = smoothstep(0, _FadeWidth, edge);
                float glow  = 1 - smoothstep(0, _GlowWidth, edge);

                float3 col = _DarkColor.rgb * lerp(0.5, 1.5, n2);
                col = lerp(col, _EdgeColor.rgb, glow * 0.8);

                return half4(col, alpha * i.color.a);
            }
            ENDHLSL
        }
    }
}