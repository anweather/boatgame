// Paving as a street, a yard, a quay or a floor wears it (the material library, #1769): a mesh of its own laid a few centimetres over the ground, its corners carrying
// how far inside the paving's edge they lie in metres and the far look's mean (PavingLaid.Mean), then their place in the stones' own metres and which way a row of them runs
// there (PavingLaid.Way, or a street's own: across it and along it, so that its rows go round a bend with it), its sides sunk into the ground so that earth meets earth with no dot
// thrown away. Painted by PavingAged.hlsl from the small map of its stones, in those metres; lit by the sun with shadows, the sky, the clouds' shade and the
// fires near it, and through the air as the ground is. _PAVING_COURSED: cut stones in rows. _PAVING_DEEP: joints and hollows that move with the eye, near by. A material
// kept as a file asks for each, or a build leaves it out.
Shader "Boat/Paving"
{
    Properties
    {
        _PavingStone ("The stone, as light", Vector) = (0.41, 0.38, 0.33, 1)
        _PavingEarth ("The earth between, as light", Vector) = (0.2, 0.172, 0.137, 1)
        _PavingGreen ("What grows in the joints, as light", Vector) = (0.06, 0.088, 0.02, 1)
        _PavingShape ("Wide, strays, corner, dome", Vector) = (0.31, 0.72, 0.16, 0)
        _PavingJoint ("Row to row, joint new, joint old", Vector) = (0.31, 0.005, 0.022, 0)
        _PavingRim ("Rim new, rim old, open new, open old", Vector) = (0.007, 0.033, 0.012, 0.04)
        _PavingDeep ("Hollow, sinks, light afar", Vector) = (0.075, 0.035, 0.87, 0)
        _PavingMap ("The map's first square and its size", Vector) = (0, 0, 1, 1)
        [NoScaleOffset] _PavingStones ("The stones", 2D) = "white" {}
        [Toggle(_PAVING_COURSED)] _Coursed ("Cut stones in rows", Float) = 0
        [Toggle(_PAVING_DEEP)] _Deep ("Joints with depth, near by", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" "RenderPipeline" = "UniversalPipeline" }

        HLSLINCLUDE
        #define _MAIN_LIGHT_SHADOWS_CASCADE 1
        #define _SHADOWS_SOFT 1
        #define AIR_LOOKS
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        #include "../../Air/Shaders/CloudShadow.hlsl"
        #include "../../Light/Shaders/LowSun.hlsl"
        #include "../../Air/Shaders/Air.hlsl"
        #include "../../Light/Shaders/FireLight.hlsl"

        CBUFFER_START(UnityPerMaterial)
        float4 _PavingStone, _PavingEarth, _PavingGreen, _PavingShape, _PavingJoint, _PavingRim, _PavingDeep, _PavingMap;
        CBUFFER_END

        float4 PavedToClip(float3 positionOS)
        {
            return TransformWorldToHClip(WorldBent(TransformObjectToWorld(positionOS)));
        }
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma target 4.5
            #pragma multi_compile_fragment _ LOW_HAZE
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma shader_feature_local_fragment _PAVING_COURSED
            #pragma shader_feature_local_fragment _PAVING_DEEP
            #ifdef _PAVING_DEEP
            #define PAVING_DEEP
            #endif
            #include "PavingAged.hlsl"
            #include "../../Light/Shaders/GroundShade.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float4 lies : TEXCOORD0;
                float4 way : TEXCOORD1;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float4 way : TEXCOORD2;
                float4 lies : TEXCOORD3;
            };

            float2 Turned(float2 v, float2 row)
            {
                return float2(v.x * row.x + v.y * row.y, v.y * row.x - v.x * row.y);
            }

            float3 TurnedBack(float3 v, float2 row)
            {
                return float3(v.x * row.x - v.z * row.y, v.y, v.z * row.x + v.x * row.y);
            }

            Varyings Vert(Attributes input)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                o.normalWS = TransformObjectToWorldNormal(input.normalOS);
                o.positionCS = PavedToClip(input.positionOS.xyz);
                o.way = float4(input.way.xy, TransformObjectToWorldNormal(float3(input.way.z, 0.0, input.way.w)).xz);
                o.lies = input.lies;
                return o;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float3 p = input.positionWS, n = normalize(input.normalWS);
                float2 local = input.way.xy, row = normalize(input.way.zw), across = ddx(local), down = ddy(local);
                Light light = GetMainLight(TransformWorldToShadowCoord(p));
                float2 sight = 0.0, sunward = Turned(light.direction.xz, row);
                #ifdef PAVING_DEEP
                sight = Turned(PavedSight(p, n), row);
                #endif
                float lit = 1.0;
                PavingDot paved = PavingAgedOf(local, across, down, input.lies.x, input.lies.yzw, sight, float3(sunward.x, light.direction.y, sunward.y), lit);
                float3 bump = TurnedBack(paved.bump, row), bent = normalize(n - (bump - n * dot(bump, n)));
                float sunHere = CloudShadow(p.xz) * light.shadowAttenuation * lit;
                float facing = (saturate(dot(bent, light.direction)) + LowSunGrazing(bent, light.direction)) * saturate(dot(n, light.direction) * 6.0 + 0.3);
                half3 sum = light.color * (facing * sunHere) + SampleSH(bent) * GroundShadeAt(input.positionCS);
                sum += FireLightShadowedOn(p, bent, 0.25, _EffectTime, GetNormalizedScreenSpaceUV(input.positionCS));
                return half4(Aired(DulledFar(paved.colour * sum, p, 0.0), p), 1.0);
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On
            ColorMask R

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            float4 Vert(float4 positionOS : POSITION) : SV_POSITION
            {
                return PavedToClip(positionOS.xyz);
            }

            half4 Frag(float4 positionCS : SV_POSITION) : SV_Target
            {
                return 0;
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }
            ZWrite On

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
            };

            Varyings Vert(float4 positionOS : POSITION, float3 normalOS : NORMAL)
            {
                Varyings o;
                o.positionCS = PavedToClip(positionOS.xyz);
                o.normalWS = TransformObjectToWorldNormal(normalOS);
                return o;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                return half4(normalize(input.normalWS), 0.0);
            }
            ENDHLSL
        }
    }
}
