// SPDX-License-Identifier: Apache-2.0
Shader "ARRift/Portal/StencilMask"
{
    Properties
    {
        [IntRange] _StencilRef ("Stencil Reference ID", Range(1, 255)) = 1
        _ApertureOpen ("Aperture Open Factor", Range(0, 1)) = 1
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Opaque"
            "Queue" = "Geometry-10"
        }

        // Write stencil ONLY inside the upright doorway opening.
        // ColorMask 0 keeps the AR camera feed / simulation background visible outside the mask.
        ColorMask 0
        ZWrite Off
        ZTest LEqual
        Cull Back

        Stencil
        {
            Ref [_StencilRef]
            Comp Always
            Pass Replace
            Fail Keep
            ZFail Keep
        }

        Pass
        {
            Name "PortalStencilWrite"
            Tags { "LightMode" = "SRPDefaultUnlit" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float _ApertureOpen;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                // Iris-open animation expanding from doorway center during PortalActivation.
                float2 centered = (input.uv - 0.5) * float2(1.0, 1.0);
                float dist = length(centered) * 2.0;
                float maxRadius = max(_ApertureOpen * 1.45, 0.001);
                clip(maxRadius - dist);
                return half4(0, 0, 0, 0);
            }
            ENDHLSL
        }
    }

    FallBack Off
}
