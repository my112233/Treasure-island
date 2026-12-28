// URP 2D Renderer용 - 기존 물 스프라이트 / 타일맵에 바로 붙이는 굴절 쉐이더
// 사용법: 이 쉐이더로 머티리얼을 만들어 Tilemap Renderer(또는 Sprite Renderer)의 Material 슬롯에 넣기
// 필요 설정: 2D Renderer Data > Camera Sorting Layer Texture > Foremost Sorting Layer 를
//            "물 타일맵보다 뒤에 있는 마지막 Sorting Layer"로 지정
Shader "Custom/2D/WaterRefractionTilemap"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _NoiseTex    ("Distortion Noise", 2D) = "gray" {}
        _Strength    ("Refraction Strength", Range(0, 0.1)) = 0.015
        _Speed       ("Noise Scroll Speed (XY)", Vector) = (0.05, 0.03, 0, 0)
        _NoiseScale  ("Noise Scale (World)", Float) = 0.3
        _ArtOpacity  ("Water Art Opacity", Range(0, 1)) = 0.5
        [Toggle] _DownOnly ("Sample Below Only", Float) = 1
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
            "CanUseSpriteAtlas" = "True"
        }

        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            Tags { "LightMode" = "Universal2D" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv         : TEXCOORD0;
                float4 color      : COLOR;     // 타일맵/타일 Color 값
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv         : TEXCOORD0;
                float4 screenPos  : TEXCOORD1;
                float2 worldXY    : TEXCOORD2;
                float4 color      : COLOR;
            };

            TEXTURE2D(_MainTex);   SAMPLER(sampler_MainTex);
            TEXTURE2D(_NoiseTex);  SAMPLER(sampler_NoiseTex);
            TEXTURE2D(_CameraSortingLayerTexture);
            SAMPLER(sampler_CameraSortingLayerTexture);

            CBUFFER_START(UnityPerMaterial)
                float  _Strength;
                float4 _Speed;
                float  _NoiseScale;
                float  _ArtOpacity;
                float  _DownOnly;
            CBUFFER_END

            Varyings vert (Attributes v)
            {
                Varyings o;
                VertexPositionInputs p = GetVertexPositionInputs(v.positionOS.xyz);
                o.positionCS = p.positionCS;
                o.screenPos  = ComputeScreenPos(p.positionCS);
                // 타일 UV는 타일마다 0~1로 반복되므로, 노이즈는 월드 좌표로 → 타일 경계에 이음새 없음
                o.worldXY    = p.positionWS.xy;
                o.uv         = v.uv;
                o.color      = v.color;
                return o;
            }

            half4 frag (Varyings i) : SV_Target
            {
                // 기존 물 타일 그림
                half4 art = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv) * i.color;
                clip(art.a - 0.001);                         // 타일 그림이 없는 픽셀은 그리지 않음

                // 서로 다르게 흐르는 노이즈 두 장
                float2 uv1 = i.worldXY * _NoiseScale + _Time.y * _Speed.xy;
                float2 uv2 = i.worldXY * _NoiseScale * 1.37 - _Time.y * _Speed.xy * 0.73;
                float2 n = SAMPLE_TEXTURE2D(_NoiseTex, sampler_NoiseTex, uv1).rg
                         + SAMPLE_TEXTURE2D(_NoiseTex, sampler_NoiseTex, uv2).rg;
                n -= 1.0;                                    // [-1, 1]

                // 항상 아래쪽 화면에서만 가져오면 수면 바로 위 물체가 물속으로 끌려오지 않음
                if (_DownOnly > 0.5) n.y = -abs(n.y);

                float2 screenUV = i.screenPos.xy / i.screenPos.w;
                half3 bg = SAMPLE_TEXTURE2D(_CameraSortingLayerTexture,
                                            sampler_CameraSortingLayerTexture,
                                            screenUV + n * _Strength).rgb;

                // 굴절된 배경 위에 기존 물 그림을 얹기
                half3 col = lerp(bg, art.rgb, art.a * _ArtOpacity);
                return half4(col, 1.0);
            }
            ENDHLSL
        }
    }
}