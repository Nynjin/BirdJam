// Unlit glow drawn over everything, without fog, so that it is seen through obstacles.
// The shape comes from the UVs: no texture is needed.
Shader "BirdJam/BirdVisionGlow"
{
    Properties
    {
        [HDR] _BaseColor ("Color", Color) = (1, 0.8, 0.2, 1)
        _CoreColor ("Core Color", Color) = (1, 1, 0.9, 1)
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent+100" "RenderType" = "Transparent" "IgnoreProjector" = "True" }

        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZTest Always
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half4 _CoreColor;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                output.color = input.color;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 centered = input.uv * 2.0 - 1.0;
                half glow = saturate(1.0 - length(centered));

                half4 color = lerp(_BaseColor, _CoreColor, glow * glow * glow) * input.color;
                color.a *= smoothstep(0.0, 1.0, glow);
                return color;
            }
            ENDHLSL
        }
    }
}
