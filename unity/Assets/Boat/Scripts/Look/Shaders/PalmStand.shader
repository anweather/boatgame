// The palms drawn many at a time (F49, PalmStand.cs, PalmStand.hlsl): Boat/Palm's look (URP's Lit, its forward, shadow and depth passes as they are, each corner moved in the wind as a palm's), but no renderer of its own: every palm of a level and shape is one draw a part, its places and dither bands from a buffer, so a palm crossing its line cross-fades between its whole and plain shapes. Kept in a build by Boat/Palm's fallback.
Shader "Boat/Palm Stand"
{
    Properties
    {
        _WorkflowMode("WorkflowMode", Float) = 1.0
        [MainTexture] _BaseMap("Albedo", 2D) = "white" {}
        [MainColor] _BaseColor("Color", Color) = (1,1,1,1)
        _Cutoff("Alpha Cutoff", Range(0.0, 1.0)) = 0.5
        _Smoothness("Smoothness", Range(0.0, 1.0)) = 0.5
        _SmoothnessTextureChannel("Smoothness texture channel", Float) = 0
        _Metallic("Metallic", Range(0.0, 1.0)) = 0.0
        _MetallicGlossMap("Metallic", 2D) = "white" {}
        _SpecColor("Specular", Color) = (0.2, 0.2, 0.2)
        _SpecGlossMap("Specular", 2D) = "white" {}
        [ToggleOff] _SpecularHighlights("Specular Highlights", Float) = 1.0
        [ToggleOff] _EnvironmentReflections("Environment Reflections", Float) = 1.0
        _BumpScale("Scale", Float) = 1.0
        _BumpMap("Normal Map", 2D) = "bump" {}
        _Parallax("Scale", Range(0.005, 0.08)) = 0.005
        _ParallaxMap("Height Map", 2D) = "black" {}
        _OcclusionStrength("Strength", Range(0.0, 1.0)) = 1.0
        _OcclusionMap("Occlusion", 2D) = "white" {}
        [HDR] _EmissionColor("Color", Color) = (0,0,0)
        _EmissionMap("Emission", 2D) = "white" {}
        _DetailMask("Detail Mask", 2D) = "white" {}
        _DetailAlbedoMapScale("Scale", Range(0.0, 2.0)) = 1.0
        _DetailAlbedoMap("Detail Albedo x2", 2D) = "linearGrey" {}
        _DetailNormalMapScale("Scale", Range(0.0, 2.0)) = 1.0
        [Normal] _DetailNormalMap("Normal Map", 2D) = "bump" {}
        [HideInInspector] _ClearCoatMask("_ClearCoatMask", Float) = 0.0
        [HideInInspector] _ClearCoatSmoothness("_ClearCoatSmoothness", Float) = 0.0
        _Surface("__surface", Float) = 0.0
        _Blend("__blend", Float) = 0.0
        _Cull("__cull", Float) = 2.0
        [ToggleUI] _AlphaClip("__clip", Float) = 0.0
        [HideInInspector] _SrcBlend("__src", Float) = 1.0
        [HideInInspector] _DstBlend("__dst", Float) = 0.0
        [HideInInspector] _SrcBlendAlpha("__srcA", Float) = 1.0
        [HideInInspector] _DstBlendAlpha("__dstA", Float) = 0.0
        [HideInInspector] _ZWrite("__zw", Float) = 1.0
        [HideInInspector] _BlendModePreserveSpecular("_BlendModePreserveSpecular", Float) = 1.0
        [HideInInspector] _AlphaToMask("__alphaToMask", Float) = 0.0
        [ToggleUI] _ReceiveShadows("Receive Shadows", Float) = 1.0
        _QueueOffset("Queue offset", Float) = 0.0
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "RenderPipeline" = "UniversalPipeline"
            "UniversalMaterialType" = "Lit"
            "IgnoreProjector" = "True"
        }
        LOD 300

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            Blend[_SrcBlend][_DstBlend], [_SrcBlendAlpha][_DstBlendAlpha]
            ZWrite[_ZWrite]
            Cull[_Cull]
            AlphaToMask[_AlphaToMask]

            HLSLPROGRAM
            #pragma target 4.5
            #define PROCEDURAL_INSTANCING_ON
            #define UNITY_INSTANCING_PROCEDURAL_FUNC PalmSetup
            #pragma vertex PalmForwardVertex
            #pragma fragment PalmForwardFragment
            #pragma multi_compile_local_fragment _ STAND_IN_FADES
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ LEAF_LIT
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile _ EVALUATE_SH_MIXED EVALUATE_SH_VERTEX
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_BLENDING
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_BOX_PROJECTION
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_ATLAS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile_fragment _ _SCREEN_SPACE_IRRADIANCE
            #pragma multi_compile_fragment _ _DBUFFER_MRT1 _DBUFFER_MRT2 _DBUFFER_MRT3
            #pragma multi_compile_fragment _ _LIGHT_COOKIES
            #pragma multi_compile _ _LIGHT_LAYERS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #include_with_pragmas "Packages/com.unity.render-pipelines.core/ShaderLibrary/FoveatedRenderingKeywords.hlsl"
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/RenderingLayers.hlsl"
            #pragma multi_compile_fragment _ REFLECTION_PROBE_ROTATION
            #pragma multi_compile_fragment _ DEBUG_DISPLAY
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/ProbeVolumeVariants.hlsl"
            #include "../../World/Shaders/LeafShadow.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitForwardPass.hlsl"
            #include "PalmSway.hlsl"
            #include "PalmLeaf.hlsl"
            #include "PalmStand.hlsl"

            Varyings PalmForwardVertex(PalmInput p, out float2 leaf : TEXCOORD12)
            {
                PalmBegin(p.instanceID);
                PalmCorner c = PalmPulled(p);
                Attributes a = (Attributes)0;
                a.instanceID = p.instanceID;
                a.positionOS = float4(PalmSwayedBent(c.position, c.sway, c.crown), 1.0);
                a.normalOS = c.normal;
                a.tangentOS = float4(1.0, 0.0, 0.0, 1.0);
                a.texcoord = c.uv;
                leaf = PalmLeaf(c.position, c.sway, c.crown);
                Varyings o = LitPassVertex(a);
                return o;
            }

            void PalmForwardFragment(Varyings input, float2 leaf : TEXCOORD12, out half4 outColor : SV_Target0
            #ifdef _WRITE_RENDERING_LAYERS
                , out uint outRenderingLayers : SV_Target1
            #endif
            )
            {
                PalmBegin(input.instanceID);
                StandInClip(input.positionCS.xy, palmBand);
                LitPassFragment(input, outColor
            #ifdef _WRITE_RENDERING_LAYERS
                    , outRenderingLayers
            #endif
                );
                outColor.rgb += PalmLeafAdded(input.positionWS, input.normalWS, input.uv, leaf);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            ZWrite On
            ZTest LEqual
            ColorMask 0
            Cull[_Cull]

            HLSLPROGRAM
            #pragma target 4.5
            #define PROCEDURAL_INSTANCING_ON
            #define UNITY_INSTANCING_PROCEDURAL_FUNC PalmSetup
            #pragma vertex PalmShadowVertex
            #pragma fragment PalmShadowFragment
            #pragma multi_compile_local_fragment _ STAND_IN_FADES
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/ShadowCasterPass.hlsl"
            #include "PalmSway.hlsl"
            #include "PalmStand.hlsl"

            Varyings PalmShadowVertex(PalmInput p)
            {
                PalmBegin(p.instanceID);
                PalmCorner c = PalmPulled(p);
                Attributes a = (Attributes)0;
                a.instanceID = p.instanceID;
                a.positionOS = float4(PalmSwayed(c.position, c.sway, c.crown), 1.0);
                a.normalOS = c.normal;
                a.texcoord = c.uv;
                Varyings o = ShadowPassVertex(a);
                return o;
            }

            half4 PalmShadowFragment(Varyings input) : SV_TARGET
            {
                PalmBegin(input.instanceID);
                StandInClip(input.positionCS.xy, palmBand);
                return ShadowPassFragment(input);
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On
            ColorMask R
            Cull[_Cull]

            HLSLPROGRAM
            #pragma target 4.5
            #define PROCEDURAL_INSTANCING_ON
            #define UNITY_INSTANCING_PROCEDURAL_FUNC PalmSetup
            #pragma vertex PalmDepthVertex
            #pragma fragment PalmDepthFragment
            #pragma multi_compile_local_fragment _ STAND_IN_FADES
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/DepthOnlyPass.hlsl"
            #include "PalmSway.hlsl"
            #include "PalmStand.hlsl"

            Varyings PalmDepthVertex(PalmInput p)
            {
                PalmBegin(p.instanceID);
                PalmCorner c = PalmPulled(p);
                Attributes a = (Attributes)0;
                a.instanceID = p.instanceID;
                a.position = float4(PalmSwayedBent(c.position, c.sway, c.crown), 1.0);
                a.texcoord = c.uv;
                Varyings o = DepthOnlyVertex(a);
                return o;
            }

            half PalmDepthFragment(Varyings input) : SV_TARGET
            {
                PalmBegin(input.instanceID);
                StandInClip(input.positionCS.xy, palmBand);
                return DepthOnlyFragment(input);
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }
            ZWrite On
            Cull[_Cull]

            HLSLPROGRAM
            #pragma target 4.5
            #define PROCEDURAL_INSTANCING_ON
            #define UNITY_INSTANCING_PROCEDURAL_FUNC PalmSetup
            #pragma vertex PalmDepthNormalsVertex
            #pragma fragment PalmDepthNormalsFragment
            #pragma multi_compile_local_fragment _ STAND_IN_FADES
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/RenderingLayers.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitDepthNormalsPass.hlsl"
            #include "PalmSway.hlsl"
            #include "PalmStand.hlsl"

            Varyings PalmDepthNormalsVertex(PalmInput p)
            {
                PalmBegin(p.instanceID);
                PalmCorner c = PalmPulled(p);
                Attributes a = (Attributes)0;
                a.instanceID = p.instanceID;
                a.positionOS = float4(PalmSwayedBent(c.position, c.sway, c.crown), 1.0);
                a.tangentOS = float4(1.0, 0.0, 0.0, 1.0);
                a.texcoord = c.uv;
                a.normal = c.normal;
                Varyings o = DepthNormalsVertex(a);
                return o;
            }

            void PalmDepthNormalsFragment(Varyings input, out half4 outNormalWS : SV_Target0
            #ifdef _WRITE_RENDERING_LAYERS
                , out uint outRenderingLayers : SV_Target1
            #endif
            )
            {
                PalmBegin(input.instanceID);
                StandInClip(input.positionCS.xy, palmBand);
                DepthNormalsFragment(input, outNormalWS
            #ifdef _WRITE_RENDERING_LAYERS
                    , outRenderingLayers
            #endif
                );
            }
            ENDHLSL
        }
    }

    FallBack "Universal Render Pipeline/Lit"
}
