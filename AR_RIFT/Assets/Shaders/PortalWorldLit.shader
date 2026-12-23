// SPDX-License-Identifier: Apache-2.0
Shader "ARRift/Portal/WorldLit"
{
    Properties
    {
        [IntRange] _StencilRef ("Stencil Reference ID", Range(1, 255)) = 1
        _BaseColor ("Base Color", Color) = (0.14, 0.24, 0.36, 1)
        _EmissionColor ("Emission Color", Color) = (0.04, 0.14, 0.22, 1)
        _RimColor ("Rim Color", Color) = (0.28, 0.85, 0.95, 1)
        _RimPower ("Rim Power", Range(1, 8)) = 3.2
        _FogColor ("Pocket World Fog Color", Color) = (0.05, 0.11, 0.20, 1)
        _FogDensity ("Pocket World Fog Density", Range(0, 0.25)) = 0.065
        _MainTex ("Albedo Texture", 2D) = "white" {}
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Opaque"
            "Queue" = "Geometry+10"
        }

        ZWrite On
        ZTest LEqual
        Cull Back

        Stencil
        {
            Ref [_StencilRef]
            Comp Equal
            Pass Keep
        }

        Pass
        {
            Name "PortalWorldForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float4 _EmissionColor;
                float4 _RimColor;
                float _RimPower;
                float4 _FogColor;
                float _FogDensity;
                float4 _MainTex_ST;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float2 uv : TEXCOORD2;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                VertexPositionInputs posInputs = GetVertexPositionInputs(input.positionOS.xyz);
                VertexNormalInputs normInputs = GetVertexNormalInputs(input.normalOS);
                output.positionCS = posInputs.positionCS;
                output.positionWS = posInputs.positionWS;
                output.normalWS = normInputs.normalWS;
                output.uv = TRANSFORM_TEX(input.uv, _MainTex);
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float3 normalWS = normalize(input.normalWS);
                float3 viewDirWS = normalize(GetWorldSpaceViewDir(input.positionWS));
                Light mainLight = GetMainLight();

                float ndotl = saturate(dot(normalWS, mainLight.direction));
                half3 texColor = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv).rgb;
                half3 albedo = texColor * _BaseColor.rgb;

                half3 ambient = SampleSH(normalWS) * 0.45 * albedo;
                half3 diffuse = albedo * mainLight.color * (ndotl * 0.85 + 0.15);
                float rim = pow(1.0 - saturate(dot(normalWS, viewDirWS)), _RimPower);
                half3 color = ambient + diffuse + _EmissionColor.rgb + _RimColor.rgb * rim * 0.55;

                // Distance fog inside the pocket world enhances genuine depth cues.
                float dist = length(_WorldSpaceCameraPos - input.positionWS);
                float fogFactor = saturate(1.0 - exp(-pow(dist * _FogDensity, 1.45)));
                color = lerp(color, _FogColor.rgb, fogFactor);

                return half4(color, 1.0);
            }
            ENDHLSL
        }
    }

    FallBack Off
}
