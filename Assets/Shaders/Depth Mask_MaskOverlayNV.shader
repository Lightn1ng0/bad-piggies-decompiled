Shader "Depth Mask/MaskOverlayNV"
{
    Properties
    {
        _Color ("Main Color", Vector) = (1, 1, 1, 1)
        _MainTex ("Base (RGB) Trans (A)", 2D) = "white" {}
        _Radius ("Vignetting radius", Float) = 0.7
        _Softness ("Vignetting softness", Float) = 0.3
    }

    SubShader
    {
        LOD 100
        Tags
        {
            "Queue" = "Transparent+10"
            "RenderType" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
            "IgnoreProjector" = "True"
            "CanUseSpriteAtlas" = "True"
        }

        Pass
        {
            Name "Universal2D"
            LOD 100
            Tags
            {
                "LightMode" = "Universal2D"
                "Queue" = "Transparent+10"
                "RenderType" = "Transparent"
                "IgnoreProjector" = "True"
            }

            Blend SrcColor OneMinusSrcAlpha, SrcColor OneMinusSrcAlpha
            ColorMask RGB

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv         : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv         : TEXCOORD0;
                float2 screenPos  : TEXCOORD1;
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                half4 _Color;
                float _Radius;
                float _Softness;
            CBUFFER_END

            Varyings vert(Attributes input)
            {
                Varyings output;
                float4 clipPos = TransformObjectToHClip(input.positionOS.xyz);
                float4 halfClip = clipPos * 0.5;
                float2 projXY = float2(halfClip.x, halfClip.y * _ProjectionParams.x);

                output.positionCS = clipPos;
                output.uv = TRANSFORM_TEX(input.uv, _MainTex);
                output.screenPos = projXY + halfClip.w;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                half4 baseTex = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv) * _Color;

                float2 centered = input.screenPos - 0.5;
                float denom = (_Radius - _Softness) - _Radius;
                float t = saturate((length(centered) - _Radius) / denom);
                float smoothT = t * t * (3.0 - 2.0 * t);

                half3 darkened = baseTex.rgb * smoothT;
                half3 finalRGB = lerp(baseTex.rgb, darkened, half3(0.5h, 0.5h, 0.5h));

                return half4(finalRGB, baseTex.a);
            }
            ENDHLSL
        }
    }
}