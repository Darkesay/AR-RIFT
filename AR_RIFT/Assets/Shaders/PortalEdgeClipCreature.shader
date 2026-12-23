// SPDX-License-Identifier: Apache-2.0
Shader "ARRift/Portal/CreatureEdgeClip"
{
    Properties
    {
        [IntRange] _StencilRef ("Stencil Reference ID", Range(1, 255)) = 1
        _BaseColor ("Creature Base Color", Color) = (0.18, 0.36, 0.48, 1)
        _EmissionColor ("Bioluminescent Accent", Color) = (0.18, 0.92, 0.88, 1)
        _EmissionStrength ("Emission Strength", Range(0, 3)) = 1.1
        _PortalOrigin ("Portal Plane Origin (WS)", Vector) = (0, 0, 0, 0)
        _PortalNormal ("Portal Forward Normal (WS)", Vector) = (0, 0, 1, 0)
        _ClipBias ("Doorway Clip Bias", Float) = 0.01
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Opaque"
            "Queue" = "Geometry+20"
        }

        // PASS 1: Portion of creature BEHIND the portal doorway (inside pocket world).
        // Renders ONLY inside the stencil mask so legs/tail behind the wall never poke out into the room!
        Pass
        {
            Name "CreatureInsidePortal"
            Tags { "LightMode" = "UniversalForward" }
            ZWrite On
            ZTest LEqual
            Cull Back

            Stencil
            {
                Ref [_StencilRef]
                Comp Equal
                Pass Keep
            }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float4 _EmissionColor;
                float _EmissionStrength;
                float4 _PortalOrigin;
                float4 _PortalNormal;
                float _ClipBias;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                VertexPositionInputs posInputs = GetVertexPositionInputs(input.positionOS.xyz);
                VertexNormalInputs normInputs = GetVertexNormalInputs(input.normalOS);
                output.positionCS = posInputs.positionCS;
                output.positionWS = posInputs.positionWS;
                output.normalWS = normInputs.normalWS;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float normLen = max(length(_PortalNormal.xyz), 0.0001);
                float signedDist = dot(input.positionWS - _PortalOrigin.xyz, _PortalNormal.xyz / normLen);
                // Keep only behind-doorway fragments in the stencil-masked pass.
                clip(_ClipBias - signedDist);

                float3 n = normalize(input.normalWS);
                float3 v = normalize(GetWorldSpaceViewDir(input.positionWS));
                Light light = GetMainLight();
                float ndotl = saturate(dot(n, light.direction));
                float rim = pow(1.0 - saturate(dot(n, v)), 2.6);
                half3 color = _BaseColor.rgb * (ndotl * 0.8 + 0.25) + _EmissionColor.rgb * (rim * _EmissionStrength * 0.65);
                return half4(color, 1.0);
            }
            ENDHLSL
        }

        // PASS 2: Portion of creature IN FRONT of the portal doorway (emerged into the player's real room).
        // Renders unconditionally without stencil masking so it stands naturally in front of the doorway!
        Pass
        {
            Name "CreatureOutsidePortal"
            Tags { "LightMode" = "SRPDefaultUnlit" }
            ZWrite On
            ZTest LEqual
            Cull Back

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float4 _EmissionColor;
                float _EmissionStrength;
                float4 _PortalOrigin;
                float4 _PortalNormal;
                float _ClipBias;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                VertexPositionInputs posInputs = GetVertexPositionInputs(input.positionOS.xyz);
                VertexNormalInputs normInputs = GetVertexNormalInputs(input.normalOS);
                output.positionCS = posInputs.positionCS;
                output.positionWS = posInputs.positionWS;
                output.normalWS = normInputs.normalWS;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float normLen = max(length(_PortalNormal.xyz), 0.0001);
                float signedDist = dot(input.positionWS - _PortalOrigin.xyz, _PortalNormal.xyz / normLen);
                // Keep only front-of-doorway fragments in the unmasked real-world pass.
                clip(signedDist + _ClipBias);

                float3 n = normalize(input.normalWS);
                float3 v = normalize(GetWorldSpaceViewDir(input.positionWS));
                Light light = GetMainLight();
                float ndotl = saturate(dot(n, light.direction));
                float rim = pow(1.0 - saturate(dot(n, v)), 2.6);
                half3 color = _BaseColor.rgb * (ndotl * 0.8 + 0.25) + _EmissionColor.rgb * (rim * _EmissionStrength * 0.65);
                return half4(color, 1.0);
            }
            ENDHLSL
        }
    }

    FallBack Off
}
