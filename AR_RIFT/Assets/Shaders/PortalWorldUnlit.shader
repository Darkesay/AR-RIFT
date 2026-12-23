// SPDX-License-Identifier: Apache-2.0
Shader "ARRift/Portal/WorldUnlit"
{
    Properties
    {
        [IntRange] _StencilRef ("Stencil Reference ID", Range(1, 255)) = 1
        _TopColor ("Sky Top Color", Color) = (0.04, 0.08, 0.22, 1)
        _HorizonColor ("Sky Horizon Color", Color) = (0.10, 0.42, 0.58, 1)
        _Intensity ("Emissive Intensity", Range(0.2, 3.0)) = 1.15
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Opaque"
            "Queue" = "Geometry+15"
        }

        ZWrite On
        ZTest LEqual
        Cull Front

        Stencil
        {
            Ref [_StencilRef]
            Comp Equal
            Pass Keep
        }

        Pass
        {
            Name "PortalWorldSkyDome"
            Tags { "LightMode" = "SRPDefaultUnlit" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _TopColor;
                float4 _HorizonColor;
                float _Intensity;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 localDir : TEXCOORD0;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.localDir = normalize(input.positionOS.xyz);
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float t = saturate(input.localDir.y * 0.85 + 0.25);
                half3 sky = lerp(_HorizonColor.rgb, _TopColor.rgb, t) * _Intensity;
                // Subtle distant aurora band inside the pocket sky dome.
                float band = exp(-abs(input.localDir.y - 0.18) * 14.0) * (0.5 + 0.5 * sin(input.localDir.x * 9.0 + _Time.y * 0.7));
                sky += half3(0.08, 0.35, 0.42) * band * 0.55;
                return half4(sky, 1.0);
            }
            ENDHLSL
        }
    }

    FallBack Off
}
