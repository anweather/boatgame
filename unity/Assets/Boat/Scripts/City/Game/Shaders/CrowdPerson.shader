// A town's or a village's people from some metres off (#149, CrowdBake): URP's Lit, its forward, shadow, depth and normals passes as they are, each point first put where
// the person's act has it by CrowdPerson.hlsl; many people of one build in one draw, each a row of the colours (_BaseMap).
Shader "Boat/Crowd Person"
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
        _Cull("__cull", Float) = 0.0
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
        [NoScaleOffset] _CrowdBones("The acts by the frame", 2D) = "black" {}
        [NoScaleOffset] _CrowdDrape("Where a cloak lies by the frame", 2D) = "black" {}
        _CrowdNeck("The neck in the arms-out stance", Vector) = (0,0,0,0)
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
            #pragma target 3.5
            #pragma vertex CrowdForwardVertex
            #pragma fragment CrowdForwardFragment
            #pragma shader_feature_local_vertex CROWD_FACE
            #pragma shader_feature_local CROWD_CLOAK
            #pragma multi_compile_fragment _ LOW_HAZE
            #define AIR_LOOKS
            #pragma multi_compile_fragment _ DARK_PLACES
            #pragma shader_feature_local _NORMALMAP
            #pragma shader_feature_local _RECEIVE_SHADOWS_OFF
            #pragma shader_feature_local_fragment CROWD_FADES
            #pragma shader_feature_local_fragment _ALPHATEST_ON
            #pragma shader_feature_local_fragment _EMISSION
            #pragma shader_feature_local_fragment _METALLICSPECGLOSSMAP
            #pragma shader_feature_local_fragment _SMOOTHNESS_TEXTURE_ALBEDO_CHANNEL_A
            #pragma shader_feature_local_fragment _OCCLUSIONMAP
            #pragma shader_feature_local_fragment _SPECULARHIGHLIGHTS_OFF
            #pragma shader_feature_local_fragment _ENVIRONMENTREFLECTIONS_OFF
            #pragma shader_feature_local_fragment _SPECULAR_SETUP
            #define _MAIN_LIGHT_SHADOWS_CASCADE 1
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_BLENDING
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_BOX_PROJECTION
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_ATLAS
            #define _SHADOWS_SOFT 1
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile_fragment _ _LIGHT_COOKIES
            #pragma multi_compile _ _LIGHT_LAYERS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ DEBUG_DISPLAY
            #pragma dynamic_branch _ FOG_EXP FOG_EXP2
            #pragma multi_compile_instancing
            #pragma instancing_options renderinglayer
            #ifdef DARK_PLACES
            #include "../../../Light/Shaders/LeafShadow.hlsl"
            #endif
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitForwardPass.hlsl"
            #include "CrowdPerson.hlsl"
            #include "../../../Air/Shaders/AiredLit.hlsl"
            #include "../../../Dark/Shaders/DarkPlaces.hlsl"
            #include "../../../Materials/Shaders/KitLit.hlsl"

            Varyings CrowdForwardVertex(CrowdAttributes p)
            {
                Attributes a = (Attributes)0;
                UNITY_SETUP_INSTANCE_ID(p);
                UNITY_TRANSFER_INSTANCE_ID(p, a);
                CrowdStood(p, a.texcoord);
                a.positionOS = CrowdBent(p.positionOS);
                a.normalOS = p.normalOS;
                a.tangentOS = float4(1.0, 0.0, 0.0, 1.0);
                return LitPassVertex(a);
            }

            void CrowdForwardFragment(
                Varyings input
                #ifdef CROWD_CLOAK
                , FRONT_FACE_TYPE face : FRONT_FACE_SEMANTIC
                #endif
                , out half4 outColor : SV_Target0
            )
            {
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                #ifdef CROWD_FADES
                CrowdFades(input.positionCS.xy);
                #endif

                SurfaceData surfaceData;
                InitializeStandardLitSurfaceData(input.uv, surfaceData);
                #ifdef CROWD_CLOAK
                half outside = IS_FRONT_VFACE(face, 1.0, 0.0);
                input.normalWS *= outside * 2.0 - 1.0;
                surfaceData.albedo *= lerp(0.45, 1.0, outside);
                surfaceData.occlusion *= lerp(0.35, 1.0, outside);
                #endif


                InputData inputData;
                InitializeInputData(input, surfaceData.normalTS, inputData);
                SETUP_DEBUG_TEXTURE_DATA(inputData, UNDO_TRANSFORM_TEX(input.uv, _BaseMap));


                InitializeBakedGIData(input, inputData);

                #ifdef DARK_PLACES
                DarkHere dark = DarkAt(inputData.positionWS, inputData.normalWS, _MainLightColor.rgb, 0.0);
                surfaceData.occlusion *= dark.sky;
                surfaceData.emission += surfaceData.albedo * dark.lamps;
                darkSunKept = dark.sun;
                #endif
                half4 color = KitLit(inputData, surfaceData, false);
                #ifdef DARK_PLACES
                half3 aired = AiredOrSceneFog(color.rgb, inputData.positionWS, inputData.fogCoord);
                color.rgb = AirWritten() ? DarkAired(color.rgb, aired, inputData.positionWS, dark.sky) : aired;
                #else
                color.rgb = AiredOrSceneFog(color.rgb, inputData.positionWS, inputData.fogCoord);
                #endif
                color.a = OutputAlpha(color.a, IsSurfaceTypeTransparent(_Surface));

                outColor = color;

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
            #pragma target 3.5
            #pragma vertex CrowdShadowVertex
            #pragma fragment ShadowPassFragment
            #pragma shader_feature_local_vertex CROWD_CLOAK
            #pragma shader_feature_local _ALPHATEST_ON
            #pragma shader_feature_local_fragment _SMOOTHNESS_TEXTURE_ALBEDO_CHANNEL_A
            #pragma multi_compile_instancing
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/ShadowCasterPass.hlsl"
            #include "CrowdPerson.hlsl"

            Varyings CrowdShadowVertex(CrowdAttributes p)
            {
                Attributes a = (Attributes)0;
                UNITY_SETUP_INSTANCE_ID(p);
                UNITY_TRANSFER_INSTANCE_ID(p, a);
                CrowdStood(p, a.texcoord);
                a.positionOS = float4(p.positionOS.xyz - p.normalOS * 0.015, 1.0);
                a.normalOS = p.normalOS;
                return ShadowPassVertex(a);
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
            #pragma target 3.5
            #pragma vertex CrowdDepthVertex
            #pragma fragment DepthOnlyFragment
            #pragma shader_feature_local_vertex CROWD_FACE
            #pragma shader_feature_local_vertex CROWD_CLOAK
            #pragma shader_feature_local _ALPHATEST_ON
            #pragma shader_feature_local_fragment _SMOOTHNESS_TEXTURE_ALBEDO_CHANNEL_A
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/DepthOnlyPass.hlsl"
            #include "CrowdPerson.hlsl"

            Varyings CrowdDepthVertex(CrowdAttributes p)
            {
                Attributes a = (Attributes)0;
                UNITY_SETUP_INSTANCE_ID(p);
                UNITY_TRANSFER_INSTANCE_ID(p, a);
                CrowdStood(p, a.texcoord);
                a.position = CrowdBent(p.positionOS);
                return DepthOnlyVertex(a);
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
            #pragma target 3.5
            #pragma vertex CrowdDepthNormalsVertex
            #pragma fragment DepthNormalsFragment
            #pragma shader_feature_local_vertex CROWD_FACE
            #pragma shader_feature_local_vertex CROWD_CLOAK
            #pragma shader_feature_local _NORMALMAP
            #pragma shader_feature_local _ALPHATEST_ON
            #pragma shader_feature_local_fragment _SMOOTHNESS_TEXTURE_ALBEDO_CHANNEL_A
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitDepthNormalsPass.hlsl"
            #include "CrowdPerson.hlsl"

            Varyings CrowdDepthNormalsVertex(CrowdAttributes p)
            {
                Attributes a = (Attributes)0;
                UNITY_SETUP_INSTANCE_ID(p);
                UNITY_TRANSFER_INSTANCE_ID(p, a);
                CrowdStood(p, a.texcoord);
                a.positionOS = CrowdBent(p.positionOS);
                a.normal = p.normalOS;
                a.tangentOS = float4(1.0, 0.0, 0.0, 1.0);
                return DepthNormalsVertex(a);
            }
            ENDHLSL
        }
    }

    FallBack Off
}
