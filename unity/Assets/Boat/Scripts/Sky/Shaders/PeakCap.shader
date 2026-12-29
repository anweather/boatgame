// The cloud that stands on an island's peak (B148, #1689; drawn by ForestBeacon with the sky's looks, FarCap's solid heaps without them): one thin cloud
// born on the weather slope, whole over the summit and poured down the lee side, where it tears and is gone. It is the stuff of the sky's own heaps
// (HeapStuff) read at a seventh of their size, a real cloud's thickness (CapDense), lit by the sky's sums at a sample, against a low sun as the clouds
// near by are, at any distance, and under an overcast the overcast's own grey. It is marched through a box of its own, so no other pixel pays for it,
// and ends softly at the ground (_PeakCapGround, the peak's heights); it hides behind whatever stands before its box's far side, and what stands within
// the box puts the cloud before it on itself (Air/Shaders/PeakCloud.hlsl; no read of the screen, D20). Four pixels side by side begin their march a
// quarter of a stride apart and share what they find (OfFour), so no grain is left where a low sun lights it hard.
// Over a saddle it is the sea of cloud pouring down the lee side (CloudPour.cs, SKY_POUR). With _PeakCap.w at 3 it is a table's cloth (TableCloth,
// brief 407): flat on the top, over the lee rim and down as far as _PeakCapReach.y, by the same heights. Those two lie on the land they hide, so each
// begins at its own front and not at its box's far side (CapOwnFront).
Shader "Boat/Peak Cap"
{
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-20" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            Blend One OneMinusSrcAlpha
            ZWrite Off
            ZTest LEqual
            Cull Front

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fragment _ LOW_HAZE
            #pragma multi_compile _ SKY_FLUFF SKY_HEAPS SKY_ALL SKY_MIXED
            #pragma multi_compile_fragment _ SKY_CLEAR_EVENING
            #pragma multi_compile_fragment _ SKY_POUR
            #include "SkyCommon.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Random.hlsl"
            #include "PeakCapForm.hlsl"
            #include "PeakCapMarch.hlsl"

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 trueWS : TEXCOORD0;
                nointerpolation float cast : TEXCOORD1;
            };

            Varyings Vert(float4 positionOS : POSITION)
            {
                Varyings o;
                o.trueWS = TransformObjectToWorld(positionOS.xyz);
                o.positionCS = TransformWorldToHClip(EarthBent(o.trueWS));
                o.cast = CapUnderCast();
                return o;
            }

            static const float4 CapTurns = float4(0.0, 0.5, 0.75, 0.25);

            float CapTurn(float2 pixel)
            {
                uint2 lane = (uint2)pixel & 1;
                return (InterleavedGradientNoise(floor(pixel * 0.5), 0) + CapTurns[lane.x + 2 * lane.y] * 4.0) * 0.25;
            }

            float4 OfFour(float4 own, float2 pixel)
            {
                float2 toward = 0.5 - (float2)((uint2)pixel & 1);
                own += toward.x * ddx_fine(own);
                return own + toward.y * ddy_fine(own);
            }

            half4 Frag(Varyings i, out float depth : SV_Depth) : SV_Target
            {
                depth = i.positionCS.z;
                Silver = _MoonSilver;
                float3 d = normalize(i.trueWS - _WorldSpaceCameraPos), sun = normalize(_SunDirection), light;
                float begins, transmit = CapMarched(d, sun, CapTurn(i.positionCS.xy), i.cast, true, light, begins);
                float4 own = 0.0;
                [branch] if (transmit < 1.0)
                {
                    float4 front = TransformWorldToHClip(_WorldSpaceCameraPos + (EarthBent(_WorldSpaceCameraPos + d * begins) - _WorldSpaceCameraPos) * CapPulled);
                    depth = front.z / front.w;
                    float3 seen = CapByNight(AiredToward(light / max(1.0 - transmit, 1e-4), i.trueWS), d, sun);
                    own = float4(seen, 1.0) * CapCovers(transmit) * CapKeptOf(AirSeenAt(i.trueWS));
                }
                return OfFour(own, i.positionCS.xy);
            }
            ENDHLSL
        }

        Pass
        {
            Name "By direction"
            Tags { "LightMode" = "PeakLights" }
            ZTest Always
            ZWrite Off
            Cull Off
            Blend Off

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex VertByDirection
            #pragma fragment FragByDirection
            #pragma multi_compile _ SKY_FLUFF SKY_HEAPS SKY_ALL SKY_MIXED
            #include "SkyCommon.hlsl"

            float4 _PeakEye;
            #define _WorldSpaceCameraPos _PeakEye.xyz
            #include "PeakCapForm.hlsl"
            #include "PeakCapMarch.hlsl"
            #include "../../Air/Shaders/PeakWay.hlsl"

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                nointerpolation float cast : TEXCOORD0;
            };

            Varyings VertByDirection(uint corner : SV_VertexID)
            {
                Varyings o;
                o.positionCS = float4(float2((corner << 1) & 2, corner & 2) * 2.0 - 1.0, 0.5, 1.0);
                o.cast = CapUnderCast();
                return o;
            }

            half4 FragByDirection(Varyings i) : SV_Target
            {
                Silver = _MoonSilver;
                float3 d = PeakWayAt(i.positionCS.xy / PeakWayTexels), sun = normalize(_SunDirection), light;
                float end, transmit = CapMarched(d, sun, 0.5, i.cast, false, light, end);
                if (transmit >= 1.0) return 0.0;
                return half4(CapByNight(light / max(1.0 - transmit, 1e-4), d, sun), 1.0) * CapCovers(transmit);
            }
            ENDHLSL
        }
    }
}
