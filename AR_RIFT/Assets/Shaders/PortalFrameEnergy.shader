// SPDX-License-Identifier: Apache-2.0
Shader "ARRift/Portal/FrameEnergy"
{
    Properties
    {
        _PrimaryColor ("Primary Energy Color", Color) = (0.14, 0.88, 0.96, 1)
        _SecondaryColor ("Secondary Energy Color", Color) = (0.58, 0.32, 0.98, 1)
        _Intensity ("Energy Intensity", Range(0, 3)) = 1.0
        _PulseSpeed ("Pulse Speed", Range(0.1, 6.0)) = 2.2
        _ActivationProgress ("Activation Progress", Range(0, 1)) = 0.0
        _ReducedFlash ("Reduced Flash (0=Off, 1=On)", Range(0, 1)) = 0
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Transparent"
            "Queue" = "Transparent+20"
        }

        Blend SrcAlpha One
        ZWrite Off
        Cull Off

        Pass
        {
            Name "PortalFrameEnergy"
            Tags { "LightMode" = "SRPDefaultUnlit" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _PrimaryColor;
                float4 _SecondaryColor;
                float _Intensity;
                float _PulseSpeed;
                float _ActivationProgress;
                float _ReducedFlash;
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
                float effectiveSpeed = lerp(_PulseSpeed, min(_PulseSpeed, 0.45), _ReducedFlash);
                float effectiveIntensity = lerp(_Intensity, min(_Intensity, 0.45), _ReducedFlash);

                float wave = 0.5 + 0.5 * sin(input.uv.y * 18.0 - _Time.y * effectiveSpeed * 2.2 + input.uv.x * 6.2831);
                float shimmer = 0.65 + 0.35 * sin(_Time.y * effectiveSpeed + input.uv.x * 12.0);
                float edgeMask = 1.0 - abs(input.uv.x * 2.0 - 1.0);
                edgeMask = pow(saturate(edgeMask), 1.6);

                half3 col = lerp(_PrimaryColor.rgb, _SecondaryColor.rgb, wave);
                float alpha = saturate(edgeMask * shimmer * _ActivationProgress * effectiveIntensity);
                return half4(col * effectiveIntensity, alpha);
            }
            ENDHLSL
        }
    }

    FallBack Off
}
