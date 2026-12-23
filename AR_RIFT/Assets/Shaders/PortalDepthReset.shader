// SPDX-License-Identifier: Apache-2.0
Shader "ARRift/Portal/DepthReset"
{
    Properties
    {
        [IntRange] _StencilRef ("Stencil Reference ID", Range(1, 255)) = 1
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Opaque"
            "Queue" = "Geometry-5"
        }

        // Clears depth strictly inside stencil aperture so virtual pocket world geometry
        // can render cleanly at full 3D depth without fighting real-world background depth.
        ColorMask 0
        ZWrite On
        ZTest Always
        Cull Back

        Stencil
        {
            Ref [_StencilRef]
            Comp Equal
            Pass Keep
        }

        Pass
        {
            Name "PortalDepthReset"
            Tags { "LightMode" = "SRPDefaultUnlit" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                float4 clipPos = TransformObjectToHClip(input.positionOS.xyz);
                // Force depth to far plane safely for both reversed-Z (Vulkan/Metal/DX) and standard-Z (OpenGL ES).
                #if UNITY_REVERSED_Z
                    clipPos.z = 0.0001 * clipPos.w;
                #else
                    clipPos.z = 0.9999 * clipPos.w;
                #endif
                output.positionCS = clipPos;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                return half4(0, 0, 0, 0);
            }
            ENDHLSL
        }
    }

    FallBack Off
}
